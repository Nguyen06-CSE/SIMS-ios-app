using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public class GradeService : IGradeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GradeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<GradeResponse>> GetGradesBySectionAsync(int sectionId)
        {
            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsBySectionAsync(sectionId);
            return enrollments.Select(e => new GradeResponse
            {
                EnrollmentID = e.EnrollmentID,
                StudentID = e.StudentID,
                StudentCode = e.Student?.StudentCode ?? string.Empty,
                StudentName = e.Student != null ? $"{e.Student.LastName} {e.Student.FirstName}" : string.Empty,
                MidtermGrade = e.MidtermGrade,
                FinalGrade = e.FinalGrade,
                OverallGrade = e.OverallGrade,
                GradePoint = e.GradePoint,
                LetterGrade = e.LetterGrade,
                Status = e.Status
            });
        }

        public async Task<bool> SubmitGradesAsync(int sectionId, List<InputGradeRequest> gradesRequest)
        {
            var section = await _unitOfWork.CourseSections.GetByIdAsync(sectionId);
            if (section == null) return false;

            foreach (var req in gradesRequest)
            {
                var enrollment = await _unitOfWork.Enrollments.GetByStudentAndSectionAsync(req.StudentID, sectionId);
                if (enrollment != null)
                {
                    enrollment.MidtermGrade = req.MidtermGrade;
                    enrollment.FinalGrade = req.FinalGrade;

                    // Calculate calculations if both scores are present
                    if (req.MidtermGrade.HasValue && req.FinalGrade.HasValue)
                    {
                        var overall = (req.MidtermGrade.Value * 0.4m) + (req.FinalGrade.Value * 0.6m);
                        enrollment.OverallGrade = Math.Round(overall, 2);

                        // Letter Grade & GPA Point
                        if (overall >= 8.5m)
                        {
                            enrollment.GradePoint = 4.0m;
                            enrollment.LetterGrade = "A";
                            enrollment.Status = "Completed";
                        }
                        else if (overall >= 7.0m)
                        {
                            enrollment.GradePoint = 3.0m;
                            enrollment.LetterGrade = "B";
                            enrollment.Status = "Completed";
                        }
                        else if (overall >= 5.5m)
                        {
                            enrollment.GradePoint = 2.0m;
                            enrollment.LetterGrade = "C";
                            enrollment.Status = "Completed";
                        }
                        else if (overall >= 4.0m)
                        {
                            enrollment.GradePoint = 1.0m;
                            enrollment.LetterGrade = "D";
                            enrollment.Status = "Completed";
                        }
                        else
                        {
                            enrollment.GradePoint = 0.0m;
                            enrollment.LetterGrade = "F";
                            enrollment.Status = "Failed";
                        }
                    }
                    else
                    {
                        enrollment.OverallGrade = null;
                        enrollment.GradePoint = null;
                        enrollment.LetterGrade = null;
                        enrollment.Status = "Enrolled";
                    }

                    _unitOfWork.Enrollments.Update(enrollment);
                }
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<StudentGradeResponse>> GetStudentGradesAsync(int studentId)
        {
            var enrollments = await _unitOfWork.Enrollments.GetEnrollmentsByStudentAsync(studentId);
            return enrollments.Select(e => new StudentGradeResponse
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
        }
    }
}
