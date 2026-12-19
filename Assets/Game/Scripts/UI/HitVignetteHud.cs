using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HitVignetteHud : MonoBehaviour
    {
        const float ShowSeconds = 0.3f;

        VisualElement vignette;
        HitFlash localFlash;
        float hideAt;

        void OnEnable()
        {
            vignette = GetComponent<UIDocument>().rootVisualElement.Q("hit-vignette");
            vignette.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            if (localFlash != null)
            {
                localFlash.Flashed -= Show;
            }

            localFlash = null;
        }

        void Update()
        {
            if (localFlash == null && FindLocalFlash() is { } flash)
            {
                localFlash = flash;
                localFlash.Flashed += Show;
            }

            if (hideAt > 0f && Time.time >= hideAt)
            {
                hideAt = 0f;
                vignette.style.display = DisplayStyle.None;
            }
        }

        void Show()
        {
            hideAt = Time.time + ShowSeconds;
            vignette.style.display = DisplayStyle.Flex;
        }

        static HitFlash FindLocalFlash()
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            return player != null && player.TryGetComponent<HitFlash>(out var flash) ? flash : null;
        }
    }
}
