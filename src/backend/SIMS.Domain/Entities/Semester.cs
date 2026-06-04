using System;
using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class Semester
    {
        public int SemesterID { get; set; }
        public string SemesterCode { get; set; } = string.Empty; // e.g. "20251"
        public string SemesterName { get; set; } = string.Empty; // e.g. "Học kỳ 1 2025-2026"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Navigation Properties
        public ICollection<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    }
}
