using Game.Core;
using Game.Haunt;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class BossHealthHud : MonoBehaviour
    {
        const float SearchInterval = 0.5f;

        Label label;
        LocalizedTextBindings bindings;
        LocalizedString text;
        string boundKey;
        Monster boss;
        int shownPercent = -1;
        float nextSearch;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("boss-health");
            label.style.display = DisplayStyle.None;
        }

        void OnDisable()
        {
            Unbind();
            boss = null;
        }

        void Update()
        {
            var haunt = HauntNetwork.Instance;
            var key = haunt != null && haunt.Phase == HauntPhase.Haunt ? HauntScenarios.Find(haunt.ScenarioId)?.BossHealthKey : null;
            if (key == null)
            {
                Hide();
                return;
            }

            if (key != boundKey)
            {
                BindTo(key);
            }

            if (boss == null && Time.time >= nextSearch)
            {
                nextSearch = Time.time + SearchInterval;
                boss = FindBoss();
            }

            if (boss == null)
            {
                Hide();
                return;
            }

            var percent = Mathf.CeilToInt(boss.HealthFraction * 100f);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                text.Arguments = new object[] { percent };
                text.RefreshString();
            }

            label.style.display = DisplayStyle.Flex;
        }

        void BindTo(string key)
        {
            Unbind();
            boundKey = key;
            bindings = new LocalizedTextBindings();
            text = bindings.Bind(key, value => label.text = value);
            text.Arguments = new object[] { 100 };
        }

        void Unbind()
        {
            bindings?.Dispose();
            bindings = null;
            boundKey = null;
            shownPercent = -1;
        }

        void Hide()
        {
            shownPercent = -1;
            label.style.display = DisplayStyle.None;
        }

        static Monster FindBoss()
        {
            foreach (var monster in FindObjectsByType<Monster>(FindObjectsSortMode.None))
            {
                if (monster.Kind == MonsterKind.Boss)
                {
                    return monster;
                }
            }

            return null;
        }
    }
}
