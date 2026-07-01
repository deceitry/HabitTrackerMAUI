using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Models;
using HabbitTracker.Repositories;

namespace HabbitTracker.ViewModels;

// ViewModel для страницы добавления новой привычки (AddHabitPage)
public partial class AddHabitViewModel : ObservableObject
{
    private readonly IHabitRepository _habitRepository;
    private readonly ICategoryRepository _categoryRepository;

    // Название новой привычки (вводится пользователем)
    [ObservableProperty]
    private string _title = string.Empty;

    // Описание новой привычки (необязательное поле)
    [ObservableProperty]
    private string _description = string.Empty;

    // Флаг загрузки — блокирует кнопку "Добавить" пока идёт сохранение
    [ObservableProperty]
    private bool _isBusy;

    // Список категорий для Picker
    [ObservableProperty]
    private ObservableCollection<Categories> _categories = new();

    // Выбранная категория в Picker
    [ObservableProperty]
    private Categories? _selectedCategory;

    public AddHabitViewModel(IHabitRepository habitRepository, ICategoryRepository categoryRepository)
    {
        _habitRepository = habitRepository;
        _categoryRepository = categoryRepository;
    }

    // Загружает список категорий при открытии страницы
    // Автоматически выбирает первую категорию в Picker
    [RelayCommand]
    private async Task LoadCategoriesAsync()
    {
        var list = await _categoryRepository.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Categories>(list);
        SelectedCategory = Categories.FirstOrDefault();
    }

    // Сохраняет новую привычку в БД и возвращается на предыдущий экран
    [RelayCommand]
    private async Task AddHabitAsync()
    {
        // Не даём сохранить привычку без названия
        if (string.IsNullOrWhiteSpace(Title))
            return;

        IsBusy = true;
        try
        {
            var habit = new Habit
            {
                Title = Title.Trim(),
                Description = Description.Trim(),
                // Берём Id выбранной категории; если не выбрана — первая из списка или 1
                CategoryId = SelectedCategory?.Id ?? Categories.FirstOrDefault()?.Id ?? 1
            };

            await _habitRepository.AddAsync(habit);

            // Сбрасываем поля формы после сохранения
            Title = string.Empty;
            Description = string.Empty;
            SelectedCategory = Categories.FirstOrDefault();

            // Возвращаемся назад в стеке навигации
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
