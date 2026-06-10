using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment?> GetByIdAsync(int id);
        Task<Enrollment?> GetByStudentAndSectionAsync(int studentId, int sectionId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(int studentId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsBySectionAsync(int sectionId);
        Task AddAsync(Enrollment enrollment);
        void Update(Enrollment enrollment);
        void Delete(Enrollment enrollment);
    }
}
