import Foundation

struct Student: Codable, Identifiable, Hashable {
    var id: Int { studentID }
    
    let studentID: Int
    let studentCode: String
    let firstName: String
    let lastName: String
    let dateOfBirth: Date
    let gender: String
    let email: String
    let phone: String?
    let address: String?
    let enrollmentDate: Date
    let status: String
    let classID: Int
    let classCode: String
    let className: String
    let avatarURL: String?
    
    var fullName: String {
        return "\(lastName) \(firstName)"
    }
}
