import SwiftUI
import Charts

struct DashboardView: View {
    @StateObject private var viewModel = DashboardViewModel()
    
    var body: some View {
        NavigationView {
            ScrollView {
                VStack(spacing: 20) {
                    if viewModel.isLoading && viewModel.dashboardData == nil {
                        ProgressView("Đang tải dữ liệu học tập...")
                            .padding(.top, 100)
                    } else if let data = viewModel.dashboardData {
                        
                        // 1. Welcome Profile Header Card
                        HStack(spacing: 16) {
                            if let profile = viewModel.studentProfile {
                                Circle()
                                    .fill(LinearGradient(colors: [Color(hex: "00c6ff"), Color(hex: "0072ff")], startPoint: .top, endPoint: .bottom))
                                    .frame(width: 60, height: 60)
                                    .overlay(
                                        Text(String(profile.firstName.first ?? "S"))
                                            .font(.title)
                                            .fontWeight(.bold)
                                            .foregroundColor(.white)
                                    )
                                
                                VStack(alignment: .leading, spacing: 4) {
                                    Text("Chào mừng,")
                                        .font(.subheadline)
                                        .foregroundColor(.secondary)
                                    
                                    Text(profile.fullName)
                                        .font(.title3)
                                        .fontWeight(.bold)
                                    
                                    Text("Lớp: \(profile.classCode) | MSSV: \(profile.studentCode)")
                                        .font(.caption)
                                        .foregroundColor(.secondary)
                                }
                            }
                            Spacer()
                        }
                        .padding()
                        .background(Color(.secondarySystemBackground))
                        .cornerRadius(16)
                        
                        // 2. Statistics Grid
                        LazyVGrid(columns: [GridItem(.flexible()), GridItem(.flexible())], spacing: 16) {
                            
                            // GPA Card
                            VStack(spacing: 12) {
                                Text("GPA TÍCH LŨY")
                                    .font(.caption)
                                    .fontWeight(.bold)
                                    .foregroundColor(.secondary)
                                
                                ZStack {
                                    Circle()
                                        .stroke(Color.secondary.opacity(0.2), lineWidth: 8)
                                        .frame(width: 80, height: 80)
                                    
                                    Circle()
                                        .trim(from: 0.0, to: CGFloat(Double(truncating: data.cumulativeGPA as NSDecimalNumber) / 4.0))
                                        .stroke(
                                            AngularGradient(colors: [Color(hex: "00c6ff"), Color(hex: "0072ff")], center: .center),
                                            style: StrokeStyle(lineWidth: 8, lineCap: .round)
                                        )
                                        .rotationEffect(Angle(degrees: -90))
                                        .frame(width: 80, height: 80)
                                    
                                    Text(String(format: "%.2f", Double(truncating: data.cumulativeGPA as NSDecimalNumber)))
                                        .font(.title3)
                                        .fontWeight(.bold)
                                }
                                .padding(.vertical, 4)
                            }
                            .padding()
                            .frame(maxWidth: .infinity)
                            .background(Color(.secondarySystemBackground))
                            .cornerRadius(16)
                            
                            // Credits Card
                            VStack(alignment: .leading, spacing: 12) {
                                Text("TÍN CHỈ TÍCH LŨY")
                                    .font(.caption)
                                    .fontWeight(.bold)
                                    .foregroundColor(.secondary)
                                
                                Text("\(data.totalCreditsCompleted)")
                                    .font(.system(size: 40, weight: .bold, design: .rounded))
                                    .foregroundColor(Color(hex: "0072ff"))
                                
                                Text("Đã đăng ký: \(data.totalCreditsRegistered) TC")
                                    .font(.caption)
                                    .foregroundColor(.secondary)
                            }
                            .padding()
                            .frame(maxWidth: .infinity, alignment: .leading)
                            .background(Color(.secondarySystemBackground))
                            .cornerRadius(16)
                        }
                        
                        // Warning Notice (Only if warning exists)
                        if data.academicStatus != "Bình thường" {
                            HStack {
                                Image(systemName: "exclamationmark.triangle.fill")
                                    .foregroundColor(.red)
                                Text("Cảnh báo học vụ: GPA của bạn đang dưới mức an toàn (2.0)!")
                                    .font(.caption)
                                    .fontWeight(.bold)
                                    .foregroundColor(.red)
                            }
                            .padding()
                            .frame(maxWidth: .infinity, alignment: .leading)
                            .background(Color.red.opacity(0.1))
                            .cornerRadius(12)
                        }
                        
                        // 3. GPA Trend Chart
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Xu hướng GPA qua các học kỳ")
                                .font(.headline)
                            
                            if data.semestersGpa.isEmpty {
                                Text("Chưa có dữ liệu học kỳ.")
                                    .foregroundColor(.secondary)
                                    .padding()
                            } else {
                                Chart(data.semestersGpa) { sem in
                                    LineMark(
                                        x: .value("Học kỳ", sem.semesterCode),
                                        y: .value("GPA", Double(truncating: sem.semesterGPA as NSDecimalNumber))
                                    )
                                    .interpolationMethod(.catmullRom)
                                    .lineStyle(StrokeStyle(lineWidth: 3))
                                    .foregroundStyle(LinearGradient(colors: [Color(hex: "00c6ff"), Color(hex: "0072ff")], startPoint: .leading, endPoint: .trailing))
                                    
                                    PointMark(
                                        x: .value("Học kỳ", sem.semesterCode),
                                        y: .value("GPA", Double(truncating: sem.semesterGPA as NSDecimalNumber))
                                    )
                                    .foregroundStyle(Color(hex: "00f2fe"))
                                }
                                .frame(height: 180)
                                .padding(.top)
                            }
                        }
                        .padding()
                        .background(Color(.secondarySystemBackground))
                        .cornerRadius(16)
                        
                        // 4. Recent Grades List
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Kết quả học tập gần đây")
                                .font(.headline)
                            
                            ForEach(data.recentEnrollments) { grade in
                                HStack {
                                    VStack(alignment: .leading, spacing: 4) {
                                        Text(grade.courseName)
                                            .font(.subheadline)
                                            .fontWeight(.semibold)
                                            .lineLimit(1)
                                        
                                        Text("Mã lớp: \(grade.sectionCode) | \(grade.credits) TC")
                                            .font(.caption)
                                            .foregroundColor(.secondary)
                                    }
                                    Spacer()
                                    
                                    VStack(alignment: .trailing, spacing: 4) {
                                        Text(grade.letterGrade ?? "-")
                                            .font(.subheadline)
                                            .fontWeight(.bold)
                                            .foregroundColor(grade.letterGrade == "F" ? .red : .primary)
                                        
                                        Text(grade.overallGrade != nil ? String(format: "%.1f", Double(truncating: grade.overallGrade! as NSDecimalNumber)) : "-")
                                            .font(.caption)
                                            .foregroundColor(.secondary)
                                    }
                                }
                                .padding(.vertical, 8)
                                Divider()
                            }
                        }
                        .padding()
                        .background(Color(.secondarySystemBackground))
                        .cornerRadius(16)
                        
                    } else if let error = viewModel.errorMessage {
                        VStack(spacing: 16) {
                            Image(systemName: "wifi.exclamationmark")
                                .font(.largeTitle)
                                .foregroundColor(.secondary)
                            Text(error)
                                .font(.subheadline)
                                .foregroundColor(.secondary)
                                .multilineTextAlignment(.center)
                            
                            Button("Thử Lại") {
                                Task {
                                    await viewModel.fetchDashboard()
                                }
                            }
                            .buttonStyle(.borderedProminent)
                        }
                        .padding(.top, 100)
                    }
                }
                .padding()
            }
            .navigationTitle("Dashboard")
            .refreshable {
                await viewModel.fetchDashboard()
            }
            .onAppear {
                Task {
                    await viewModel.fetchDashboard()
                }
            }
        }
    }
}
