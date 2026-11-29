using ConstructionSelfStudy.Data.Models;

namespace ConstructionSelfStudy.Services.Categories
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
        Task CreateAsync(string name, string? description);
        Task<bool> UpdateAsync(int id, string name, string? description);
        Task<bool> HasCoursesAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}