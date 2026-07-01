using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Models;
using HabbitTracker.Repositories;
using HabbitTracker.Services;

namespace HabbitTracker.ViewModels;

// ViewModel для страницы статистики (StatsPage)
// Показывает выполнение привычек за выбранную дату с фильтром по категории
public partial class StatsPageViewModel : ObservableObject
{
    private readonly IHabitRepository _habitRepository;
    private readonly IHabitCompletionRepository _completionRepository;
    private readonly ICategoryRepository _categoryRepository;

    // Дата, выбранная в DatePicker — при изменении автоматически перезагружает статистику
    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Today;

    // Максимальная дата в DatePicker (нельзя выбрать будущее)
    public DateTime Today { get; } = DateTime.Today;

    // Счётчики для карточек статистики
    [ObservableProperty] private int _totalHabits;
    [ObservableProperty] private int _completedCount;
    [ObservableProperty] private int _notCompletedCount;
    [ObservableProperty] private int _completionPercentage;  // 0–100
    [ObservableProperty] private double _completionRatio;    // 0.0–1.0 для ProgressBar
    [ObservableProperty] private int _totalCompletions;      // всего отметок за всё время
    [ObservableProperty] private int _overallCurrentStreak;  // общая серия дней
    [ObservableProperty] private bool _isBusy;

    // Список категорий для Picker фильтрации
    [ObservableProperty] private ObservableCollection<Categories> _categories = new();

    // Выбранная категория — при изменении перезагружает статистику
    // и уведомляет UI об изменении IsFilterActive
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFilterActive))]
    private Categories? _selectedCategory;

    // Активен ли фильтр — управляет видимостью кнопки "✕ Все"
    public bool IsFilterActive => SelectedCategory != null;

    // Списки привычек для нижних карточек страницы
    [ObservableProperty] private ObservableCollection<Habit> _completedHabits = new();
    [ObservableProperty] private ObservableCollection<Habit> _notCompletedHabits = new();

    // Флаги для управления видимостью списков и текстовых заглушек
    [ObservableProperty] private bool _hasCompletedHabits;
    [ObservableProperty] private bool _hasNotCompletedHabits;
    [ObservableProperty] private bool _noCompletedHabits;
    [ObservableProperty] private bool _noNotCompletedHabits;

    public StatsPageViewModel(
        IHabitRepository habitRepository,
        IHabitCompletionRepository completionRepository,
        ICategoryRepository categoryRepository)
    {
        _habitRepository = habitRepository;
        _completionRepository = completionRepository;
        _categoryRepository = categoryRepository;
    }

    // Перезагружает статистику при смене даты в DatePicker
    partial void OnSelectedDateChanged(DateTime value) =>
        LoadStatsCommand.Execute(null);

    // Перезагружает статистику при смене категории в Picker
    partial void OnSelectedCategoryChanged(Categories? value) =>
        LoadStatsCommand.Execute(null);

    // Сбрасывает фильтр — показывает статистику по всем привычкам
    [RelayCommand]
    private void ResetFilter() => SelectedCategory = null;

    // Загружает и рассчитывает статистику для выбранной даты и категории
    [RelayCommand]
    private async Task LoadStatsAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            var categoryList = await _categoryRepository.GetAllCategoriesAsync();

            // Сохраняем выбранную категорию чтобы не сбросить её при перезагрузке
            var previousCategoryId = SelectedCategory?.Id;
            Categories = new ObservableCollection<Categories>(categoryList);
            if (previousCategoryId.HasValue)
                SelectedCategory = categoryList.FirstOrDefault(c => c.Id == previousCategoryId.Value);

            // Загружаем все привычки (включая архивные) и все выполнения
            var allHabits = await _habitRepository.GetAllWithArchivedAsync();
            var allCompletions = await _completionRepository.GetAllAsync();

            // Если выбрана категория — оставляем только её привычки
            var habitsForStats = SelectedCategory != null
                ? allHabits.Where(h => h.CategoryId == SelectedCategory.Id).ToList()
                : allHabits;

            // Оставляем только выполнения для отфильтрованных привычек
            var habitIds = habitsForStats.Select(h => h.Id).ToHashSet();
            var completionsForStats = allCompletions
                .Where(c => habitIds.Contains(c.HabitId))
                .ToList();

            var queryDate = SelectedDate.Date;

            // Привычки, которые существовали в выбранную дату
            var habitsOnDate = habitsForStats
                .Where(h => h.CreatedAt.Date <= queryDate &&
                            (h.ArchivedAt == null || h.ArchivedAt.Value.Date > queryDate))
                .ToList();

            // Выполнения именно за выбранную дату
            var completionsForDate = completionsForStats
                .Where(c => c.CompletedDate.Date == queryDate)
                .ToList();

            var completedIds = completionsForDate.Select(c => c.HabitId).ToHashSet();

            // Разделяем привычки на выполненные и невыполненные
            var completed = habitsOnDate.Where(h => completedIds.Contains(h.Id)).ToList();
            var notCompleted = habitsOnDate.Where(h => !completedIds.Contains(h.Id)).ToList();

            // Заполняем карточки статистики
            TotalHabits = habitsOnDate.Count;
            CompletedCount = completed.Count;
            NotCompletedCount = notCompleted.Count;
            CompletionPercentage = TotalHabits > 0
                ? (int)Math.Round((double)CompletedCount / TotalHabits * 100)
                : 0;
            CompletionRatio = TotalHabits > 0
                ? (double)CompletedCount / TotalHabits
                : 0;
            TotalCompletions = completionsForStats.Count;

            // Рассчитываем общую серию через StreakService
            OverallCurrentStreak = StreakService.CalculateOverallCurrentStreak(habitsForStats, completionsForStats);

            // Обновляем списки выполненных/невыполненных привычек
            CompletedHabits = new ObservableCollection<Habit>(completed);
            NotCompletedHabits = new ObservableCollection<Habit>(notCompleted);

            // Флаги для показа списков или текстовых заглушек ("Нет выполненных...")
            HasCompletedHabits = completed.Count > 0;
            HasNotCompletedHabits = notCompleted.Count > 0;
            NoCompletedHabits = completed.Count == 0;
            NoNotCompletedHabits = notCompleted.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
