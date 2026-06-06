import Foundation

struct Course: Codable, Identifiable, Hashable {
    var id: Int { courseID }
    let courseID: Int
    let courseCode: String
    let courseName: String
    let credits: Int
    let departmentID: Int
    let departmentName: String
}

struct CourseSection: Codable, Identifiable, Hashable {
    var id: Int { sectionID }
    let sectionID: Int
    let sectionCode: String
    let courseID: Int
    let courseCode: String
    let courseName: String
    let credits: Int
    let semesterID: Int
    let semesterName: String
    let lecturerID: Int
    let lecturerName: String
    let room: String?
    let maxStudents: Int
    let enrolledCount: Int
}
