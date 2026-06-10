using System;

namespace SIMS.Domain.Entities
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin", "Lecturer", "Student"

        // Foreign keys for linking to core profiles
        public int? StudentID { get; set; }
        public int? LecturerID { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Student? Student { get; set; }
        public Lecturer? Lecturer { get; set; }
    }
}
