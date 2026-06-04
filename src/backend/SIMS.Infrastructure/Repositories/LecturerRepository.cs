using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Persistence;

namespace SIMS.Infrastructure.Repositories
{
    public class LecturerRepository : GenericRepository<Lecturer>, ILecturerRepository
    {
        public LecturerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Lecturer?> GetByCodeAsync(string lecturerCode)
        {
            return await _dbSet
                .Include(l => l.Department)
                .FirstOrDefaultAsync(l => l.LecturerCode == lecturerCode);
        }
    }
}
