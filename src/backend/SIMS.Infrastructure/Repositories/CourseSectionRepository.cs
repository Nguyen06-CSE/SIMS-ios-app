using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class CourseSectionRepository : GenericRepository<CourseSection>, ICourseSectionRepository
    {
        public CourseSectionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<CourseSection?> GetByCodeAsync(string sectionCode)
        {
            return await _dbSet
                .Include(cs => cs.Course)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Lecturer)
                .FirstOrDefaultAsync(cs => cs.SectionCode == sectionCode);
        }

        public async Task<IEnumerable<CourseSection>> GetSectionsByLecturerAsync(int lecturerID, int semesterID)
        {
            return await _dbSet
                .Include(cs => cs.Course)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Lecturer)
                .Include(cs => cs.Enrollments)
                .Where(cs => cs.LecturerID == lecturerID && cs.SemesterID == semesterID)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseSection>> GetSectionsBySemesterAsync(int semesterID)
        {
            return await _dbSet
                .Include(cs => cs.Course)
                .Include(cs => cs.Lecturer)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Enrollments)
                .Where(cs => cs.SemesterID == semesterID)
                .ToListAsync();
        }

        public async Task<CourseSection?> GetSectionWithDetailsAsync(int sectionId)
        {
            return await _dbSet
                .Include(cs => cs.Course)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Lecturer)
                .Include(cs => cs.Enrollments)
                .FirstOrDefaultAsync(cs => cs.SectionID == sectionId);
        }
    }
}
