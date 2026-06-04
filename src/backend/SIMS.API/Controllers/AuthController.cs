using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SIMS.API.Models;
using SIMS.Application.DTOs;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Services;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtProvider _jwtProvider;
        private readonly IConfiguration _configuration;

        public AuthController(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtProvider jwtProvider, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;
            _configuration = configuration;
        }

        [HttpPost("login")]
        [HttpPost("~/api/auth/login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest? request)
        {
            if (request == null)
            {
                return BadRequest(ApiResponse<LoginResponse>.Fail("Login request body is required."));
            }

            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(ApiResponse<LoginResponse>.Fail("Username and password are required."));
            }

            var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username);
            if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(ApiResponse<LoginResponse>.Fail("Invalid username or password."));
            }

            var response = new LoginResponse
            {
                Token = _jwtProvider.GenerateToken(user),
                ExpiresIn = GetExpiresInSeconds(),
                Role = user.Role,
                StudentID = user.StudentID,
                LecturerID = user.LecturerID,
                Username = user.Username
            };

            return Ok(ApiResponse<LoginResponse>.Ok(response, "Login successful."));
        }

        private int GetExpiresInSeconds()
        {
            var expireMinutes = int.TryParse(_configuration["JwtSettings:ExpireMinutes"], out var minutes)
                ? minutes
                : 1440;

            return expireMinutes * 60;
        }
    }
}
