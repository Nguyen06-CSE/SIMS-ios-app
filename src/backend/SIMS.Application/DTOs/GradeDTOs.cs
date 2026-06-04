namespace SIMS.Application.DTOs
{
    public class GradeResponse
    {
        public int EnrollmentID { get; set; }
        public int StudentID { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public decimal? MidtermGrade { get; set; }
        public decimal? FinalGrade { get; set; }
        public decimal? OverallGrade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? LetterGrade { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class InputGradeRequest
    {
        public int StudentID { get; set; }
        public decimal? MidtermGrade { get; set; }
        public decimal? FinalGrade { get; set; }
    }

    public class StudentGradeResponse
    {
        public int EnrollmentID { get; set; }
        public int SectionID { get; set; }
        public string SectionCode { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public decimal? MidtermGrade { get; set; }
        public decimal? FinalGrade { get; set; }
        public decimal? OverallGrade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? LetterGrade { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
