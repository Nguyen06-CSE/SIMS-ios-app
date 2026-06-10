using SIMS.Domain.Entities;

namespace SIMS.Application.Interfaces
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }
}
