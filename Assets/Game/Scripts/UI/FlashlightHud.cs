using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class FlashlightHud : MonoBehaviour
    {
        Label label;
        PlayerLife life;
        LocalizedTextBindings bindings;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("flashlight-hint");
            label.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            bindings.Bind(label, "hud.flashlight");
        }

        void OnDisable()
        {
            if (life != null)
            {
                life.Changed -= Show;
            }

            life = null;
            bindings?.Dispose();
        }

        void Update()
        {
            if (life != null)
            {
                return;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return;
            }

            life = player.GetComponent<PlayerLife>();
            life.Changed += Show;
            Show();
        }

        void Show()
        {
            label.style.display = life.IsAlive ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
