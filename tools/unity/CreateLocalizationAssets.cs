using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

public static class CreateLocalizationAssets
{
    const string Root = "Assets/Game/Localization";
    const string TableName = "UI";

    const string StringsFile = "tools/unity/localization/ui-strings.tsv";

    static List<(string key, string vi, string en)> ReadEntries()
    {
        var entries = new List<(string, string, string)>();
        var lines = File.ReadAllLines(StringsFile, System.Text.Encoding.UTF8);
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Length == 0)
            {
                continue;
            }

            var columns = lines[i].Split('\t');
            if (columns.Length != 3)
            {
                throw new InvalidDataException($"{StringsFile}:{i + 1} needs key, vi and en separated by tabs");
            }

            entries.Add((columns[0], columns[1], columns[2]));
        }

        return entries;
    }

    public static string Run()
    {
        Directory.CreateDirectory($"{Root}/Locales");
        Directory.CreateDirectory($"{Root}/Tables");

        var settings = LocalizationEditorSettings.ActiveLocalizationSettings;
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<LocalizationSettings>();
            AssetDatabase.CreateAsset(settings, $"{Root}/LocalizationSettings.asset");
            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
        }

        var locales = new List<Locale> { GetOrCreateLocale("vi"), GetOrCreateLocale("en") };

        var collection = LocalizationEditorSettings.GetStringTableCollection(TableName)
            ?? LocalizationEditorSettings.CreateStringTableCollection(TableName, $"{Root}/Tables", locales);

        var vi = (StringTable)collection.GetTable(new LocaleIdentifier("vi"));
        var en = (StringTable)collection.GetTable(new LocaleIdentifier("en"));
        foreach (var (key, viText, enText) in ReadEntries())
        {
            vi.AddEntry(key, viText);
            en.AddEntry(key, enText);
        }

        EditorUtility.SetDirty(vi);
        EditorUtility.SetDirty(en);
        EditorUtility.SetDirty(vi.SharedData);
        AssetDatabase.SaveAssets();
        return $"locales={LocalizationEditorSettings.GetLocales().Count} entries={vi.SharedData.Entries.Count}";
    }

    static Locale GetOrCreateLocale(string code)
    {
        var existing = LocalizationEditorSettings.GetLocale(code);
        if (existing != null)
        {
            return existing;
        }

        var locale = Locale.CreateLocale(code);
        AssetDatabase.CreateAsset(locale, $"{Root}/Locales/{locale.name} ({code}).asset");
        LocalizationEditorSettings.AddLocale(locale);
        return locale;
    }
}
