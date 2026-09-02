namespace IconMaker.Core;

public enum UiLanguage
{
    Japanese,
    English,
    Spanish,
    Portuguese,
    German,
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
        UiLanguage.Portuguese,
        UiLanguage.German,
        UiLanguage.Russian,
        UiLanguage.ChineseSimplified,
        UiLanguage.Korean
    ];

    public static string ToStorage(UiLanguage language) => language switch
    {
        UiLanguage.English => "en",
        UiLanguage.Spanish => "es",
        UiLanguage.Portuguese => "pt",
        UiLanguage.German => "de",
        UiLanguage.Russian => "ru",
        UiLanguage.ChineseSimplified => "zh-Hans",
        UiLanguage.Korean => "ko",
        _ => "ja"
    };

    public static string NativeName(UiLanguage language) => language switch
    {
        UiLanguage.English => "English",
        UiLanguage.Spanish => "Español",
        UiLanguage.Portuguese => "Português",
        UiLanguage.German => "Deutsch",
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
            "pt" or "pt-br" or "pt-pt" or "portuguese" or "português" => UiLanguage.Portuguese,
            "de" or "de-de" or "de-at" or "de-ch" or "german" or "deutsch" => UiLanguage.German,
            "ru" or "russian" => UiLanguage.Russian,
            "zh" or "zh-hans" or "zh-cn" or "chinese" => UiLanguage.ChineseSimplified,
            "ko" or "korean" => UiLanguage.Korean,
            _ => UiLanguage.Japanese
        };
    }
}
