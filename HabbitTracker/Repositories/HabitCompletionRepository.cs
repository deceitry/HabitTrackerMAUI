using HabbitTracker.Models;
using HabbitTracker.Services;

namespace HabbitTracker.Repositories;

// Репозиторий для работы с таблицей отметок выполнения привычек
public class HabitCompletionRepository : IHabitCompletionRepository
{
    private readonly DatabaseService _databaseService;

    public HabitCompletionRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    // Возвращает все записи о выполнениях (используется в статистике)
    public async Task<List<HabitCompletion>> GetAllAsync()
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection().Table<HabitCompletion>().ToListAsync();
    }

    // Возвращает все выполнения конкретной привычки (для страницы деталей и расчёта стрика)
    public async Task<List<HabitCompletion>> GetByHabitIdAsync(int habitId)
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection()
            .Table<HabitCompletion>()
            .Where(c => c.HabitId == habitId)
            .ToListAsync();
    }

    // Возвращает все выполнения за конкретную дату (диапазон: начало дня — начало следующего дня)
    public async Task<List<HabitCompletion>> GetByDateAsync(DateTime date)
    {
        await _databaseService.InitAsync();
        var start = date.Date;
        var end = start.AddDays(1);
        return await _databaseService.GetConnection()
            .Table<HabitCompletion>()
            .Where(c => c.CompletedDate >= start && c.CompletedDate < end)
            .ToListAsync();
    }

    // Проверяет, выполнена ли привычка сегодня (используется при загрузке списка привычек)
    public async Task<bool> IsCompletedTodayAsync(int habitId)
    {
        await _databaseService.InitAsync();
        var today = DateTime.UtcNow.Date;
        var count = await _databaseService.GetConnection()
            .Table<HabitCompletion>()
            .CountAsync(c => c.HabitId == habitId && c.CompletedDate >= today && c.CompletedDate < today.AddDays(1));
        return count > 0;
    }

    // Добавляет отметку о выполнении — дата устанавливается автоматически (UTC)
    public async Task AddAsync(HabitCompletion completion)
    {
        await _databaseService.InitAsync();
        completion.CompletedDate = DateTime.UtcNow;
        await _databaseService.GetConnection().InsertAsync(completion);
    }

    // Удаляет одну отметку по Id
    public async Task DeleteAsync(int id)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection().DeleteAsync<HabitCompletion>(id);
    }

    // Удаляет все выполнения для конкретной привычки (при полном удалении привычки)
    public async Task DeleteAllByHabitIdAsync(int habitId)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection()
            .Table<HabitCompletion>()
            .DeleteAsync(c => c.HabitId == habitId);
    }

    // Возвращает общее количество всех отметок выполнения в базе
    public async Task<int> GetTotalCountAsync()
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection()
            .Table<HabitCompletion>()
            .CountAsync();
    }
}
