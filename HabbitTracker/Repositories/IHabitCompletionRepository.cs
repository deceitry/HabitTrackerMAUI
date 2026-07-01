using HabbitTracker.Models;

namespace HabbitTracker.Repositories;

public interface IHabitCompletionRepository
{
    Task<List<HabitCompletion>> GetAllAsync();
    Task<List<HabitCompletion>> GetByHabitIdAsync(int habitId);
    Task<List<HabitCompletion>> GetByDateAsync(DateTime date);
    Task<bool> IsCompletedTodayAsync(int habitId);
    Task AddAsync(HabitCompletion completion);
    Task DeleteAsync(int id);
    Task DeleteAllByHabitIdAsync(int habitId);
    Task<int> GetTotalCountAsync();
}
