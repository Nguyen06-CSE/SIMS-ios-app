# SOFTWARE REQUIREMENT SPECIFICATION (SRS)
## Tài Liệu Tả Đặc Tả Yêu Cầu Phần Mềm - SIMS Project

---

## 1. Mô tả bài toán (Problem Description)
Hiện nay, việc quản lý thông tin sinh viên, học phần, lớp học và kết quả học tập tại nhiều cơ sở đào tạo vẫn gặp nhiều khó khăn do dữ liệu phân tán hoặc quản lý thủ công bằng các công cụ bảng tính (Excel). Điều này dẫn đến các bất cập:
* **Tính toàn vẹn dữ liệu kém:** Dễ xảy ra sai sót khi cập nhật thông tin cá nhân hoặc điểm số theo cách thủ công.
* **Thời gian xử lý chậm:** Tính toán điểm tổng kết, điểm chữ và điểm trung bình tích lũy (GPA) bằng phương pháp thủ công mất nhiều thời gian, dễ gây tranh cãi và sai lệch.
* **Giao tiếp hạn chế:** Sinh viên khó theo dõi tiến độ học tập một cách trực quan, tức thời trên thiết bị di động, trong khi giảng viên gặp bất tiện khi nhập điểm ngoài giờ lên lớp.

Dự án **Student Information Management System (SIMS)** ra đời nhằm cung cấp giải pháp chuyển đổi số toàn diện, kết nối dữ liệu tập trung qua hệ thống Web API (.NET 8) và giao diện di động hiện đại (SwiftUI) giúp tối ưu hóa công tác quản lý của nhà trường và nâng cao trải nghiệm học tập của sinh viên.

---

## 2. Mục tiêu hệ thống (System Objectives)
* **Xây dựng cơ sở dữ liệu tập trung:** Đảm bảo dữ liệu sinh viên, giảng viên, điểm thi được lưu trữ an toàn, nhất quán theo chuẩn 3NF trên SQL Server.
* **Tự động hóa hoàn toàn nghiệp vụ tính toán:** Tự động tính điểm tổng kết hệ 10, quy đổi điểm chữ (A, B, C, D, F), quy đổi điểm hệ 4 và tính toán GPA học kỳ, GPA tích lũy.
* **Phát triển ứng dụng di động iOS tiện dụng:** Cho phép sinh viên tra cứu điểm, xem biểu đồ tiến độ học tập trực quan và giảng viên nhập điểm nhanh chóng mọi lúc mọi nơi.
* **Bảo mật và phân quyền:** Đảm bảo an toàn thông tin bằng cơ chế xác thực JWT (JSON Web Token), mã hóa mật khẩu và phân quyền người dùng chặt chẽ.

---

## 3. Đối tượng sử dụng (Users / Actors)
Hệ thống SIMS phân chia người dùng thành 3 nhóm đối tượng chính (Actors):
1. **Quản trị viên (Admin):** Cán bộ đào tạo phụ trách quản lý danh mục hệ thống (Khoa, Lớp sinh hoạt, Môn học, Lớp học phần, cấu hình Học kỳ và tài khoản người dùng).
2. **Giảng viên (Lecturer):** Người phụ trách giảng dạy. Có quyền quản lý danh sách lớp học phần được phân công và nhập/sửa điểm cho sinh viên thuộc lớp đó.
3. **Sinh viên (Student):** Người học. Có quyền xem thông tin cá nhân, kết quả học tập cá nhân, GPA học kỳ, GPA tích lũy và theo dõi biểu đồ tiến độ học tập.

---

## 4. Functional Requirements (Yêu cầu chức năng)

Các yêu cầu chức năng của hệ thống được chi tiết hóa trong bảng dưới đây:

