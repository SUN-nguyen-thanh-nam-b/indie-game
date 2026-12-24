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
        Label ending;
        Button leave;
        LocalizedTextBindings bindings;
        HauntWinner shownWinner;
        bool leaving;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("result-panel");
            title = root.Q<Label>("result-title");
            ending = root.Q<Label>("result-ending");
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
            var endingKey = HauntText.EndingKey(haunt.ScenarioId, haunt.Winner);
            if (endingKey != null)
            {
                bindings.Bind(ending, endingKey);
            }

            ending.style.display = endingKey != null ? DisplayStyle.Flex : DisplayStyle.None;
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
