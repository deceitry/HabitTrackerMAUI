using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Models;
using HabbitTracker.Repositories;

namespace HabbitTracker.ViewModels;

// ViewModel для страницы редактирования привычки (EditHabitPage)
// [QueryProperty] — получает Id привычки из параметра навигации "?id=X"
[QueryProperty(nameof(HabitId), "id")]
public partial class EditHabitViewModel : ObservableObject
{
    private readonly IHabitRepository _habitRepository;
    private readonly ICategoryRepository _categoryRepository;

    // Id редактируемой привычки — передаётся через Shell-навигацию
    [ObservableProperty]
    private int _habitId;

    // Поля формы, привязанные к полям ввода на странице
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    // Флаг загрузки — блокирует кнопку "Сохранить" пока идёт запрос
    [ObservableProperty]
    private bool _isBusy;

    // Список категорий для Picker
    [ObservableProperty]
    private ObservableCollection<Categories> _categories = new();

    // Категория, выбранная в Picker
    [ObservableProperty]
    private Categories? _selectedCategory;

    public EditHabitViewModel(IHabitRepository habitRepository, ICategoryRepository categoryRepository)
    {
        _habitRepository = habitRepository;
        _categoryRepository = categoryRepository;
    }

    // Автоматически загружает данные привычки как только пришёл Id через навигацию
    partial void OnHabitIdChanged(int value) =>
        LoadHabitCommand.Execute(null);

    // Загружает данные привычки из БД и заполняет поля формы
    [RelayCommand]
    private async Task LoadHabitAsync()
    {
        if (HabitId <= 0)
            return;

        var habit = await _habitRepository.GetByIdAsync(HabitId);
        if (habit is null)
            return;

        // Заполняем поля формы текущими значениями привычки
        Title = habit.Title;
        Description = habit.Description;

        // Загружаем категории и выбираем текущую категорию привычки
        var list = await _categoryRepository.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Categories>(list);
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == habit.CategoryId)
                           ?? Categories.FirstOrDefault();
    }

    // Сохраняет изменения привычки в БД и возвращается назад
    [RelayCommand]
    private async Task SaveAsync()
    {
        // Не сохраняем если название пустое
        if (string.IsNullOrWhiteSpace(Title))
            return;

        IsBusy = true;
        try
        {
            var habit = await _habitRepository.GetByIdAsync(HabitId);
            if (habit is null)
                return;

            // Применяем изменения из формы к объекту привычки
            habit.Title = Title.Trim();
            habit.Description = Description.Trim();
            habit.CategoryId = SelectedCategory?.Id ?? habit.CategoryId;

            await _habitRepository.UpdateAsync(habit);
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Отменяет редактирование и возвращается назад без сохранения
    [RelayCommand]
    private async Task CancelAsync() =>
        await Shell.Current.GoToAsync("..");
}
