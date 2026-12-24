using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class HauntHud : MonoBehaviour
    {
        const float BannerSeconds = 8f;
        const float RollSeconds = 6f;

        VisualElement banner;
        Label started;
        Label title;
        Label role;
        Label goal;
        Label goalLine;
        Label roll;
        Label ghost;
        HauntNetwork haunt;
        PlayerLife localLife;
        HauntPhase shownPhase;
        LocalizedTextBindings stateBindings;
        LocalizedTextBindings rollBindings;
        LocalizedTextBindings ghostBindings;
        float bannerUntil;
        float rollUntil;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            banner = root.Q("haunt-banner");
            started = root.Q<Label>("haunt-started");
            title = root.Q<Label>("haunt-title");
            role = root.Q<Label>("haunt-role");
            goal = root.Q<Label>("haunt-goal");
            goalLine = root.Q<Label>("haunt-goal-line");
            roll = root.Q<Label>("haunt-roll");
            ghost = root.Q<Label>("ghost-status");
            ghostBindings = new LocalizedTextBindings();
            ghostBindings.Bind(ghost, HauntText.GhostKey);
            Hide(banner);
            Hide(ghost);
            Hide(goalLine);
            Hide(roll);
        }

        void OnDisable()
        {
            if (haunt != null)
            {
                haunt.StateChanged -= OnStateChanged;
                haunt.HauntRolled -= ShowRoll;
            }

            if (localLife != null)
            {
                localLife.Changed -= ShowGhost;
            }

            haunt = null;
            localLife = null;
            stateBindings?.Dispose();
            rollBindings?.Dispose();
            ghostBindings?.Dispose();
        }

        void Update()
        {
            if (haunt == null && HauntNetwork.Instance != null)
            {
                haunt = HauntNetwork.Instance;
                haunt.StateChanged += OnStateChanged;
                haunt.HauntRolled += ShowRoll;
                shownPhase = HauntPhase.Exploring;
                ShowState(false);
            }

            if (localLife == null && FindLocalLife() is { } life)
            {
                localLife = life;
                localLife.Changed += ShowGhost;
                ShowGhost();
            }

            if (bannerUntil > 0f && Time.time >= bannerUntil)
            {
                bannerUntil = 0f;
                Hide(banner);
                Show(goalLine, haunt != null && haunt.Phase == HauntPhase.Haunt);
            }

            if (rollUntil > 0f && Time.time >= rollUntil)
            {
                rollUntil = 0f;
                Hide(roll);
            }
        }

        void OnStateChanged()
        {
            ShowState(shownPhase == HauntPhase.Exploring && haunt.Phase == HauntPhase.Haunt);
        }

        void ShowState(bool withBanner)
        {
            shownPhase = haunt.Phase;
            stateBindings?.Dispose();
            stateBindings = null;
            if (haunt.Phase != HauntPhase.Haunt)
            {
                bannerUntil = 0f;
                Hide(banner);
                Hide(goalLine);
                return;
            }

            var isTraitor = haunt.HasTraitor && haunt.TraitorClientId == NetworkManager.Singleton.LocalClientId;
            var goalKey = isTraitor ? HauntText.TraitorGoalKey(haunt.ScenarioId) : HauntText.HeroGoalKey(haunt.ScenarioId);
            var roleKey = isTraitor ? HauntText.YouAreTraitorKey : haunt.HasTraitor ? HauntText.TraitorRevealedKey : null;

            stateBindings = new LocalizedTextBindings();
            stateBindings.Bind(started, HauntText.StartedKey);
            stateBindings.Bind(title, HauntText.TitleKey(haunt.ScenarioId));
            stateBindings.Bind(goal, goalKey);
            stateBindings.Bind(goalLine, goalKey);
            Show(role, roleKey != null);
            if (roleKey != null)
            {
                stateBindings.Bind(role, roleKey);
            }

            if (withBanner)
            {
                bannerUntil = Time.time + BannerSeconds;
                Show(banner, true);
                Hide(goalLine);
            }
            else if (bannerUntil == 0f)
            {
                Show(goalLine, true);
            }
        }

        void ShowRoll(int[] faces, int omenCount)
        {
            rollBindings?.Dispose();
            rollBindings = new LocalizedTextBindings();
            var text = rollBindings.Bind(HauntText.RollKey, value => roll.text = value);
            text.Arguments = new object[] { string.Join(" ", faces), faces.Sum(), HauntRoll.Threshold(omenCount) };
            text.RefreshString();
            rollUntil = Time.time + RollSeconds;
            Show(roll, true);
        }

        void ShowGhost()
        {
            Show(ghost, localLife.IsGhost.Value && !localLife.AwaitingReturn.Value);
        }

        static PlayerLife FindLocalLife()
        {
            var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
            return player != null && player.TryGetComponent<PlayerLife>(out var life) ? life : null;
        }

        static void Show(VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        static void Hide(VisualElement element) => Show(element, false);
    }
}
