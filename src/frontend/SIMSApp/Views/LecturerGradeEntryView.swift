import SwiftUI

struct LecturerGradeEntryView: View {
    let sectionID: Int
    let sectionCode: String
    
    @StateObject private var viewModel = LecturerViewModel()
    
    var body: some View {
        VStack {
            if viewModel.isLoading && viewModel.studentGrades.isEmpty {
                ProgressView("Đang tải danh sách sinh viên...")
                    .padding()
            } else {
                if let success = viewModel.successMessage {
                    Text(success)
                        .font(.caption)
                        .foregroundColor(.green)
                        .padding()
                        .frame(maxWidth: .infinity)
                        .background(Color.green.opacity(0.1))
                }
                
                if let error = viewModel.errorMessage {
                    Text(error)
                        .font(.caption)
                        .foregroundColor(.red)
                        .padding()
                        .frame(maxWidth: .infinity)
                        .background(Color.red.opacity(0.1))
                }
                
                List {
                    ForEach($viewModel.studentGrades) { $grade in
                        GradeInputRow(grade: $grade)
                    }
                }
                .listStyle(.plain)
            }
        }
        .navigationTitle(sectionCode)
        .navigationBarTitleDisplayMode(.inline)
        .navigationBarItems(trailing:
            Button(action: {
                Task {
                    await viewModel.submitGrades(sectionId: sectionID)
                }
            }) {
                if viewModel.isLoading {
                    ProgressView()
                } else {
                    Text("Lưu Điểm")
                        .fontWeight(.bold)
                }
            }
            .disabled(viewModel.isLoading)
        )
        .onAppear {
            Task {
                await viewModel.fetchStudentGrades(sectionId: sectionID)
            }
        }
    }
}

// Row component for editing grades of a single student
struct GradeInputRow: View {
    @Binding var grade: LecturerStudentGrade
    
    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack {
                Text(grade.studentName)
                    .font(.subheadline)
                    .fontWeight(.bold)
                Spacer()
                Text(grade.studentCode)
                    .font(.caption)
                    .foregroundColor(.secondary)
            }
            
            HStack(spacing: 16) {
                // Midterm Input
                HStack(spacing: 4) {
                    Text("Quá trình:")
                        .font(.caption)
                        .foregroundColor(.secondary)
                    
                    TextField("-", text: Binding(
                        get: { grade.midtermGrade != nil ? "\(grade.midtermGrade!)" : "" },
                        set: {
                            if $0.isEmpty {
                                grade.midtermGrade = nil
                            } else if let decVal = Decimal(string: $0) {
                                grade.midtermGrade = decVal
                            }
                        }
                    ))
                    .frame(width: 45)
                    .multilineTextAlignment(.center)
                    .textFieldStyle(.roundedBorder)
                    .keyboardType(.decimalPad)
                }
                
                // Final Input
                HStack(spacing: 4) {
                    Text("Cuối kỳ:")
                        .font(.caption)
                        .foregroundColor(.secondary)
                    
                    TextField("-", text: Binding(
                        get: { grade.finalGrade != nil ? "\(grade.finalGrade!)" : "" },
                        set: {
                            if $0.isEmpty {
                                grade.finalGrade = nil
                            } else if let decVal = Decimal(string: $0) {
                                grade.finalGrade = decVal
                            }
                        }
                    ))
                    .frame(width: 45)
                    .multilineTextAlignment(.center)
                    .textFieldStyle(.roundedBorder)
                    .keyboardType(.decimalPad)
                }
                
                Spacer()
                
                // Result Display
                if let overall = grade.overallGrade {
                    VStack(alignment: .trailing, spacing: 2) {
                        Text("Tổng: \(String(format: "%.1f", Double(truncating: overall as NSDecimalNumber)))")
                            .font(.caption)
                            .fontWeight(.bold)
                            .foregroundColor(Color(hex: "0072ff"))
                        
                        Text("Điểm chữ: \(grade.letterGrade ?? "-")")
                            .font(.caption2)
                            .foregroundColor(.secondary)
                    }
                }
            }
        }
        .padding(.vertical, 6)
    }
}
