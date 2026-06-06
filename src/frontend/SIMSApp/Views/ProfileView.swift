import SwiftUI

struct ProfileView: View {
    @EnvironmentObject var authViewModel: LoginViewModel
    
    var body: some View {
        NavigationView {
            VStack(spacing: 20) {
                // Avatar Frame
                Circle()
                    .fill(LinearGradient(colors: [Color(hex: "203A43"), Color(hex: "2C5364")], startPoint: .top, endPoint: .bottom))
                    .frame(width: 90, height: 90)
                    .overlay(
                        Image(systemName: "person.circle.fill")
                            .font(.system(size: 80))
                            .foregroundColor(.white.opacity(0.8))
                    )
                    .padding(.top, 20)
                
                Text(UserDefaults.standard.string(forKey: "username") ?? "User")
                    .font(.title2)
                    .fontWeight(.bold)
                
                Text(authViewModel.userRole ?? "User")
                    .font(.subheadline)
                    .foregroundColor(.secondary)
                    .padding(.horizontal, 16)
                    .padding(.vertical, 4)
                    .background(Color.secondary.opacity(0.1))
                    .cornerRadius(8)
                
                // Account Info Card
                VStack(alignment: .leading, spacing: 16) {
                    Text("THÔNG TIN TÀI KHOẢN")
                        .font(.caption)
                        .fontWeight(.bold)
                        .foregroundColor(.secondary)
                    
                    HStack {
                        Image(systemName: "person")
                            .foregroundColor(Color(hex: "0072ff"))
                        Text("Tên đăng nhập:")
                            .foregroundColor(.secondary)
                        Spacer()
                        Text(UserDefaults.standard.string(forKey: "username") ?? "-")
                            .fontWeight(.semibold)
                    }
                    
                    HStack {
                        Image(systemName: "shield")
                            .foregroundColor(Color(hex: "0072ff"))
                        Text("Quyền truy cập:")
                            .foregroundColor(.secondary)
                        Spacer()
                        Text(authViewModel.userRole ?? "-")
                            .fontWeight(.semibold)
                    }
                    
                    HStack {
                        Image(systemName: "number")
                            .foregroundColor(Color(hex: "0072ff"))
                        Text("ID hồ sơ liên kết:")
                            .foregroundColor(.secondary)
                        Spacer()
                        if let sID = authViewModel.studentID {
                            Text("Student ID #\(sID)")
                        } else if let lID = authViewModel.lecturerID {
                            Text("Lecturer ID #\(lID)")
                        } else {
                            Text("Không có (Quản trị)")
                        }
                    }
                }
                .padding()
                .background(Color(.secondarySystemBackground))
                .cornerRadius(16)
                .padding(.horizontal)
                
                Spacer()
                
                // Logout Button
                Button(action: {
                    authViewModel.logout()
                }) {
                    HStack {
                        Image(systemName: "power")
                        Text("Đăng Xuất")
                            .fontWeight(.bold)
                    }
                    .foregroundColor(.white)
                    .frame(maxWidth: .infinity)
                    .padding()
                    .background(Color.red)
                    .cornerRadius(12)
                    .shadow(color: Color.red.opacity(0.3), radius: 8, x: 0, y: 4)
                }
                .padding()
            }
            .navigationTitle("Hồ Sơ Cá Nhân")
        }
    }
}