| Mã yêu cầu | Nhóm chức năng | Mô tả chức năng | Đối tượng thực hiện |
| :--- | :--- | :--- | :--- |
| **FR-01** | Xác thực hệ thống | Đăng nhập bằng tài khoản được cấp, cấp JWT token bảo mật, đăng xuất và đổi mật khẩu. | Admin, Lecturer, Student |
| **FR-02** | Quản lý sinh viên | Xem danh sách, thêm, sửa, xóa, tìm kiếm thông tin cá nhân sinh viên và lớp sinh hoạt. | Admin |
| **FR-03** | Quản lý giảng viên | Xem danh sách, thêm, sửa, xóa thông tin cá nhân giảng viên và phân bổ khoa. | Admin |
| **FR-04** | Quản lý học phần | Quản lý danh mục môn học (số tín chỉ, khoa phụ trách) và mở lớp học phần theo học kỳ. | Admin |
| **FR-05** | Nhập điểm học phần | Nhập điểm quá trình (Midterm), điểm cuối kỳ (Final) cho sinh viên trong lớp học phần phụ trách. | Lecturer |
| **FR-06** | Tính điểm tự động | Tự động tính điểm tổng kết (Overall = Midterm*0.4 + Final*0.6), quy đổi điểm chữ, điểm hệ 4. | System |
| **FR-07** | Tra cứu điểm & GPA | Tra cứu kết quả học tập chi tiết của cá nhân theo từng học kỳ. | Student |
| **FR-08** | Dashboard thống kê | Hiển thị biểu đồ tiến độ GPA, tổng số tín chỉ tích lũy, cảnh báo học tập (nếu GPA < 2.0). | Student, Lecturer |

---

## 5. Non-Functional Requirements (Yêu cầu phi chức năng)
* **Hiệu năng (Performance):** 
  * API phản hồi trong thời gian < 300ms đối với các tác vụ tra cứu thông thường.
  * Hệ thống hỗ trợ tối thiểu 100 người dùng đồng thời không bị trễ/nghẽn mạng.
* **Tính sẵn sàng & Khả năng chịu tải (Availability & Scalability):**
  * Hệ thống hoạt động liên tục 24/7. Dữ liệu được sao lưu định kỳ.
* **Khả năng tương thích (Compatibility):**
  * Ứng dụng di động chạy mượt mà từ iOS 16.0 trở lên.
  * Backend API tương thích hoàn toàn với nền tảng Docker để dễ dàng deploy lên Azure/Render.
* **Tính dễ sử dụng (Usability):**
  * Giao diện SwiftUI hiện đại, hỗ trợ Dynamic Type (tự động co giãn chữ), hỗ trợ cả Light Mode và Dark Mode.
* **Khả năng bảo trì (Maintainability):**
  * Sử dụng Clean Architecture ở Backend và MVVM ở Mobile để tách biệt hoàn toàn mã nguồn giao diện, nghiệp vụ và truy cập dữ liệu.

---

## 6. Sơ đồ Use Case (Use Case Diagram)

Dưới đây là sơ đồ mô tả các tác nhân (Actors) và mối quan hệ với các chức năng chính của hệ thống SIMS:

```mermaid
graph LR
    subgraph Actors
        A[Admin - Quản trị viên]
        L[Lecturer - Giảng viên]
        S[Student - Sinh viên]
    end

    subgraph SIMS ["Hệ Thống Quản Lý Sinh Viên (SIMS)"]
        UC1((Đăng nhập & Xác thực))
        UC2((Quản lý Sinh viên / Giảng viên))
        UC3((Quản lý Học phần / Lớp học phần))
        UC4((Phân công Giảng dạy))
        UC5((Nhập / Sửa điểm học tập))
        UC6((Xem điểm & Tính GPA tự động))
        UC7((Xem Dashboard & Biểu đồ học lực))
    end

    A --> UC1
    A --> UC2
    A --> UC3
    A --> UC4

    L --> UC1
    L --> UC5
    L --> UC7

    S --> UC1
    S --> UC6
    S --> UC7
```

---

## 7. Đặc tả Use Case chi tiết (Use Case Description)

### UC-01: Nhập điểm học phần (Lecturer)
* **Tác nhân chính:** Giảng viên (Lecturer).
* **Mô tả:** Giảng viên truy cập vào lớp học phần được phân công giảng dạy để nhập điểm quá trình và điểm cuối kỳ cho sinh viên.
* **Điều kiện tiên quyết:** Giảng viên đã đăng nhập thành công vào hệ thống và được phân công phụ trách lớp học phần đó.
* **Luồng sự kiện chính (Basic Flow):**
  1. Giảng viên chọn chức năng "Lớp học phần phụ trách" trên ứng dụng di động.
  2. Hệ thống hiển thị danh sách các lớp học phần được phân công trong học kỳ hiện tại.
  3. Giảng viên chọn lớp học phần cụ thể.
  4. Hệ thống tải và hiển thị danh sách sinh viên kèm theo các cột điểm: Điểm quá trình, Điểm cuối kỳ.
  5. Giảng viên nhập điểm hoặc cập nhật điểm cho một hoặc nhiều sinh viên.
  6. Giảng viên nhấn nút "Lưu bảng điểm".
  7. Hệ thống kiểm tra tính hợp lệ của dữ liệu (điểm từ 0 đến 10).
  8. Hệ thống tính toán điểm tổng kết, điểm chữ, điểm hệ 4 cho từng sinh viên và lưu vào database.
  9. Hệ thống gửi thông báo cập nhật thành công.
