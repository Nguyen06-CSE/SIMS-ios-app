# SYSTEM ARCHITECTURE DESIGN DOCUMENT (SADD)
## Tài Liệu Thiết Kế Kiến Trúc Hệ Thống - SIMS Project

---

## 1. System Architecture (Kiến trúc Hệ thống)
Hệ thống SIMS áp dụng kiến trúc **Client-Server** kết hợp **Monorepo** quản lý mã nguồn. Phía Client là ứng dụng di động iOS native (SwiftUI) tương tác trực tiếp với API Server (ASP.NET Core Web API 8.0) thông qua HTTPS. Database Server sử dụng Microsoft SQL Server làm nơi lưu trữ dữ liệu tập trung.

```mermaid
graph TD
    subgraph Client_Layer ["Client Layer (iOS Native)"]
        iOS[SwiftUI App]
    end

    subgraph API_Gateway ["Security & Routing"]
        Proxy[Nginx / Reverse Proxy]
    end

    subgraph Server_Layer ["Application Server Layer"]
        API[ASP.NET Core Web API]
    end

    subgraph Database_Layer ["Database Layer"]
        DB[(SQL Server Database)]
    end

    iOS -- HTTPS / RESTful API --> Proxy
    Proxy -- Forward Request --> API
    API -- Entity Framework Core --> DB
```

---

## 2. Layer Architecture (Kiến trúc Phân lớp)

### A. Backend - Clean Architecture
Mã nguồn Backend được chia làm 4 dự án (Projects) riêng biệt trong một Solution để tuân thủ nguyên lý đảo ngược phụ thuộc (Dependency Inversion):

1. **Domain (Core):** Lớp trung tâm, chứa các Business Entities, Value Objects, Domain Exceptions và Interfaces cho Repositories. Hoàn toàn độc lập, không phụ thuộc vào bất kỳ thư viện ngoài nào (kể cả EF Core).
2. **Application:** Chứa logic nghiệp vụ ứng dụng (Use Cases). Triển khai DTOs, Validators (FluentValidation), Services, Mappers (AutoMapper) và CQRS Handlers.
3. **Infrastructure:** Triển khai các tác vụ giao tiếp phần cứng, bên ngoài. Bao gồm: EF Core DbContext, triển khai Repositories, Unit of Work, tích hợp bên thứ ba (JWT Token Generator, Local Storage, Email Service).
4. **Presentation (Web API):** Điểm tiếp nhận request từ Client. Chứa Controllers, Middlewares xử lý Exception, Logging, Cors và Dependency Injection Configurations.

```mermaid
graph TD
    Presentation[Presentation / API] --> Application[Application Layer]
    Infrastructure[Infrastructure] --> Application
    Infrastructure --> Domain[Domain Layer]
    Application --> Domain
```

### B. Frontend iOS - MVVM & Service Pattern
Ứng dụng SwiftUI được tổ chức theo mô hình **MVVM** tách biệt hoàn toàn Logic và Giao diện:
* **View:** Sử dụng SwiftUI khai báo giao diện. Lắng nghe các thay đổi trạng thái từ ViewModel để tự động render lại UI.
* **ViewModel:** Kế thừa `ObservableObject` hoặc sử dụng `@Observable` macro. Chịu trách nhiệm quản lý state, gọi Service để tương tác API và định dạng dữ liệu cho View hiển thị.
* **Service:** Chịu trách nhiệm gọi API qua mạng (HTTP Requests) và chuyển đổi JSON thành các Swift Models (Codable).
* **Model:** Các struct định nghĩa dữ liệu (Codable, Hashable, Identifiable).

---

## 3. Folder Structure (Cấu trúc Thư mục)

Kiến trúc thư mục chi tiết của dự án monorepo được tổ chức như sau:

