import Foundation

enum NetworkError: LocalizedError {
    case invalidURL
    case invalidResponse
    case unauthorized
    case forbidden
    case badRequest(String)
    case serverError(String)
    case decodingError(Error)
    case unknown(Error)
    
    var errorDescription: String? {
        switch self {
        case .invalidURL:
            return "Đường dẫn URL không hợp lệ."
        case .invalidResponse:
            return "Phản hồi từ máy chủ không hợp lệ."
        case .unauthorized:
            return "Phiên làm việc hết hạn, vui lòng đăng nhập lại."
        case .forbidden:
            return "Tài khoản của bạn không có quyền thực hiện chức năng này."
        case .badRequest(let reason):
            return reason
        case .serverError(let reason):
            return reason
        case .decodingError(let error):
            return "Lỗi phân tích dữ liệu: \(error.localizedDescription)"
        case .unknown(let error):
            return error.localizedDescription
        }
    }
}

// Custom Standard API Wrapper Envelope matching Backend
struct ApiResponseEnvelope<T: Codable>: Codable {
    let success: Bool
    let data: T?
    let errors: ApiErrorDetail?
    let message: String
}

struct ApiErrorDetail: Codable {
    let code: String?
    let reason: String?
}

class NetworkService {
    static let shared = NetworkService()
    
    // IP của máy Mac chạy API (sử dụng localhost khi chạy Simulator)
    private let baseURL = "http://192.168.101.16:5042/api/v1"
    
    private init() {}
    
    func request<T: Codable>(
        endpoint: String,
        method: String = "GET",
        body: Data? = nil
    ) async throws -> T {
        guard let url = URL(string: "\(baseURL)/\(endpoint)") else {
            throw NetworkError.invalidURL
        }
        
        var request = URLRequest(url: url)
        request.httpMethod = method
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        
        // Tự động đính kèm Token từ Keychain nếu có
        if let token = KeychainHelper.shared.getToken() {
            request.setValue("Bearer \(token)", forHTTPHeaderField: "Authorization")
        }
        
        if let body = body {
            request.httpBody = body
        }
        
        let (data, response) = try await URLSession.shared.data(for: request)
        
        guard let httpResponse = response as? HTTPURLResponse else {
            throw NetworkError.invalidResponse
        }
        
        // Configure Custom JSON Decoder
        let decoder = JSONDecoder()
        let dateFormatter = DateFormatter()
        dateFormatter.dateFormat = "yyyy-MM-dd'T'HH:mm:ss"
        decoder.dateDecodingStrategy = .custom { decoder -> Date in
            let container = try decoder.singleValueContainer()
            let dateStr = try container.decode(String.self)
            
            // Try ISO8601 or ISO8601 without fractional seconds
            if let date = dateFormatter.date(from: dateStr) {
                return date
            }
            
            let simpleFormatter = DateFormatter()
            simpleFormatter.dateFormat = "yyyy-MM-dd"
            if let date = simpleFormatter.date(from: dateStr) {
                return date
            }
            
            throw DecodingError.dataCorruptedError(in: container, debugDescription: "Cannot decode date string \(dateStr)")
        }
        
        switch httpResponse.statusCode {
        case 200...299:
            do {
                let envelope = try decoder.decode(ApiResponseEnvelope<T>.self, from: data)
                if envelope.success, let val = envelope.data {
                    return val
                } else {
                    throw NetworkError.badRequest(envelope.errors?.reason ?? envelope.message)
                }
            } catch {
                throw NetworkError.decodingError(error)
            }
            
        case 401:
            throw NetworkError.unauthorized
        case 403:
            throw NetworkError.forbidden
        case 400:
            let envelope = try? decoder.decode(ApiResponseEnvelope<T>.self, from: data)
            throw NetworkError.badRequest(envelope?.errors?.reason ?? "Yêu cầu không hợp lệ.")
        case 500:
            let envelope = try? decoder.decode(ApiResponseEnvelope<T>.self, from: data)
            throw NetworkError.serverError(envelope?.errors?.reason ?? "Lỗi máy chủ.")
        default:
            throw NetworkError.invalidResponse
        }
    }
}
