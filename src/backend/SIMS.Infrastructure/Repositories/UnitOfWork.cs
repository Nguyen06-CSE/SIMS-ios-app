using System;
using System.Threading.Tasks;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IStudentRepository Students { get; private set; }
        public ILecturerRepository Lecturers { get; private set; }
        public ICourseRepository Courses { get; private set; }
        public ICourseSectionRepository CourseSections { get; private set; }
        public ISemesterRepository Semesters { get; private set; }
        public IEnrollmentRepository Enrollments { get; private set; }
        public IUserRepository Users { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Students = new StudentRepository(_context);
            Lecturers = new LecturerRepository(_context);
            Courses = new CourseRepository(_context);
            CourseSections = new CourseSectionRepository(_context);
            Semesters = new SemesterRepository(_context);
            Enrollments = new EnrollmentRepository(_context);
            Users = new UserRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