* **Luồng rẽ nhánh / Ngoại lệ (Exception Flow):**
  * *Bước 7 - Dữ liệu điểm không hợp lệ:* Nếu điểm nhập vào nhỏ hơn 0 hoặc lớn hơn 10, hệ thống hiển thị thông báo lỗi "Điểm số không hợp lệ (phải từ 0.00 đến 10.00)" và không lưu dữ liệu.

### UC-02: Xem GPA và tiến độ học tập (Student)
* **Tác nhân chính:** Sinh viên (Student).
* **Mô tả:** Sinh viên xem thông tin tóm tắt kết quả học tập, điểm trung bình tích lũy (GPA) hệ 4 cùng biểu đồ đường thể hiện tiến độ học lực qua từng học kỳ.
* **Điều kiện tiên quyết:** Sinh viên đã đăng nhập thành công.
* **Luồng sự kiện chính (Basic Flow):**
  1. Sinh viên mở ứng dụng di động và truy cập vào màn hình "Dashboard".
  2. Màn hình tự động gửi request kèm JWT token đến API yêu cầu thông tin học tập cá nhân.
  3. API xác thực token, truy vấn dữ liệu điểm từ bảng `Enrollments` của sinh viên này.
  4. Hệ thống tính toán điểm trung bình học kỳ, GPA tích lũy tổng thể và số tín chỉ đã đạt.
  5. Hệ thống trả về dữ liệu định dạng JSON.
  6. Ứng dụng SwiftUI nhận dữ liệu và hiển thị:
     * Tổng số tín chỉ tích lũy.
     * Điểm GPA tích lũy hiện tại (ví dụ: 3.45/4.0).
     * Biểu đồ đường (Line Chart) mô tả xu hướng GPA qua các học kỳ.
* **Luồng rẽ nhánh / Ngoại lệ (Exception Flow):**
  * *Bước 3 - Sinh viên chưa có điểm:* Nếu sinh viên mới nhập học chưa có điểm số nào, màn hình Dashboard hiển thị trạng thái mặc định: GPA = 0.00, Tín chỉ = 0, kèm thông báo "Chưa có dữ liệu học lực học kỳ".

---

## 8. Sơ đồ Hoạt động (Activity Diagram)
Sơ đồ hoạt động mô tả tiến trình **Nhập điểm và Tính toán GPA tự động** từ phía Giảng viên và Hệ thống:

```mermaid
graph TD
    Start([Bắt đầu]) --> Login[Giảng viên đăng nhập thành công]
    Login --> SelectSection[Chọn Lớp Học Phần Phụ Trách]
    SelectSection --> InputForm[Mở Form Nhập Điểm]
    InputForm --> EnterGrades[Nhập điểm Midterm & Final]
    EnterGrades --> ClickSave[Nhấn Lưu Bảng Điểm]
    ClickSave --> Validate{Điểm hợp lệ? <br> 0 <= Điểm <= 10}
    
    Validate -- Không --> ShowError[Hiển thị thông báo lỗi điểm nhập sai]
    ShowError --> InputForm

    Validate -- Có --> DB_Update[Lưu điểm vào cơ sở dữ liệu]
    DB_Update --> CalcFormula[Hệ thống tự động tính toán:<br>1. Overall = Midterm*0.4 + Final*0.6<br>2. Quy đổi sang Điểm chữ & Điểm hệ 4]
    CalcFormula --> RefreshGPA[Tự động cập nhật GPA học kỳ & GPA tích lũy của Sinh viên]
    RefreshGPA --> NotifySuccess[Hiển thị thông báo lưu thành công]
    NotifySuccess --> End([Kết thúc])
```

