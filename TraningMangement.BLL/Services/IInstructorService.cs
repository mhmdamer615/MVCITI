using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.BLL.VM;

namespace TraningMangement.BLL.Services
{
    public interface IInstructorService
    {
        IEnumerable<InstructorVM> GetAll();
        InstructorVM GetById(Guid id);
        void Create(InstructorVM vm);
        void Update(InstructorVM vm);
        void Delete(Guid id);
    }
}
