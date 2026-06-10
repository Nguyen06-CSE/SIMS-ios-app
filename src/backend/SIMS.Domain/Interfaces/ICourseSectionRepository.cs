using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Domain.Entities;

namespace SIMS.Domain.Interfaces
{
    public interface ICourseSectionRepository : IGenericRepository<CourseSection>
    {
        Task<CourseSection?> GetByCodeAsync(string sectionCode);
        Task<IEnumerable<CourseSection>> GetSectionsByLecturerAsync(int lecturerID, int semesterID);
        Task<IEnumerable<CourseSection>> GetSectionsBySemesterAsync(int semesterID);
        Task<CourseSection?> GetSectionWithDetailsAsync(int sectionId);
    }
}
