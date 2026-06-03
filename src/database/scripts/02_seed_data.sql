-- ==========================================
-- DATABASE SEED DATA - FOR SIMS PROJECT
-- AUTHOR: Senior Architect / Database Engineer
-- ==========================================

-- Use database if needed (e.g. USE SIMSDb;)
-- Note: Run this script after 01_schema.sql has been executed.

-- 1. Seed Departments
INSERT INTO Departments (DepartmentCode, DepartmentName) VALUES
('CNTT', N'Khoa Công nghệ thông tin'),
('QTKD', N'Khoa Quản trị kinh doanh'),
('NNA', N'Khoa Ngôn ngữ Anh');

-- 2. Seed Lecturers
INSERT INTO Lecturers (LecturerCode, FirstName, LastName, Email, Phone, DepartmentID) VALUES
('GV001', N'Văn A', N'Nguyễn', 'nguyenvana@sims.edu.vn', '0912345678', 1), -- CNTT
('GV002', N'Thị B', N'Trần', 'tranthib@sims.edu.vn', '0912345679', 1),   -- CNTT
('GV003', N'Văn C', N'Phạm', 'phamvanc@sims.edu.vn', '0912345680', 2),   -- QTKD
('GV004', N'Thị D', N'Lê', 'lethid@sims.edu.vn', '0912345681', 3);      -- NNA

-- 3. Seed AcademicClasses (Lớp hành chính)
INSERT INTO AcademicClasses (ClassCode, ClassName, DepartmentID, AcademicYear) VALUES
('20CNTT1', N'Lớp Công nghệ thông tin 1 - K20', 1, '2020-2024'),
('21CNTT1', N'Lớp Công nghệ thông tin 1 - K21', 1, '2021-2025'),
('20QTKD1', N'Lớp Quản trị kinh doanh 1 - K20', 2, '2020-2024');

-- 4. Seed Students
INSERT INTO Students (StudentCode, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, EnrollmentDate, Status, ClassID, AvatarURL) VALUES
('SV001', N'Gia Bảo', N'Nguyễn', '2002-05-12', N'Nam', 'nguyengiabao@student.edu.vn', '0988888881', N'123 Đường Ba Đình, Hà Nội', '2020-09-05', 'Active', 1, NULL),
('SV002', N'Minh Thư', N'Trần', '2002-08-20', N'Nữ', 'tranminhthu@student.edu.vn', '0988888882', N'456 Đường Nguyễn Huệ, TP.HCM', '2020-09-05', 'Active', 1, NULL),
('SV003', N'Hoàng Long', N'Lê', '2002-11-02', N'Nam', 'lehoanglong@student.edu.vn', '0988888883', N'789 Đường Hùng Vương, Đà Nẵng', '2020-09-05', 'Active', 1, NULL),
('SV004', N'Thanh Hằng', N'Phạm', '2003-03-15', N'Nữ', 'phamthanhhang@student.edu.vn', '0988888884', N'12 Đường Lê Lợi, Cần Thơ', '2021-09-05', 'Active', 2, NULL),
('SV005', N'Tuấn Kiệt', N'Vũ', '2002-01-25', N'Nam', 'vutuankiet@student.edu.vn', '0988888885', N'34 Đường Trần Hưng Đạo, Hải Phòng', '2020-09-05', 'Active', 3, NULL);

-- 5. Seed Courses (Danh mục học phần)
INSERT INTO Courses (CourseCode, CourseName, Credits, DepartmentID) VALUES
('CSDL101', N'Cơ sở dữ liệu', 3, 1),
('LTHDT202', N'Lập trình hướng đối tượng', 4, 1),
('IOS301', N'Lập trình iOS với SwiftUI', 3, 1),
('MAR401', N'Nguyên lý tiếp thị', 3, 2),
('ENG101', N'Tiếng Anh cơ bản 1', 2, 3);

-- 6. Seed Semesters
INSERT INTO Semesters (SemesterCode, SemesterName, StartDate, EndDate) VALUES
('20241', N'Học kỳ I - Năm học 2024-2025', '2024-09-01', '2025-01-15'),
('20242', N'Học kỳ II - Năm học 2024-2025', '2025-02-10', '2025-06-30');

-- 7. Seed CourseSections (Lớp học phần)
INSERT INTO CourseSections (SectionCode, CourseID, SemesterID, LecturerID, Room, MaxStudents) VALUES
('CSDL101_SEC1_20241', 1, 1, 1, 'Room 302-A1', 40),  -- Môn CSDL, HK 1, GV Nguyễn Văn A
('LTHDT202_SEC1_20241', 2, 1, 2, 'Lab 105-B', 30),   -- Môn OOP, HK 1, GV Trần Thị B
('IOS301_SEC1_20242', 3, 2, 2, 'Lab 105-B', 30),     -- Môn iOS, HK 2, GV Trần Thị B
('MAR401_SEC1_20241', 4, 1, 3, 'Room 201-C2', 50);   -- Môn Marketing, HK 1, GV Phạm Văn C

