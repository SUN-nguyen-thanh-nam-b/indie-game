using System.Linq;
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
    public sealed class SealHud : MonoBehaviour
    {
        Label sealsLabel;
        Label progressLabel;
        LocalizedTextBindings bindings;
        LocalizedString sealsText;
        LocalizedString progressText;
        int shownBroken = -1;
        int shownPercent = -1;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            sealsLabel = root.Q<Label>("seals");
            progressLabel = root.Q<Label>("seal-progress");
            bindings = new LocalizedTextBindings();
            sealsText = bindings.Bind(HauntText.SealsKey, value => sealsLabel.text = value);
            sealsText.Arguments = new object[] { 0, SealProgress.SealCount };
            progressText = bindings.Bind(HauntText.SealProgressKey, value => progressLabel.text = value);
            progressText.Arguments = new object[] { 0 };
            Show(sealsLabel, false);
            Show(progressLabel, false);
        }

        void OnDisable()
        {
            bindings?.Dispose();
            shownBroken = -1;
            shownPercent = -1;
        }

        void Update()
        {
            var haunt = HauntNetwork.Instance;
            var active = haunt != null && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == HauntScenarios.MidnightRite;
            var rite = active ? haunt.GetComponent<MidnightRiteScenario>() : null;
            if (rite == null || !rite.Seals.Any())
            {
                Show(sealsLabel, false);
                Show(progressLabel, false);
                return;
            }

            var broken = rite.SealsBroken;
            if (broken != shownBroken)
            {
                shownBroken = broken;
                sealsText.Arguments = new object[] { broken, SealProgress.SealCount };
                sealsText.RefreshString();
            }

            Show(sealsLabel, true);
            ShowProgress(rite);
        }

        void ShowProgress(MidnightRiteScenario rite)
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            var life = player != null ? player.GetComponent<PlayerLife>() : null;
            var breaking = life != null && life.IsAlive && life.Side == CombatSide.Hero
                ? rite.Seals.Where(seal => !seal.Broken && MidnightRiteScenario.IsInside(seal, player.transform.position)).ToList()
                : null;
            if (breaking == null || breaking.Count == 0)
            {
                Show(progressLabel, false);
                return;
            }

            var percent = Mathf.FloorToInt(breaking[0].Progress * 100f);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                progressText.Arguments = new object[] { percent };
                progressText.RefreshString();
            }

            Show(progressLabel, true);
        }

        static void Show(VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
