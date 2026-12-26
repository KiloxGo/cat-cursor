using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

static class Localization
{
    public const string SystemDefault = "system", Chinese = "zh-Hans", English = "en";
    static readonly Dictionary<string, string> translations = Load();

    static Dictionary<string, string> Load()
    {
        using (var stream = typeof(Localization).Assembly.GetManifestResourceStream("zh-Hans.json"))
        {
            if (stream == null) return new Dictionary<string, string>();
            using (var reader = new StreamReader(stream))
                return new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(reader.ReadToEnd());
        }
    }

    public static string Resolve(string tag)
    {
        switch (tag.ToLowerInvariant())
        {
            case "zh": case "zh-cn": case "zh-sg": case "zh-chs": case "zh-hans": return Chinese;
            default: return tag.StartsWith("zh-Hans-", StringComparison.OrdinalIgnoreCase) ? Chinese : English;
        }
    }

    public static string Text(string language, string key)
    {
        if (language == SystemDefault) language = Resolve(CultureInfo.CurrentUICulture.Name);
        return language == Chinese && translations.TryGetValue(key, out var value) ? value : key;
    }
}
