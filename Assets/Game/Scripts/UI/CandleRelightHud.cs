using Game.Core;
using Game.Haunt;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class CandleRelightHud : MonoBehaviour
    {
        const string RelightKey = "hud.candle_relight";

        Label label;
        LocalizedTextBindings bindings;
        LocalizedString relightText;
        int shownSeconds = -1;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("candle-relight");
            bindings = new LocalizedTextBindings();
            relightText = bindings.Bind(RelightKey, value => label.text = value);
            relightText.Arguments = new object[] { 0 };
            label.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            bindings?.Dispose();
            shownSeconds = -1;
        }

        void Update()
        {
            var haunt = HauntNetwork.Instance;
            var seance = haunt != null ? haunt.GetComponent<LastSeanceScenario>() : null;
            if (seance == null || !seance.IsActive || seance.RelightAt.Value <= 0)
            {
                label.style.display = DisplayStyle.None;
                return;
            }

            var seconds = ReturnWait.SecondsLeft(NetworkManager.Singleton.ServerTime.Time, seance.RelightAt.Value);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                relightText.Arguments = new object[] { seconds };
                relightText.RefreshString();
            }

            label.style.display = DisplayStyle.Flex;
        }
    }
}
