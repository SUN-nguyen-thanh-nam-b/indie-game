using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class WalkieHud : MonoBehaviour
    {
        Label label;
        PlayerWalkie walkie;
        LocalizedTextBindings bindings;
        WalkieStatus? shownStatus;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("walkie-status");
            label.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            if (walkie != null)
            {
                walkie.StatusChanged -= Show;
            }

            walkie = null;
            shownStatus = null;
            bindings?.Dispose();
        }

        void Update()
        {
            if (walkie != null)
            {
                return;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return;
            }

            walkie = player.GetComponent<PlayerWalkie>();
            walkie.StatusChanged += Show;
            Show();
        }

        void Show()
        {
            var status = walkie.Status;
            if (shownStatus == status)
            {
                return;
            }

            shownStatus = status;
            bindings?.Dispose();
            bindings = new LocalizedTextBindings();
            bindings.Bind(label, KeyFor(status));
            label.style.display = DisplayStyle.Flex;
        }

        static string KeyFor(WalkieStatus status)
        {
            return status switch
            {
                WalkieStatus.Talking => "hud.walkie_talking",
                WalkieStatus.Lost => "hud.walkie_lost",
                _ => "hud.walkie_ready",
            };
        }
    }
}
