namespace SIMS.Application.DTOs
{
    public class CourseResponse
    {
        public int CourseID { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    public class SectionResponse
    {
        public int SectionID { get; set; }
        public string SectionCode { get; set; } = string.Empty;
        public int CourseID { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int SemesterID { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int LecturerID { get; set; }
        public string LecturerName { get; set; } = string.Empty;
        public string? Room { get; set; }
        public int MaxStudents { get; set; }
        public int EnrolledCount { get; set; }
    }
}
