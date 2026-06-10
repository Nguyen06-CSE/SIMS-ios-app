using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetByCodeAsync(string studentCode);
        Task<IEnumerable<Student>> GetStudentsByClassAsync(int classId);
        Task<IEnumerable<Student>> SearchStudentsAsync(string? searchTerm, int? classId, int page, int pageSize);
        Task<int> GetSearchCountAsync(string? searchTerm, int? classId);
    }
}
