using SQLite;

namespace HabbitTracker.Models;

// Модель таблицы привычек в базе данных SQLite
public class Habit
{
    // Уникальный идентификатор, генерируется автоматически
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Название привычки (обязательное поле)
    public string Title { get; set; } = string.Empty;

    // Описание привычки (необязательное)
    public string Description { get; set; } = string.Empty;

    // Ссылка на категорию (внешний ключ → Categories.Id)
    public int CategoryId { get; set; }

    // Дата и время создания привычки (UTC)
    public DateTime CreatedAt { get; set; }

    // Флаг: привычка в архиве (удалена мягко, не отображается в списке)
    public bool IsArchived { get; set; }

    // Дата архивации (null если привычка активна)
    public DateTime? ArchivedAt { get; set; }
}