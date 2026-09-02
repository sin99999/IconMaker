namespace IconMaker.Core;

public enum UiLanguage
{
    Japanese,
    English,
    Spanish,
    Portuguese,
    German,
    French,
    Russian,
    ChineseSimplified,
    ChineseTraditional,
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
        UiLanguage.French,
        UiLanguage.Russian,
        UiLanguage.ChineseSimplified,
        UiLanguage.ChineseTraditional,
        UiLanguage.Korean
    ];

    public static string ToStorage(UiLanguage language) => language switch
    {
        UiLanguage.English => "en",
        UiLanguage.Spanish => "es",
        UiLanguage.Portuguese => "pt",
        UiLanguage.German => "de",
        UiLanguage.French => "fr",
        UiLanguage.Russian => "ru",
        UiLanguage.ChineseSimplified => "zh-Hans",
        UiLanguage.ChineseTraditional => "zh-Hant",
        UiLanguage.Korean => "ko",
        _ => "ja"
    };

    public static string NativeName(UiLanguage language) => language switch
    {
        UiLanguage.English => "English",
        UiLanguage.Spanish => "Español",
        UiLanguage.Portuguese => "Português",
        UiLanguage.German => "Deutsch",
        UiLanguage.French => "Français",
        UiLanguage.Russian => "Русский",
        UiLanguage.ChineseSimplified => "简体中文",
        UiLanguage.ChineseTraditional => "繁體中文",
        UiLanguage.Korean => "한국어",
        _ => "日本語"
    };

    public static UiLanguage Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return UiLanguage.Japanese;
        }

        var key = text.Trim().ToLowerInvariant();
        if (key.StartsWith("zh-hant", StringComparison.Ordinal)
            || key is "zh-tw" or "zh-hk" or "zh-mo")
        {
            return UiLanguage.ChineseTraditional;
        }

        return key switch
        {
            "en" or "english" => UiLanguage.English,
            "es" or "spanish" or "español" => UiLanguage.Spanish,
            "pt" or "pt-br" or "pt-pt" or "portuguese" or "português" => UiLanguage.Portuguese,
            "de" or "de-de" or "de-at" or "de-ch" or "german" or "deutsch" => UiLanguage.German,
            "fr" or "fr-fr" or "fr-ca" or "french" or "français" => UiLanguage.French,
            "ru" or "russian" => UiLanguage.Russian,
            "zh" or "zh-hans" or "zh-cn" or "chinese" => UiLanguage.ChineseSimplified,
            "ko" or "korean" => UiLanguage.Korean,
            _ => UiLanguage.Japanese
        };
    }
}
