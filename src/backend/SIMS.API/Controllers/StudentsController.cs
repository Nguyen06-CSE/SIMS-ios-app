using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.API.Models;
using SIMS.Application.DTOs;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Services;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public StudentsController(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        [HttpGet("~/api/students")]
        [Authorize(Roles = "Admin,Lecturer")]
        public async Task<ActionResult<ApiResponse<PagedResponse<StudentResponse>>>> GetStudents(
            [FromQuery] string? searchTerm,
            [FromQuery] int? classId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var students = await _unitOfWork.Students.SearchStudentsAsync(searchTerm, classId, page, pageSize);
            var total = await _unitOfWork.Students.GetSearchCountAsync(searchTerm, classId);

            var response = new PagedResponse<StudentResponse>
            {
                Items = students.Select(ToStudentResponse),
                Page = page,
                PageSize = pageSize,
                TotalItems = total
            };

            return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(response));
        }

        [HttpGet("{id:int}")]
        [HttpGet("~/api/students/{id:int}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> GetStudent(int id)
        {
            if (!CanAccessStudent(id))
            {
                return Forbid();
            }

            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound(ApiResponse<StudentResponse>.Fail("Student not found."));
            }

            return Ok(ApiResponse<StudentResponse>.Ok(ToStudentResponse(student)));
        }

        [HttpPost]
        [HttpPost("~/api/students")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> CreateStudent(StudentCreateRequest? request)
        {
            if (request == null)
            {
                return BadRequest(ApiResponse<StudentResponse>.Fail("Student request body is required."));
            }

            var validationErrors = ValidateStudentRequest(request.FirstName, request.LastName, request.Email, request.Gender, request.ClassID, request.Password, requirePassword: true);
            if (validationErrors.Count > 0)
            {
                return BadRequest(ApiResponse<StudentResponse>.Fail("Invalid student data.", validationErrors));
            }

            var studentCode = GenerateStudentCode();
            var student = new Student
            {
                StudentCode = studentCode,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender.Trim(),
                Email = request.Email.Trim(),
                Phone = request.Phone?.Trim(),
                Address = request.Address?.Trim(),
                EnrollmentDate = DateTime.UtcNow,
                Status = "Active",
                ClassID = request.ClassID
            };

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();

            var user = new User
            {
                Username = student.StudentCode.ToLowerInvariant(),
                PasswordHash = _passwordHasher.Hash(request.Password),
                Role = "Student",
                StudentID = student.StudentID
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            var response = ToStudentResponse(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentID }, ApiResponse<StudentResponse>.Ok(response, "Student created successfully."));
        }

        [HttpPut("{id:int}")]
        [HttpPut("~/api/students/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> UpdateStudent(int id, StudentUpdateRequest? request)
        {
            if (request == null)
            {
                return BadRequest(ApiResponse<StudentResponse>.Fail("Student request body is required."));
            }

            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound(ApiResponse<StudentResponse>.Fail("Student not found."));
            }

            var validationErrors = ValidateStudentRequest(request.FirstName, request.LastName, request.Email, request.Gender, student.ClassID);
            if (validationErrors.Count > 0)
            {
                return BadRequest(ApiResponse<StudentResponse>.Fail("Invalid student data.", validationErrors));
            }

            student.FirstName = request.FirstName.Trim();
            student.LastName = request.LastName.Trim();
            student.DateOfBirth = request.DateOfBirth;
            student.Gender = request.Gender.Trim();
            student.Email = request.Email.Trim();
            student.Phone = request.Phone?.Trim();
            student.Address = request.Address?.Trim();
            student.Status = request.Status.Trim();
            student.AvatarURL = request.AvatarURL?.Trim();
            student.LastModifiedAt = DateTime.UtcNow;

            _unitOfWork.Students.Update(student);
            await _unitOfWork.CompleteAsync();

            return Ok(ApiResponse<StudentResponse>.Ok(ToStudentResponse(student), "Student updated successfully."));
        }

        [HttpDelete("{id:int}")]
        [HttpDelete("~/api/students/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteStudent(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound(ApiResponse<object>.Fail("Student not found."));
            }

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.CompleteAsync();

            return Ok(ApiResponse<object>.Ok(new { studentId = id }, "Student deleted successfully."));
        }

        [HttpGet("me/dashboard")]
        [HttpGet("~/api/students/me/dashboard")]
        [Authorize(Roles = "Student,Admin")]
        public async Task<ActionResult<ApiResponse<object>>> GetMyDashboard()
        {
            var studentId = GetStudentIdFromClaims();
            if (!studentId.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail("Current account is not linked to a student profile."));
            }

            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsByStudentAsync(studentId.Value);
            var completed = enrollments
                .Where(e => e.Status == "Completed" && e.GradePoint.HasValue && e.CourseSection?.Course != null)
                .ToList();

            var totalCredits = completed.Sum(e => e.CourseSection!.Course!.Credits);
            var cumulativeGpa = totalCredits == 0
                ? 0m
                : Math.Round(completed.Sum(e => e.GradePoint!.Value * e.CourseSection!.Course!.Credits) / totalCredits, 2);

            var semesterGpa = completed
                .Where(e => e.CourseSection?.Semester != null)
                .GroupBy(e => new
                {
                    e.CourseSection!.SemesterID,
                    e.CourseSection!.Semester!.SemesterName
                })
                .Select(group =>
                {
                    var credits = group.Sum(e => e.CourseSection!.Course!.Credits);
                    var gpa = credits == 0
                        ? 0m
                        : Math.Round(group.Sum(e => e.GradePoint!.Value * e.CourseSection!.Course!.Credits) / credits, 2);

                    return new
                    {
                        group.Key.SemesterID,
                        group.Key.SemesterName,
                        Credits = credits,
                        GPA = gpa
                    };
                })
                .OrderBy(item => item.SemesterID)
                .ToList();

            var grades = enrollments.Select(e => new StudentGradeResponse
            {
                EnrollmentID = e.EnrollmentID,
                SectionID = e.SectionID,
                SectionCode = e.CourseSection?.SectionCode ?? string.Empty,
                CourseCode = e.CourseSection?.Course?.CourseCode ?? string.Empty,
                CourseName = e.CourseSection?.Course?.CourseName ?? string.Empty,
                Credits = e.CourseSection?.Course?.Credits ?? 0,
                SemesterName = e.CourseSection?.Semester?.SemesterName ?? string.Empty,
                MidtermGrade = e.MidtermGrade,
                FinalGrade = e.FinalGrade,
                OverallGrade = e.OverallGrade,
                GradePoint = e.GradePoint,
                LetterGrade = e.LetterGrade,
                Status = e.Status
            }).ToList();

            var dashboard = new
            {
                StudentID = studentId.Value,
                TotalCompletedCredits = totalCredits,
                CumulativeGPA = cumulativeGpa,
                AcademicWarning = totalCredits > 0 && cumulativeGpa < 2.0m,
                SemesterGPA = semesterGpa,
                Grades = grades
            };

            return Ok(ApiResponse<object>.Ok(dashboard));
        }

        private bool CanAccessStudent(int studentId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Lecturer"))
            {
                return true;
            }

            return GetStudentIdFromClaims() == studentId;
        }

        private int? GetStudentIdFromClaims()
        {
            var value = User.FindFirstValue("StudentID");
            return int.TryParse(value, out var studentId) ? studentId : null;
        }

        private static StudentResponse ToStudentResponse(Student student)
        {
            return new StudentResponse
            {
                StudentID = student.StudentID,
                StudentCode = student.StudentCode,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Gender = student.Gender,
                Email = student.Email,
                Phone = student.Phone,
                Address = student.Address,
                EnrollmentDate = student.EnrollmentDate,
                Status = student.Status,
                ClassID = student.ClassID,
                ClassCode = student.AcademicClass?.ClassCode ?? string.Empty,
                ClassName = student.AcademicClass?.ClassName ?? string.Empty,
                AvatarURL = student.AvatarURL
            };
        }

        private static List<string> ValidateStudentRequest(string firstName, string lastName, string email, string gender, int classId, string? password = null, bool requirePassword = false)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(firstName)) errors.Add("First name is required.");
            if (string.IsNullOrWhiteSpace(lastName)) errors.Add("Last name is required.");
            if (string.IsNullOrWhiteSpace(email)) errors.Add("Email is required.");
            if (string.IsNullOrWhiteSpace(gender))
            {
                errors.Add("Gender is required.");
            }
            else if (!new[] { "Nam", "Nữ", "Khác" }.Contains(gender.Trim()))
            {
                errors.Add("Gender must be Nam, Nữ, or Khác.");
            }
            if (classId <= 0) errors.Add("ClassID must be greater than 0.");
            if (requirePassword && string.IsNullOrWhiteSpace(password)) errors.Add("Password is required.");
            return errors;
        }

        private static string GenerateStudentCode()
        {
            return $"SV{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        }
    }
}