```
/sims-project
├── /docs                            # Tài liệu dự án (SRS, Architecture)
├── /src
│   ├── /database
│   │   ├── /scripts                 # SQL DDL & Seed scripts
│   │   └── README.md
│   │
│   ├── /backend                     # ASP.NET Core Solution
│   │   ├── SIMS.Solution.sln
│   │   ├── /SIMS.Domain             # Domain Project
│   │   │   ├── /Entities            # Student, Course, Lecturer...
│   │   │   ├── /Common              # Base Entity, Value Object
│   │   │   └── /Interfaces          # IStudentRepository, IUnitOfWork
│   │   │
│   │   ├── /SIMS.Application        # Application Project
│   │   │   ├── /DTOs                # Data Transfer Objects
│   │   │   ├── /Services            # Business Service implementations
│   │   │   ├── /Validators          # FluentValidation Rules
│   │   │   └── /Mappings            # AutoMapper Profiles
│   │   │
│   │   ├── /SIMS.Infrastructure     # Infrastructure Project
│   │   │   ├── /Persistence         # ApplicationDbContext, Migrations
│   │   │   ├── /Repositories        # StudentRepository, GenericRepository
│   │   │   └── /Services            # JwtProvider, FileStorageService
│   │   │
│   │   └── /SIMS.API                # Presentation Project
│   │       ├── /Controllers         # API Endpoints
│   │       ├── /Middlewares         # ExceptionMiddleware, AuthMiddleware
│   │       ├── appsettings.json
│   │       └── Program.cs
│   │
│   └── /frontend                    # iOS SwiftUI App Project
│       ├── SIMSApp.xcodeproj
│       ├── /SIMSApp
│       │   ├── /App                 # Entry point (SIMSApp.swift)
│       │   ├── /Views               # SwiftUI View files
│       │   ├── /ViewModels          # Observable viewmodels
│       │   ├── /Models              # Data Structs (Codable)
│       │   ├── /Services            # NetworkService, KeychainHelper
│       │   ├── /Components          # Reusable Views (Cards, Inputs)
│       │   ├── /Resources           # Colors, Assets.xcassets
│       │   └── Info.plist
```

---

## 4. Database Architecture (Kiến trúc Cơ sở Dữ liệu)
* **Quy chuẩn 3NF:** Phân rã dữ liệu tối đa để tránh trùng lặp thông tin (ví dụ: Tách bảng `Departments` và `Lecturers` khỏi lớp học phần).
* **Audit Fields:** Mọi bảng dữ liệu chính đều kế thừa lớp base chứa các trường kiểm vết lịch sử:
  * `CreatedBy` (VARCHAR)
  * `CreatedAt` (DATETIME)
  * `LastModifiedBy` (VARCHAR)
  * `LastModifiedAt` (DATETIME)
* **Soft Delete:** Thay vì thực sự xóa dữ liệu (gây mất toàn vẹn dữ liệu điểm thi), hệ thống sử dụng cờ `IsDeleted` (BIT). Phía EF Core cấu hình Global Query Filter để tự động lọc bỏ các thực thể có `IsDeleted = 1`.
* **Database Indexes:**
  * Khóa chính (`PRIMARY KEY`) mặc định là Clustered Index.
  * Đánh chỉ mục phi cụm (Non-Clustered Index) cho các cột dùng để tìm kiếm và Join: `Students(StudentCode)`, `Courses(CourseCode)`, `Enrollments(StudentID, SectionID)`.

---

## 5. API Architecture (Kiến trúc API)
* **RESTful Standards:** API sử dụng các phương thức HTTP thích hợp:
  * `GET`: Truy vấn thông tin.
  * `POST`: Tạo mới thực thể.
  * `PUT`: Cập nhật toàn bộ thực thể.
  * `PATCH`: Cập nhật một phần thực thể (ví dụ: chỉ cập nhật ảnh đại diện).
  * `DELETE`: Xóa thực thể (Soft delete).
* **API Versioning:** Sử dụng URI versioning để dễ nâng cấp mà không ảnh hưởng client cũ: `/api/v1/students/...`
* **Response Envelope:** Mọi API phản hồi đều bọc chung một cấu trúc chuẩn doanh nghiệp:
  ```json
  {
    "success": true,
    "data": { ... },
    "errors": null,
    "message": "Yêu cầu xử lý thành công."
  }
  ```

