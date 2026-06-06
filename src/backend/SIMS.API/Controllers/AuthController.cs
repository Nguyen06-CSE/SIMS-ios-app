using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SIMS.Application.Services;
using SIMS.Application.DTOs;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "INVALID_REQUEST", Reason = "Tên đăng nhập và mật khẩu không được để trống." },
                    message = "Lỗi dữ liệu đầu vào."
                });
            }

            var result = await _authService.LoginAsync(request);
            if (result == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "UNAUTHORIZED", Reason = "Tên đăng nhập hoặc mật khẩu không chính xác." },
                    message = "Xác thực thất bại."
                });
            }

            return Ok(new
            {
                success = true,
                data = result,
                errors = (object?)null,
                message = "Đăng nhập thành công."
            });
        }
    }
}
