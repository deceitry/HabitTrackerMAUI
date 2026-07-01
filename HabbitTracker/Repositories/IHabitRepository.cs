using HabbitTracker.Models;

namespace HabbitTracker.Repositories;

public interface IHabitRepository
{
    Task<List<Habit>> GetAllAsync();
    Task<List<Habit>> GetAllWithArchivedAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task AddAsync(Habit habit);
    Task UpdateAsync(Habit habit);
    Task ArchiveHabitAsync(int id);
    Task DeleteAsync(int id);
}