---

## 6. Authentication Flow (Luồng Xác thực JWT)
Hệ thống sử dụng cơ chế xác thực không lưu trạng thái (Stateless) bằng **JWT (JSON Web Token)** kết hợp với cơ chế tự động xoay vòng Token (**Refresh Token Pattern**) để tăng tính bảo mật:

```mermaid
sequenceDiagram
    autonumber
    actor User as Client App (SwiftUI)
    participant Server as ASP.NET Core API
    participant DB as SQL Server

    User->>Server: 1. Gửi Username & Password (POST /api/auth/login)
    Server->>DB: 2. Kiểm tra tài khoản & so khớp PasswordHash
    DB-->>Server: 3. Trả về thông tin User hợp lệ
    Server->>Server: 4. Tạo AccessToken (Hạn 15 phút) & RefreshToken (Hạn 30 ngày)
    Server->>DB: 5. Lưu RefreshToken vào bảng Users (hoặc UserTokens)
    Server-->>User: 6. Trả về JSON (AccessToken, RefreshToken, Role)
    Note over User: Client lưu AccessToken vào bộ nhớ RAM<br/>và RefreshToken vào iOS Secure Keychain

    User->>Server: 7. Gọi API bảo mật kèm Header: Authorization Bearer <AccessToken>
    Server-->>User: 8. Trả về dữ liệu (200 OK)
```

### Xử lý khi AccessToken Hết hạn (Token Rotation):
Khi API trả về lỗi `401 Unauthorized` do AccessToken hết hạn:
1. Client App tự động gửi request `POST /api/auth/refresh` chứa `RefreshToken` cũ trong Keychain.
2. Server API xác thực `RefreshToken` đối chiếu với database, nếu hợp lệ:
   * Tạo một cặp `AccessToken` và `RefreshToken` mới.
   * Cập nhật `RefreshToken` mới vào DB (xóa token cũ để tránh Replay Attack).
   * Trả về cặp token mới cho Client.

---

## 7. Authorization Flow (Luồng Phân quyền)
Áp dụng cơ chế phân quyền dựa trên vai trò (**Role-Based Access Control - RBAC**) tích hợp với **Policy-Based Authorization** của .NET:
* Các vai trò chính: `Admin`, `Lecturer`, `Student`.
* Phía Controller khai báo các Attribute cụ thể để phân quyền:
  * `[Authorize(Roles = "Admin")]` -> Chỉ quản trị viên mới truy cập được.
  * `[Authorize(Roles = "Lecturer,Admin")]` -> Giảng viên và Admin được phép truy cập.
* Khi Client gửi request, Middleware Auth sẽ phân tách Claims từ JWT Token và xác thực xem Role Claim của User có quyền truy cập Endpoint tương ứng hay không. Nếu không, trả về `403 Forbidden`.

---

## 8. Entity Relationship Diagram (ERD - Sơ đồ Quan hệ Thực thể)

Dưới đây là sơ đồ chi tiết các bảng cơ sở dữ liệu quan hệ đạt chuẩn 3NF:

