using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Models;
using HabbitTracker.Repositories;

namespace HabbitTracker.ViewModels;

// Главный ViewModel для страницы списка привычек (HabitsPage)
// Управляет загрузкой, фильтрацией, отметкой выполнения и навигацией
public partial class HabitsListViewModel : ObservableObject
{
    private readonly IHabitRepository _habitRepository;
    private readonly IHabitCompletionRepository _completionRepository;
    private readonly ICategoryRepository _categoryRepository;

    // Полный список всех привычек до применения фильтров
    private List<HabitItemViewModel> _allHabits = new();

    // Отфильтрованный список, который отображается в CollectionView
    [ObservableProperty]
    private ObservableCollection<HabitItemViewModel> _habits = new();

    // Список категорий для Picker фильтрации
    [ObservableProperty]
    private ObservableCollection<Categories> _categories = new();

    // Выбранная категория — при изменении автоматически применяет фильтр
    // и уведомляет UI об изменении IsFilterActive
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFilterActive))]
    private Categories? _selectedCategory;

    // Текст поиска — при изменении автоматически применяет фильтр
    // и уведомляет UI об изменении IsFilterActive
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFilterActive))]
    private string _searchText = string.Empty;

    // Активен ли хотя бы один фильтр — управляет видимостью кнопки "Сбросить"
    public bool IsFilterActive =>
        SelectedCategory != null || !string.IsNullOrWhiteSpace(SearchText);

    // Флаг обновления через pull-to-refresh
    [ObservableProperty]
    private bool _isRefreshing;

    // Флаг загрузки — блокирует повторные запросы
    [ObservableProperty]
    private bool _isBusy;

    // Текст баннера "Сегодня выполнено: X / Y"
    [ObservableProperty]
    private string _summaryText = "Сегодня выполнено: 0 / 0";

    // Вспомогательный объект для подсчёта статистики в баннере
    public StatsViewModel Stats { get; } = new();

    public HabitsListViewModel(
        IHabitRepository habitRepository,
        IHabitCompletionRepository completionRepository,
        ICategoryRepository categoryRepository)
    {
        _habitRepository = habitRepository;
        _completionRepository = completionRepository;
        _categoryRepository = categoryRepository;
    }

    // Автоматически перефильтровывает список при изменении текста поиска
    partial void OnSearchTextChanged(string value) => ApplyFilters();

    // Автоматически перефильтровывает список при смене категории
    partial void OnSelectedCategoryChanged(Categories? value) => ApplyFilters();

    // Загружает привычки из базы данных (вызывается при открытии страницы)
    [RelayCommand]
    private async Task LoadHabitsAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            await LoadDataAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Обновляет список при pull-to-refresh (свайп вниз)
    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        try
        {
            await LoadDataAsync();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    // Отмечает привычку как выполненную сегодня и обновляет баннер
    [RelayCommand]
    private async Task MarkCompletedAsync(HabitItemViewModel item)
    {
        if (item is null || item.IsCompletedToday)
            return;

        var completion = new HabitCompletion { HabitId = item.Habit.Id };
        await _completionRepository.AddAsync(completion);

        // Обновляем состояние в UI без перезагрузки из БД
        item.IsCompletedToday = true;
        Stats.CompletedToday++;
        SummaryText = Stats.SummaryText;
    }

    // Переходит на страницу деталей привычки
    [RelayCommand]
    private async Task ViewDetailsAsync(HabitItemViewModel item)
    {
        if (item is null)
            return;

        await Shell.Current.GoToAsync($"HabitDetailsPage?id={item.Habit.Id}");
    }

    // Переходит на страницу редактирования привычки
    [RelayCommand]
    private async Task EditHabitAsync(HabitItemViewModel item)
    {
        if (item is null)
            return;

        await Shell.Current.GoToAsync($"EditHabitPage?id={item.Habit.Id}");
    }

    // Архивирует привычку (мягкое удаление) и убирает её из списка
    [RelayCommand]
    private async Task DeleteHabitAsync(HabitItemViewModel item)
    {
        if (item is null)
            return;

        await _habitRepository.ArchiveHabitAsync(item.Habit.Id);

        // Убираем из локального кэша и обновляем счётчики без запроса к БД
        _allHabits.Remove(item);
        Stats.TotalHabits--;
        if (item.IsCompletedToday)
            Stats.CompletedToday--;
        SummaryText = Stats.SummaryText;

        ApplyFilters();
    }

    // Сбрасывает все фильтры — показывает все привычки
    [RelayCommand]
    private void ResetFilters()
    {
        SelectedCategory = null;
        SearchText = string.Empty;
    }

    // Переходит на страницу управления категориями
    [RelayCommand]
    private static async Task OpenCategoriesAsync() =>
        await Shell.Current.GoToAsync("CategoryPage");

    // Загружает данные из БД: привычки, выполнения за сегодня, категории
    private async Task LoadDataAsync()
    {
        var habits = await _habitRepository.GetAllAsync();
        var completionsToday = await _completionRepository.GetByDateAsync(DateTime.UtcNow.Date);
        var completedIds = completionsToday.Select(c => c.HabitId).ToHashSet();

        var categoryList = await _categoryRepository.GetAllCategoriesAsync();
        var categoryMap = categoryList.ToDictionary(c => c.Id, c => c.Name);

        // Создаём ViewModel для каждой привычки с признаком выполнения и названием категории
        _allHabits = habits
            .Select(h => new HabitItemViewModel(h, completedIds.Contains(h.Id))
            {
                CategoryName = categoryMap.TryGetValue(h.CategoryId, out var name) ? name : string.Empty
            })
            .ToList();

        Categories = new ObservableCollection<Categories>(categoryList);

        // Обновляем баннер "Сегодня выполнено"
        var completedCount = habits.Count(h => completedIds.Contains(h.Id));
        Stats.TotalHabits = habits.Count;
        Stats.CompletedToday = completedCount;
        SummaryText = Stats.SummaryText;

        ApplyFilters();
    }

    // Применяет активные фильтры (категория и/или поиск) к полному списку привычек
    private void ApplyFilters()
    {
        var filtered = _allHabits.AsEnumerable();

        
        if (SelectedCategory != null)
            filtered = filtered.Where(h => h.Habit.CategoryId == SelectedCategory.Id);

        
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            filtered = filtered.Where(h =>
                h.Habit.Title.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        Habits = new ObservableCollection<HabitItemViewModel>(filtered);
    }
}
