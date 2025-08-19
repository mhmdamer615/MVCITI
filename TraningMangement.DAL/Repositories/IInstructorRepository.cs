using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.DAL.Models;

namespace TraningMangement.DAL.Repositories
{
    public interface IInstructorRepository
    {
        IEnumerable<Instructor> GetAll();
        Instructor GetById(Guid id);
        void Add(Instructor instructor);
        void Update(Instructor instructor);
        void Delete(Guid id);
        void Save();
    }
}
