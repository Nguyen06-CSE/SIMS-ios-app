using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class Department : BaseEntity
    {
        public int DepartmentID { get; set; }
        public string DepartmentCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;

        // Navigation Properties
        public ICollection<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
        public ICollection<AcademicClass> AcademicClasses { get; set; } = new List<AcademicClass>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
