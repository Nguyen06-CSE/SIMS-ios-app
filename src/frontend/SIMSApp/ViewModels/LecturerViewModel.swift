import Foundation

@MainActor
class LecturerViewModel: ObservableObject {
    @Published var isLoading = false
    @Published var sections: [CourseSection] = []
    @Published var studentGrades: [LecturerStudentGrade] = []
    @Published var errorMessage: String? = nil
    @Published var successMessage: String? = nil
    
    func fetchSections(lecturerId: Int) async {
        isLoading = true
        errorMessage = nil
        
        do {
            // Sử dụng học kỳ mặc định là 1 (mã học kỳ 20241) để demo
            let data: [CourseSection] = try await NetworkService.shared.request(
                endpoint: "courses/sections/lecturer/\(lecturerId)?semesterId=1"
            )
            self.sections = data
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Lỗi kết nối máy chủ: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
    
    func fetchStudentGrades(sectionId: Int) async {
        isLoading = true
        errorMessage = nil
        successMessage = nil
        
        do {
            let data: [LecturerStudentGrade] = try await NetworkService.shared.request(
                endpoint: "grades/sections/\(sectionId)/students"
            )
            self.studentGrades = data
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Lỗi tải bảng điểm: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
    
    func submitGrades(sectionId: Int) async {
        isLoading = true
        errorMessage = nil
        successMessage = nil
        
        // Prepare body array
        let gradesPayload = studentGrades.map { grade -> [String: Any] in
            var dict: [String: Any] = ["studentID": grade.studentID]
            if let midterm = grade.midtermGrade {
                dict["midtermGrade"] = Double(truncating: midterm as NSDecimalNumber)
            }
            if let final = grade.finalGrade {
                dict["finalGrade"] = Double(truncating: final as NSDecimalNumber)
            }
            return dict
        }
        
        guard let httpBody = try? JSONSerialization.data(withJSONObject: gradesPayload) else {
            isLoading = false
            errorMessage = "Lỗi nén dữ liệu điểm."
            return
        }
        
        do {
            let _: Bool = try await NetworkService.shared.request(
                endpoint: "grades/sections/\(sectionId)/submit",
                method: "POST",
                body: httpBody
            )
            successMessage = "Lưu điểm thành công!"
            
            // Reload grades to update calculated columns (overall, grade point)
            await fetchStudentGrades(sectionId: sectionId)
        } catch let error as NetworkError {
            errorMessage = error.localizedDescription
        } catch {
            errorMessage = "Lỗi cập nhật bảng điểm: \(error.localizedDescription)"
        }
        
        isLoading = false
    }
}
