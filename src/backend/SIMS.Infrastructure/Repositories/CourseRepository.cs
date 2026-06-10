using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public new async Task<Course?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.CourseID == id);
        }

        public new async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _dbSet
                .Include(c => c.Department)
                .OrderBy(c => c.CourseCode)
                .ToListAsync();
        }

        public async Task<Course?> GetByCodeAsync(string courseCode)
        {
            return await _dbSet
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.CourseCode == courseCode);
        }

        public async Task<IEnumerable<Course>> GetCoursesByDepartmentAsync(int departmentId)
        {
            return await _dbSet
                .Include(c => c.Department)
                .Where(c => c.DepartmentID == departmentId)
                .OrderBy(c => c.CourseCode)
                .ToListAsync();
        }
    }
}
