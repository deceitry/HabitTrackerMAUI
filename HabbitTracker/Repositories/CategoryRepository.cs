using HabbitTracker.Models;
using HabbitTracker.Services;

namespace HabbitTracker.Repositories;

// Репозиторий для работы с таблицей категорий привычек
public class CategoryRepository : ICategoryRepository
{
    private readonly DatabaseService _databaseService;

    public CategoryRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    // Возвращает все категории (используется в Picker при добавлении/редактировании привычки)
    public async Task<List<Categories>> GetAllCategoriesAsync()
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection().Table<Categories>().ToListAsync();
    }

    // Возвращает категорию по Id, или null если не найдена
    public async Task<Categories?> GetCategoryByIdAsync(int id)
    {
        await _databaseService.InitAsync();
        return await _databaseService.GetConnection().FindAsync<Categories>(id);
    }

    // Создаёт новую категорию — дата создания устанавливается автоматически (UTC)
    public async Task CreateCategoryAsync(Categories category)
    {
        await _databaseService.InitAsync();
        category.CreatedAt = DateTime.UtcNow;
        await _databaseService.GetConnection().InsertAsync(category);
    }

    
    public async Task UpdateCategoryAsync(Categories category)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection().UpdateAsync(category);
    }

    
    public async Task DeleteCategoryAsync(int id)
    {
        await _databaseService.InitAsync();
        await _databaseService.GetConnection().DeleteAsync<Categories>(id);
    }
}
