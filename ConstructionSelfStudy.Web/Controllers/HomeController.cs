using System.Diagnostics;
using ConstructionSelfStudy.Services.Categories;
using ConstructionSelfStudy.Services.Courses;
using ConstructionSelfStudy.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionSelfStudy.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ICategoryService _categoryService;

        public HomeController(ICourseService courseService, ICategoryService categoryService)
        {
            _courseService = courseService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.LatestCourses = (await _courseService.GetApprovedAsync()).Take(3);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        public IActionResult HttpError(int code)
        {
            if (code == 404)
                return View("NotFound");

            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}