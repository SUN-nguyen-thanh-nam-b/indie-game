using Game.Voice;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class VoiceStatusHud : MonoBehaviour
    {
        LocalizedTextBindings bindings;
        Label label;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("voice-status");
            bindings = new LocalizedTextBindings();
            bindings.Bind(label, VoiceService.UnavailableKey);
            if (VoiceService.Instance != null)
            {
                VoiceService.Instance.StateChanged += OnStateChanged;
                OnStateChanged(VoiceService.Instance.State);
            }
            else
            {
                Show(true);
            }
        }

        void OnDisable()
        {
            if (VoiceService.Instance != null)
            {
                VoiceService.Instance.StateChanged -= OnStateChanged;
            }

            bindings.Dispose();
        }

        void OnStateChanged(VoiceState state)
        {
            var unavailable = state == VoiceState.Failed || (state == VoiceState.Connected && !VoiceService.Instance.HasMicrophone);
            Show(unavailable);
        }

        void Show(bool visible)
        {
            label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
