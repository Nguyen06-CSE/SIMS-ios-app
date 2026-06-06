using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Interfaces;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardResponse> GetStudentDashboardAsync(int studentId)
        {
            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsByStudentAsync(studentId);
            
            var response = new DashboardResponse();
            
            if (!enrollments.Any())
            {
                return response;
            }

            // 1. Calculate general stats
            int totalCreditsRegistered = 0;
            int totalCreditsCompleted = 0;
            decimal totalGradePointsProduct = 0;
            int totalGpaCredits = 0;

            foreach (var e in enrollments)
            {
                int credits = e.CourseSection?.Course?.Credits ?? 0;
                totalCreditsRegistered += credits;

                if (e.Status == "Completed")
                {
                    if (e.LetterGrade != "F")
                    {
                        totalCreditsCompleted += credits;
                    }

                    if (e.GradePoint.HasValue)
                    {
                        totalGradePointsProduct += e.GradePoint.Value * credits;
                        totalGpaCredits += credits;
                    }
                }
            }

            response.TotalCreditsRegistered = totalCreditsRegistered;
            response.TotalCreditsCompleted = totalCreditsCompleted;
            
            if (totalGpaCredits > 0)
            {
                response.CumulativeGPA = Math.Round(totalGradePointsProduct / totalGpaCredits, 2);
            }
            else
            {
                response.CumulativeGPA = 0.00m;
            }

            // 2. Set academic warning if GPA < 2.0
            if (response.CumulativeGPA < 2.0m && totalGpaCredits > 0)
            {
                response.AcademicStatus = "Cảnh cáo học vụ";
            }
            else
            {
                response.AcademicStatus = "Bình thường";
            }

            // 3. Calculate GPAs grouped by Semester
            var semesterGroups = enrollments
                .Where(e => e.CourseSection?.Semester != null)
                .GroupBy(e => e.CourseSection!.SemesterID);

            foreach (var group in semesterGroups)
            {
                var sampleEnrollment = group.First();
                var semester = sampleEnrollment.CourseSection!.Semester!;

                int semCreditsRegistered = 0;
                int semCreditsCompleted = 0;
                decimal semGradePointsProduct = 0;
                int semGpaCredits = 0;

                foreach (var e in group)
                {
                    int credits = e.CourseSection?.Course?.Credits ?? 0;
                    semCreditsRegistered += credits;

                    if (e.Status == "Completed")
                    {
                        if (e.LetterGrade != "F")
                        {
                            semCreditsCompleted += credits;
                        }

                        if (e.GradePoint.HasValue)
                        {
                            semGradePointsProduct += e.GradePoint.Value * credits;
                            semGpaCredits += credits;
                        }
                    }
                }

                decimal semGpa = semGpaCredits > 0 
                    ? Math.Round(semGradePointsProduct / semGpaCredits, 2)
                    : 0.00m;

                response.SemestersGpa.Add(new SemesterGpaResponse
                {
                    SemesterID = semester.SemesterID,
                    SemesterCode = semester.SemesterCode,
                    SemesterName = semester.SemesterName,
                    SemesterGPA = semGpa,
                    CreditsRegistered = semCreditsRegistered,
                    CreditsCompleted = semCreditsCompleted
                });
            }

            // Sort semester GPAs chronologically by code
            response.SemestersGpa = response.SemestersGpa.OrderBy(s => s.SemesterCode).ToList();

            // 4. Map recent enrollments (last 3 entries)
            response.RecentEnrollments = enrollments
                .OrderByDescending(e => e.EnrollmentDate)
                .Take(3)
                .Select(e => new StudentGradeResponse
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

            return response;
        }
    }
}
