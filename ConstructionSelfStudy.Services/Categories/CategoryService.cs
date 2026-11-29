using ConstructionSelfStudy.Data;
using ConstructionSelfStudy.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionSelfStudy.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        public async Task<Category?> GetByIdAsync(int id)
            => await _context.Categories.FindAsync(id);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
            => await _context.Categories.AnyAsync(c => c.Name == name && c.Id != excludeId);

        public async Task CreateAsync(string name, string? description)
        {
            _context.Categories.Add(new Category { Name = name, Description = description });
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, string name, string? description)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            category.Name = name;
            category.Description = description;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HasCoursesAsync(int id)
            => await _context.Courses.AnyAsync(c => c.CategoryId == id);

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null || await HasCoursesAsync(id)) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}