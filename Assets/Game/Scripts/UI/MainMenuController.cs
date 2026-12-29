using Game.Core;
using Game.Net;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class MainMenuController : MonoBehaviour
    {
        const string ConnectingKey = "status.connecting";

        LocalizedTextBindings bindings;
        LocalizedString status;
        TextField codeField;
        Label statusLabel;
        Button createButton;
        Button joinButton;
        VisualElement characterRow;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            codeField = root.Q<TextField>("code");
            statusLabel = root.Q<Label>("status");
            createButton = root.Q<Button>("create");
            joinButton = root.Q<Button>("join");
            characterRow = root.Q("character");
            var languageButton = root.Q<Button>("language");
            var quitButton = root.Q<Button>("quit");

            bindings = new LocalizedTextBindings();
            bindings.Bind(root.Q<Label>("character-title"), "menu.character");
            bindings.Bind(createButton, "menu.create");
            bindings.Bind(joinButton, "menu.join");
            bindings.Bind(quitButton, "menu.quit");
            bindings.Bind("menu.code_placeholder", value => codeField.textEdition.placeholder = value);
            bindings.Bind("menu.language", value =>
                languageButton.text = $"{value}: {LanguageController.CurrentCode?.ToUpperInvariant()}");
            status = bindings.Bind(ConnectingKey, value => statusLabel.text = value);
            SetStatus(SessionService.Instance?.TakePendingStatusKey());

            _ = new CharacterPicker(root, () => PlayerPrefs.GetString(CharacterChoice.PlayerPrefsKey, ""), SaveCharacter);

            createButton.clicked += OnCreate;
            joinButton.clicked += OnJoin;
            languageButton.clicked += ToggleLanguage;
            quitButton.clicked += Application.Quit;

            if (SessionService.Instance != null)
            {
                SessionService.Instance.Failed += OnFailed;
            }
        }

        void OnDisable()
        {
            if (SessionService.Instance != null)
            {
                SessionService.Instance.Failed -= OnFailed;
            }

            bindings?.Dispose();
        }

        async void OnCreate()
        {
            SetBusy(true);
            await SessionService.Instance.CreateAsync();
            SetBusy(false);
        }

        async void OnJoin()
        {
            SetBusy(true);
            await SessionService.Instance.JoinAsync(codeField.value);
            SetBusy(false);
        }

        static void SaveCharacter(string id)
        {
            PlayerPrefs.SetString(CharacterChoice.PlayerPrefsKey, id);
            PlayerPrefs.Save();
        }

        void ToggleLanguage()
        {
            var next = LanguageController.CurrentCode == LanguagePreference.Vietnamese
                ? LanguagePreference.English
                : LanguagePreference.Vietnamese;
            LanguageController.SetLanguage(next);
        }

        void OnFailed(string key)
        {
            SetStatus(key);
        }

        void SetBusy(bool busy)
        {
            if (this == null)
            {
                return;
            }

            createButton.SetEnabled(!busy);
            joinButton.SetEnabled(!busy);
            characterRow.SetEnabled(!busy);
            if (busy)
            {
                SetStatus(ConnectingKey);
            }
        }

        void SetStatus(string key)
        {
            statusLabel.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key != null)
            {
                status.TableEntryReference = key;
            }
        }
    }
}
