using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.API.Models;
using SIMS.Application.DTOs;
using SIMS.Domain.Interfaces;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class GradesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public GradesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("lecturer/sections/{sectionId:int}/students")]
        [HttpGet("~/api/lecturer/sections/{sectionId:int}/students")]
        [Authorize(Roles = "Lecturer,Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<GradeResponse>>>> GetSectionStudents(int sectionId)
        {
            if (!await CanAccessSection(sectionId))
            {
                return Forbid();
            }

            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsBySectionAsync(sectionId);
            var response = enrollments.Select(e => new GradeResponse
            {
                EnrollmentID = e.EnrollmentID,
                StudentID = e.StudentID,
                StudentCode = e.Student?.StudentCode ?? string.Empty,
                StudentName = e.Student == null ? string.Empty : $"{e.Student.LastName} {e.Student.FirstName}",
                MidtermGrade = e.MidtermGrade,
                FinalGrade = e.FinalGrade,
                OverallGrade = e.OverallGrade,
                GradePoint = e.GradePoint,
                LetterGrade = e.LetterGrade,
                Status = e.Status
            });

            return Ok(ApiResponse<IEnumerable<GradeResponse>>.Ok(response));
        }

        [HttpPost("lecturer/sections/{sectionId:int}/grades")]
        [HttpPost("~/api/lecturer/sections/{sectionId:int}/grades")]
        [Authorize(Roles = "Lecturer,Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<GradeResponse>>>> SaveGrades(int sectionId, IEnumerable<InputGradeRequest>? requests)
        {
            if (!await CanAccessSection(sectionId))
            {
                return Forbid();
            }

            if (requests == null)
            {
                return BadRequest(ApiResponse<IEnumerable<GradeResponse>>.Fail("Grade request body is required."));
            }

            var requestList = requests.ToList();
            var errors = ValidateGradeRequests(requestList);
            if (errors.Count > 0)
            {
                return BadRequest(ApiResponse<IEnumerable<GradeResponse>>.Fail("Invalid grade data.", errors));
            }

            foreach (var request in requestList)
            {
                var enrollment = await _unitOfWork.Enrollments.GetByStudentAndSectionAsync(request.StudentID, sectionId);
                if (enrollment == null)
                {
                    errors.Add($"Student {request.StudentID} is not enrolled in section {sectionId}.");
                    continue;
                }

                enrollment.MidtermGrade = request.MidtermGrade;
                enrollment.FinalGrade = request.FinalGrade;

                if (request.MidtermGrade.HasValue && request.FinalGrade.HasValue)
                {
                    var overall = Math.Round(request.MidtermGrade.Value * 0.4m + request.FinalGrade.Value * 0.6m, 2);
                    var converted = ConvertGrade(overall);

                    enrollment.OverallGrade = overall;
                    enrollment.LetterGrade = converted.LetterGrade;
                    enrollment.GradePoint = converted.GradePoint;
                    enrollment.Status = converted.LetterGrade == "F" ? "Failed" : "Completed";
                }
                else
                {
                    enrollment.OverallGrade = null;
                    enrollment.LetterGrade = null;
                    enrollment.GradePoint = null;
                    enrollment.Status = "Enrolled";
                }

                _unitOfWork.Enrollments.Update(enrollment);
            }

            if (errors.Count > 0)
            {
                return BadRequest(ApiResponse<IEnumerable<GradeResponse>>.Fail("Some students are not enrolled in this section.", errors));
            }

            await _unitOfWork.CompleteAsync();

            var updatedEnrollments = await _unitOfWork.Enrollments.GetEnrollmentsBySectionAsync(sectionId);
            var response = updatedEnrollments.Select(e => new GradeResponse
            {
                EnrollmentID = e.EnrollmentID,
                StudentID = e.StudentID,
                StudentCode = e.Student?.StudentCode ?? string.Empty,
                StudentName = e.Student == null ? string.Empty : $"{e.Student.LastName} {e.Student.FirstName}",
                MidtermGrade = e.MidtermGrade,
                FinalGrade = e.FinalGrade,
                OverallGrade = e.OverallGrade,
                GradePoint = e.GradePoint,
                LetterGrade = e.LetterGrade,
                Status = e.Status
            });

            return Ok(ApiResponse<IEnumerable<GradeResponse>>.Ok(response, "Grades saved successfully."));
        }

        [HttpGet("students/{studentId:int}/grades")]
        [HttpGet("~/api/students/{studentId:int}/grades")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<IEnumerable<StudentGradeResponse>>>> GetStudentGrades(int studentId)
        {
            if (!CanAccessStudentGrades(studentId))
            {
                return Forbid();
            }

            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsByStudentAsync(studentId);
            var response = enrollments.Select(e => new StudentGradeResponse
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
            });

            return Ok(ApiResponse<IEnumerable<StudentGradeResponse>>.Ok(response));
        }

        private async Task<bool> CanAccessSection(int sectionId)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var lecturerId = GetLecturerIdFromClaims();
            if (!lecturerId.HasValue)
            {
                return false;
            }

            var section = await _unitOfWork.CourseSections.GetSectionWithDetailsAsync(sectionId);
            return section?.LecturerID == lecturerId.Value;
        }

        private bool CanAccessStudentGrades(int studentId)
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

        private int? GetLecturerIdFromClaims()
        {
            var value = User.FindFirstValue("LecturerID");
            return int.TryParse(value, out var lecturerId) ? lecturerId : null;
        }

        private static List<string> ValidateGradeRequests(IEnumerable<InputGradeRequest> requests)
        {
            var errors = new List<string>();

            foreach (var request in requests)
            {
                if (request.StudentID <= 0)
                {
                    errors.Add("StudentID must be greater than 0.");
                }

                if (!IsValidGrade(request.MidtermGrade))
                {
                    errors.Add($"Midterm grade for student {request.StudentID} must be between 0 and 10.");
                }

                if (!IsValidGrade(request.FinalGrade))
                {
                    errors.Add($"Final grade for student {request.StudentID} must be between 0 and 10.");
                }
            }

            return errors;
        }

        private static bool IsValidGrade(decimal? grade)
        {
            return !grade.HasValue || grade.Value is >= 0m and <= 10m;
        }

        private static (string LetterGrade, decimal GradePoint) ConvertGrade(decimal overallGrade)
        {
            return overallGrade switch
            {
                >= 8.5m => ("A", 4.0m),
                >= 7.0m => ("B", 3.0m),
                >= 5.5m => ("C", 2.0m),
                >= 4.0m => ("D", 1.0m),
                _ => ("F", 0.0m)
            };
        }
    }
}
