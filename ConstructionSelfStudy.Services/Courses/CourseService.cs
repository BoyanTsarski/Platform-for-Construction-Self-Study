using ConstructionSelfStudy.Data;
using ConstructionSelfStudy.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionSelfStudy.Services.Courses
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetApprovedAsync(int? categoryId = null)
        {
            var query = _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Author)
                .Where(c => c.Status == ContentStatus.Approved);

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);

            return await query.OrderByDescending(c => c.CreatedOn).ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetByAuthorAsync(string authorId)
            => await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Where(c => c.AuthorId == authorId)
                .OrderByDescending(c => c.CreatedOn)
                .ToListAsync();

        public async Task<IEnumerable<Course>> GetPendingAsync()
            => await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Author)
                .Where(c => c.Status == ContentStatus.PendingApproval)
                .OrderBy(c => c.CreatedOn)
                .ToListAsync();

        public async Task<Course?> GetDetailsAsync(int id)
            => await _context.Courses
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Author)
                .Include(c => c.Lessons.OrderBy(l => l.Order))
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<Course?> GetByIdAsync(int id)
            => await _context.Courses.FindAsync(id);

        public async Task<int> CreateAsync(string title, string description, int difficulty, int categoryId, string authorId)
        {
            var course = new Course
            {
                Title = title,
                Description = description,
                Difficulty = difficulty,
                CategoryId = categoryId,
                AuthorId = authorId,
                Status = ContentStatus.Draft,
                CreatedOn = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course.Id;
        }

        public async Task<bool> UpdateAsync(int id, string title, string description, int difficulty, int categoryId)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            course.Title = title;
            course.Description = description;
            course.Difficulty = difficulty;
            course.CategoryId = categoryId;

            if (course.Status == ContentStatus.Approved || course.Status == ContentStatus.Rejected)
                course.Status = ContentStatus.Draft;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetStatusAsync(int id, ContentStatus status)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            course.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}