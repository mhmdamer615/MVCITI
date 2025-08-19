using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.DAL.Data;
using TraningMangement.DAL.Models;

namespace TraningMangement.DAL.Repositories
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly ApplicationDbContext _context;

        public InstructorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Instructor> GetAll() => _context.Instructors.ToList();

        public Instructor GetById(Guid id) => _context.Instructors.Find(id);

        public void Add(Instructor instructor) => _context.Instructors.Add(instructor);

        public void Update(Instructor instructor) => _context.Instructors.Update(instructor);

        public void Delete(Guid id)
        {
            var instructor = GetById(id);
            if (instructor != null)
                _context.Instructors.Remove(instructor);
        }

        public void Save() => _context.SaveChanges();
    }
}
