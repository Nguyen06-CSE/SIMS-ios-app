using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.CourseSection)
                .ThenInclude(cs => cs!.Course)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id);
        }

        public async Task<Enrollment?> GetByStudentAndSectionAsync(int studentId, int sectionId)
        {
            return await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentID == studentId && e.SectionID == sectionId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .Include(e => e.CourseSection)
                .ThenInclude(cs => cs!.Course)
                .Include(e => e.CourseSection)
                .ThenInclude(cs => cs!.Semester)
                .Where(e => e.StudentID == studentId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsBySectionAsync(int sectionId)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.SectionID == sectionId)
                .ToListAsync();
        }

        public async Task AddAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);
        }

        public void Update(Enrollment enrollment)
        {
            _context.Enrollments.Update(enrollment);
        }

        public void Delete(Enrollment enrollment)
        {
            _context.Enrollments.Remove(enrollment);
        }
    }
}
