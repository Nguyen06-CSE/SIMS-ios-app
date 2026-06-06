using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseResponse>> GetAllCoursesAsync();
        Task<IEnumerable<SectionResponse>> GetSectionsBySemesterAsync(int semesterId);
        Task<IEnumerable<SectionResponse>> GetSectionsByLecturerAsync(int lecturerId, int semesterId);
    }
}
