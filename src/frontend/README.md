# 📱 SIMS iOS App — Hướng Dẫn Cấu Hình và Chạy Dự Án

**Tên ứng dụng:** Student Information Management System (SIMS)  
**Ngôn ngữ lập trình:** Swift 5.9+  
**Framework UI:** SwiftUI  
**Kiến trúc:** MVVM (Model – View – ViewModel)  
**iOS Deployment Target tối thiểu:** iOS 16.0  
**Xcode yêu cầu:** Xcode 15.0 trở lên

---

## Mục lục
1. [Yêu cầu hệ thống](#1-yêu-cầu-hệ-thống)
2. [Cấu trúc thư mục mã nguồn](#2-cấu-trúc-thư-mục-mã-nguồn)
3. [Khởi tạo dự án Xcode](#3-khởi-tạo-dự-án-xcode)
4. [Import mã nguồn vào Xcode](#4-import-mã-nguồn-vào-xcode)
5. [Cấu hình bắt buộc trong Xcode](#5-cấu-hình-bắt-buộc-trong-xcode)
6. [Cấu hình kết nối với Backend API](#6-cấu-hình-kết-nối-với-backend-api)
7. [Chạy ứng dụng trên iOS Simulator](#7-chạy-ứng-dụng-trên-ios-simulator)
8. [Tài khoản kiểm thử mẫu](#8-tài-khoản-kiểm-thử-mẫu)
9. [Kiểm thử tính năng theo vai trò](#9-kiểm-thử-tính-năng-theo-vai-trò)
10. [Xử lý các lỗi thường gặp](#10-xử-lý-các-lỗi-thường-gặp)

---

## 1. Yêu cầu hệ thống

Trước khi bắt đầu, hãy đảm bảo máy tính của bạn đã cài đặt đầy đủ các công cụ sau:

| Công cụ | Phiên bản | Mục đích |
| :--- | :--- | :--- |
| **macOS** | Ventura 13.0+ hoặc Sonoma 14.0+ | Hệ điều hành để chạy Xcode |
| **Xcode** | 15.0 trở lên | IDE lập trình iOS |
| **Swift** | 5.9+ (tích hợp sẵn trong Xcode) | Ngôn ngữ lập trình |
| **iOS Simulator** | iOS 16.0+ (tích hợp sẵn trong Xcode) | Môi trường giả lập chạy ứng dụng |
| **Docker Desktop** | 4.0+ | Chạy SQL Server (cho Backend API) |

> **Cách kiểm tra phiên bản Xcode đã cài:**
> Mở **Terminal** → gõ lệnh `xcodebuild -version` → kết quả hiển thị phiên bản Xcode.

---

## 2. Cấu trúc thư mục mã nguồn

Trước khi import vào Xcode, hãy làm quen với cấu trúc mã nguồn được tổ chức sẵn:

```
/src/frontend/SIMSApp/
├── /App
│   └── SIMSAppApp.swift         # Điểm khởi chạy ứng dụng, điều phối trạng thái auth
│
├── /Models                      # Cấu trúc dữ liệu khớp với JSON API
│   ├── AuthModels.swift         # LoginResponse
│   ├── Student.swift            # Thông tin sinh viên
│   ├── Course.swift             # Thông tin môn học & lớp học phần
│   ├── Grade.swift              # Điểm số sinh viên & bảng điểm giảng viên
│   └── DashboardData.swift      # Dữ liệu Dashboard (GPA, tín chỉ, biểu đồ)
│
├── /Services                    # Dịch vụ kết nối bên ngoài
│   ├── KeychainHelper.swift     # Lưu trữ JWT Token an toàn trong iOS Keychain
│   └── NetworkService.swift     # Gọi HTTP API với async/await, tự động chèn Token
│
├── /ViewModels                  # Logic nghiệp vụ giao diện (MVVM)
│   ├── LoginViewModel.swift     # Đăng nhập, tự động khôi phục phiên, đăng xuất
│   ├── DashboardViewModel.swift # Tải dữ liệu GPA, tín chỉ, lịch sử học tập
│   ├── GradeViewModel.swift     # Tải và lọc bảng điểm sinh viên
│   └── LecturerViewModel.swift  # Tải lớp phụ trách, nhập và gửi điểm
│
└── /Views                       # Giao diện SwiftUI
    ├── LoginView.swift          # Màn hình đăng nhập (Glassmorphism design)
    ├── MainTabView.swift        # Điều hướng TabView theo vai trò đăng nhập
    ├── DashboardView.swift      # Dashboard GPA + Swift Charts
    ├── GradeView.swift          # Bảng điểm + bộ lọc học kỳ
    ├── ProfileView.swift        # Hồ sơ cá nhân + đăng xuất
    ├── LecturerSectionsView.swift      # Danh sách lớp giảng dạy (Giảng viên)
    └── LecturerGradeEntryView.swift    # Form nhập điểm (Giảng viên)
```

---

## 3. Khởi tạo dự án Xcode

Vì chúng ta đã viết sẵn mã nguồn theo cấu trúc thư mục bên trên, bạn cần tạo một project Xcode **trống** để bao bọc mã nguồn đó:

**Bước 3.1 — Mở Xcode và tạo project mới:**
1. Mở ứng dụng **Xcode** trên máy Mac.
2. Trên màn hình Welcome to Xcode, chọn **Create New Project...** (hoặc dùng phím tắt `Shift + Cmd + N`).

**Bước 3.2 — Chọn mẫu project:**
1. Chọn tab **iOS** ở thanh trên cùng.
2. Chọn mẫu **App** → nhấn **Next**.

**Bước 3.3 — Điền thông tin project:**
Điền chính xác các thông tin sau (phân biệt chữ hoa/thường):

| Trường | Giá trị cần điền |
| :--- | :--- |
| **Product Name** | `SIMSApp` |
| **Team** | Tài khoản Apple ID của bạn (hoặc None nếu chạy Simulator) |
| **Organization Identifier** | `com.sims` |
| **Bundle Identifier** | `com.sims.SIMSApp` (tự động điền) |
| **Interface** | `SwiftUI` |
| **Language** | `Swift` |

> Bỏ chọn tất cả các tùy chọn phụ (Use Core Data, Include Tests) để giữ project gọn gàng.

**Bước 3.4 — Lưu project đúng vị trí:**
Khi hộp thoại chọn thư mục lưu hiện ra:
1. Điều hướng đến: `/Users/local/Developer/SMIS project/src/frontend/`
2. **KHÔNG tạo thêm thư mục con** — lưu trực tiếp vào thư mục `frontend`.
3. Nhấn **Create**.

**Bước 3.5 — Xóa các file mặc định dư thừa:**
Sau khi tạo xong, Xcode sẽ tự sinh ra một số file mặc định. Bạn cần xóa chúng để tránh xung đột với mã nguồn đã viết sẵn:
1. Trong Xcode, tìm và **xóa** file `ContentView.swift` (nhấn chuột phải → Delete → Move to Trash).
2. Tìm và **xóa** file `SIMSAppApp.swift` do Xcode tự tạo *(bản của chúng ta ở trong thư mục `/App`)*.

---

## 4. Import mã nguồn vào Xcode

**Bước 4.1 — Mở cửa sổ Finder:**
Mở Finder và điều hướng đến thư mục: `/Users/local/Developer/SMIS project/src/frontend/SIMSApp/`

Bạn sẽ thấy các thư mục: `App`, `Models`, `Services`, `ViewModels`, `Views`.

**Bước 4.2 — Kéo thả từng thư mục vào Xcode:**
1. Trong Xcode, ở cột Navigator bên trái, nhấp chọn **thư mục gốc của project** (biểu tượng màu xanh tên `SIMSApp`).
2. Mở Finder song song với Xcode.
3. Kéo thả lần lượt từng thư mục (`App`, `Models`, `Services`, `ViewModels`, `Views`) từ Finder vào navigator của Xcode.
4. Khi hộp thoại xuất hiện, cấu hình như sau:

| Tùy chọn | Giá trị cần chọn |
| :--- | :--- |
| **Destination** | ✅ Chọn **Copy items if needed** |
| **Added folders** | ✅ Chọn **Create groups** (không phải "Create folder references") |
| **Add to targets** | ✅ Chọn **SIMSApp** |

5. Nhấn **Finish**.

**Bước 4.3 — Kiểm tra kết quả import:**
Sau khi import xong, cấu trúc project trong Xcode navigator bên trái cần trông giống như:
```
SIMSApp (project root)
├── SIMSApp (group)
│   ├── App/
│   │   └── SIMSAppApp.swift
│   ├── Models/
│   ├── Services/
│   ├── ViewModels/
│   └── Views/
└── Products/
```

---

## 5. Cấu hình bắt buộc trong Xcode

### 5.1 — Thiết lập iOS Deployment Target (iOS 16.0+)

Ứng dụng sử dụng thư viện **Swift Charts** để vẽ biểu đồ GPA. Thư viện này yêu cầu tối thiểu iOS 16.0.

1. Trong Xcode Navigator, nhấp chọn file **`SIMSApp` (file `.xcodeproj` màu xanh)** ở đầu cột trái.
2. Chọn **Target** tên `SIMSApp` trong danh sách Targets bên trái.
3. Chọn tab **General** ở thanh trên.
4. Tìm phần **Minimum Deployments**.
5. Đổi giá trị **iOS** từ bất kỳ → chọn **16.0** từ dropdown menu.

### 5.2 — Thêm framework Swift Charts

Swift Charts là framework gốc của Apple (không cần cài thêm thư viện ngoài), nhưng cần đảm bảo nó được liên kết:

1. Vẫn ở tab **General** của Target `SIMSApp`.
2. Cuộn xuống phần **Frameworks, Libraries, and Embedded Content**.
3. Nhấn nút **+** (dấu cộng).
4. Tìm kiếm `Charts` → chọn **Charts.framework** → nhấn **Add**.

> Nếu bạn dùng iOS 16+ Simulator, `import Charts` trong `DashboardView.swift` sẽ tự hoạt động mà không cần thêm thủ công.

### 5.3 — Cấu hình App Transport Security (ATS) — **Bắt buộc**

Đây là bước **cực kỳ quan trọng**. Mặc định iOS chặn toàn bộ kết nối HTTP không mã hóa (chỉ cho phép HTTPS). Vì Backend của chúng ta chạy ở địa chỉ `http://localhost:5000` trong môi trường phát triển, cần tắt hạn chế này.

**Cách thực hiện qua file `Info.plist`:**

1. Trong Xcode Navigator, tìm và nhấp vào file **`Info.plist`**.
2. Nhấp chuột phải vào một dòng bất kỳ trong file → chọn **Add Row**.
3. Gõ `App Transport Security Settings` → chọn từ gợi ý dropdown → nhấn `Enter`.  
   *(Kiểu dữ liệu tự động là `Dictionary`)*
4. Nhấp vào mũi tên tam giác ▶ bên trái để mở rộng mục vừa thêm.
5. Nhấp nút **+** để thêm sub-key mới vào bên trong.
6. Gõ `Allow Arbitrary Loads` → chọn từ gợi ý → nhấn `Enter`.  
   *(Kiểu dữ liệu là `Boolean`)*
7. Đổi giá trị từ `NO` → **`YES`**.

**Hoặc chỉnh sửa trực tiếp bằng Source Code (XML):**

Nhấp chuột phải vào `Info.plist` → **Open As** → **Source Code**, rồi thêm đoạn sau vào bên trong tag `<dict>` chính:

```xml
<key>NSAppTransportSecurity</key>
<dict>
    <key>NSAllowsArbitraryLoads</key>
    <true/>
</dict>
```

> ⚠️ **Lưu ý bảo mật:** Cấu hình này chỉ dùng cho môi trường **phát triển (Development)** khi chạy Simulator kết nối đến localhost. Khi deploy lên App Store, bạn bắt buộc phải dùng HTTPS và xóa cấu hình này đi.

---

## 6. Cấu hình kết nối với Backend API

### 6.1 — Kiểm tra địa chỉ Base URL

Mở file [NetworkService.swift](./SIMSApp/Services/NetworkService.swift), tìm dòng:

```swift
private let baseURL = "http://localhost:5000/api/v1"
```

**Khi chạy trên iOS Simulator:** `localhost` tự động trỏ về máy Mac của bạn đang chạy Backend → không cần thay đổi.

**Khi chạy trên iPhone/iPad thật:** bạn cần thay `localhost` bằng địa chỉ IP nội bộ của máy Mac trong mạng LAN (ví dụ: `192.168.1.5`):

```swift
private let baseURL = "http://192.168.1.5:5000/api/v1"
```

> Tìm địa chỉ IP của Mac: Mở **System Settings → Network → Wi-Fi → Details** → xem mục **IP Address**.

### 6.2 — Khởi động Backend API trước khi chạy app

Ứng dụng iOS cần Backend API hoạt động để đăng nhập và tải dữ liệu. Thực hiện theo thứ tự:

**Bước 1:** Khởi động Docker và kiểm tra SQL Server container đang chạy:
```bash
docker ps
```
Phải thấy container tên `sql_server_sims` với trạng thái `Up`.  
Nếu chưa có, chạy lại lệnh khởi động SQL Server (xem hướng dẫn tại `src/database/README.md`).

**Bước 2:** Mở Terminal, điều hướng đến thư mục Backend:
```bash
cd "/Users/caotiendattx/Developer/SMIS project/src/backend"
```

**Bước 3:** Khôi phục thư viện và chạy API Server:
```bash
dotnet restore
dotnet run --project SIMS.API
```

**Bước 4:** Chờ cho đến khi Terminal hiển thị thông báo tương tự:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

**Bước 5:** Xác nhận API hoạt động bình thường bằng cách mở trình duyệt và truy cập: `http://localhost:5000/swagger` — nếu giao diện Swagger UI hiện ra, backend đã sẵn sàng.

---

## 7. Chạy ứng dụng trên iOS Simulator

### 7.1 — Chọn Simulator phù hợp

1. Ở thanh toolbar phía trên Xcode (hàng ngang bên trên editor), tìm dropdown chọn thiết bị (bên cạnh nút Run màu tam giác ▶).
2. Nhấp vào dropdown → chọn **iPhone 15** hoặc **iPhone 16** (khuyên dùng để giao diện hiển thị chuẩn nhất).
3. Đảm bảo Simulator đang chạy hệ điều hành **iOS 16.0** trở lên.

> Nếu chưa có Simulator phù hợp: Vào **Xcode → Settings (Cmd + ,) → Platforms** → tải thêm iOS Simulator Runtime.

### 7.2 — Build và chạy ứng dụng

Nhấn nút **▶ Run** (hoặc phím tắt `Cmd + R`).

Xcode sẽ thực hiện lần lượt:
1. **Biên dịch (Build):** Kiểm tra và dịch toàn bộ mã nguồn Swift → mất khoảng 30–60 giây lần đầu.
2. **Cài đặt:** Cài ứng dụng lên Simulator đã chọn.
3. **Khởi chạy:** Mở ứng dụng trên Simulator.

### 7.3 — Kiểm tra build thành công

Nếu build thành công, bạn sẽ thấy:
- Thanh trạng thái Xcode hiển thị `Build Succeeded`.
- iOS Simulator tự động mở và hiển thị màn hình **Đăng nhập** của ứng dụng SIMS.

---

## 8. Tài khoản kiểm thử mẫu

Sử dụng các tài khoản mẫu sau để đăng nhập và kiểm tra từng vai trò:

| Tên đăng nhập | Mật khẩu | Vai trò | Hồ sơ liên kết |
| :--- | :--- | :--- | :--- |
| `sv_giabao` | `Password123` | Sinh viên | Nguyễn Gia Bảo (MSSV: SV001) |
| `sv_minhthu` | `Password123` | Sinh viên | Trần Minh Thư (MSSV: SV002) |
| `gv_nguyenana` | `Password123` | Giảng viên | Nguyễn Văn A (GV001) |
| `gv_tranb` | `Password123` | Giảng viên | Trần Thị B (GV002) |
| `admin` | `Password123` | Quản trị | Tài khoản hệ thống |

---

## 9. Kiểm thử tính năng theo vai trò

### Vai trò Sinh viên (`sv_giabao`)
Sau khi đăng nhập, bạn được chuyển đến **TabView 3 tab**:

| Tab | Nội dung kiểm thử |
| :--- | :--- |
| **Dashboard** (🏠) | Kiểm tra: vòng tròn GPA hiển thị đúng 3.xx/4.0 — biểu đồ đường GPA qua học kỳ 1 và 2 hiển thị đúng — thẻ tín chỉ tích lũy hiển thị đúng số |
| **Bảng Điểm** (📄) | Kiểm tra: Picker học kỳ lọc đúng danh sách môn — điểm F hiển thị màu đỏ cảnh báo — hiển thị đầy đủ cột Quá trình, Cuối kỳ, Tổng kết, Điểm chữ |
| **Hồ Sơ** (👤) | Kiểm tra: hiển thị đúng tên đăng nhập, vai trò, ID — nút Đăng xuất xóa token và trả về màn hình Login |

### Vai trò Giảng viên (`gv_tranb`)
Sau khi đăng nhập, bạn được chuyển đến **TabView 2 tab**:

| Tab | Nội dung kiểm thử |
| :--- | :--- |
| **Lớp Giảng Dạy** (📚) | Kiểm tra: hiển thị danh sách lớp học phần được phân công — nhấp vào một lớp → mở màn hình nhập điểm |
| **Form nhập điểm** | Kiểm tra: nhập điểm Midterm và Final cho một sinh viên → nhấn **Lưu Điểm** → thông báo thành công xuất hiện — tải lại bảng điểm thấy cột Tổng kết, Điểm chữ đã được tính tự động |

### Kiểm thử tự động khôi phục phiên (Auto-login)
1. Đăng nhập thành công với bất kỳ tài khoản nào.
2. **Tắt hoàn toàn ứng dụng** trên Simulator (nhấn Home → vuốt ứng dụng lên để tắt).
3. **Mở lại ứng dụng** → ứng dụng phải tự động nhận ra token còn hiệu lực trong Keychain và **bỏ qua màn hình đăng nhập**, vào thẳng Dashboard.

---

## 10. Xử lý các lỗi thường gặp

### ❌ Lỗi: `'Charts' module not found`
**Nguyên nhân:** Simulator đang chạy iOS 15 trở xuống, chưa hỗ trợ Swift Charts.  
**Cách sửa:** Chuyển sang Simulator chạy iOS 16.0 trở lên (xem mục 7.1).

---

### ❌ Lỗi: `Connection refused` hoặc `Network request failed`
**Nguyên nhân:** Backend API chưa được khởi động hoặc chạy trên cổng khác.  
**Cách sửa:**
1. Kiểm tra Docker container SQL Server đang chạy: `docker ps`
2. Kiểm tra Backend API đang lắng nghe: `curl http://localhost:5000/swagger`
3. Đảm bảo `baseURL` trong `NetworkService.swift` trỏ đúng về `http://localhost:5000/api/v1`.

---

### ❌ Lỗi: `The resource could not be loaded because the App Transport Security policy requires the use of a secure connection`
**Nguyên nhân:** Chưa cấu hình `NSAllowsArbitraryLoads` trong `Info.plist`.  
**Cách sửa:** Thực hiện đầy đủ bước **5.3** trong hướng dẫn này.

---

### ❌ Lỗi: Build thất bại — `Ambiguous use of 'init'` hoặc các lỗi Swift
**Nguyên nhân:** Xcode tự tạo ra một file `SIMSAppApp.swift` trùng tên với file trong thư mục `/App`.  
**Cách sửa:** Xóa file `SIMSAppApp.swift` do Xcode tự tạo (không phải file trong thư mục `App/`), giữ lại đúng một file entry point duy nhất.

---

### ❌ Lỗi: Màn hình trắng hoặc không có dữ liệu trên Dashboard
**Nguyên nhân:** Token đã hết hạn hoặc StudentID không được ghi vào `UserDefaults`.  
**Cách sửa:**
1. Đăng xuất hoàn toàn → đăng nhập lại.
2. Mở **Debug console** của Xcode để xem log lỗi chi tiết từ `NetworkService`.

---

*Tài liệu này được biên soạn cho dự án portfolio SIMS. Mọi thắc mắc hoặc cần hỗ trợ thêm, hãy tham khảo tài liệu thiết kế kiến trúc tại `docs/architecture_design.md` hoặc tài liệu SRS tại `docs/srs.md`.*
