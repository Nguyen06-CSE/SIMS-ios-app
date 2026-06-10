using System.Threading.Tasks;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public interface IDashboardService
    {
        Task<DashboardResponse> GetStudentDashboardAsync(int studentId);
    }
}
