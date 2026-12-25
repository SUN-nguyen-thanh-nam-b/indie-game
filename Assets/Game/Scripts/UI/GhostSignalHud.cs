using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class GhostSignalHud : MonoBehaviour
    {
        Label label;
        LocalizedTextBindings bindings;
        LocalizedString ready;
        LocalizedString wait;
        int shown = int.MinValue;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("ghost-signal");
            label.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            ready = bindings.Bind(HauntText.GhostSignalKey, value => { if (shown == 0) label.text = value; });
            wait = bindings.Bind(HauntText.GhostSignalWaitKey, value => { if (shown > 0) label.text = value; });
            wait.Arguments = new object[] { 0 };
        }

        void OnDisable()
        {
            bindings?.Dispose();
            shown = int.MinValue;
        }

        void Update()
        {
            var network = NetworkManager.Singleton;
            var player = network != null ? network.LocalClient?.PlayerObject : null;
            var life = player != null ? player.GetComponent<PlayerLife>() : null;
            var signal = player != null ? player.GetComponent<GhostSignal>() : null;
            if (life == null || signal == null || !life.IsGhost.Value || life.AwaitingReturn.Value)
            {
                label.style.display = DisplayStyle.None;
                shown = int.MinValue;
                return;
            }

            var seconds = GhostSignalRules.SecondsLeft(network.ServerTime.Time, signal.LastAt.Value);
            if (seconds != shown)
            {
                shown = seconds;
                var text = seconds > 0 ? wait : ready;
                if (seconds > 0)
                {
                    wait.Arguments = new object[] { seconds };
                }

                text.RefreshString();
            }

            label.style.display = DisplayStyle.Flex;
        }
    }
}
