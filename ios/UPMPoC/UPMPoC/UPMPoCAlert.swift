import UIKit

@objc public class UPMPoCAlert: NSObject {

    @objc public static func showAlert() {
        DispatchQueue.main.async {
            guard let rootVC = UIApplication.shared.keyWindow?.rootViewController else { return }

            var topVC = rootVC
            while let presented = topVC.presentedViewController {
                topVC = presented
            }

            let alert = UIAlertController(
                title: nil,
                message: "유니티 플러그인/UPM PoC입니다.",
                preferredStyle: .alert
            )
            alert.addAction(UIAlertAction(title: "확인", style: .default, handler: nil))
            topVC.present(alert, animated: true, completion: nil)
        }
    }
}
