using ConstructionSelfStudy.Data.Models;

namespace ConstructionSelfStudy.Services.Courses
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetApprovedAsync(int? categoryId = null);
        Task<IEnumerable<Course>> GetByAuthorAsync(string authorId);
        Task<IEnumerable<Course>> GetPendingAsync();
        Task<Course?> GetDetailsAsync(int id);
        Task<Course?> GetByIdAsync(int id);

        Task<int> CreateAsync(string title, string description, int difficulty, int categoryId, string authorId);
        Task<bool> UpdateAsync(int id, string title, string description, int difficulty, int categoryId);
        Task<bool> SetStatusAsync(int id, ContentStatus status);
        Task<bool> DeleteAsync(int id);
    }
}