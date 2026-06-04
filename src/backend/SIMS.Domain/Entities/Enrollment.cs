using System;

namespace SIMS.Domain.Entities
{
    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        public int StudentID { get; set; }
        public int SectionID { get; set; }

        public decimal? MidtermGrade { get; set; }
        public decimal? FinalGrade { get; set; }
        public decimal? OverallGrade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? LetterGrade { get; set; }
        public string Status { get; set; } = "Enrolled"; // "Enrolled", "Completed", "Failed"
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Student? Student { get; set; }
        public CourseSection? CourseSection { get; set; }
    }
}
