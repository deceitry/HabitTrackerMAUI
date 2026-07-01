using HabbitTracker.Models;

namespace HabbitTracker.Repositories;

public interface ICategoryRepository
{
    Task<List<Categories>> GetAllCategoriesAsync();
    Task<Categories?> GetCategoryByIdAsync(int id);
    Task CreateCategoryAsync(Categories category);
    Task UpdateCategoryAsync(Categories category);
    Task DeleteCategoryAsync(int id);
}
