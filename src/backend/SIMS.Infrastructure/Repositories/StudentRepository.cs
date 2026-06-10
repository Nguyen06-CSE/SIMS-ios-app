using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public new async Task<Student?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(s => s.AcademicClass)
                .ThenInclude(c => c!.Department)
                .FirstOrDefaultAsync(s => s.StudentID == id);
        }

        public async Task<Student?> GetByCodeAsync(string studentCode)
        {
            return await _dbSet
                .Include(s => s.AcademicClass)
                .ThenInclude(c => c!.Department)
                .FirstOrDefaultAsync(s => s.StudentCode == studentCode);
        }

        public async Task<IEnumerable<Student>> GetStudentsByClassAsync(int classId)
        {
            return await _dbSet
                .Where(s => s.ClassID == classId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> SearchStudentsAsync(string? searchTerm, int? classId, int page, int pageSize)
        {
            IQueryable<Student> query = _dbSet.Include(s => s.AcademicClass);

            if (classId.HasValue)
            {
                query = query.Where(s => s.ClassID == classId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string searchLower = searchTerm.ToLower();
                query = query.Where(s => 
                    s.StudentCode.ToLower().Contains(searchLower) ||
                    s.FirstName.ToLower().Contains(searchLower) ||
                    s.LastName.ToLower().Contains(searchLower) ||
                    s.Email.ToLower().Contains(searchLower));
            }

            return await query
                .OrderBy(s => s.StudentCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetSearchCountAsync(string? searchTerm, int? classId)
        {
            IQueryable<Student> query = _dbSet;

            if (classId.HasValue)
            {
                query = query.Where(s => s.ClassID == classId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string searchLower = searchTerm.ToLower();
                query = query.Where(s => 
                    s.StudentCode.ToLower().Contains(searchLower) ||
                    s.FirstName.ToLower().Contains(searchLower) ||
                    s.LastName.ToLower().Contains(searchLower) ||
                    s.Email.ToLower().Contains(searchLower));
            }

            return await query.CountAsync();
        }
    }
}