-- 8. Seed Enrollments (Đăng ký môn học & Kết quả điểm số)
-- Quy ước tính điểm hệ 10: Overall = Midterm * 0.4 + Final * 0.6
-- Quy đổi: >=8.5 (A/4.0), 7.0-8.4 (B/3.0), 5.5-6.9 (C/2.0), 4.0-5.4 (D/1.0), <4.0 (F/0.0)

-- SV001 (Nguyễn Gia Bảo)
INSERT INTO Enrollments (StudentID, SectionID, MidtermGrade, FinalGrade, OverallGrade, GradePoint, LetterGrade, Status) VALUES
(1, 1, 8.5, 9.0, 8.80, 4.00, 'A', 'Completed'), -- CSDL: 8.80
(1, 2, 7.0, 8.0, 7.60, 3.00, 'B', 'Completed'), -- OOP: 7.60
(1, 3, 9.0, 9.5, 9.30, 4.00, 'A', 'Completed'); -- iOS: 9.30

-- SV002 (Trần Minh Thư)
INSERT INTO Enrollments (StudentID, SectionID, MidtermGrade, FinalGrade, OverallGrade, GradePoint, LetterGrade, Status) VALUES
(2, 1, 9.0, 8.0, 8.40, 3.00, 'B', 'Completed'), -- CSDL: 8.40
(2, 2, 6.0, 7.0, 6.60, 2.00, 'C', 'Completed'), -- OOP: 6.60
(2, 3, 8.0, 9.0, 8.60, 4.00, 'A', 'Completed'); -- iOS: 8.60

-- SV003 (Lê Hoàng Long)
INSERT INTO Enrollments (StudentID, SectionID, MidtermGrade, FinalGrade, OverallGrade, GradePoint, LetterGrade, Status) VALUES
(3, 1, 4.0, 5.0, 4.60, 1.00, 'D', 'Completed'), -- CSDL: 4.60
(3, 2, 3.0, 3.5, 3.30, 0.00, 'F', 'Failed');    -- OOP: 3.30 (Trượt môn)

-- SV004 (Phạm Thanh Hằng)
INSERT INTO Enrollments (StudentID, SectionID, MidtermGrade, FinalGrade, OverallGrade, GradePoint, LetterGrade, Status) VALUES
(4, 1, 7.5, 7.0, 7.20, 3.00, 'B', 'Completed'), -- CSDL: 7.20
(4, 2, 8.0, 8.5, 8.30, 3.00, 'B', 'Completed'); -- OOP: 8.30

-- SV005 (Vũ Tuấn Kiệt)
INSERT INTO Enrollments (StudentID, SectionID, MidtermGrade, FinalGrade, OverallGrade, GradePoint, LetterGrade, Status) VALUES
(5, 4, 8.0, 8.0, 8.00, 3.00, 'B', 'Completed'); -- QTKD học Marketing: 8.00

-- 9. Seed Users (Tài khoản thử nghiệm)
-- Password mặc định: "Password123" cho tất cả tài khoản
-- Hash dưới đây là mã hóa BCrypt tương ứng với "Password123" để dùng khi tích hợp ASP.NET Core Identity.
INSERT INTO Users (Username, PasswordHash, Role, StudentID, LecturerID) VALUES
('admin', '$2y$12$4YkM9z1H7sW7L.x89tq94u7oN67fKj.R8k61W2W9K4s5Vn7kE8l9a', 'Admin', NULL, NULL),
('gv_nguyenana', '$2y$12$4YkM9z1H7sW7L.x89tq94u7oN67fKj.R8k61W2W9K4s5Vn7kE8l9a', 'Lecturer', NULL, 1),
('gv_tranb', '$2y$12$4YkM9z1H7sW7L.x89tq94u7oN67fKj.R8k61W2W9K4s5Vn7kE8l9a', 'Lecturer', NULL, 2),
('sv_giabao', '$2y$12$4YkM9z1H7sW7L.x89tq94u7oN67fKj.R8k61W2W9K4s5Vn7kE8l9a', 'Student', 1, NULL),
('sv_minhthu', '$2y$12$4YkM9z1H7sW7L.x89tq94u7oN67fKj.R8k61W2W9K4s5Vn7kE8l9a', 'Student', 2, NULL);
