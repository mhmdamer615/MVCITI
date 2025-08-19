using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TraningMangement.BLL.Services;
using TraningMangement.BLL.VM;
using TraningMangement.DAL.Models;

namespace TraningMangement.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }


        public IActionResult Index(string searchName, int page = 1)
        {
            var model = _courseService.GetPaged(searchName, page, 2); 
            return View(model);
        }

        public IActionResult Details(Guid id)
        {
            var course = _courseService.GetById(id); 
            if (course == null) return NotFound();
            return View(course);
        }

        public IActionResult Create()
        {


            return View(new CreateCourseVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public IActionResult Create(CreateCourseVM vm)
        {
            if (ModelState.IsValid)
            {
                _courseService.Create(vm);
                return RedirectToAction("Index");
            }

            return View(vm);
        }

        public IActionResult Edit(Guid id)
        {
 
            var vm = _courseService.GetEditById(id); 
            if (vm == null) return NotFound();
            
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(EditCourseVM vm)
        {
            if (ModelState.IsValid)
            {
                _courseService.Update(vm);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        
        public IActionResult Delete(Guid id)
        {
            _courseService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
