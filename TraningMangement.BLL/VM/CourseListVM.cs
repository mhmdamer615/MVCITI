using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraningMangement.BLL.VM
{
    public class CourseListVM
    {
        public IEnumerable<CourseDetailsVM> Courses { get; set; } = new List<CourseDetailsVM>();

        public string SearchName { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
