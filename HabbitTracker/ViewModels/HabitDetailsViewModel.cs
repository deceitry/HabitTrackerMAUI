using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabbitTracker.Repositories;
using HabbitTracker.Services;

namespace HabbitTracker.ViewModels;

// ViewModel для страницы деталей привычки (HabitDetailsPage)
// [QueryProperty] — получает Id привычки из параметра навигации "?id=X"
[QueryProperty(nameof(HabitId), "id")]
public partial class HabitDetailsViewModel : ObservableObject
{
    private readonly IHabitRepository _habitRepository;
    private readonly IHabitCompletionRepository _completionRepository;

    // Id привычки — приходит через Shell-навигацию
    [ObservableProperty] private int _habitId;

    // Название привычки для заголовка страницы
    [ObservableProperty] private string _title = string.Empty;

    // Описание привычки — при изменении уведомляет об изменении HasDescription
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDescription))]
    private string _description = string.Empty;

    // Текущая серия выполнения (дней подряд до сегодня/вчера)
    [ObservableProperty] private int _currentStreak;

    // Лучшая серия за всё время
    [ObservableProperty] private int _bestStreak;

    // Общее количество отметок выполнения за всё время
    [ObservableProperty] private int _totalCompletions;

    // Флаг загрузки — предотвращает двойную загрузку
    [ObservableProperty] private bool _isBusy;

    // Управляет видимостью блока описания в UI (скрываем если описание пустое)
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public HabitDetailsViewModel(
        IHabitRepository habitRepository,
        IHabitCompletionRepository completionRepository)
    {
        _habitRepository = habitRepository;
        _completionRepository = completionRepository;
    }

    // Запускает загрузку как только Shell передал Id привычки
    partial void OnHabitIdChanged(int value) => LoadCommand.Execute(null);

    // Загружает данные привычки и рассчитывает статистику
    [RelayCommand]
    private async Task LoadAsync()
    {
        // IsBusy guard защищает от двойного вызова (OnHabitIdChanged + OnAppearing)
        if (IsBusy || HabitId <= 0)
            return;

        IsBusy = true;
        try
        {
            var habit = await _habitRepository.GetByIdAsync(HabitId);
            if (habit is null)
                return;

            Title = habit.Title;
            Description = habit.Description;

            // Загружаем все даты выполнения для расчёта стриков
            var completions = await _completionRepository.GetByHabitIdAsync(HabitId);
            var dates = completions.Select(c => c.CompletedDate).ToList();

            TotalCompletions = completions.Count;
            CurrentStreak = StreakService.CalculateCurrentStreak(dates);
            BestStreak = StreakService.CalculateBestStreak(dates);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Возвращается на предыдущий экран (список привычек)
    [RelayCommand]
    private static async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
}
