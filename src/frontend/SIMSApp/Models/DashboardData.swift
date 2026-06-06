import Foundation

struct DashboardResponseData: Codable {
    let cumulativeGPA: Decimal
    let totalCreditsRegistered: Int
    let totalCreditsCompleted: Int
    let academicStatus: String
    let semestersGpa: [SemesterGpaData]
    let recentEnrollments: [StudentGrade]
}

struct SemesterGpaData: Codable, Identifiable, Hashable {
    var id: Int { semesterID }
    let semesterID: Int
    let semesterCode: String
    let semesterName: String
    let semesterGPA: Decimal
    let creditsRegistered: Int
    let creditsCompleted: Int
}
