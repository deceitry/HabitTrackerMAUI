using SQLite;

namespace HabbitTracker.Models;

// Модель таблицы категорий привычек в SQLite
public class Categories
{
    // Уникальный идентификатор категории
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Название категории (например: "Спорт", "Здоровье")
    public string Name { get; set; } = string.Empty;

    // Дата создания категории (UTC)
    public DateTime CreatedAt { get; set; }
}
