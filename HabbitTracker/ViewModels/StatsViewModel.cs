using CommunityToolkit.Mvvm.ComponentModel;

namespace HabbitTracker.ViewModels;

// Вспомогательная ViewModel для баннера "Сегодня выполнено: X / Y" на HabitsPage
// Хранится как свойство Stats внутри HabitsListViewModel
public partial class StatsViewModel : ObservableObject
{
    // Общее количество активных привычек
    // При изменении автоматически обновляет текст SummaryText в UI
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    private int _totalHabits;

    // Количество привычек, выполненных сегодня
    // При изменении автоматически обновляет текст SummaryText в UI
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    private int _completedToday;

    // Форматированный текст для баннера — пересчитывается при изменении счётчиков
    public string SummaryText => $"Сегодня выполнено: {CompletedToday} / {TotalHabits}";
}
