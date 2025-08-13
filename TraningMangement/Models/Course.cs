using System.ComponentModel.DataAnnotations;

namespace TraningMangement.Models
{
    public enum CourseCategory
    {
        Programming,
        Design,
        Marketing,
        Business
    }
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; } 
        public CourseCategory Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public Guid InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
    }
}
