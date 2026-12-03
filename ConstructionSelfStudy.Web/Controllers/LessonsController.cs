using System.Security.Claims;
using ConstructionSelfStudy.Data.Models;
using ConstructionSelfStudy.Services.Courses;
using ConstructionSelfStudy.Services.Lessons;
using ConstructionSelfStudy.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionSelfStudy.Web.Controllers
{
    public class LessonsController : Controller
    {
        private readonly ILessonService _lessonService;
        private readonly ICourseService _courseService;

        public LessonsController(ILessonService lessonService, ICourseService courseService)
        {
            _lessonService = lessonService;
            _courseService = courseService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private bool IsAdmin => User.IsInRole("Administrator");
        private bool CanManage(Course course) => IsAdmin || course.AuthorId == CurrentUserId;
        private bool CanView(Course course) => course.Status == ContentStatus.Approved || CanManage(course);

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null || !CanView(lesson.Course)) return NotFound();

            var (previousId, nextId) = await _lessonService.GetNeighboursAsync(lesson.CourseId, lesson.Order);

            ViewBag.PreviousId = previousId;
            ViewBag.NextId = nextId;
            ViewBag.CanManage = CanManage(lesson.Course);
            ViewBag.IsCompleted = CurrentUserId != null
                && await _lessonService.IsCompletedAsync(CurrentUserId, id);

            return View(lesson);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Complete(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null || !CanView(lesson.Course)) return NotFound();

            await _lessonService.MarkCompletedAsync(CurrentUserId!, id);
            TempData["Success"] = "Урокът е отбелязан като завършен.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Create(int courseId)
        {
            var course = await _courseService.GetByIdAsync(courseId);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            return View(new LessonFormModel { CourseId = courseId, CourseTitle = course.Title });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Create(LessonFormModel model)
        {
            var course = await _courseService.GetByIdAsync(model.CourseId);
            if (course == null) return NotFound();
            if (!CanManage(course)) return Forbid();

            if (!ModelState.IsValid)
            {
                model.CourseTitle = course.Title;
                return View(model);
            }

            int id = await _lessonService.CreateAsync(
                model.CourseId, model.Title, model.Content, model.MaterialsNeeded, model.ToolsNeeded);

            TempData["Success"] = "Урокът е добавен.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Edit(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            if (!CanManage(lesson.Course)) return Forbid();

            return View(new LessonFormModel
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                CourseTitle = lesson.Course.Title,
                Title = lesson.Title,
                Content = lesson.Content,
                MaterialsNeeded = lesson.MaterialsNeeded,
                ToolsNeeded = lesson.ToolsNeeded,
                Order = lesson.Order
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Edit(LessonFormModel model)
        {
            var lesson = await _lessonService.GetByIdAsync(model.Id);
            if (lesson == null) return NotFound();
            if (!CanManage(lesson.Course)) return Forbid();

            if (!ModelState.IsValid)
            {
                model.CourseTitle = lesson.Course.Title;
                return View(model);
            }

            await _lessonService.UpdateAsync(
                model.Id, model.Title, model.Content, model.MaterialsNeeded, model.ToolsNeeded, model.Order);

            TempData["Success"] = "Промените са запазени.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> Delete(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            if (!CanManage(lesson.Course)) return Forbid();

            return View(lesson);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Author,Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            if (!CanManage(lesson.Course)) return Forbid();

            int courseId = lesson.CourseId;
            await _lessonService.DeleteAsync(id);

            TempData["Success"] = "Урокът е изтрит.";
            return RedirectToAction("Details", "Courses", new { id = courseId });
        }
    }
}