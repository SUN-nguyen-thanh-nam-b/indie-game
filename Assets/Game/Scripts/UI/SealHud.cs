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
        ISealSource bound;
        int shownBroken = -1;
        int shownPercent = -1;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            sealsLabel = root.Q<Label>("seals");
            progressLabel = root.Q<Label>("seal-progress");
            Show(sealsLabel, false);
            Show(progressLabel, false);
        }

        void OnDisable()
        {
            Unbind();
        }

        void Update()
        {
            var source = ActiveSource();
            if (source == null || !source.Seals.Any())
            {
                Show(sealsLabel, false);
                Show(progressLabel, false);
                return;
            }

            if (source != bound)
            {
                BindTo(source);
            }

            var broken = source.SealsBroken;
            if (broken != shownBroken)
            {
                shownBroken = broken;
                sealsText.Arguments = new object[] { broken, source.Seals.Count() };
                sealsText.RefreshString();
            }

            Show(sealsLabel, true);
            ShowProgress(source);
        }

        static ISealSource ActiveSource()
        {
            var haunt = HauntNetwork.Instance;
            return haunt != null && haunt.Phase == HauntPhase.Haunt
                ? haunt.GetComponents<ISealSource>().FirstOrDefault(source => source.IsActive)
                : null;
        }

        void BindTo(ISealSource source)
        {
            Unbind();
            bound = source;
            bindings = new LocalizedTextBindings();
            sealsText = bindings.Bind(source.CountKey, value => sealsLabel.text = value);
            sealsText.Arguments = new object[] { 0, source.Seals.Count() };
            progressText = bindings.Bind(source.ProgressKey, value => progressLabel.text = value);
            progressText.Arguments = new object[] { 0 };
        }

        void Unbind()
        {
            bindings?.Dispose();
            bindings = null;
            bound = null;
            shownBroken = -1;
            shownPercent = -1;
        }

        void ShowProgress(ISealSource source)
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            var life = player != null ? player.GetComponent<PlayerLife>() : null;
            var breaking = life != null && life.IsAlive && life.Side == CombatSide.Hero
                ? source.Seals.Where(seal => !seal.Broken && seal.Contains(player.transform.position)).ToList()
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
