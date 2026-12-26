import Foundation

enum AppLanguage: String, CaseIterable {
    case system, chinese = "zh-Hans", english = "en"

    static func resolve(_ tag: String) -> AppLanguage {
        let lang = Locale.Language(identifier: tag)
        return lang.languageCode == "zh" && lang.script == "Hans" ? .chinese : .english
    }
    private static let preferred = resolve(Locale.preferredLanguages.first ?? "en")
    private static let translations: [String: String] = {
        guard let url = Bundle.main.url(forResource: "zh-Hans", withExtension: "json"),
              let data = try? Data(contentsOf: url) else { return [:] }
        return (try? JSONDecoder().decode([String: String].self, from: data)) ?? [:]
    }()

    func text(_ key: String) -> String {
        let active = self == .system ? Self.preferred : self
        return active == .chinese ? Self.translations[key] ?? key : key
    }
}
