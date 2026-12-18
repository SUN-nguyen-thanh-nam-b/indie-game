using Game.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class RoomCodeHud : MonoBehaviour
    {
        LocalizedTextBindings bindings;

        void OnEnable()
        {
            var label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("room-code");
            var session = SessionService.Instance?.Current;
            if (session == null || !session.IsHost)
            {
                label.style.display = DisplayStyle.None;
                return;
            }

            bindings = new LocalizedTextBindings();
            var text = bindings.Bind("status.room_code", value => label.text = value);
            text.Arguments = new object[] { session.Code };
            text.RefreshString();
        }

        void OnDisable()
        {
            bindings?.Dispose();
        }
    }
}
