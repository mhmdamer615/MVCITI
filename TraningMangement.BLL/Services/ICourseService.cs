using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.BLL.VM;

namespace TraningMangement.BLL.Services
{
    public interface ICourseService
    {
        IEnumerable<CourseDetailsVM> GetAll();
        CourseDetailsVM GetById(Guid id);
        void Create(CreateCourseVM vm);
        EditCourseVM GetEditById(Guid id);
        void Update(EditCourseVM vm);
        void Delete(Guid id);

        CourseListVM GetPaged(string searchName, int page, int pageSize);
    }
}
