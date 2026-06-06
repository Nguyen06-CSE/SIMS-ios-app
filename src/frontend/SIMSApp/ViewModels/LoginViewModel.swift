import Foundation

@MainActor
class LoginViewModel: ObservableObject {
    @Published var username = ""
    @Published var password = ""
    @Published var isLoading = false
    @Published var errorMessage: String? = nil
    @Published var isLoggedIn = false
    @Published var userRole: String? = nil
    @Published var studentID: Int? = nil
    @Published var lecturerID: Int? = nil
    
    init() {
        autoLogin()
    }
    
    func login() async {
        guard !username.isEmpty && !password.isEmpty else {
            errorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu."
            return
        }
        
        isLoading = true
        errorMessage = nil
        
        let requestBody = ["username": username, "password": password]
        guard let httpBody = try? JSONSerialization.data(withJSONObject: requestBody) else {
            isLoading = false
            errorMessage = "Lỗi chuẩn bị dữ liệu gửi đi."
            return
        }
        
        do {
            let response: LoginResponse = try await NetworkService.shared.request(
                endpoint: "auth/login",
                method: "POST",
                body: httpBody
            )
            
            // Lưu token vào Keychain bảo mật
            let tokenSaved = KeychainHelper.shared.saveToken(response.token)
            
            if tokenSaved {
                // Lưu thông tin vai trò và định danh cục bộ
                UserDefaults.standard.set(response.role, forKey: "user_role")
                UserDefaults.standard.set(response.username, forKey: "username")
                
                if let sID = response.studentID {
                    UserDefaults.standard.set(sID, forKey: "student_id")
                    self.studentID = sID
                }
                if let lID = response.lecturerID {
                    UserDefaults.standard.set(lID, forKey: "lecturer_id")
                    self.lecturerID = lID
                }
                
                self.userRole = response.role
                self.isLoggedIn = true
            } else {
                errorMessage = "Không thể lưu trữ khóa bảo mật Keychain."
            }
            
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Lỗi kết nối mạng: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
    
    func autoLogin() {
        if let token = KeychainHelper.shared.getToken(), !token.isEmpty {
            self.userRole = UserDefaults.standard.string(forKey: "user_role")
            
            let sID = UserDefaults.standard.integer(forKey: "student_id")
            if sID > 0 { self.studentID = sID }
            
            let lID = UserDefaults.standard.integer(forKey: "lecturer_id")
            if lID > 0 { self.lecturerID = lID }
            
            self.isLoggedIn = true
        }
    }
    
    func logout() {
        _ = KeychainHelper.shared.deleteToken()
        UserDefaults.standard.removeObject(forKey: "user_role")
        UserDefaults.standard.removeObject(forKey: "username")
        UserDefaults.standard.removeObject(forKey: "student_id")
        UserDefaults.standard.removeObject(forKey: "lecturer_id")
        
        self.username = ""
        self.password = ""
        self.studentID = nil
        self.lecturerID = nil
        self.userRole = nil
        self.isLoggedIn = false
    }
}
