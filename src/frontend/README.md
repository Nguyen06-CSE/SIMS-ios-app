# SIMS Frontend - iOS Mobile Application

Thư mục này chứa mã nguồn ứng dụng Mobile dành cho sinh viên và giảng viên được viết bằng **SwiftUI** và kiến trúc **MVVM (Model-View-ViewModel)**.

## Kiến Trúc Ứng Dụng (MVVM Pattern)
Ứng dụng sẽ được phân chia theo các module chức năng chính:

1. **Models**: Định nghĩa cấu trúc dữ liệu cục bộ khớp với API JSON response (e.g. `Student`, `Course`, `Grade`). Tuân thủ `Codable`, `Identifiable`.
2. **Views**: Các màn hình SwiftUI khai báo giao diện người dùng (Dashboard, Student Profile, Grade Sheet, Course Details).
3. **ViewModels**: 
   * Quản lý trạng thái giao diện (State Management).
   * Gọi API thông qua Network Service, xử lý nghiệp vụ trình diễn và cập nhật UI.
   * Kế thừa `ObservableObject` (hoặc `@Observable` macro từ iOS 17+).
4. **Services / Network Layer**: 
   * Lớp quản lý gọi API HTTP (`URLSession` hoặc `Alamofire`).
   * Xử lý xác thực JWT (lưu token an toàn trong Keychain), tự động thêm Header Token vào request.
   * Xử lý lỗi mạng và parse JSON.

---

## Nguyên Tắc Thiết Kế UI/UX
* **Modern Premium Design**: Sử dụng hệ thống màu tùy chỉnh (Harmonious Color Palette), hỗ trợ Dark Mode đầy đủ, góc bo mềm mại, đổ bóng nhẹ.
* **Micro-animations**: Áp dụng hiệu ứng chuyển động mượt mà khi nhấn nút, chuyển trang hoặc tải dữ liệu.
* **Component-driven UI**: Tách nhỏ giao diện thành các thành phần giao diện nhỏ tái sử dụng được (như `GradeCard`, `StudentRow`, `CustomTextField`).
* **Hỗ trợ đa dạng kích thước**: Thiết kế responsive bằng cách sử dụng `GeometryReader` hoặc các stack phù hợp đảm bảo hiển thị đẹp trên mọi dòng iPhone.
