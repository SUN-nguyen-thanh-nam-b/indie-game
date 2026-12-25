using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class StaminaHud : MonoBehaviour
    {
        static readonly Color Normal = new(0.88f, 0.84f, 0.75f);
        static readonly Color Spent = new(0.86f, 0.43f, 0.39f);

        VisualElement bar;
        VisualElement fill;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            bar = root.Q("stamina-bar");
            fill = root.Q("stamina-fill");
            bar.style.display = DisplayStyle.None;
        }

        void Update()
        {
            var network = NetworkManager.Singleton;
            var player = network != null ? network.LocalClient?.PlayerObject : null;
            var stamina = player != null ? player.GetComponent<PlayerStamina>() : null;
            if (stamina == null || stamina.Fraction >= 1f)
            {
                bar.style.display = DisplayStyle.None;
                return;
            }

            bar.style.display = DisplayStyle.Flex;
            fill.style.width = Length.Percent(stamina.Fraction * 100f);
            fill.style.backgroundColor = stamina.Exhausted ? Spent : Normal;
        }
    }
}
