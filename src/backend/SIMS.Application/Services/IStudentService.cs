using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public interface IStudentService
    {
        Task<StudentResponse?> GetByIdAsync(int id);
        Task<StudentResponse?> GetByCodeAsync(string studentCode);
        Task<IEnumerable<StudentResponse>> SearchStudentsAsync(string? searchTerm, int? classId, int page, int pageSize);
        Task<int> GetSearchCountAsync(string? searchTerm, int? classId);
        Task<StudentResponse> CreateAsync(StudentCreateRequest request);
        Task<StudentResponse?> UpdateAsync(int id, StudentUpdateRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
