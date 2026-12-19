using Game.Core;
using Game.Haunt;
using Game.Net;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HauntResultHud : MonoBehaviour
    {
        VisualElement panel;
        Label title;
        Button leave;
        LocalizedTextBindings bindings;
        HauntWinner shownWinner;
        bool leaving;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("result-panel");
            title = root.Q<Label>("result-title");
            leave = root.Q<Button>("result-leave");
            panel.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            bindings.Bind(leave, HauntText.LeaveKey);
            leave.clicked += Leave;
        }

        void OnDisable()
        {
            leave.clicked -= Leave;
            bindings?.Dispose();
        }

        void Update()
        {
            var haunt = HauntNetwork.Instance;
            if (haunt == null || haunt.Phase != HauntPhase.Ended || haunt.Winner == shownWinner)
            {
                return;
            }

            shownWinner = haunt.Winner;
            bindings.Bind(title, HauntText.WinnerKey(haunt.Winner));
            panel.style.display = DisplayStyle.Flex;
            ReleasePlayer();
        }

        static void ReleasePlayer()
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            if (player != null && player.TryGetComponent<FirstPersonController>(out var controller))
            {
                controller.enabled = false;
            }

            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }

        async void Leave()
        {
            if (leaving || SessionService.Instance == null)
            {
                return;
            }

            leaving = true;
            await SessionService.Instance.LeaveAsync();
        }
    }
}
