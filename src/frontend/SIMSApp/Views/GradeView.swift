import SwiftUI

struct GradeView: View {
    @StateObject private var viewModel = GradeViewModel()
    
    var body: some View {
        NavigationView {
            VStack(spacing: 0) {
                // Semester Selector Bar
                VStack(alignment: .leading, spacing: 8) {
                    Text("LỌC THEO HỌC KỲ")
                        .font(.caption2)
                        .fontWeight(.bold)
                        .foregroundColor(.secondary)
                        .padding(.horizontal)
                    
                    Picker("Học kỳ", selection: $viewModel.selectedSemester) {
                        ForEach(viewModel.semesters, id: \.self) { sem in
                            Text(sem).tag(sem)
                        }
                    }
                    .pickerStyle(.menu)
                    .padding(.horizontal, 10)
                    .padding(.vertical, 6)
                    .background(Color(.secondarySystemBackground))
                    .cornerRadius(10)
                    .padding(.horizontal)
                }
                .padding(.vertical, 10)
                
                Divider()
                
                // Grades List
                if viewModel.isLoading && viewModel.grades.isEmpty {
                    Spacer()
                    ProgressView("Đang tải bảng điểm...")
                    Spacer()
                } else if viewModel.filteredGrades.isEmpty {
                    Spacer()
                    VStack(spacing: 12) {
                        Image(systemName: "doc.text.magnifyingglass")
                            .font(.system(size: 50))
                            .foregroundColor(.secondary)
                        Text("Không tìm thấy kết quả điểm số.")
                            .foregroundColor(.secondary)
                    }
                    Spacer()
                } else {
                    List {
                        ForEach(viewModel.filteredGrades) { grade in
                            VStack(alignment: .leading, spacing: 12) {
                                // Course Code & Credits
                                HStack {
                                    Text(grade.courseCode)
                                        .font(.caption)
                                        .fontWeight(.bold)
                                        .padding(.horizontal, 8)
                                        .padding(.vertical, 4)
                                        .background(Color(hex: "0072ff").opacity(0.1))
                                        .foregroundColor(Color(hex: "0072ff"))
                                        .cornerRadius(6)
                                    
                                    Text("\(grade.credits) Tín chỉ")
                                        .font(.caption)
                                        .foregroundColor(.secondary)
                                    
                                    Spacer()
                                    
                                    Text(grade.semesterName)
                                        .font(.caption2)
                                        .foregroundColor(.secondary)
                                }
                                
                                // Course Name
                                Text(grade.courseName)
                                    .font(.body)
                                    .fontWeight(.bold)
                                
                                // Grades Grid
                                HStack(spacing: 0) {
                                    GradeComponent(label: "Quá trình (40%)", val: grade.midtermGrade)
                                    Spacer()
                                    GradeComponent(label: "Cuối kỳ (60%)", val: grade.finalGrade)
                                    Spacer()
                                    GradeComponent(label: "Tổng kết (10)", val: grade.overallGrade, isBold: true)
                                    Spacer()
                                    
                                    // Letter Grade
                                    VStack(spacing: 4) {
                                        Text("Điểm chữ")
                                            .font(.caption2)
                                            .foregroundColor(.secondary)
                                        Text(grade.letterGrade ?? "-")
                                            .font(.title3)
                                            .fontWeight(.bold)
                                            .foregroundColor(grade.letterGrade == "F" ? .red : Color(hex: "0072ff"))
                                    }
                                }
                                .padding(.top, 4)
                            }
                            .padding(.vertical, 8)
                            .listRowBackground(Color(.systemBackground))
                        }
                    }
                    .listStyle(.plain)
                    .refreshable {
                        await viewModel.fetchGrades()
                    }
                }
            }
            .navigationTitle("Bảng Điểm")
            .onAppear {
                Task {
                    await viewModel.fetchGrades()
                }
            }
        }
    }
}

// Subview for single Grade element
struct GradeComponent: View {
    let label: String
    let val: Decimal?
    var isBold = false
    
    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(label)
                .font(.system(size: 10))
                .foregroundColor(.secondary)
            
            if let score = val {
                Text(String(format: "%.1f", Double(truncating: score as NSDecimalNumber)))
                    .font(.subheadline)
                    .fontWeight(isBold ? .bold : .medium)
            } else {
                Text("-")
                    .font(.subheadline)
                    .foregroundColor(.secondary)
            }
        }
    }
}
