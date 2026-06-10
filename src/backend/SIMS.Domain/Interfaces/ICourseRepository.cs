using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetByCodeAsync(string courseCode);
        Task<IEnumerable<Course>> GetCoursesByDepartmentAsync(int departmentId);
    }
}
