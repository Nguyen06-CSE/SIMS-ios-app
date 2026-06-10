import Foundation

@MainActor
class DashboardViewModel: ObservableObject {
    @Published var isLoading = false
    @Published var dashboardData: DashboardResponseData? = nil
    @Published var errorMessage: String? = nil
    @Published var studentProfile: Student? = nil
    
    func fetchDashboard() async {
        isLoading = true
        errorMessage = nil
        
        do {
            // 1. Fetch Dashboard data (GPA history, credits)
            let data: DashboardResponseData = try await NetworkService.shared.request(endpoint: "grades/my-dashboard")
            self.dashboardData = data
            
            // 2. Fetch Student Profile details using StudentID
            if let studentID = UserDefaults.standard.object(forKey: "student_id") as? Int {
                let profile: Student = try await NetworkService.shared.request(endpoint: "students/\(studentID)")
                self.studentProfile = profile
            }
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Không thể tải dữ liệu: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
}
