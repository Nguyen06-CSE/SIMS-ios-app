# Hướng Dẫn Thiết Lập Cơ Sở Dữ Liệu (SIMSDb)

Thư mục này chứa toàn bộ mã nguồn SQL DDL và dữ liệu mẫu (seed data) để tạo và cấu hình cơ sở dữ liệu quan hệ cho dự án **Student Information Management System (SIMS)** trên hệ quản trị cơ sở dữ liệu **SQL Server**.

## 1. Thành Phần File Script
* **[01_schema.sql](file:///Users/caotiendattx/Developer/SMIS%20project/src/database/scripts/01_schema.sql)**: Chứa mã nguồn SQL tạo cấu trúc bảng (Tables), định nghĩa các ràng buộc khóa chính (Primary Key), khóa ngoại (Foreign Key), ràng buộc dữ liệu (`CHECK`, `DEFAULT`), và tính toàn vẹn thực thể chuẩn hóa 3NF.
* **[02_seed_data.sql](file:///Users/caotiendattx/Developer/SMIS%20project/src/database/scripts/02_seed_data.sql)**: Chứa dữ liệu thử nghiệm chuẩn doanh nghiệp để phục vụ kiểm thử API và giao diện Mobile sau này.

---

## 2. Hướng Dẫn Cài Đặt & Chạy Script

### Cách A: Sử dụng SQL Server Management Studio (SSMS) hoặc Azure Data Studio
1. Mở SSMS và kết nối vào SQL Server Engine của bạn.
2. Tạo mới một cơ sở dữ liệu trống bằng câu lệnh:
   ```sql
   CREATE DATABASE SIMSDb;
   GO
   USE SIMSDb;
   GO
   ```
3. Mở tệp `01_schema.sql`, copy nội dung hoặc kéo thả vào SSMS, nhấn **Execute** (hoặc phím `F5`) để tạo các bảng.
4. Mở tệp `02_seed_data.sql`, nhấn **Execute** (hoặc phím `F5`) để đổ dữ liệu mẫu vào cơ sở dữ liệu.

### Cách B: Sử dụng Docker (Khuyên dùng nếu dùng macOS / Linux)
Nếu bạn sử dụng macOS hoặc muốn cô lập môi trường phát triển, hãy chạy SQL Server bằng Docker:
1. Chạy container SQL Server 2022:
   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Password123" \
      -p 1433:1433 --name sql_server_sims \
      -d mcr.microsoft.com/mssql/server:2022-latest
   ```
2. Kết nối client vào host `localhost,1433` với tài khoản `sa` và mật khẩu `YourStrong@Password123`.
3. Chạy lần lượt các script `01_schema.sql` và `02_seed_data.sql` bên trong database `SIMSDb` mới tạo.

---

## 3. Cách Kiểm Tra & Xác Minh (Verification)
Sau khi chạy xong hai script trên, bạn hãy chạy câu lệnh SQL này để xác minh dữ liệu đã được nạp chính xác hay chưa:

```sql
-- Kiểm tra số lượng bản ghi của từng bảng
SELECT 'Departments' AS TableName, COUNT(*) AS RowCount FROM Departments
UNION ALL
SELECT 'Lecturers', COUNT(*) FROM Lecturers
UNION ALL
SELECT 'AcademicClasses', COUNT(*) FROM AcademicClasses
UNION ALL
SELECT 'Students', COUNT(*) FROM Students
UNION ALL
SELECT 'Courses', COUNT(*) FROM Courses
UNION ALL
SELECT 'Semesters', COUNT(*) FROM Semesters
UNION ALL
SELECT 'CourseSections', COUNT(*) FROM CourseSections
UNION ALL
SELECT 'Enrollments', COUNT(*) FROM Enrollments
UNION ALL
SELECT 'Users', COUNT(*) FROM Users;
```

---

## 4. Truy Vấn Thực Tế: Cách Tính GPA Của Sinh Viên
Để phục vụ việc thiết lập API tính toán GPA tự động ở Phase sau, dưới đây là câu lệnh truy vấn mẫu tính điểm trung bình tích lũy (GPA) hệ 4 của từng sinh viên dựa trên tổng số tín chỉ của các môn học đã vượt qua (Status = 'Completed'):

```sql
SELECT 
    s.StudentCode,
    s.LastName + ' ' + s.FirstName AS StudentName,
    COUNT(e.EnrollmentID) AS TotalCoursesEnrolled,
    SUM(c.Credits) AS TotalCreditsRegistered,
    -- Tính GPA hệ 4: Tổng (Điểm Hệ 4 * Tín chỉ) / Tổng số tín chỉ
    CAST(SUM(e.GradePoint * c.Credits) / SUM(c.Credits) AS DECIMAL(3,2)) AS CumulativeGPA
FROM 
    Students s
INNER JOIN 
    Enrollments e ON s.StudentID = e.StudentID
INNER JOIN 
    CourseSections cs ON e.SectionID = cs.SectionID
INNER JOIN 
    Courses c ON cs.CourseID = c.CourseID
WHERE 
    e.Status = 'Completed' -- Chỉ tính các học phần đã hoàn thành
GROUP BY 
    s.StudentID, s.StudentCode, s.FirstName, s.LastName;
```
