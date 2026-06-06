# Hướng Dẫn Cấu Hình và Chạy iOS App (SIMS SwiftUI)

Thư mục này chứa mã nguồn ứng dụng di động iOS viết bằng **SwiftUI** theo mô hình **MVVM**. Để chạy ứng dụng này trên thiết bị hoặc Simulator của bạn, hãy làm theo hướng dẫn dưới đây.

---

## 1. Các bước Khởi tạo Dự án trong Xcode

1. Mở phần mềm **Xcode** trên máy Mac của bạn.
2. Chọn **File > New > Project...**
3. Chọn mẫu **App** dưới danh mục **iOS** và nhấn **Next**.
4. Thiết lập các thông số:
   * **Product Name:** `SIMSApp`
   * **Organization Identifier:** `com.sims`
   * **Interface:** `SwiftUI`
   * **Language:** `Swift`
5. Chọn lưu dự án trực tiếp vào thư mục gốc của frontend: `/src/frontend`.
6. Xóa các tệp mặc định được tự động sinh ra trong Xcode (như `ContentView.swift`, `SIMSAppApp.swift` cũ) để tránh bị trùng lặp.
7. Kéo thả các thư mục mã nguồn chúng ta đã lập trình vào Xcode:
   * `/App`
   * `/Models`
   * `/Services`
   * `/ViewModels`
   * `/Views`
   *(Nhớ chọn **"Copy items if needed"** và **"Create groups"** khi kéo thả).*

---

## 2. Cấu hình Cực kỳ Quan trọng (Bắt buộc)

### A. Thiết lập iOS Deployment Target (Tối thiểu iOS 16.0)
Ứng dụng sử dụng thư viện đồ họa **Swift Charts** để vẽ biểu đồ GPA của sinh viên. Thư viện này chỉ được hỗ trợ từ iOS 16.0 trở lên.
1. Nhấp chọn file dự án `SIMSApp` ở cột danh mục bên trái Xcode.
2. Chọn Target `SIMSApp`.
3. Tại tab **General**, phần **Minimum Deployments**, chọn **iOS 16.0** (hoặc cao hơn).

### B. Cho phép gọi HTTP API cục bộ (App Transport Security)
Mặc định hệ điều hành iOS cấm tất cả các kết nối HTTP không bảo mật (chỉ cho phép HTTPS). Vì Backend của chúng ta chạy cục bộ dưới dạng `http://localhost:5000` (giao thức HTTP), bạn cần cấu hình bỏ chặn kết nối:
1. Mở file **`Info.plist`** của dự án trong Xcode.
2. Thêm một Key mới có tên: **`App Transport Security Settings`** (kiểu Dictionary).
3. Bên trong key đó, tạo một Sub-key: **`Allow Arbitrary Loads`** (kiểu Boolean) và đặt giá trị là **`YES`**.
*(Nếu không thực hiện bước này, mọi request gọi API từ ứng dụng di động sẽ bị hệ điều hành iOS tự động chặn và trả lỗi mạng).*

---

## 3. Các Tài Khoản Kiểm Thử Mẫu (Test Accounts)
Bạn có thể chạy song song Backend API và iOS Simulator, nhập các tài khoản mẫu sau để kiểm tra phân quyền (Role-Based routing):

| Tên đăng nhập | Mật khẩu | Quyền | Đối tượng liên kết | Chức năng kiểm thử |
| :--- | :--- | :--- | :--- | :--- |
| **`sv_giabao`** | `Password123` | Sinh viên | Nguyễn Gia Bảo (SV001) | Xem GPA tích lũy, tín chỉ, biểu đồ GPA xu hướng và bảng điểm chi tiết các kỳ |
| **`sv_minhthu`** | `Password123` | Sinh viên | Trần Minh Thư (SV002) | Xem Dashboard học lực tương tự Gia Bảo |
| **`gv_tranb`** | `Password123` | Giảng viên | Trần Thị B (GV002) | Xem danh sách lớp phụ trách giảng dạy, chọn lớp, nhập/sửa điểm quá trình/cuối kỳ cho sinh viên |
| **`admin`** | `Password123` | Quản trị | Không | Đăng nhập xem profile quản trị và chức năng quản lý sinh viên hệ thống |
