using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.DAL.Data;
using TraningMangement.DAL.Models;

namespace TraningMangement.DAL.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Course> GetAll() => _context.Courses.ToList();

        public Course GetById(Guid id) => _context.Courses.Find(id);

        public void Add(Course course) => _context.Courses.Add(course);

        public void Update(Course course) => _context.Courses.Update(course);

        public void Delete(Guid id)
        {
            var course = GetById(id);
            if (course != null)
                _context.Courses.Remove(course);
        }

        public void Save() => _context.SaveChanges();
    }
}


