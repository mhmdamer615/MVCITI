using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TraningMangement.BLL.VM;
using TraningMangement.DAL.Data;
using TraningMangement.DAL.Models;
using TraningMangement.DAL.Repositories;

namespace TraningMangement.BLL.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo)
        {
            _repo = repo;
        }



        public IEnumerable<CourseDetailsVM> GetAll()
        {
            return _repo.GetAll().Select(c => new CourseDetailsVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorFullName = c.Instructor != null
                    ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                    : "N/A"
            }).ToList();
        }

        public CourseDetailsVM GetById(Guid id)
        {
            var c = _repo.GetById(id);
            if (c == null) return null;

            return new CourseDetailsVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorFullName = c.Instructor != null
                    ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                    : "N/A"
            };
        }

        public void Create(CreateCourseVM vm)
        {
            var course = new Course
            {


                Id = Guid.NewGuid(),
                Name = vm.Name,
                Description = vm.Description,
                Category = vm.Category, // الحل هنا
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                IsActive = vm.IsActive,
                InstructorId = vm.InstructorId == Guid.Empty ? null : vm.InstructorId
            };


            _repo.Add(course);
            _repo.Save();
        }


        public EditCourseVM GetEditById(Guid id)
        {
            var c = _repo.GetById(id);
            if (c == null) return null;

            return new EditCourseVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorId = c.InstructorId ?? Guid.Empty
            };
        }

        public void Update(EditCourseVM vm)
        {
            var course = _repo.GetById(vm.Id);
            if (course == null) return;

            course.Name = vm.Name;
            course.Description = vm.Description;
            course.Category = vm.Category;
            course.StartDate = vm.StartDate;
            course.EndDate = vm.EndDate;
            course.IsActive = vm.IsActive;
            course.InstructorId = vm.InstructorId == Guid.Empty ? null : vm.InstructorId;

            _repo.Update(course);
            _repo.Save();
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
        }

        public CourseListVM GetPaged(string searchName, int page, int pageSize = 5)
        {
            var query = _repo.GetAll().AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
                query = query.Where(c => c.Name.Contains(searchName));

            var totalCount = query.Count();

            var courses = query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CourseDetailsVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Category = c.Category,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    InstructorFullName = c.Instructor != null
                        ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                        : "N/A"
                })
                .ToList();

            return new CourseListVM
            {
                Courses = courses,
                SearchName = searchName,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }



    }
}