```mermaid
erDiagram
    Departments ||--o{ Lecturers : "has"
    Departments ||--o{ AcademicClasses : "has"
    Departments ||--o{ Courses : "has"
    AcademicClasses ||--o{ Students : "belongs_to"
    Lecturers ||--o{ CourseSections : "teaches"
    Semesters ||--o{ CourseSections : "opened_in"
    Courses ||--o{ CourseSections : "instantiated_as"
    Students ||--o{ Enrollments : "registers"
    CourseSections ||--o{ Enrollments : "has_students"
    Students ||--o| Users : "linked_to"
    Lecturers ||--o| Users : "linked_to"

    Departments {
        int DepartmentID PK
        string DepartmentCode UK
        string DepartmentName
        datetime CreatedAt
    }

    Lecturers {
        int LecturerID PK
        string LecturerCode UK
        string FirstName
        string LastName
        string Email UK
        string Phone
        int DepartmentID FK
    }

    AcademicClasses {
        int ClassID PK
        string ClassCode UK
        string ClassName
        int DepartmentID FK
        string AcademicYear
    }

    Students {
        int StudentID PK
        string StudentCode UK
        string FirstName
        string LastName
        date DateOfBirth
        string Gender
        string Email UK
        string Phone
        string Address
        date EnrollmentDate
        string Status
        int ClassID FK
    }

    Courses {
        int CourseID PK
        string CourseCode UK
        string CourseName
        int Credits
        int DepartmentID FK
    }

    Semesters {
        int SemesterID PK
        string SemesterCode UK
        string SemesterName
        date StartDate
        date EndDate
    }

    CourseSections {
        int SectionID PK
        string SectionCode UK
        int CourseID FK
        int SemesterID FK
        int LecturerID FK
        string Room
        int MaxStudents
    }

    Enrollments {
        int EnrollmentID PK
        int StudentID FK
        int SectionID FK
        decimal MidtermGrade
        decimal FinalGrade
        decimal OverallGrade
        decimal GradePoint
        string LetterGrade
        string Status
        datetime EnrollmentDate
    }

    Users {
        int UserID PK
        string Username UK
        string PasswordHash
        string Role
        int StudentID FK "Nullable, Unique"
        int LecturerID FK "Nullable, Unique"
        datetime CreatedAt
    }
```

---

## 9. Repository Pattern & Unit of Work

Nhằm cô lập lớp nghiệp vụ (Application Layer) khỏi chi tiết triển khai truy cập cơ sở dữ liệu (EF Core), hệ thống áp dụng bộ đôi thiết kế **Repository & Unit of Work**:

### Interface mẫu (Domain Layer):
```csharp
public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetByCodeAsync(string studentCode);
    Task<IEnumerable<Student>> GetStudentsWithDetailsAsync();
}

public interface IUnitOfWork : IDisposable
{
    IStudentRepository Students { get; }
    Task<int> CompleteAsync(); // Thực thi Transaction SaveChangesAsync()
}
```

---

## 10. Dependency Injection (DI)

ASP.NET Core hỗ trợ sẵn IoC Container. Hệ thống đăng ký thời gian sống (Lifetime) của dịch vụ theo các mức thích hợp:
* **Transient (`AddTransient`):** Thích hợp cho các dịch vụ nhẹ, không giữ trạng thái (ví dụ: trình tạo Token, trình mã hóa mật khẩu).
* **Scoped (`AddScoped`):** Đăng ký cho các dịch vụ nghiệp vụ (Services) và Repositories. Một đối tượng mới được tạo ra cho mỗi HTTP Request và giải phóng khi kết thúc request. Đảm bảo DbContext hoạt động an toàn.
* **Singleton (`AddSingleton`):** Dành cho các dịch vụ chia sẻ dữ liệu toàn cục (như Caching service, Configuration Service).

