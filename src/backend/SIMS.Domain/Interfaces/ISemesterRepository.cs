using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface ISemesterRepository
    {
        Task<Semester?> GetByIdAsync(int id);
        Task<Semester?> GetByCodeAsync(string semesterCode);
        Task<System.Collections.Generic.IEnumerable<Semester>> GetAllAsync();
    }
}
