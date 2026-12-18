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

    static readonly (string key, string vi, string en)[] Entries =
    {
        ("menu.create", "Tạo phòng", "Create room"),
        ("menu.join", "Vào phòng", "Join room"),
        ("menu.code_placeholder", "Nhập mã phòng", "Enter room code"),
        ("menu.language", "Ngôn ngữ", "Language"),
        ("menu.quit", "Thoát", "Quit"),
        ("status.connecting", "Đang kết nối…", "Connecting…"),
        ("status.room_code", "Mã phòng: {0}", "Room code: {0}"),
        ("status.join_failed", "Không vào được phòng. Kiểm tra lại mã.", "Could not join. Check the code."),
        ("status.create_failed", "Không tạo được phòng. Thử lại sau.", "Could not create a room. Try again later."),
        ("status.host_left", "Host đã thoát.", "The host has left."),
        ("status.voice_unavailable", "Voice không khả dụng", "Voice unavailable"),
        ("hud.walkie_ready", "Bộ đàm: giữ V để nói", "Walkie: hold V to talk"),
        ("hud.walkie_talking", "Đang nói qua bộ đàm", "Talking on walkie"),
        ("hud.walkie_lost", "Mất bộ đàm", "Walkie lost"),
        ("hud.door_open", "E: Mở cửa", "E: Open door"),
        ("hud.door_sealed", "Cửa không mở được", "The door won't open"),
    };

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
        foreach (var (key, viText, enText) in Entries)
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
