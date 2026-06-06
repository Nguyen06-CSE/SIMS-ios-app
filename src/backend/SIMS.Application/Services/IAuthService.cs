using System.Threading.Tasks;
using SIMS.Application.DTOs;

namespace SIMS.Application.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
