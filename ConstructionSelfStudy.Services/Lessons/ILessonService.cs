using ConstructionSelfStudy.Data.Models;

namespace ConstructionSelfStudy.Services.Lessons
{
    public interface ILessonService
    {
        Task<Lesson?> GetByIdAsync(int id);
        Task<int> CreateAsync(int courseId, string title, string content, string? materials, string? tools);
        Task<bool> UpdateAsync(int id, string title, string content, string? materials, string? tools, int order);
        Task<bool> DeleteAsync(int id);

        Task<(int? PreviousId, int? NextId)> GetNeighboursAsync(int courseId, int order);

        Task<bool> IsCompletedAsync(string userId, int lessonId);
        Task MarkCompletedAsync(string userId, int lessonId);
        Task<HashSet<int>> GetCompletedLessonIdsAsync(string userId, int courseId);
    }
}