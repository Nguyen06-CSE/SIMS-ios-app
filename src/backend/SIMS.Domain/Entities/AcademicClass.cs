using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class AcademicClass : BaseEntity
    {
        public int ClassID { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public int DepartmentID { get; set; }
        public string AcademicYear { get; set; } = string.Empty;

        // Navigation Properties
        public Department? Department { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
