using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class Lecturer : BaseEntity
    {
        public int LecturerID { get; set; }
        public string LecturerCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int DepartmentID { get; set; }

        // Navigation Properties
        public Department? Department { get; set; }
        public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
        public User? User { get; set; }
    }
}
