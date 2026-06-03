-- ==========================================
-- DATABASE SCHEMA DESIGN - FOR SIMS PROJECT
-- DESIGN: 3NF (Third Normal Form)
-- RDBMS: SQL Server
-- AUTHOR: Senior Architect / Database Engineer
-- ==========================================

-- 1. Create Departments Table
-- Tránh lưu tên Khoa trực tiếp trong Sinh viên/Giảng viên để chống dư thừa dữ liệu.
CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentCode VARCHAR(10) NOT NULL UNIQUE,
    DepartmentName NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- 2. Create Lecturers Table
-- Lưu trữ thông tin chi tiết giảng viên. Liên kết với Khoa.
CREATE TABLE Lecturers (
    LecturerID INT IDENTITY(1,1) PRIMARY KEY,
    LecturerCode VARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Phone VARCHAR(15) NULL,
    DepartmentID INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- 3. Create AcademicClasses Table
-- Lớp sinh hoạt (lớp hành chính của sinh viên khi nhập học).
CREATE TABLE AcademicClasses (
    ClassID INT IDENTITY(1,1) PRIMARY KEY,
    ClassCode VARCHAR(20) NOT NULL UNIQUE,
    ClassName NVARCHAR(100) NOT NULL,
    DepartmentID INT NOT NULL,
    AcademicYear VARCHAR(9) NOT NULL, -- e.g. 2022-2026
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- 4. Create Students Table
-- Thông tin cá nhân của sinh viên. Mỗi sinh viên bắt buộc thuộc về một lớp hành chính (AcademicClass).
CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentCode VARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender NVARCHAR(10) NOT NULL CHECK (Gender IN (N'Nam', N'Nữ', N'Khác')),
    Email VARCHAR(100) NOT NULL UNIQUE,
    Phone VARCHAR(15) NULL,
    Address NVARCHAR(200) NULL,
    EnrollmentDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Suspended', 'Graduated')),
    ClassID INT NOT NULL,
    AvatarURL VARCHAR(255) NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ClassID) REFERENCES AcademicClasses(ClassID)
);

-- 5. Create Courses Table
-- Danh mục môn học trong chương trình đào tạo.
CREATE TABLE Courses (
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode VARCHAR(10) NOT NULL UNIQUE,
    CourseName NVARCHAR(100) NOT NULL,
    Credits INT NOT NULL CHECK (Credits > 0),
    DepartmentID INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- 6. Create Semesters Table
-- Quản lý học kỳ học tập.
CREATE TABLE Semesters (
    SemesterID INT IDENTITY(1,1) PRIMARY KEY,
    SemesterCode VARCHAR(10) NOT NULL UNIQUE, -- e.g. 20251 (HK1 năm 2025)
    SemesterName NVARCHAR(50) NOT NULL,       -- e.g. Học kỳ 1 2025-2026
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    CONSTRAINT CK_SemesterDates CHECK (EndDate > StartDate)
);

-- 7. Create CourseSections Table (Lớp học phần)
-- Lớp môn học mở ra trong học kỳ cụ thể, phân công giảng viên dạy cụ thể.
CREATE TABLE CourseSections (
    SectionID INT IDENTITY(1,1) PRIMARY KEY,
    SectionCode VARCHAR(30) NOT NULL UNIQUE, -- e.g. COMP1411_SEC01_20251
    CourseID INT NOT NULL,
    SemesterID INT NOT NULL,
    LecturerID INT NOT NULL,
    Room VARCHAR(20) NULL,
    MaxStudents INT NOT NULL DEFAULT 40 CHECK (MaxStudents > 0),
    FOREIGN KEY (CourseID) REFERENCES Courses(CourseID),
    FOREIGN KEY (SemesterID) REFERENCES Semesters(SemesterID),
    FOREIGN KEY (LecturerID) REFERENCES Lecturers(LecturerID)
);

-- 8. Create Enrollments Table
-- Mối quan hệ Nhiều-Nhiều giữa Sinh viên và Lớp học phần, lưu trữ kết quả học tập.
CREATE TABLE Enrollments (
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    SectionID INT NOT NULL,
    MidtermGrade DECIMAL(4,2) NULL CHECK (MidtermGrade >= 0 AND MidtermGrade <= 10),
    FinalGrade DECIMAL(4,2) NULL CHECK (FinalGrade >= 0 AND FinalGrade <= 10),
    OverallGrade DECIMAL(4,2) NULL CHECK (OverallGrade >= 0 AND OverallGrade <= 10),
    GradePoint DECIMAL(3,2) NULL CHECK (GradePoint >= 0 AND GradePoint <= 4.0),
    LetterGrade VARCHAR(2) NULL CHECK (LetterGrade IN ('A', 'B', 'C', 'D', 'F')),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Enrolled' CHECK (Status IN ('Enrolled', 'Completed', 'Failed')),
    EnrollmentDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Student_Section UNIQUE (StudentID, SectionID),
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    FOREIGN KEY (SectionID) REFERENCES CourseSections(SectionID)
);

-- 9. Create Users Table (Authentication)
-- Đảm bảo phân quyền chính xác. Tài khoản liên kết 1-1 với Students hoặc Lecturers qua khóa ngoại Unique.
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Lecturer', 'Student')),
    StudentID INT NULL UNIQUE,
    LecturerID INT NULL UNIQUE,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID) ON DELETE SET NULL,
    FOREIGN KEY (LecturerID) REFERENCES Lecturers(LecturerID) ON DELETE SET NULL
);
