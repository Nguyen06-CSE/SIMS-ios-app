using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class CourseSection : BaseEntity
    {
        public int SectionID { get; set; }
        public string SectionCode { get; set; } = string.Empty; // e.g. "CSDL101_SEC1_20241"
        public int CourseID { get; set; }
        public int SemesterID { get; set; }
        public int LecturerID { get; set; }
        public string? Room { get; set; }
        public int MaxStudents { get; set; } = 40;

        // Navigation Properties
        public Course? Course { get; set; }
        public Semester? Semester { get; set; }
        public Lecturer? Lecturer { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
