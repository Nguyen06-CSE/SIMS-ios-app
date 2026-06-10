using System.Threading.Tasks;
using SIMS.Domain.Interfaces;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;

namespace SIMS.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtProvider _jwtProvider;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtProvider jwtProvider)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username);
            if (user == null)
            {
                return null;
            }

            bool isValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
            if (!isValid)
            {
                return null;
            }

            var token = _jwtProvider.GenerateToken(user);

            return new LoginResponse
            {
                Token = token,
                Role = user.Role,
                StudentID = user.StudentID,
                LecturerID = user.LecturerID,
                Username = user.Username
            };
        }
    }
}
