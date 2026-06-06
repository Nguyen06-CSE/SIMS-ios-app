using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CourseResponse>> GetAllCoursesAsync()
        {
            var courses = await _unitOfWork.Courses.GetAllAsync();
            return courses.Select(c => new CourseResponse
            {
                CourseID = c.CourseID,
                CourseCode = c.CourseCode,
                CourseName = c.CourseName,
                Credits = c.Credits,
                DepartmentID = c.DepartmentID,
                DepartmentName = c.Department?.DepartmentName ?? string.Empty
            });
        }

        public async Task<IEnumerable<SectionResponse>> GetSectionsBySemesterAsync(int semesterId)
        {
            var sections = await _unitOfWork.CourseSections.GetSectionsBySemesterAsync(semesterId);
            var responses = new List<SectionResponse>();

            foreach (var cs in sections)
            {
                var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsBySectionAsync(cs.SectionID);
                responses.Add(new SectionResponse
                {
                    SectionID = cs.SectionID,
                    SectionCode = cs.SectionCode,
                    CourseID = cs.CourseID,
                    CourseCode = cs.Course?.CourseCode ?? string.Empty,
                    CourseName = cs.Course?.CourseName ?? string.Empty,
                    Credits = cs.Course?.Credits ?? 0,
                    SemesterID = cs.SemesterID,
                    SemesterName = cs.Semester?.SemesterName ?? string.Empty,
                    LecturerID = cs.LecturerID,
                    LecturerName = cs.Lecturer != null ? $"{cs.Lecturer.LastName} {cs.Lecturer.FirstName}" : string.Empty,
                    Room = cs.Room,
                    MaxStudents = cs.MaxStudents,
                    EnrolledCount = enrollments.Count()
                });
            }

            return responses;
        }

        public async Task<IEnumerable<SectionResponse>> GetSectionsByLecturerAsync(int lecturerId, int semesterId)
        {
            var sections = await _unitOfWork.CourseSections.GetSectionsByLecturerAsync(lecturerId, semesterId);
            var responses = new List<SectionResponse>();

            foreach (var cs in sections)
            {
                var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsBySectionAsync(cs.SectionID);
                responses.Add(new SectionResponse
                {
                    SectionID = cs.SectionID,
                    SectionCode = cs.SectionCode,
                    CourseID = cs.CourseID,
                    CourseCode = cs.Course?.CourseCode ?? string.Empty,
                    CourseName = cs.Course?.CourseName ?? string.Empty,
                    Credits = cs.Course?.Credits ?? 0,
                    SemesterID = cs.SemesterID,
                    SemesterName = cs.Semester?.SemesterName ?? string.Empty,
                    LecturerID = cs.LecturerID,
                    LecturerName = cs.Lecturer != null ? $"{cs.Lecturer.LastName} {cs.Lecturer.FirstName}" : string.Empty,
                    Room = cs.Room,
                    MaxStudents = cs.MaxStudents,
                    EnrolledCount = enrollments.Count()
                });
            }

            return responses;
        }
    }
}
