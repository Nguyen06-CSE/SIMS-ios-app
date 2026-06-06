using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SIMS.Application.Services;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(new
            {
                success = true,
                data = courses,
                errors = (object?)null,
                message = "Lấy danh mục môn học thành công."
            });
        }

        [HttpGet("sections")]
        public async Task<IActionResult> GetSections([FromQuery] int semesterId)
        {
            if (semesterId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "BAD_REQUEST", Reason = "SemesterID không hợp lệ." },
                    message = "Lỗi truy vấn."
                });
            }

            var sections = await _courseService.GetSectionsBySemesterAsync(semesterId);
            return Ok(new
            {
                success = true,
                data = sections,
                errors = (object?)null,
                message = "Lấy danh sách lớp học phần thành công."
            });
        }

        [HttpGet("sections/lecturer/{lecturerId}")]
        public async Task<IActionResult> GetSectionsByLecturer(int lecturerId, [FromQuery] int semesterId)
        {
            if (lecturerId <= 0 || semesterId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "BAD_REQUEST", Reason = "LecturerID hoặc SemesterID không hợp lệ." },
                    message = "Lỗi truy vấn."
                });
            }

            var sections = await _courseService.GetSectionsByLecturerAsync(lecturerId, semesterId);
            return Ok(new
            {
                success = true,
                data = sections,
                errors = (object?)null,
                message = "Lấy danh sách lớp giảng dạy thành công."
            });
        }
    }
}