---

## 9. Sơ đồ Tuần tự (Sequence Diagram)
Sơ đồ tuần tự thể hiện sự tương tác giữa các lớp kiến trúc khi **Sinh viên yêu cầu xem thông tin GPA tại màn hình Dashboard**:

```mermaid
sequenceDiagram
    autonumber
    actor SinhVien as Sinh viên (Student)
    participant UI as Mobile UI (SwiftUI View)
    participant VM as DashboardViewModel
    participant API as ASP.NET Core Web API
    participant DB as SQL Server Database

    SinhVien->>UI: Truy cập màn hình Dashboard
    UI->>VM: Gọi hàm loadDashboardData()
    VM->>API: HTTP GET /api/students/me/dashboard (Gửi kèm JWT Token)
    
    activate API
    API->>API: Xác thực Token & lấy StudentID từ Claims
    API->>DB: SELECT * FROM Enrollments WHERE StudentID = X
    activate DB
    DB-->>API: Trả về danh sách điểm thi & khóa ngoại học phần
    deactivate DB
    
    API->>API: 1. Join với bảng Courses lấy số tín chỉ<br>2. Tính GPA học kỳ & GPA tích lũy (hệ 4.0)
    API-->>VM: Trả về JSON (gồm GPA, số tín chỉ, danh sách môn)
    deactivate API
    
    VM->>VM: Cập nhật @Published properties (gpa, credits, chartData)
    VM-->>UI: SwiftUI tự động Re-render giao diện hiển thị
    UI-->>SinhVien: Hiển thị GPA, tiến độ tín chỉ và Biểu đồ đường
```

---

## 10. Yêu cầu Cơ sở dữ liệu (Database Requirement)
Cơ sở dữ liệu phải đáp ứng các tiêu chuẩn khắt khe để đảm bảo hiệu năng và tính toàn vẹn dữ liệu:
* **Tính toàn vẹn thực thể (Referential Integrity):** Khai báo đầy đủ các ràng buộc khóa ngoại `FOREIGN KEY` kèm điều kiện `ON DELETE SET NULL` hoặc cấm xóa (Restrict) để tránh mất mát thông tin lịch sử điểm số.
* **Ràng buộc kiểm tra (Check Constraints):**
  * Điểm số (`MidtermGrade`, `FinalGrade`, `OverallGrade`): $0 \le Điểm \le 10$.
  * Điểm tích lũy (`GradePoint`): $0 \le GradePoint \le 4.0$.
  * Điểm chữ (`LetterGrade`): Phải nằm trong tập giá trị `{'A', 'B', 'C', 'D', 'F'}`.
  * Sĩ số lớp (`MaxStudents`): $> 0$.
* **Đánh chỉ mục (Database Indexing):** Đánh chỉ mục phi cụm (Non-Clustered Indexes) trên các trường truy vấn tần suất cao:
  * `Students(StudentCode)`
  * `Courses(CourseCode)`
  * `CourseSections(SectionCode)`
  * `Users(Username)`
  * `Enrollments(StudentID, SectionID)` để tăng tốc độ kết hợp bảng (Join tables) khi tính GPA.

---

## 11. Yêu cầu API (API Requirement)
Hệ thống Backend cung cấp các RESTful API endpoints sử dụng định dạng dữ liệu truyền tải JSON.

### Các API Endpoints chính:

#### 1. Xác thực (Authentication)
* **`POST /api/auth/login`**
  * *Request Body:* `{ "username": "...", "password": "..." }`
  * *Response (200 OK):* `{ "token": "<JWT_TOKEN>", "role": "Student/Lecturer/Admin", "expiresIn": 86400 }`
  * *Error (401 Unauthorized):* `{ "message": "Tên đăng nhập hoặc mật khẩu không chính xác" }`

#### 2. Quản lý Sinh viên (Dành cho Admin)
* **`GET /api/students`**: Lấy danh sách toàn bộ sinh viên (Hỗ trợ phân trang, lọc theo lớp hành chính).
* **`POST /api/students`**: Thêm mới một sinh viên.
* **`GET /api/students/{id}`**: Xem chi tiết thông tin một sinh viên.
* **`PUT /api/students/{id}`**: Cập nhật thông tin sinh viên.
* **`DELETE /api/students/{id}`**: Xóa sinh viên (Soft delete - chuyển trạng thái).

