using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TraningMangement.BLL.Custom_Validator;
using TraningMangement.DAL.Models;

namespace TraningMangement.BLL.VM
{
    public class BaseCourseVM
    {
        [Remote(action: "IsCourseNameUnique", controller: "Courses")]
        [NoNumber]
        [Required, MaxLength(100)] public string Name { get; set; } = "";
        [Required, MaxLength(500)] public string Description { get; set; } = "";
        [Required]
        public CourseCategory Category { get; set; }
        [Required, DataType(DataType.Date)] public DateTime StartDate { get; set; }
        [Required, DataType(DataType.Date)] public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        [Required] public Guid InstructorId { get; set; }

    }
}