### Cấu hình mẫu trong `Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories & Unit of Work (Scoped)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Services (Scoped)
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ITokenService, TokenService>();
```

---

## 11. Logging (Ghi vết Hệ thống)
Hệ thống sử dụng thư viện **Serilog** thay cho Logger mặc định để hỗ trợ **Structured Logging** (Ghi log có cấu trúc dưới định dạng JSON) giúp dễ dàng tích hợp với các hệ thống phân tích như Elasticsearch / Seq:

* **Sinks cấu hình:**
  * `Console Sink`: Xuất log trực quan ra Console môi trường Development.
  * `File Sink`: Ghi log ra các file cục bộ với cấu hình tự động phân chia (Rolling File) theo ngày và giới hạn dung lượng file tối đa 10MB để tránh tràn ổ cứng.
* **Log Level Rules:**
  * `Information`: Ghi lại các sự kiện nghiệp vụ quan trọng (User login thành công, Tính điểm GPA cho sinh viên).
  * `Warning`: Cảnh báo lỗi nhẹ, không ảnh hưởng vận hành (Token sắp hết hạn, Sai thông tin đăng nhập).
  * `Error`: Ghi lại toàn bộ Exceptions xảy ra trong hệ thống cùng StackTrace chi tiết.

---

## 12. Exception Handling (Xử lý Ngoại lệ Toàn cục)
Hệ thống không sử dụng các khối `try-catch` lặp đi lặp lại ở tầng Controller. Thay vào đó, một **Global Exception Handling Middleware** được đăng ký ở tầng API để bắt giữ mọi lỗi chưa được xử lý:

* **Hoạt động:** Khi xảy ra lỗi (ví dụ: `NullReferenceException` hoặc `EntityNotFoundException` tùy chỉnh):
  1. Middleware sẽ bắt lấy lỗi này.
  2. Ghi vết chi tiết vào Serilog (`Log.Error`).
  3. Bọc lỗi lại theo cấu trúc tiêu chuẩn chuẩn RFC 7807 (Problem Details).
  4. Trả về HTTP Status Code tương ứng (400 Bad Request, 404 Not Found, 500 Internal Server Error) kèm phản hồi JSON chuẩn đồng bộ với Client.

### Schema JSON lỗi gửi về Mobile Client:
```json
{
  "success": false,
  "data": null,
  "errors": {
    "Code": "INTERNAL_SERVER_ERROR",
    "Reason": "Đã xảy ra sự cố ngoài ý muốn trên máy chủ. Vui lòng liên hệ quản trị viên."
  },
  "message": "Lỗi xử lý yêu cầu."
}
```

---

## 13. Deployment Architecture (Kiến trúc Triển khai)
Hệ thống được đóng gói thành các **Docker Containers** để đảm bảo tính độc lập môi trường và dễ dàng scale:

* **Database (SQL Server):** Có thể chạy container độc lập hoặc dùng dịch vụ Cloud SQL (như Azure SQL Database) để đảm bảo tính an toàn dữ liệu và cơ chế tự động backup.
* **Backend Web API:** Được đóng gói qua Dockerfile (sử dụng multi-stage build để tối ưu dung lượng ảnh). Chạy trên nền tảng Docker Container, được đặt phía sau một Reverse Proxy (Nginx) hỗ trợ mã hóa SSL/HTTPS. Có thể deploy lên **Render** hoặc **Azure App Services**.

---

## 14. CI/CD Pipeline (Quy trình Tự động hóa)
Quy trình xây dựng, kiểm thử và deploy tự động được cấu hình bằng **GitHub Actions** thông qua tệp `.github/workflows/deploy.yml`:

```mermaid
graph LR
    Push[Code Push to Branch: main / develop] --> Checkout[Checkout Code]
    Checkout --> Build[Build App & Check Linter]
    Build --> Test[Run Unit Tests]
    Test --> DockerBuild[Build Docker Image]
    DockerBuild --> PushRegistry[Push Image to Registry / DockerHub]
    PushRegistry --> TriggerDeploy[Deploy to Render / Azure Web App]
```

### Các bước trong Pipeline:
1. **Continuous Integration (CI):**
   * Tự động chạy mỗi khi có Pull Request hoặc Push vào nhánh `develop`.
   * Cài đặt môi trường .NET Core SDK.
   * Chạy lệnh `dotnet restore` và `dotnet build`.
   * Chạy toàn bộ các bài kiểm thử tự động (`dotnet test`).
2. **Continuous Deployment (CD):**
   * Chỉ kích hoạt khi merge code thành công vào nhánh `main`.
   * Thực hiện build Docker Image.
   * Đẩy Image lên Registry an toàn (Docker Hub / Azure Container Registry).
   * Gửi tín hiệu Webhook để máy chủ đích (Render hoặc Azure App Services) tự động kéo Image mới nhất về và khởi chạy (Rolling update không gây gián đoạn dịch vụ).
