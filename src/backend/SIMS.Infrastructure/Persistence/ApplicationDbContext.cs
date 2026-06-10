using Microsoft.EntityFrameworkCore;
using System;
using SIMS.Domain.Entities;

namespace SIMS.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Lecturer> Lecturers { get; set; } = null!;
        public DbSet<AcademicClass> AcademicClasses { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Semester> Semesters { get; set; } = null!;
        public DbSet<CourseSection> CourseSections { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Global Query Filter for Soft Delete
            modelBuilder.Entity<Department>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Lecturer>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AcademicClass>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Student>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Course>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<CourseSection>().HasQueryFilter(e => !e.IsDeleted);

            // Department Configuration
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.DepartmentID);
                entity.HasIndex(d => d.DepartmentCode).IsUnique();
                entity.Property(d => d.DepartmentCode).HasMaxLength(10).IsRequired();
                entity.Property(d => d.DepartmentName).HasMaxLength(100).IsRequired();
            });

            // Lecturer Configuration
            modelBuilder.Entity<Lecturer>(entity =>
            {
                entity.HasKey(l => l.LecturerID);
                entity.HasIndex(l => l.LecturerCode).IsUnique();
                entity.HasIndex(l => l.Email).IsUnique();
                entity.Property(l => l.LecturerCode).HasMaxLength(20).IsRequired();
                entity.Property(l => l.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(l => l.LastName).HasMaxLength(50).IsRequired();
                entity.Property(l => l.Email).HasMaxLength(100).IsRequired();
                entity.Property(l => l.Phone).HasMaxLength(15);
                entity.HasOne(l => l.Department)
                      .WithMany(d => d.Lecturers)
                      .HasForeignKey(l => l.DepartmentID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // AcademicClass Configuration
            modelBuilder.Entity<AcademicClass>(entity =>
            {
                entity.HasKey(c => c.ClassID);
                entity.HasIndex(c => c.ClassCode).IsUnique();
                entity.Property(c => c.ClassCode).HasMaxLength(20).IsRequired();
                entity.Property(c => c.ClassName).HasMaxLength(100).IsRequired();
                entity.Property(c => c.AcademicYear).HasMaxLength(9).IsRequired();
                entity.HasOne(c => c.Department)
                      .WithMany(d => d.AcademicClasses)
                      .HasForeignKey(c => c.DepartmentID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Student Configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentID);
                entity.HasIndex(s => s.StudentCode).IsUnique();
                entity.HasIndex(s => s.Email).IsUnique();
                entity.Property(s => s.StudentCode).HasMaxLength(20).IsRequired();
                entity.Property(s => s.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(s => s.LastName).HasMaxLength(50).IsRequired();
                entity.Property(s => s.Email).HasMaxLength(100).IsRequired();
                entity.Property(s => s.Phone).HasMaxLength(15);
                entity.Property(s => s.Address).HasMaxLength(200);
                entity.Property(s => s.Status).HasMaxLength(20).HasDefaultValue("Active");
                entity.Property(s => s.AvatarURL).HasMaxLength(255);
                entity.HasOne(s => s.AcademicClass)
                      .WithMany(c => c.Students)
                      .HasForeignKey(s => s.ClassID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Course Configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseID);
                entity.HasIndex(c => c.CourseCode).IsUnique();
                entity.Property(c => c.CourseCode).HasMaxLength(10).IsRequired();
                entity.Property(c => c.CourseName).HasMaxLength(100).IsRequired();
                entity.HasOne(c => c.Department)
                      .WithMany(d => d.Courses)
                      .HasForeignKey(c => c.DepartmentID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Semester Configuration
            modelBuilder.Entity<Semester>(entity =>
            {
                entity.HasKey(s => s.SemesterID);
                entity.HasIndex(s => s.SemesterCode).IsUnique();
                entity.Property(s => s.SemesterCode).HasMaxLength(10).IsRequired();
                entity.Property(s => s.SemesterName).HasMaxLength(50).IsRequired();
            });

            // CourseSection Configuration
            modelBuilder.Entity<CourseSection>(entity =>
            {
                entity.HasKey(cs => cs.SectionID);
                entity.HasIndex(cs => cs.SectionCode).IsUnique();
                entity.Property(cs => cs.SectionCode).HasMaxLength(30).IsRequired();
                entity.Property(cs => cs.Room).HasMaxLength(20);
                entity.HasOne(cs => cs.Course)
                      .WithMany(c => c.CourseSections)
                      .HasForeignKey(cs => cs.CourseID)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(cs => cs.Semester)
                      .WithMany(s => s.CourseSections)
                      .HasForeignKey(cs => cs.SemesterID)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(cs => cs.Lecturer)
                      .WithMany(l => l.CourseSections)
                      .HasForeignKey(cs => cs.LecturerID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Enrollment Configuration
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentID);
                entity.HasIndex(e => new { e.StudentID, e.SectionID }).IsUnique();
                entity.Property(e => e.MidtermGrade).HasColumnType("decimal(4,2)");
                entity.Property(e => e.FinalGrade).HasColumnType("decimal(4,2)");
                entity.Property(e => e.OverallGrade).HasColumnType("decimal(4,2)");
                entity.Property(e => e.GradePoint).HasColumnType("decimal(3,2)");
                entity.Property(e => e.LetterGrade).HasMaxLength(2);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Enrolled");
                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Enrollments)
                      .HasForeignKey(e => e.StudentID)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.CourseSection)
                      .WithMany(cs => cs.Enrollments)
                      .HasForeignKey(e => e.SectionID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserID);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.StudentID).IsUnique();
                entity.HasIndex(u => u.LecturerID).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
                entity.Property(u => u.Role).HasMaxLength(20).IsRequired();
                entity.HasOne(u => u.Student)
                      .WithOne(s => s.User)
                      .HasForeignKey<User>(u => u.StudentID)
                      .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(u => u.Lecturer)
                      .WithOne(l => l.User)
                      .HasForeignKey<User>(u => u.LecturerID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed Data directly through EF Core Model Builder
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // 1. Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentID = 1, DepartmentCode = "CNTT", DepartmentName = "Khoa Công nghệ thông tin" },
                new Department { DepartmentID = 2, DepartmentCode = "QTKD", DepartmentName = "Khoa Quản trị kinh doanh" },
                new Department { DepartmentID = 3, DepartmentCode = "NNA", DepartmentName = "Khoa Ngôn ngữ Anh" }
            );

            // 2. Seed Lecturers
            modelBuilder.Entity<Lecturer>().HasData(
                new Lecturer { LecturerID = 1, LecturerCode = "GV001", FirstName = "Văn A", LastName = "Nguyễn", Email = "nguyenvana@sims.edu.vn", Phone = "0912345678", DepartmentID = 1 },
                new Lecturer { LecturerID = 2, LecturerCode = "GV002", FirstName = "Thị B", LastName = "Trần", Email = "tranthib@sims.edu.vn", Phone = "0912345679", DepartmentID = 1 },
                new Lecturer { LecturerID = 3, LecturerCode = "GV003", FirstName = "Văn C", LastName = "Phạm", Email = "phamvanc@sims.edu.vn", Phone = "0912345680", DepartmentID = 2 },
                new Lecturer { LecturerID = 4, LecturerCode = "GV004", FirstName = "Thị D", LastName = "Lê", Email = "lethid@sims.edu.vn", Phone = "0912345681", DepartmentID = 3 }
            );

            // 3. Seed AcademicClasses
            modelBuilder.Entity<AcademicClass>().HasData(
                new AcademicClass { ClassID = 1, ClassCode = "20CNTT1", ClassName = "Lớp Công nghệ thông tin 1 - K20", DepartmentID = 1, AcademicYear = "2020-2024" },
                new AcademicClass { ClassID = 2, ClassCode = "21CNTT1", ClassName = "Lớp Công nghệ thông tin 1 - K21", DepartmentID = 1, AcademicYear = "2021-2025" },
                new AcademicClass { ClassID = 3, ClassCode = "20QTKD1", ClassName = "Lớp Quản trị kinh doanh 1 - K20", DepartmentID = 2, AcademicYear = "2020-2024" }
            );

            // 4. Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentID = 1, StudentCode = "SV001", FirstName = "Gia Bảo", LastName = "Nguyễn", DateOfBirth = new DateTime(2002, 5, 12), Gender = "Nam", Email = "nguyengiabao@student.edu.vn", Phone = "0988888881", Address = "123 Đường Ba Đình, Hà Nội", EnrollmentDate = new DateTime(2020, 9, 5), Status = "Active", ClassID = 1 },
                new Student { StudentID = 2, StudentCode = "SV002", FirstName = "Minh Thư", LastName = "Trần", DateOfBirth = new DateTime(2002, 8, 20), Gender = "Nữ", Email = "tranminhthu@student.edu.vn", Phone = "0988888882", Address = "456 Đường Nguyễn Huệ, TP.HCM", EnrollmentDate = new DateTime(2020, 9, 5), Status = "Active", ClassID = 1 },
                new Student { StudentID = 3, StudentCode = "SV003", FirstName = "Hoàng Long", LastName = "Lê", DateOfBirth = new DateTime(2002, 11, 2), Gender = "Nam", Email = "lehoanglong@student.edu.vn", Phone = "0988888883", Address = "789 Đường Hùng Vương, Đà Nẵng", EnrollmentDate = new DateTime(2020, 9, 5), Status = "Active", ClassID = 1 },
                new Student { StudentID = 4, StudentCode = "SV004", FirstName = "Thanh Hằng", LastName = "Phạm", DateOfBirth = new DateTime(2003, 3, 15), Gender = "Nữ", Email = "phamthanhhang@student.edu.vn", Phone = "0988888884", Address = "12 Đường Lê Lợi, Cần Thơ", EnrollmentDate = new DateTime(2021, 9, 5), Status = "Active", ClassID = 2 },
                new Student { StudentID = 5, StudentCode = "SV005", FirstName = "Tuấn Kiệt", LastName = "Vũ", DateOfBirth = new DateTime(2002, 1, 25), Gender = "Nam", Email = "vutuankiet@student.edu.vn", Phone = "0988888885", Address = "34 Đường Trần Hưng Đạo, Hải Phòng", EnrollmentDate = new DateTime(2020, 9, 5), Status = "Active", ClassID = 3 }
            );

            // 5. Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseID = 1, CourseCode = "CSDL101", CourseName = "Cơ sở dữ liệu", Credits = 3, DepartmentID = 1 },
                new Course { CourseID = 2, CourseCode = "LTHDT202", CourseName = "Lập trình hướng đối tượng", Credits = 4, DepartmentID = 1 },
                new Course { CourseID = 3, CourseCode = "IOS301", CourseName = "Lập trình iOS với SwiftUI", Credits = 3, DepartmentID = 1 },
                new Course { CourseID = 4, CourseCode = "MAR401", CourseName = "Nguyên lý tiếp thị", Credits = 3, DepartmentID = 2 },
                new Course { CourseID = 5, CourseCode = "ENG101", CourseName = "Tiếng Anh cơ bản 1", Credits = 2, DepartmentID = 3 }
            );

            // 6. Seed Semesters
            modelBuilder.Entity<Semester>().HasData(
                new Semester { SemesterID = 1, SemesterCode = "20241", SemesterName = "Học kỳ I - Năm học 2024-2025", StartDate = new DateTime(2024, 9, 1), EndDate = new DateTime(2025, 1, 15) },
                new Semester { SemesterID = 2, SemesterCode = "20242", SemesterName = "Học kỳ II - Năm học 2024-2025", StartDate = new DateTime(2025, 2, 10), EndDate = new DateTime(2025, 6, 30) }
            );

            // 7. Seed CourseSections
            modelBuilder.Entity<CourseSection>().HasData(
                new CourseSection { SectionID = 1, SectionCode = "CSDL101_SEC1_20241", CourseID = 1, SemesterID = 1, LecturerID = 1, Room = "Room 302-A1", MaxStudents = 40 },
                new CourseSection { SectionID = 2, SectionCode = "LTHDT202_SEC1_20241", CourseID = 2, SemesterID = 1, LecturerID = 2, Room = "Lab 105-B", MaxStudents = 30 },
                new CourseSection { SectionID = 3, SectionCode = "IOS301_SEC1_20242", CourseID = 3, SemesterID = 2, LecturerID = 2, Room = "Lab 105-B", MaxStudents = 30 },
                new CourseSection { SectionID = 4, SectionCode = "MAR401_SEC1_20241", CourseID = 4, SemesterID = 1, LecturerID = 3, Room = "Room 201-C2", MaxStudents = 50 }
            );

            // 8. Seed Enrollments
            modelBuilder.Entity<Enrollment>().HasData(
                // Bảo (SV001)
                new Enrollment { EnrollmentID = 1, StudentID = 1, SectionID = 1, MidtermGrade = 8.5m, FinalGrade = 9.0m, OverallGrade = 8.80m, GradePoint = 4.00m, LetterGrade = "A", Status = "Completed" },
                new Enrollment { EnrollmentID = 2, StudentID = 1, SectionID = 2, MidtermGrade = 7.0m, FinalGrade = 8.0m, OverallGrade = 7.60m, GradePoint = 3.00m, LetterGrade = "B", Status = "Completed" },
                new Enrollment { EnrollmentID = 3, StudentID = 1, SectionID = 3, MidtermGrade = 9.0m, FinalGrade = 9.5m, OverallGrade = 9.30m, GradePoint = 4.00m, LetterGrade = "A", Status = "Completed" },
                // Thư (SV002)
                new Enrollment { EnrollmentID = 4, StudentID = 2, SectionID = 1, MidtermGrade = 9.0m, FinalGrade = 8.0m, OverallGrade = 8.40m, GradePoint = 3.00m, LetterGrade = "B", Status = "Completed" },
                new Enrollment { EnrollmentID = 5, StudentID = 2, SectionID = 2, MidtermGrade = 6.0m, FinalGrade = 7.0m, OverallGrade = 6.60m, GradePoint = 2.00m, LetterGrade = "C", Status = "Completed" },
                new Enrollment { EnrollmentID = 6, StudentID = 2, SectionID = 3, MidtermGrade = 8.0m, FinalGrade = 9.0m, OverallGrade = 8.60m, GradePoint = 4.00m, LetterGrade = "A", Status = "Completed" },
                // Long (SV003)
                new Enrollment { EnrollmentID = 7, StudentID = 3, SectionID = 1, MidtermGrade = 4.0m, FinalGrade = 5.0m, OverallGrade = 4.60m, GradePoint = 1.00m, LetterGrade = "D", Status = "Completed" },
                new Enrollment { EnrollmentID = 8, StudentID = 3, SectionID = 2, MidtermGrade = 3.0m, FinalGrade = 3.5m, OverallGrade = 3.30m, GradePoint = 0.00m, LetterGrade = "F", Status = "Failed" },
                // Hằng (SV004)
                new Enrollment { EnrollmentID = 9, StudentID = 4, SectionID = 1, MidtermGrade = 7.5m, FinalGrade = 7.0m, OverallGrade = 7.20m, GradePoint = 3.00m, LetterGrade = "B", Status = "Completed" },
                new Enrollment { EnrollmentID = 10, StudentID = 4, SectionID = 2, MidtermGrade = 8.0m, FinalGrade = 8.5m, OverallGrade = 8.30m, GradePoint = 3.00m, LetterGrade = "B", Status = "Completed" },
                // Kiệt (SV005)
                new Enrollment { EnrollmentID = 11, StudentID = 5, SectionID = 4, MidtermGrade = 8.0m, FinalGrade = 8.0m, OverallGrade = 8.00m, GradePoint = 3.00m, LetterGrade = "B", Status = "Completed" }
            );

            // 9. Seed Users
            // BCrypt Hashed representation of "Password123"
            string pHash = "$2a$12$Oyi/YfWxyIkaU2NJjoU1MeC8C759x7X5Ppp8kokn790w/.gncjm6m";
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, Username = "admin", PasswordHash = pHash, Role = "Admin" },
                new User { UserID = 2, Username = "gv_nguyenana", PasswordHash = pHash, Role = "Lecturer", LecturerID = 1 },
                new User { UserID = 3, Username = "gv_tranb", PasswordHash = pHash, Role = "Lecturer", LecturerID = 2 },
                new User { UserID = 4, Username = "sv_giabao", PasswordHash = pHash, Role = "Student", StudentID = 1 },
                new User { UserID = 5, Username = "sv_minhthu", PasswordHash = pHash, Role = "Student", StudentID = 2 }
            );
        }
    }
}
