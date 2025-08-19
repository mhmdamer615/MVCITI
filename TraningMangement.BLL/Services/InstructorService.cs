using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.BLL.VM;
using TraningMangement.DAL.Models;
using TraningMangement.DAL.Repositories;

namespace TraningMangement.BLL.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _repo;

        public InstructorService(IInstructorRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<InstructorVM> GetAll()
        {
            return _repo.GetAll().Select(i => new InstructorVM
            {
                Id = i.Id,
                FirstName = i.FirstName,
                LastName = i.LastName,
                
            });
        }

        public InstructorVM GetById(Guid id)
        {
            var i = _repo.GetById(id);
            if (i == null) return null;

            return new InstructorVM
            {
                Id = i.Id,
                FirstName = i.FirstName,
                LastName = i.LastName,
            };
        }

        public void Create(InstructorVM vm)
        {
            var instructor = new Instructor
            {
                Id = Guid.NewGuid(),
                FirstName = vm.FirstName,
                LastName = vm.LastName,
            };

            _repo.Add(instructor);
            _repo.Save();
        }

        public void Update(InstructorVM vm)
        {
            var instructor = _repo.GetById(vm.Id);
            if (instructor == null) return;

            instructor.FirstName = vm.FirstName;
            instructor.LastName = vm.LastName;

            _repo.Update(instructor);
            _repo.Save();
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
        }
    }
}
