using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HauntStatusHud : MonoBehaviour
    {
        const float RefreshSeconds = 0.25f;

        Label label;
        float nextRefresh;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("haunt-status");
            label.style.display = DisplayStyle.None;
        }

        void Update()
        {
            if (Time.unscaledTime < nextRefresh)
            {
                return;
            }

            nextRefresh = Time.unscaledTime + RefreshSeconds;
            var text = Compose();
            label.text = text;
            label.style.display = text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        static string Compose()
        {
            var haunt = HauntNetwork.Instance;
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            if (haunt == null || haunt.Phase != HauntPhase.Haunt || player == null || haunt.ActiveScenario is not IHauntStatus status)
            {
                return "";
            }

            return string.Join("\n", status.StatusFor(player.GetComponent<PlayerLife>()).Select(Localize));
        }

        static string Localize(StatusLine line)
        {
            var database = LocalizationSettings.StringDatabase;
            var args = line.Args.Select(arg => arg is string text && text.StartsWith(HauntAnnouncer.AreaPrefix)
                ? database.GetLocalizedString(LocalizedTextBindings.Table, text)
                : arg).ToArray();
            return database.GetLocalizedString(LocalizedTextBindings.Table, line.Key, args);
        }
    }
}
