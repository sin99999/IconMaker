using System.IO;
using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class LanguageTests
{
    [Fact]
    public void SaveAndLoad_RoundTripKorean()
    {
        string path = Path.Combine(Path.GetTempPath(), "IconMakerTests", Guid.NewGuid().ToString("N"), "settings.json");
        var store = new LanguageStore(path);
        store.Save(UiLanguage.Korean);
        Assert.Equal(UiLanguage.Korean, new LanguageStore(path).Load());
    }

    [Fact]
    public void MissingFile_ReturnsJapanese()
    {
        string path = Path.Combine(Path.GetTempPath(), "IconMakerTests", Guid.NewGuid().ToString("N"), "missing.json");
        Assert.Equal(UiLanguage.Japanese, new LanguageStore(path).Load());
    }

    [Fact]
    public void English_FallsBackToJapaneseAppTitle()
    {
        UiStrings text = UiStrings.For(UiLanguage.English);
        Assert.Equal("IconMaker", text.AppTitle);
        Assert.Equal("File", text.FileMenu);
        Assert.False(string.IsNullOrEmpty(text.UnsavedMessage));
    }

    [Fact]
    public void French_And_TraditionalChinese_UseExpectedMenus()
    {
        UiStrings french = UiStrings.For(UiLanguage.French);
        Assert.Equal("Fichier", french.FileMenu);
        Assert.Equal("Langue", french.Language);
        Assert.Equal("fr", UiLanguages.ToStorage(UiLanguage.French));
        Assert.Equal(UiLanguage.French, UiLanguages.Parse("fr-FR"));

        UiStrings taiwan = UiStrings.For(UiLanguage.ChineseTraditional);
        Assert.Equal("檔案", taiwan.FileMenu);
        Assert.Equal("語言", taiwan.Language);
        Assert.Equal("zh-Hant", UiLanguages.ToStorage(UiLanguage.ChineseTraditional));
        Assert.Equal(UiLanguage.ChineseTraditional, UiLanguages.Parse("zh-TW"));
        Assert.Equal(UiLanguage.ChineseSimplified, UiLanguages.Parse("zh-CN"));
    }

    [Fact]
    public void German_UsesGermanMenus()
    {
        UiStrings text = UiStrings.For(UiLanguage.German);
        Assert.Equal("Datei", text.FileMenu);
        Assert.Equal("Sprache", text.Language);
        Assert.Equal("de", UiLanguages.ToStorage(UiLanguage.German));
        Assert.Equal(UiLanguage.German, UiLanguages.Parse("de-DE"));
    }

    [Fact]
    public void Portuguese_UsesPortugueseMenus()
    {
        UiStrings text = UiStrings.For(UiLanguage.Portuguese);
        Assert.Equal("Arquivo", text.FileMenu);
        Assert.Equal("Idioma", text.Language);
        Assert.Equal("pt", UiLanguages.ToStorage(UiLanguage.Portuguese));
        Assert.Equal(UiLanguage.Portuguese, UiLanguages.Parse("pt-BR"));
    }
}
