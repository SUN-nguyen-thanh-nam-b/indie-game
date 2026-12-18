using Game.Exploration;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class OmenCountHud : MonoBehaviour
    {
        Label label;
        ExplorationNetwork exploration;
        LocalizedTextBindings bindings;
        LocalizedString text;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("omen-count");
            label.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            text = bindings.Bind("hud.omen_count", value => label.text = value);
            text.Arguments = new object[] { 0 };
        }

        void OnDisable()
        {
            if (exploration != null)
            {
                exploration.OmensChanged -= Show;
            }

            exploration = null;
            bindings?.Dispose();
        }

        void Update()
        {
            if (exploration != null || ExplorationNetwork.Instance == null)
            {
                return;
            }

            exploration = ExplorationNetwork.Instance;
            exploration.OmensChanged += Show;
            Show();
        }

        void Show()
        {
            var count = exploration.OmenCount;
            text.Arguments = new object[] { count };
            text.RefreshString();
            label.style.display = count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
