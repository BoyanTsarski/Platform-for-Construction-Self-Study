using ConstructionSelfStudy.Services.Categories;
using ConstructionSelfStudy.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionSelfStudy.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
            => View(await _categoryService.GetAllAsync());

        [HttpGet]
        public IActionResult Create() => View(new CategoryFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormModel model)
        {
            if (await _categoryService.ExistsByNameAsync(model.Name))
                ModelState.AddModelError(nameof(model.Name), "Вече има категория с това име.");

            if (!ModelState.IsValid) return View(model);

            await _categoryService.CreateAsync(model.Name, model.Description);
            TempData["Success"] = "Категорията е създадена.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();

            return View(new CategoryFormModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryFormModel model)
        {
            if (await _categoryService.ExistsByNameAsync(model.Name, model.Id))
                ModelState.AddModelError(nameof(model.Name), "Вече има категория с това име.");

            if (!ModelState.IsValid) return View(model);

            if (!await _categoryService.UpdateAsync(model.Id, model.Name, model.Description))
                return NotFound();

            TempData["Success"] = "Категорията е редактирана.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();

            ViewBag.HasCourses = await _categoryService.HasCoursesAsync(id);
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _categoryService.DeleteAsync(id))
            {
                TempData["Error"] = "Категорията не може да бъде изтрита, защото има курсове в нея.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Категорията е изтрита.";
            return RedirectToAction(nameof(Index));
        }
    }
}