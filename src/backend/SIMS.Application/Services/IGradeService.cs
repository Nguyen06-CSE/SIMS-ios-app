using System.Collections.Generic;
using System.Threading.Tasks;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public interface IGradeService
    {
        Task<IEnumerable<GradeResponse>> GetGradesBySectionAsync(int sectionId);
        Task<bool> SubmitGradesAsync(int sectionId, List<InputGradeRequest> gradesRequest);
        Task<IEnumerable<StudentGradeResponse>> GetStudentGradesAsync(int studentId);
    }
}
