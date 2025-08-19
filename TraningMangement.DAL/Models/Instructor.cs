using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraningMangement.DAL.Models
{
    public enum Specialization
    {
        SoftwareDevelopment, Marketing, Business, Design
    }

    public class Instructor
    {
        [Key] public Guid Id { get; set; }
        [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(1000)] public string? Bio { get; set; }
        public Specialization Specialization { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();

        public string FullName => $"{FirstName} {LastName}";
    }
}

