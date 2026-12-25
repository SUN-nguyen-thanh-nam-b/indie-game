using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class ReturnWaitHud : MonoBehaviour
    {
        VisualElement overlay;
        Label text;
        LocalizedTextBindings bindings;
        LocalizedString waitText;
        string boundKey;
        int shownSeconds = -1;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            overlay = root.Q("return-wait");
            text = root.Q<Label>("return-wait-text");
            overlay.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            bindings?.Dispose();
            boundKey = null;
            shownSeconds = -1;
        }

        void Update()
        {
            var network = NetworkManager.Singleton;
            var player = network != null ? network.LocalClient?.PlayerObject : null;
            var life = player != null ? player.GetComponent<PlayerLife>() : null;
            if (life == null || !life.AwaitingReturn.Value)
            {
                overlay.style.display = DisplayStyle.None;
                shownSeconds = -1;
                return;
            }

            BindTo(HauntText.ReturnKey(HauntNetwork.Instance != null ? HauntNetwork.Instance.ScenarioId : null));
            var seconds = ReturnWait.SecondsLeft(network.ServerTime.Time, life.ReturnAt.Value);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                waitText.Arguments = new object[] { seconds };
                waitText.RefreshString();
            }

            overlay.style.display = DisplayStyle.Flex;
        }

        void BindTo(string key)
        {
            if (key == boundKey)
            {
                return;
            }

            bindings?.Dispose();
            bindings = new LocalizedTextBindings();
            waitText = bindings.Bind(key, value => text.text = value);
            waitText.Arguments = new object[] { 0 };
            boundKey = key;
            shownSeconds = -1;
        }
    }
}
