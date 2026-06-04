using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.API.Models;
using SIMS.Application.DTOs;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class CoursesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CoursesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("courses")]
        [HttpGet("~/api/courses")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<IEnumerable<CourseResponse>>>> GetCourses([FromQuery] int? departmentId)
        {
            var courses = departmentId.HasValue
                ? await _unitOfWork.Courses.GetCoursesByDepartmentAsync(departmentId.Value)
                : await _unitOfWork.Courses.GetAllAsync();

            return Ok(ApiResponse<IEnumerable<CourseResponse>>.Ok(courses.Select(ToCourseResponse)));
        }

        [HttpGet("courses/{id:int}")]
        [HttpGet("~/api/courses/{id:int}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<CourseResponse>>> GetCourse(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound(ApiResponse<CourseResponse>.Fail("Course not found."));
            }

            return Ok(ApiResponse<CourseResponse>.Ok(ToCourseResponse(course)));
        }

        [HttpGet("semesters")]
        [HttpGet("~/api/semesters")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<IEnumerable<Semester>>>> GetSemesters()
        {
            var semesters = await _unitOfWork.Semesters.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<Semester>>.Ok(semesters.OrderBy(s => s.StartDate)));
        }

        [HttpGet("sections")]
        [HttpGet("~/api/sections")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<IEnumerable<SectionResponse>>>> GetSections([FromQuery] int semesterId)
        {
            if (semesterId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<SectionResponse>>.Fail("semesterId is required."));
            }

            var sections = await _unitOfWork.CourseSections.GetSectionsBySemesterAsync(semesterId);
            return Ok(ApiResponse<IEnumerable<SectionResponse>>.Ok(sections.Select(ToSectionResponse)));
        }

        [HttpGet("lecturer/sections")]
        [HttpGet("~/api/lecturer/sections")]
        [Authorize(Roles = "Lecturer,Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SectionResponse>>>> GetLecturerSections([FromQuery] int semesterId)
        {
            if (semesterId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<SectionResponse>>.Fail("semesterId is required."));
            }

            var lecturerId = GetLecturerIdFromClaims();
            if (!lecturerId.HasValue && !User.IsInRole("Admin"))
            {
                return BadRequest(ApiResponse<IEnumerable<SectionResponse>>.Fail("Current account is not linked to a lecturer profile."));
            }

            var sections = User.IsInRole("Admin")
                ? await _unitOfWork.CourseSections.GetSectionsBySemesterAsync(semesterId)
                : await _unitOfWork.CourseSections.GetSectionsByLecturerAsync(lecturerId!.Value, semesterId);

            return Ok(ApiResponse<IEnumerable<SectionResponse>>.Ok(sections.Select(ToSectionResponse)));
        }

        private int? GetLecturerIdFromClaims()
        {
            var value = User.FindFirstValue("LecturerID");
            return int.TryParse(value, out var lecturerId) ? lecturerId : null;
        }

        private static CourseResponse ToCourseResponse(Course course)
        {
            return new CourseResponse
            {
                CourseID = course.CourseID,
                CourseCode = course.CourseCode,
                CourseName = course.CourseName,
                Credits = course.Credits,
                DepartmentID = course.DepartmentID,
                DepartmentName = course.Department?.DepartmentName ?? string.Empty
            };
        }

        private static SectionResponse ToSectionResponse(CourseSection section)
        {
            return new SectionResponse
            {
                SectionID = section.SectionID,
                SectionCode = section.SectionCode,
                CourseID = section.CourseID,
                CourseCode = section.Course?.CourseCode ?? string.Empty,
                CourseName = section.Course?.CourseName ?? string.Empty,
                Credits = section.Course?.Credits ?? 0,
                SemesterID = section.SemesterID,
                SemesterName = section.Semester?.SemesterName ?? string.Empty,
                LecturerID = section.LecturerID,
                LecturerName = section.Lecturer == null ? string.Empty : $"{section.Lecturer.LastName} {section.Lecturer.FirstName}",
                Room = section.Room,
                MaxStudents = section.MaxStudents,
                EnrolledCount = section.Enrollments.Count
            };
        }
    }
}
