using Game.Haunt;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HauntAnnouncementHud : MonoBehaviour
    {
        const float ShowSeconds = 4f;

        Label label;
        HauntAnnouncer announcer;
        float hideAt;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("haunt-announcement");
            label.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            if (announcer != null)
            {
                announcer.Announced -= Show;
            }

            announcer = null;
        }

        void Update()
        {
            if (announcer != HauntAnnouncer.Instance)
            {
                OnDisable();
                announcer = HauntAnnouncer.Instance;
                if (announcer != null)
                {
                    announcer.Announced += Show;
                }
            }

            if (hideAt > 0f && Time.time >= hideAt)
            {
                hideAt = 0f;
                label.style.display = DisplayStyle.None;
            }
        }

        void Show(string key, string[] args)
        {
            var database = LocalizationSettings.StringDatabase;
            var resolved = new object[args.Length];
            for (var i = 0; i < args.Length; i++)
            {
                resolved[i] = args[i].StartsWith(HauntAnnouncer.AreaPrefix)
                    ? database.GetLocalizedString(LocalizedTextBindings.Table, args[i])
                    : args[i];
            }

            label.text = database.GetLocalizedString(LocalizedTextBindings.Table, key, resolved);
            label.style.display = DisplayStyle.Flex;
            hideAt = Time.time + ShowSeconds;
        }
    }
}
