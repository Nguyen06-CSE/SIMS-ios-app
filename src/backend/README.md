# SIMS Backend - ASP.NET Core 8 Web API

Thư mục này chứa mã nguồn Backend của hệ thống quản lý sinh viên (SIMS) được phát triển bằng **ASP.NET Core Web API** và **Entity Framework Core (SQL Server)**.

## Kiến Trúc Hệ Thống (Clean Architecture)
Dự án backend sẽ tuân thủ nghiêm ngặt **Clean Architecture** (hoặc Onion Architecture) với 4 phân lớp chính:

1. **Domain (Core Layer)**: 
   * Chứa các Entity lõi (Student, Course, Enrollment, v.v.), Value Objects, Exception đặc thù và định nghĩa Domain interfaces.
   * Không phụ thuộc vào bất kỳ thư viện hay framework bên ngoài nào.
2. **Application (Use Cases Layer)**:
   * Chứa logic nghiệp vụ ứng dụng (Services, CQRS Handlers - nếu dùng MediatR, DTOs, Mappers, Validators).
   * Định nghĩa các Interfaces cho hạ tầng (như `IUnitOfWork`, `IRepository`, `IEmailService`).
3. **Infrastructure (Data & External Services Layer)**:
   * Triển khai Entity Framework Core DbContext, Repositories, Migrations.
   * Triển khai các dịch vụ tích hợp bên ngoài (JWT Token Generator, Local storage, Mail sender).
4. **Presentation (API / Web Layer)**:
   * Chứa các Controllers định nghĩa RESTful endpoints.
   * Cấu hình Middleware (Error Handling, CORS, Logging, Auth).
   * Điểm khởi chạy ứng dụng (`Program.cs`, `appsettings.json`).

---

## Các Quy Chuẩn Code (Clean Code & SOLID)
* **Single Responsibility**: Mỗi Controller/Service/Repository chỉ xử lý một nhiệm vụ duy nhất.
* **Dependency Injection**: Luôn đăng ký và sử dụng service thông qua Interface và Constructor Injection.
* **RESTful API**: Endpoints đặt tên danh từ số nhiều (e.g. `GET /api/students`, `POST /api/students`, `DELETE /api/students/{id}`).
* **Data Validation**: Sử dụng `FluentValidation` hoặc Data Annotations để bắt lỗi dữ liệu đầu vào trước khi lưu vào DB.
