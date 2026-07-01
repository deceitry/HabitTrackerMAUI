using HabbitTracker.Models;
using HabbitTracker.Services;

namespace HabbitTracker.Repositories;

// Репозиторий для работы с таблицей привычек в SQLite
// Реализует интерфейс IHabitRepository — вся логика доступа к данным здесь
public class HabitRepository : IHabitRepository
{
    private readonly DatabaseService _databaseService;

    // DI: DatabaseService передаётся через конструктор
    public HabitRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    // Возвращает все активные (не архивированные) привычки
    public async Task<List<Habit>> GetAllAsync()
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection()
            .Table<Habit>()
            .Where(h => !h.IsArchived)
            .ToListAsync();
    }

    // Возвращает все привычки, включая архивированные (для статистики)
    public async Task<List<Habit>> GetAllWithArchivedAsync()
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection().Table<Habit>().ToListAsync();
    }

    // Возвращает одну привычку по Id, или null если не найдена
    public async Task<Habit?> GetByIdAsync(int id)
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection().FindAsync<Habit>(id);
    }

    // Добавляет новую привычку — дата создания устанавливается автоматически (UTC)
    public async Task AddAsync(Habit habit)
    {
        await _databaseService.InitAsync();
        habit.CreatedAt = DateTime.UtcNow;
        await _databaseService.GetConnection().InsertAsync(habit);
    }

    // Обновляет существующую привычку (название, описание, категория)
    public async Task UpdateAsync(Habit habit)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection().UpdateAsync(habit);
    }

    // Мягкое удаление: помечает привычку как архивированную, не удаляет из БД
    // Это сохраняет историю выполнений и не ломает статистику
    public async Task ArchiveHabitAsync(int id)
    {
        await _databaseService.InitAsync();
        var habit = await GetByIdAsync(id);
        if (habit is null)
            return;
        habit.IsArchived = true;
        habit.ArchivedAt = DateTime.Now;
        await _databaseService.GetConnection().UpdateAsync(habit);
    }

    // Полное удаление привычки из базы данных (используется редко)
    public async Task DeleteAsync(int id)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection().DeleteAsync<Habit>(id);
    }
}
