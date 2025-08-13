using System.ComponentModel.DataAnnotations;

namespace TraningMangement.Models
{
    public enum Specialization
    {
        SoftwareDevelopment,
        Marketing,
        Business,
        Design
    }

    public class Instructor
    {
        public Guid Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        public Specialization Specialization { get; set; }

        public bool IsActive { get; set; }

        public List<Course> Courses { get; set; } = new List<Course>();
    }
}
