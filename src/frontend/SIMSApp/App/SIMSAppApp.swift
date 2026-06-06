import SwiftUI

@main
struct SIMSAppApp: App {
    @StateObject private var authViewModel = LoginViewModel()
    
    var body: some Scene {
        WindowGroup {
            Group {
                if authViewModel.isLoggedIn {
                    MainTabView()
                } else {
                    LoginView()
                }
            }
            .environmentObject(authViewModel)
            .preferredColorScheme(.dark) // Force dark mode for premium aesthetics
        }
    }
}
