using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface ILecturerRepository : IGenericRepository<Lecturer>
    {
        Task<Lecturer?> GetByCodeAsync(string lecturerCode);
    }
}
