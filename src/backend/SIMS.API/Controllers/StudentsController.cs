using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SIMS.Application.Services;
using SIMS.Application.DTOs;

namespace SIMS.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize] // Require authorization by default
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "NOT_FOUND", Reason = $"Không tìm thấy sinh viên có ID = {id}." },
                    message = "Lỗi truy vấn."
                });
            }

            return Ok(new
            {
                success = true,
                data = student,
                errors = (object?)null,
                message = "Lấy dữ liệu sinh viên thành công."
            });
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var student = await _studentService.GetByCodeAsync(code);
            if (student == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "NOT_FOUND", Reason = $"Không tìm thấy sinh viên có mã = {code}." },
                    message = "Lỗi truy vấn."
                });
            }

            return Ok(new
            {
                success = true,
                data = student,
                errors = (object?)null,
                message = "Lấy dữ liệu sinh viên thành công."
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Search([FromQuery] string? searchTerm, [FromQuery] int? classId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var items = await _studentService.SearchStudentsAsync(searchTerm, classId, page, pageSize);
            var totalCount = await _studentService.GetSearchCountAsync(searchTerm, classId);
            var totalPages = (int)System.Math.Ceiling((double)totalCount / pageSize);

            return Ok(new
            {
                success = true,
                data = new
                {
                    items,
                    totalCount,
                    page,
                    pageSize,
                    totalPages
                },
                errors = (object?)null,
                message = "Lấy danh sách sinh viên thành công."
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] StudentCreateRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email) || request.ClassID <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "BAD_REQUEST", Reason = "Dữ liệu sinh viên không hợp lệ." },
                    message = "Lỗi dữ liệu đầu vào."
                });
            }

            var createdStudent = await _studentService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById), new { id = createdStudent.StudentID }, new
            {
                success = true,
                data = createdStudent,
                errors = (object?)null,
                message = "Thêm mới sinh viên thành công."
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "BAD_REQUEST", Reason = "Dữ liệu cập nhật không hợp lệ." },
                    message = "Lỗi dữ liệu đầu vào."
                });
            }

            var updatedStudent = await _studentService.UpdateAsync(id, request);
            if (updatedStudent == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "NOT_FOUND", Reason = $"Không tìm thấy sinh viên có ID = {id}." },
                    message = "Cập nhật thất bại."
                });
            }

            return Ok(new
            {
                success = true,
                data = updatedStudent,
                errors = (object?)null,
                message = "Cập nhật sinh viên thành công."
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _studentService.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    errors = new { Code = "NOT_FOUND", Reason = $"Không tìm thấy sinh viên có ID = {id}." },
                    message = "Xóa thất bại."
                });
            }

            return Ok(new
            {
                success = true,
                data = true,
                errors = (object?)null,
                message = "Xóa sinh viên thành công (Soft delete)."
            });
        }
    }
}
