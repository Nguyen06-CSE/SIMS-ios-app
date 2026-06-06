import Foundation

struct StudentGrade: Codable, Identifiable, Hashable {
    var id: Int { enrollmentID }
    let enrollmentID: Int
    let sectionID: Int
    let sectionCode: String
    let courseCode: String
    let courseName: String
    let credits: Int
    let semesterName: String
    let midtermGrade: Decimal?
    let finalGrade: Decimal?
    let overallGrade: Decimal?
    let gradePoint: Decimal?
    let letterGrade: String?
    let status: String
}

struct LecturerStudentGrade: Codable, Identifiable, Hashable {
    var id: Int { enrollmentID }
    let enrollmentID: Int
    let studentID: Int
    let studentCode: String
    let studentName: String
    var midtermGrade: Decimal?
    var finalGrade: Decimal?
    let overallGrade: Decimal?
    let gradePoint: Decimal?
    let letterGrade: String?
    let status: String
}
