using CommunityToolkit.Mvvm.ComponentModel;
using HabbitTracker.Models;

namespace HabbitTracker.ViewModels;

// ViewModel-обёртка для одной привычки в списке на HabitsPage
// Хранит модель привычки + состояние выполнения на сегодня
public partial class HabitItemViewModel : ObservableObject
{
    // Исходная модель привычки из базы данных
    public Habit Habit { get; }

    // Флаг: выполнена ли привычка сегодня
    // При изменении автоматически уведомляет UI об изменении IsNotCompletedToday
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotCompletedToday))]
    private bool _isCompletedToday;

    // Обратное значение IsCompletedToday — используется для показа/скрытия кнопки подтверждения
    public bool IsNotCompletedToday => !IsCompletedToday;

    // Название категории — заполняется при загрузке списка из словаря категорий
    public string CategoryName { get; set; } = string.Empty;

    public HabitItemViewModel(Habit habit, bool isCompletedToday)
    {
        Habit = habit;
        _isCompletedToday = isCompletedToday;
    }
}
