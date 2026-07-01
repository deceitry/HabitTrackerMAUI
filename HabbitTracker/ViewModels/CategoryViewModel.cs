using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Models;
using HabbitTracker.Repositories;

namespace HabbitTracker.ViewModels;

// ViewModel для страницы управления категориями (CategoryPage)
public partial class CategoryViewModel : ObservableObject
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IHabitRepository _habitRepository;

    // Список категорий, отображаемый в CollectionView на странице
    [ObservableProperty]
    private ObservableCollection<Categories> _categories = new();

    // Флаг загрузки
    [ObservableProperty]
    private bool _isBusy;

    public CategoryViewModel(ICategoryRepository categoryRepository, IHabitRepository habitRepository)
    {
        _categoryRepository = categoryRepository;
        _habitRepository = habitRepository;
    }

    // Загружает список всех категорий из БД
    [RelayCommand]
    private async Task LoadCategoriesAsync()
    {
        IsBusy = true;
        try
        {
            var list = await _categoryRepository.GetAllCategoriesAsync();
            Categories = new ObservableCollection<Categories>(list);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Показывает диалог ввода и создаёт новую категорию
    // Проверяет: не пустое название, нет дубликата
    [RelayCommand]
    private async Task AddCategoryAsync()
    {
        var input = await Shell.Current.DisplayPromptAsync(
            "Новая категория",
            "Введите название:",
            accept: "Добавить",
            cancel: "Отмена",
            maxLength: 50);

        
        if (input is null)
            return;

        var normalized = input.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", "Название не может быть пустым.", "OK");
            return;
        }

        
        var existing = await _categoryRepository.GetAllCategoriesAsync();
        if (existing.Any(c => string.Equals(c.Name.Trim(), normalized, StringComparison.OrdinalIgnoreCase)))
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Категория «{normalized}» уже существует.", "OK");
            return;
        }

        await _categoryRepository.CreateCategoryAsync(new Categories { Name = normalized });
        await LoadCategoriesAsync();
    }

    // Показывает диалог редактирования и обновляет название категории
    // Защищает системную категорию "Без категории" от изменений
    [RelayCommand]
    private async Task EditCategoryAsync(Categories category)
    {
        // Системную категорию нельзя переименовывать
        if (string.Equals(category.Name, "Без категории", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.DisplayAlertAsync("Нельзя изменить", "Системная категория «Без категории» не может быть изменена.", "OK");
            return;
        }

        var input = await Shell.Current.DisplayPromptAsync(
            "Редактировать категорию",
            "Новое название:",
            accept: "Сохранить",
            cancel: "Отмена",
            initialValue: category.Name,
            maxLength: 50);

        if (input is null)
            return;

        var normalized = input.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", "Название не может быть пустым.", "OK");
            return;
        }

        // Проверка на дубликат среди других категорий (исключаем саму редактируемую)
        var existing = await _categoryRepository.GetAllCategoriesAsync();
        if (existing.Any(c => c.Id != category.Id &&
                              string.Equals(c.Name.Trim(), normalized, StringComparison.OrdinalIgnoreCase)))
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Категория «{normalized}» уже существует.", "OK");
            return;
        }

        category.Name = normalized;
        await _categoryRepository.UpdateCategoryAsync(category);
        await LoadCategoriesAsync();
    }

    // Удаляет категорию после подтверждения
    // Защищает системную категорию и категории с привязанными привычками
    [RelayCommand]
    private async Task DeleteCategoryAsync(Categories category)
    {
        // Системную категорию нельзя удалять
        if (string.Equals(category.Name, "Без категории", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.DisplayAlertAsync(
                "Нельзя удалить",
                "Системная категория «Без категории» не может быть удалена.",
                "OK");
            return;
        }

        // Нельзя удалить категорию если к ней привязаны привычки
        var allHabits = await _habitRepository.GetAllWithArchivedAsync();
        var linkedCount = allHabits.Count(h => h.CategoryId == category.Id);

        if (linkedCount > 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Нельзя удалить",
                $"К категории «{category.Name}» привязано {linkedCount} привычек.\nСначала измените или удалите эти привычки.",
                "OK");
            return;
        }

        // Запрашиваем подтверждение перед удалением
        var confirmed = await Shell.Current.DisplayAlertAsync(
            "Удалить категорию",
            $"Удалить «{category.Name}»?",
            "Удалить", "Отмена");

        if (!confirmed)
            return;

        await _categoryRepository.DeleteCategoryAsync(category.Id);
        await LoadCategoriesAsync();
    }
}
