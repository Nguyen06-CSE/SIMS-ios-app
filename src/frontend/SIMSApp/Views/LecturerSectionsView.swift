import SwiftUI

struct LecturerSectionsView: View {
    @StateObject private var viewModel = LecturerViewModel()
    
    var body: some View {
        NavigationView {
            VStack {
                if viewModel.isLoading && viewModel.sections.isEmpty {
                    ProgressView("Đang tải danh sách lớp học...")
                } else if viewModel.sections.isEmpty {
                    VStack(spacing: 16) {
                        Image(systemName: "folder.badge.minus")
                            .font(.system(size: 60))
                            .foregroundColor(.secondary)
                        Text("Chưa được phân công giảng dạy lớp nào.")
                            .foregroundColor(.secondary)
                    }
                } else {
                    List(viewModel.sections) { sec in
                        NavigationLink(destination: LecturerGradeEntryView(sectionID: sec.sectionID, sectionCode: sec.sectionCode)) {
                            VStack(alignment: .leading, spacing: 8) {
                                Text(sec.courseName)
                                    .font(.headline)
                                    .fontWeight(.bold)
                                
                                Text("Mã lớp: \(sec.sectionCode)")
                                    .font(.subheadline)
                                    .foregroundColor(.secondary)
                                
                                HStack(spacing: 16) {
                                    HStack(spacing: 4) {
                                        Image(systemName: "mappin.circle")
                                        Text(sec.room ?? "Chưa rõ phòng")
                                    }
                                    
                                    HStack(spacing: 4) {
                                        Image(systemName: "person.3")
                                        Text("\(sec.enrolledCount)/\(sec.maxStudents) SV")
                                    }
                                    
                                    HStack(spacing: 4) {
                                        Image(systemName: "book")
                                        Text("\(sec.credits) Tín chỉ")
                                    }
                                }
                                .font(.caption)
                                .foregroundColor(.secondary)
                            }
                            .padding(.vertical, 4)
                        }
                    }
                    .listStyle(.plain)
                    .refreshable {
                        await loadSections()
                    }
                }
            }
            .navigationTitle("Lớp Giảng Dạy")
            .onAppear {
                Task {
                    await loadSections()
                }
            }
        }
    }
    
    private func loadSections() async {
        let lecturerID = UserDefaults.standard.integer(forKey: "lecturer_id")
        if lecturerID > 0 {
            await viewModel.fetchSections(lecturerId: lecturerID)
        }
    }
}
