using Microsoft.AspNetCore.Mvc;
using TraningMangement.Models;
using TraningMangement.Models.VM;

namespace TraningMangement.Controllers
{
    public class CourseController : Controller
    {
        private static readonly List<Course> _courses = new List<Course>
        {
            new Course
            {
                Id = 1,
                Name = "C# Fundamentals",
                Description = "Learn the basics of C# programming.",
                Category = CourseCategory.Programming,
                StartDate = new DateTime(2025, 1, 15),
                EndDate = new DateTime(2025, 2, 15),
                IsActive = true
            },
            new Course
            {
                Id = 2,
                Name = "UI/UX Design",
                Description = "Principles of user interface and user experience design.",
                Category = CourseCategory.Design,
                StartDate = new DateTime(2025, 3, 1),
                EndDate = new DateTime(2025, 4, 1),
                IsActive = false
            },
            new Course
            {
                Id = 3,
                Name = "Digital Marketing",
                Description = "Learn SEO, social media marketing, and more.",
                Category = CourseCategory.Marketing,
                StartDate = new DateTime(2025, 5, 10),
                EndDate = new DateTime(2025, 6, 10),
                IsActive = true
            }
        };


        public IActionResult Index(CourseCategory? category)
        {
            var courses = _courses.AsEnumerable();

            if (category.HasValue)
                courses = courses.Where(c => c.Category == category.Value);

            ViewBag.SelectedCategory = category;
            return View(courses);
        }

        public IActionResult GetById(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();

            var vm = new CourseVM
            {
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                StartDate = course.StartDate,
                EndDate = course.EndDate,
                InstructorId = course.InstructorId
            };

            return View("Details", vm);
        }
    }
}
