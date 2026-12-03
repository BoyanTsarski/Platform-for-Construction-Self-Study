using ConstructionSelfStudy.Data;
using ConstructionSelfStudy.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionSelfStudy.Services.Lessons
{
    public class LessonService : ILessonService
    {
        private readonly ApplicationDbContext _context;

        public LessonService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Lesson?> GetByIdAsync(int id)
            => await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == id);

        public async Task<int> CreateAsync(int courseId, string title, string content, string? materials, string? tools)
        {
            int nextOrder = (await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .MaxAsync(l => (int?)l.Order) ?? 0) + 1;

            var lesson = new Lesson
            {
                CourseId = courseId,
                Title = title,
                Content = content,
                MaterialsNeeded = materials,
                ToolsNeeded = tools,
                Order = nextOrder
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
            return lesson.Id;
        }

        public async Task<bool> UpdateAsync(int id, string title, string content, string? materials, string? tools, int order)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return false;

            lesson.Title = title;
            lesson.Content = content;
            lesson.MaterialsNeeded = materials;
            lesson.ToolsNeeded = tools;
            lesson.Order = order;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return false;

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(int? PreviousId, int? NextId)> GetNeighboursAsync(int courseId, int order)
        {
            int? previousId = await _context.Lessons
                .Where(l => l.CourseId == courseId && l.Order < order)
                .OrderByDescending(l => l.Order)
                .Select(l => (int?)l.Id)
                .FirstOrDefaultAsync();

            int? nextId = await _context.Lessons
                .Where(l => l.CourseId == courseId && l.Order > order)
                .OrderBy(l => l.Order)
                .Select(l => (int?)l.Id)
                .FirstOrDefaultAsync();

            return (previousId, nextId);
        }

        public async Task<bool> IsCompletedAsync(string userId, int lessonId)
            => await _context.LessonProgresses
                .AnyAsync(p => p.UserId == userId && p.LessonId == lessonId);

        public async Task MarkCompletedAsync(string userId, int lessonId)
        {
            if (await IsCompletedAsync(userId, lessonId)) return;

            _context.LessonProgresses.Add(new LessonProgress
            {
                UserId = userId,
                LessonId = lessonId,
                CompletedOn = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task<HashSet<int>> GetCompletedLessonIdsAsync(string userId, int courseId)
        {
            var ids = await _context.LessonProgresses
                .Where(p => p.UserId == userId && p.Lesson.CourseId == courseId)
                .Select(p => p.LessonId)
                .ToListAsync();

            return ids.ToHashSet();
        }
    }
}