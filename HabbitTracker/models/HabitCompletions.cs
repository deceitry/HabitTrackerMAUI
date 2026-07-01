using SQLite;

namespace HabbitTracker.Models;

// Модель таблицы отметок выполнения привычек в SQLite
// Каждая запись = один факт выполнения привычки за определённый день
public class HabitCompletion
{
    // Уникальный идентификатор записи
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Ссылка на привычку (внешний ключ → Habit.Id)
    public int HabitId { get; set; }

    // Дата и время выполнения (UTC, устанавливается в репозитории)
    public DateTime CompletedDate { get; set; }
}