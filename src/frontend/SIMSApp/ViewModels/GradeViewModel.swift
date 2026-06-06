import Foundation

@MainActor
class GradeViewModel: ObservableObject {
    @Published var isLoading = false
    @Published var grades: [StudentGrade] = []
    @Published var selectedSemester = "Tất cả"
    @Published var semesters: [String] = ["Tất cả"]
    @Published var errorMessage: String? = nil
    
    func fetchGrades() async {
        isLoading = true
        errorMessage = nil
        
        do {
            let data: [StudentGrade] = try await NetworkService.shared.request(endpoint: "grades/my-grades")
            self.grades = data
            
            // Extract unique semester names to populate Picker
            let uniqueSemesters = Set(data.map { $0.semesterName })
            self.semesters = ["Tất cả"] + uniqueSemesters.sorted()
            
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Lỗi kết nối máy chủ: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
    
    var filteredGrades: [StudentGrade] {
        if selectedSemester == "Tất cả" {
            return grades
        } else {
            return grades.filter { $0.semesterName == selectedSemester }
        }
    }
}
