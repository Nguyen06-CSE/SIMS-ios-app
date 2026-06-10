using System;
using System.Collections.Generic;

namespace SIMS.Domain.Entities
{
    public class Student : BaseEntity
    {
        public int StudentID { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty; // "Nam", "Nữ", "Khác"
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = "Active"; // "Active", "Suspended", "Graduated"
        public int ClassID { get; set; }
        public string? AvatarURL { get; set; }

        // Navigation Properties
        public AcademicClass? AcademicClass { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public User? User { get; set; }
    }
}
