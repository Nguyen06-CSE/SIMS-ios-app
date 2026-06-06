import SwiftUI

struct MainTabView: View {
    @EnvironmentObject var authViewModel: LoginViewModel
    
    var body: some View {
        TabView {
            if authViewModel.userRole == "Student" {
                // Student Tabs
                DashboardView()
                    .tabItem {
                        Label("Dashboard", systemImage: "house.fill")
                    }
                
                GradeView()
                    .tabItem {
                        Label("Bảng Điểm", systemImage: "doc.text.fill")
                    }
                
                ProfileView()
                    .tabItem {
                        Label("Hồ Sơ", systemImage: "person.fill")
                    }
            } else if authViewModel.userRole == "Lecturer" {
                // Lecturer Tabs
                LecturerSectionsView()
                    .tabItem {
                        Label("Lớp Giảng Dạy", systemImage: "book.closed.fill")
                    }
                
                ProfileView()
                    .tabItem {
                        Label("Hồ Sơ", systemImage: "person.fill")
                    }
            } else {
                // Admin or fallback View
                ProfileView()
                    .tabItem {
                        Label("Hồ Sơ", systemImage: "person.fill")
                    }
            }
        }
    }
}
