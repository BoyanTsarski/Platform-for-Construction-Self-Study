using System.Security.Claims;
using ConstructionSelfStudy.Data.Models;
using ConstructionSelfStudy.Services.Categories;
using ConstructionSelfStudy.Services.Courses;
using ConstructionSelfStudy.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ConstructionSelfStudy.Services.Lessons;

namespace ConstructionSelfStudy.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ICategoryService _categoryService;
        private readonly ILessonService _lessonService;

        public CoursesController(ICourseService courseService, ICategoryService categoryService, ILessonService lessonService)
        {
            _courseService = courseService;
            _categoryService = categoryService;
            _lessonService = lessonService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private bool IsAdmin => User.IsInRole("Administrator");
        private bool CanManage(Course course) => IsAdmin || course.AuthorId == CurrentUserId;


        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId)
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.SelectedCategoryId = categoryId;
            return View(await _courseService.GetApprovedAsync(categoryId));
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetDetailsAsync(id);
            if (course == null) return NotFound();

            if (course.Status != ContentStatus.Approved && !CanManage(course))
                return NotFound();

            ViewBag.CanManage = CanManage(course);
            ViewBag.CompletedIds = CurrentUserId != null
                ? await _lessonService.GetCompletedLessonIdsAsync(CurrentUserId, id)
                : new HashSet<int>();

            return View(course);
        }


        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Mine()
            => View(await _courseService.GetByAuthorAsync(CurrentUserId!));

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Create()
            => View(new CourseFormModel { Categories = await GetCategoryItemsAsync() });

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Create(CourseFormModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            int id = await _courseService.CreateAsync(
                model.Title, model.Description, model.Difficulty, model.CategoryId, CurrentUserId!);

            TempData["Success"] = "Курсът е създаден като чернова.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            return View(new CourseFormModel
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Difficulty = course.Difficulty,
                CategoryId = course.CategoryId,
                Categories = await GetCategoryItemsAsync()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Edit(CourseFormModel model)
        {
            var course = await _courseService.GetByIdAsync(model.Id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            await _courseService.UpdateAsync(
                model.Id, model.Title, model.Description, model.Difficulty, model.CategoryId);

            TempData["Success"] = "Промените са запазени.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            if (course.Status == ContentStatus.Draft || course.Status == ContentStatus.Rejected)
            {
                await _courseService.SetStatusAsync(id, ContentStatus.PendingApproval);
                TempData["Success"] = "Курсът е изпратен за одобрение.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            await _courseService.DeleteAsync(id);
            TempData["Success"] = "Курсът е изтрит.";
            return RedirectToAction(nameof(Mine));
        }


        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Pending()
            => View(await _courseService.GetPendingAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Approve(int id)
        {
            await _courseService.SetStatusAsync(id, ContentStatus.Approved);
            TempData["Success"] = "Курсът е одобрен.";
            return RedirectToAction(nameof(Pending));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Reject(int id)
        {
            await _courseService.SetStatusAsync(id, ContentStatus.Rejected);
            TempData["Success"] = "Курсът е отказан.";
            return RedirectToAction(nameof(Pending));
        }

        private async Task<IEnumerable<SelectListItem>> GetCategoryItemsAsync()
            => (await _categoryService.GetAllAsync())
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()));
    }
}