#### 3. Quản lý Điểm & GPA (Dành cho Giảng viên & Sinh viên)
* **`GET /api/lecturer/sections/{sectionId}/students`**: Giảng viên lấy danh sách sinh viên lớp học phần để nhập điểm.
* **`POST /api/lecturer/sections/{sectionId}/grades`**: Giảng viên gửi danh sách điểm đã nhập lên server.
* **`GET /api/students/me/dashboard`**: Sinh viên lấy thông tin tổng kết học lực, điểm GPA và dữ liệu vẽ biểu đồ.

---

## 12. Yêu cầu Ứng dụng Di động (Mobile App Requirement)
Ứng dụng di động iOS được xây dựng bằng **SwiftUI** theo mô hình **MVVM**. Các yêu cầu cụ thể gồm:

* **Màn hình Đăng nhập (LoginView):**
  * Giao diện tối giản, tập trung.
  * Hỗ trợ lưu thông tin đăng nhập tự động hoặc FaceID/TouchID thông qua Local Authentication.
* **Màn hình Dashboard (DashboardView):**
  * Thiết kế theo phong cách thẻ (Cards).
  * Hiển thị chỉ số GPA lớn, nổi bật bằng vòng tròn tiến trình (Circular Progress Bar).
  * Hiển thị biểu đồ xu hướng học tập (Sử dụng thư viện **Swift Charts** có sẵn từ iOS 16).
* **Màn hình Bảng điểm (GradeView):**
  * Cho phép chọn xem điểm theo từng học kỳ thông qua Picker.
  * Danh sách môn học hiển thị mã môn, tên môn, số tín chỉ, điểm tổng kết hệ 10 và điểm chữ (A, B, C...). Điểm F sẽ được làm nổi bật bằng màu đỏ cảnh báo.
* **Màn hình Cá nhân (ProfileView):**
  * Hiển thị ảnh thẻ sinh viên, thông tin lớp hành chính, email và chức năng đăng xuất.

---

## 13. Yêu cầu Bảo mật (Security Requirement)
* **Xác thực và Phân quyền:** Sử dụng JWT được ký bằng thuật toán mật mã đối xứng `HMAC SHA256`. Token có thời hạn hết hạn ngắn (e.g. 1 ngày).
* **Mã hóa dữ liệu truyền tải:** Toàn bộ kết nối API giữa ứng dụng Mobile và Backend bắt buộc phải qua giao thức mã hóa kết nối **HTTPS (SSL/TLS)**.
* **Bảo mật lưu trữ cục bộ (Mobile Local Storage):** Không lưu mật khẩu hoặc JWT Token trực tiếp vào `UserDefaults`. Bắt buộc phải lưu vào vùng nhớ bảo mật mã hóa **Keychain Services** của iOS.
* **Phòng chống các lỗ hổng bảo mật:**
  * Sử dụng Entity Framework Core với Parameterized Queries giúp ngăn chặn triệt để tấn công **SQL Injection**.
  * Thiết lập CORS policy chỉ cho phép ứng dụng đã đăng ký được gọi API.
  * Bắt buộc kiểm tra dữ liệu đầu vào (Input Validation) ở cả client và server nhằm tránh lỗi tràn bộ đệm hoặc chèn mã độc XSS.

---

## 14. Tính năng mở rộng tương lai (Future Features)
* **Thông báo đẩy (Push Notifications):** Tự động gửi thông báo trực tiếp đến điện thoại sinh viên ngay khi giảng viên hoàn tất nhập điểm học phần.
* **Đăng ký học phần trực tuyến:** Cho phép sinh viên thực hiện thao tác chọn môn học và đăng ký lớp học phần trực tiếp trên ứng dụng di động thay vì phải vào cổng thông tin web.
* **Xuất kết quả học tập:** Tích hợp tính năng xuất bảng điểm chính thức định dạng PDF có chữ ký số để phục vụ nhu cầu in ấn học bạ của sinh viên.
* **Nhận diện khuôn mặt (FaceID Integration):** Tích hợp bảo mật sinh trắc học FaceID ngay khi mở ứng dụng để tăng cường tính riêng tư dữ liệu cá nhân.
