using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraningMangement.DAL.Models
{
    public enum CourseCategory { Programming, Design, Marketing, Business }

    public class Course
    {
        [Key] public Guid Id { get; set; }

        [ Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string Description { get; set; } = string.Empty;
        [Required] public CourseCategory Category { get; set; }
        [Required, DataType(DataType.Date)] public DateTime StartDate { get; set; }
        [Required, DataType(DataType.Date)] public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

         public Guid? InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
    }
}
