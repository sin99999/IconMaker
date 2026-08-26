namespace IconMaker.Core;

public enum UiLanguage
{
    Japanese,
    English,
    Spanish,
    Russian,
    ChineseSimplified,
    Korean
}

public static class UiLanguages
{
    public static readonly UiLanguage[] All =
    [
        UiLanguage.Japanese,
        UiLanguage.English,
        UiLanguage.Spanish,
        UiLanguage.Russian,
        UiLanguage.ChineseSimplified,
        UiLanguage.Korean
    ];

    public static string ToStorage(UiLanguage language) => language switch
    {
        UiLanguage.English => "en",
        UiLanguage.Spanish => "es",
        UiLanguage.Russian => "ru",
        UiLanguage.ChineseSimplified => "zh-Hans",
        UiLanguage.Korean => "ko",
        _ => "ja"
    };

    public static string NativeName(UiLanguage language) => language switch
    {
        UiLanguage.English => "English",
        UiLanguage.Spanish => "Español",
        UiLanguage.Russian => "Русский",
        UiLanguage.ChineseSimplified => "简体中文",
        UiLanguage.Korean => "한국어",
        _ => "日本語"
    };

    public static UiLanguage Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return UiLanguage.Japanese;
        }

        return text.Trim().ToLowerInvariant() switch
        {
            "en" or "english" => UiLanguage.English,
            "es" or "spanish" or "español" => UiLanguage.Spanish,
            "ru" or "russian" => UiLanguage.Russian,
            "zh" or "zh-hans" or "zh-cn" or "chinese" => UiLanguage.ChineseSimplified,
            "ko" or "korean" => UiLanguage.Korean,
            _ => UiLanguage.Japanese
        };
    }
}
