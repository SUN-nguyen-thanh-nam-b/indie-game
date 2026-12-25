using System.Collections.Generic;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HitPopupHud : MonoBehaviour
    {
        const float LifeSeconds = 1f;
        const float RiseMeters = 0.6f;
        const float MaxDistance = 14f;

        static readonly Color HitColor = new(0.95f, 0.3f, 0.25f);
        static readonly Color MissColor = new(0.85f, 0.85f, 0.85f);

        sealed class Popup
        {
            public Label Label;
            public Vector3 Origin;
            public float Age;
        }

        readonly List<Popup> popups = new();
        VisualElement root;
        LocalizedTextBindings bindings;
        string missText = "Miss";
        string shieldedText = "Shielded";
        string noEffectText = "No effect";
        Camera eyes;

        void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            bindings = new LocalizedTextBindings();
            bindings.Bind("combat.miss", value => missText = value);
            bindings.Bind("combat.shielded", value => shieldedText = value);
            bindings.Bind("combat.no_effect", value => noEffectText = value);
            HitPopup.Shown += OnShown;
        }

        void OnDisable()
        {
            HitPopup.Shown -= OnShown;
            bindings?.Dispose();
            foreach (var popup in popups)
            {
                popup.Label.RemoveFromHierarchy();
            }

            popups.Clear();
        }

        void OnShown(Vector3 position, int damage)
        {
            var label = new Label(TextFor(damage)) { pickingMode = PickingMode.Ignore };
            label.style.position = Position.Absolute;
            label.style.fontSize = 30;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.color = damage > 0 ? HitColor : MissColor;
            label.style.display = DisplayStyle.None;
            root.Add(label);
            popups.Add(new Popup { Label = label, Origin = position });
        }

        string TextFor(int damage) => damage switch
        {
            > 0 => $"-{damage}",
            HitPopup.Shielded => shieldedText,
            HitPopup.NoEffect => noEffectText,
            _ => missText,
        };

        void Update()
        {
            var camera = LocalCamera();
            for (var i = popups.Count - 1; i >= 0; i--)
            {
                var popup = popups[i];
                popup.Age += Time.deltaTime;
                if (popup.Age >= LifeSeconds)
                {
                    popup.Label.RemoveFromHierarchy();
                    popups.RemoveAt(i);
                    continue;
                }

                Place(popup, camera);
            }
        }

        Camera LocalCamera()
        {
            if (eyes != null)
            {
                return eyes;
            }

            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            eyes = player != null ? player.GetComponentInChildren<Camera>() : null;
            return eyes;
        }

        void Place(Popup popup, Camera camera)
        {
            var t = popup.Age / LifeSeconds;
            var world = popup.Origin + Vector3.up * (RiseMeters * t);
            var visible = camera != null
                && Vector3.Distance(camera.transform.position, world) <= MaxDistance
                && PopupSight.Clear(camera.transform.position, popup.Origin);
            var screen = visible ? camera.WorldToScreenPoint(world) : Vector3.zero;
            if (!visible || screen.z <= 0f || root.panel == null)
            {
                popup.Label.style.display = DisplayStyle.None;
                return;
            }

            var panel = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
            popup.Label.style.display = DisplayStyle.Flex;
            popup.Label.style.left = panel.x;
            popup.Label.style.top = panel.y;
            popup.Label.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            popup.Label.style.opacity = 1f - t * t;
        }
    }
}
