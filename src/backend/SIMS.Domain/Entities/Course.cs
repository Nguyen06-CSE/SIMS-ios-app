using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class Course : BaseEntity
    {
        public int CourseID { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int DepartmentID { get; set; }

        // Navigation Properties
        public Department? Department { get; set; }
        public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    }
}
