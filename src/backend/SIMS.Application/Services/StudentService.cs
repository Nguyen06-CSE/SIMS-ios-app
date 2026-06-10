using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;

namespace SIMS.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public StudentService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<StudentResponse?> GetByIdAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return null;

            // Load class details
            var academicClass = await _unitOfWork.CourseSections.GetByIdAsync(student.ClassID); // Using unitOfWork

            return MapToResponse(student);
        }

        public async Task<StudentResponse?> GetByCodeAsync(string studentCode)
        {
            var student = await _unitOfWork.Students.GetByCodeAsync(studentCode);
            if (student == null) return null;

            return MapToResponse(student);
        }

        public async Task<IEnumerable<StudentResponse>> SearchStudentsAsync(string? searchTerm, int? classId, int page, int pageSize)
        {
            var students = await _unitOfWork.Students.SearchStudentsAsync(searchTerm, classId, page, pageSize);
            return students.Select(MapToResponse);
        }

        public async Task<int> GetSearchCountAsync(string? searchTerm, int? classId)
        {
            return await _unitOfWork.Students.GetSearchCountAsync(searchTerm, classId);
        }

        public async Task<StudentResponse> CreateAsync(StudentCreateRequest request)
        {
            // 1. Generate sequential student code
            var students = await _unitOfWork.Students.GetAllAsync();
            int nextNumber = students.Any() ? students.Max(s => s.StudentID) + 1 : 1;
            string studentCode = $"SV{nextNumber:D3}";

            // 2. Create student entity
            var student = new Student
            {
                StudentCode = studentCode,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address,
                EnrollmentDate = DateTime.UtcNow,
                Status = "Active",
                ClassID = request.ClassID
            };

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync(); // Save to get StudentID

            // 3. Create associated login account
            var user = new User
            {
                Username = $"sv_{studentCode.ToLower()}",
                PasswordHash = _passwordHasher.Hash(request.Password),
                Role = "Student",
                StudentID = student.StudentID
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            return MapToResponse(student);
        }

        public async Task<StudentResponse?> UpdateAsync(int id, StudentUpdateRequest request)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return null;

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.DateOfBirth = request.DateOfBirth;
            student.Gender = request.Gender;
            student.Email = request.Email;
            student.Phone = request.Phone;
            student.Address = request.Address;
            student.Status = request.Status;
            student.AvatarURL = request.AvatarURL;
            student.LastModifiedAt = DateTime.UtcNow;

            _unitOfWork.Students.Update(student);
            await _unitOfWork.CompleteAsync();

            return MapToResponse(student);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return false;

            _unitOfWork.Students.Delete(student); // Triggers soft delete in GenericRepository
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private StudentResponse MapToResponse(Student s)
        {
            return new StudentResponse
            {
                StudentID = s.StudentID,
                StudentCode = s.StudentCode,
                FirstName = s.FirstName,
                LastName = s.LastName,
                DateOfBirth = s.DateOfBirth,
                Gender = s.Gender,
                Email = s.Email,
                Phone = s.Phone,
                Address = s.Address,
                EnrollmentDate = s.EnrollmentDate,
                Status = s.Status,
                ClassID = s.ClassID,
                ClassCode = s.AcademicClass?.ClassCode ?? string.Empty,
                ClassName = s.AcademicClass?.ClassName ?? string.Empty,
                AvatarURL = s.AvatarURL
            };
        }
    }
}
