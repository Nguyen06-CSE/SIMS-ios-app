using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using SIMS.Application.Services;
using SIMS.Application.DTOs;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class GradesController : ControllerBase
    {
        private readonly IGradeService _gradeService;
        private readonly IDashboardService _dashboardService;

        public GradesController(IGradeService gradeService, IDashboardService dashboardService)
        {
            _gradeService = gradeService;
            _dashboardService = dashboardService;
        }

        [HttpGet("sections/{sectionId}/students")]
        [Authorize(Roles = "Lecturer,Admin")]
        public async Task<IActionResult> GetSectionGrades(int sectionId)
        {
            var grades = await _gradeService.GetGradesBySectionAsync(sectionId);
            return Ok(new
            {
                success = true,
                data = grades,
                errors = (object?)null,
                message = "Lấy bảng điểm lớp học phần thành công."
            });
        }

        [HttpPost("sections/{sectionId}/submit")]
        [Authorize(Roles = "Lecturer,Admin")]
        public async Task<IActionResult> SubmitGrades(int sectionId, [FromBody] List<InputGradeRequest> request)
        {
            if (request == null || !request.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "BAD_REQUEST", Reason = "Bảng điểm nhập vào trống." },
                    message = "Lỗi dữ liệu đầu vào."
                });
            }

            var success = await _gradeService.SubmitGradesAsync(sectionId, request);
            if (!success)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "NOT_FOUND", Reason = $"Không tìm thấy lớp học phần có ID = {sectionId}." },
                    message = "Nhập điểm thất bại."
                });
            }

            return Ok(new
            {
                success = true,
                data = true,
                errors = (object?)null,
                message = "Cập nhật điểm số thành công."
            });
        }

        [HttpGet("my-grades")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyGrades()
        {
            var studentIdClaim = User.FindFirst("StudentID");
            if (studentIdClaim == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "UNAUTHORIZED", Reason = "Tài khoản không được liên kết với hồ sơ sinh viên." },
                    message = "Lỗi xác thực."
                });
            }

            int studentId = int.Parse(studentIdClaim.Value);
            var grades = await _gradeService.GetStudentGradesAsync(studentId);
            
            return Ok(new
            {
                success = true,
                data = grades,
                errors = (object?)null,
                message = "Lấy bảng điểm cá nhân thành công."
            });
        }

        [HttpGet("my-dashboard")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyDashboard()
        {
            var studentIdClaim = User.FindFirst("StudentID");
            if (studentIdClaim == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "UNAUTHORIZED", Reason = "Tài khoản không được liên kết với hồ sơ sinh viên." },
                    message = "Lỗi xác thực."
                });
            }

            int studentId = int.Parse(studentIdClaim.Value);
            var dashboard = await _dashboardService.GetStudentDashboardAsync(studentId);
            
            return Ok(new
            {
                success = true,
                data = dashboard,
                errors = (object?)null,
                message = "Lấy thông tin tổng lực dashboard thành công."
            });
        }
    }
}
