namespace SIMS.Application.DTOs
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string Role { get; set; } = string.Empty; // "Admin", "Lecturer", "Student"
        public int? StudentID { get; set; }
        public int? LecturerID { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
