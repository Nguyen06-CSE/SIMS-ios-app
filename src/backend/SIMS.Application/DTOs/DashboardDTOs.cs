using System.Collections.Generic;

namespace SIMS.Application.DTOs
{
    public class DashboardResponse
    {
        public decimal CumulativeGPA { get; set; }
        public int TotalCreditsRegistered { get; set; }
        public int TotalCreditsCompleted { get; set; }
        public string AcademicStatus { get; set; } = "Bình thường"; // "Bình thường", "Cảnh cáo học vụ"
        public List<SemesterGpaResponse> SemestersGpa { get; set; } = new List<SemesterGpaResponse>();
        public List<StudentGradeResponse> RecentEnrollments { get; set; } = new List<StudentGradeResponse>();
    }

    public class SemesterGpaResponse
    {
        public int SemesterID { get; set; }
        public string SemesterCode { get; set; } = string.Empty;
        public string SemesterName { get; set; } = string.Empty;
        public decimal SemesterGPA { get; set; }
        public int CreditsRegistered { get; set; }
        public int CreditsCompleted { get; set; }
    }
}
