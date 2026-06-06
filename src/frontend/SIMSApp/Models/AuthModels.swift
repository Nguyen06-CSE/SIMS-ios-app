import Foundation

struct LoginResponse: Codable {
    let token: String
    let role: String // "Admin", "Lecturer", "Student"
    let studentID: Int?
    let lecturerID: Int?
    let username: String
    
    enum CodingKeys: String, CodingKey {
        case token, role, username
        case studentID = "studentID"
        case lecturerID = "lecturerID"
    }
}
