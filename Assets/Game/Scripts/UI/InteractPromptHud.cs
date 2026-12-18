using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class InteractPromptHud : MonoBehaviour
    {
        Label label;
        PlayerInteractor interactor;
        LocalizedTextBindings bindings;
        string shownKey;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("interact-prompt");
            label.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            if (interactor != null)
            {
                interactor.TargetChanged -= Show;
            }

            interactor = null;
            shownKey = null;
            bindings?.Dispose();
            bindings = null;
        }

        void Update()
        {
            if (interactor != null)
            {
                return;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return;
            }

            interactor = player.GetComponent<PlayerInteractor>();
            interactor.TargetChanged += Show;
            Show();
        }

        void Show()
        {
            var key = interactor.TargetPromptKey;
            if (key == shownKey)
            {
                return;
            }

            shownKey = key;
            bindings?.Dispose();
            bindings = null;
            if (key == null)
            {
                label.style.display = DisplayStyle.None;
                return;
            }

            bindings = new LocalizedTextBindings();
            bindings.Bind(label, key);
            label.style.display = DisplayStyle.Flex;
        }
    }
}
