using System;
using System.Threading.Tasks;

namespace SIMS.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        ILecturerRepository Lecturers { get; }
        ICourseRepository Courses { get; }
        ICourseSectionRepository CourseSections { get; }
        ISemesterRepository Semesters { get; }
        IEnrollmentRepository Enrollments { get; }
        IUserRepository Users { get; }
        
        Task<int> CompleteAsync();
    }
}
