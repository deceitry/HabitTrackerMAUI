using SQLite;
using HabbitTracker.Models;

namespace HabbitTracker.Services;

// Сервис для работы с базой данных SQLite
// Отвечает за создание файла БД, таблиц и начальное заполнение данными
public class DatabaseService
{
    // Подключение к SQLite (null до первого вызова InitAsync)
    private SQLiteAsyncConnection? _database;

    // Инициализация базы данных: вызывается перед каждой операцией в репозиториях
    // Повторный вызов игнорируется — БД создаётся только один раз
    public async Task InitAsync()
    {
        // Если соединение уже открыто — ничего не делаем
        if (_database != null)
            return;

        // Путь к файлу БД в папке данных приложения на устройстве
        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "HabitTracker.db3");

        // Открываем асинхронное соединение с файлом базы данных
        _database = new SQLiteAsyncConnection(dbPath);

        // Создаём таблицы если они ещё не существуют
        await _database.CreateTableAsync<Categories>();
        await _database.CreateTableAsync<Habit>();
        await _database.CreateTableAsync<HabitCompletion>();

        // Заполняем базовые категории при первом запуске
        await SeedDefaultCategoriesAsync();
    }

    // Добавляет стандартные категории при первом запуске приложения
    // Пропускает категории, которые уже есть в базе (защита от дублирования)
    private async Task SeedDefaultCategoriesAsync()
    {
        var existing = await _database!.Table<Categories>().ToListAsync();
        var existingNames = existing
            .Select(c => c.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Список категорий по умолчанию
        var toSeed = new[] { "Без категории", "Спорт", "Здоровье", "Учёба" }
            .Where(name => !existingNames.Contains(name));

        foreach (var name in toSeed)
            await _database.InsertAsync(new Categories { Name = name, CreatedAt = DateTime.UtcNow });
    }

    // Возвращает открытое соединение с базой данных для репозиториев
    public SQLiteAsyncConnection GetConnection() => _database!;
}
