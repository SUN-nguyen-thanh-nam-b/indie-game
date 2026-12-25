using Game.Core;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class LeverSummonHud : MonoBehaviour
    {
        [SerializeField] InputActionAsset controls;

        Label leversLabel;
        Label summonLabel;
        LocalizedTextBindings bindings;
        LocalizedString leversText;
        LocalizedString summonText;
        LocalizedString progressText;
        LocalizedString ghostText;
        LocalizedString shownSummon;
        InputAction hold;
        FalseFrequencyScenario scenario;
        (int down, int need) shownCount = (-1, -1);
        int shownPercent = -1;
        float held;
        bool sent;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            leversLabel = root.Q<Label>("levers");
            summonLabel = root.Q<Label>("lever-summon");
            Hide(leversLabel);
            Hide(summonLabel);
            hold = controls.FindAction("Player/Summon", true);
            bindings = new LocalizedTextBindings();
            leversText = bindings.Bind(HauntText.LeversKey, value => leversLabel.text = value);
            leversText.Arguments = new object[] { 0, 0 };
            summonText = bindings.Bind(HauntText.SummonKey, value => { if (shownSummon == summonText) summonLabel.text = value; });
            progressText = bindings.Bind(HauntText.SummonProgressKey, value => { if (shownSummon == progressText) summonLabel.text = value; });
            progressText.Arguments = new object[] { 0 };
            ghostText = bindings.Bind(HauntText.LeverGhostKey, value => { if (shownSummon == ghostText) summonLabel.text = value; });
        }

        void OnDisable()
        {
            bindings?.Dispose();
            shownCount = (-1, -1);
            shownSummon = null;
        }

        void Update()
        {
            scenario ??= FindFirstObjectByType<FalseFrequencyScenario>();
            var network = NetworkManager.Singleton;
            if (scenario == null || network == null || !scenario.IsActive)
            {
                Hide(leversLabel);
                HideSummon();
                return;
            }

            ShowCount(scenario.LeversDown(network.ServerTime.Time), scenario.Need.Value);
            var player = network.LocalClient?.PlayerObject;
            var life = player != null ? player.GetComponent<PlayerLife>() : null;
            var lever = life != null ? scenario.NearestLever(life.transform.position, LeverRules.Reach) : -1;
            if (lever < 0)
            {
                HideSummon();
                return;
            }

            if (scenario.Lever(lever).Summoned)
            {
                ShowSummon(ghostText);
                held = 0f;
                return;
            }

            if (!life.IsAlive || life.Side != CombatSide.Hero)
            {
                HideSummon();
                return;
            }

            Hold(lever);
        }

        void Hold(int lever)
        {
            if (!hold.IsPressed())
            {
                held = 0f;
                sent = false;
                ShowSummon(summonText);
                return;
            }

            held += Time.deltaTime;
            if (held >= LeverRules.SummonSeconds && !sent)
            {
                sent = true;
                scenario.SummonRpc(lever);
            }

            var percent = Mathf.Min(100, Mathf.FloorToInt(held / LeverRules.SummonSeconds * 100f));
            if (percent != shownPercent || shownSummon != progressText)
            {
                shownPercent = percent;
                progressText.Arguments = new object[] { percent };
                shownSummon = progressText;
                progressText.RefreshString();
            }

            summonLabel.style.display = DisplayStyle.Flex;
        }

        void ShowCount(int down, int need)
        {
            if ((down, need) != shownCount)
            {
                shownCount = (down, need);
                leversText.Arguments = new object[] { down, need };
                leversText.RefreshString();
            }

            leversLabel.style.display = DisplayStyle.Flex;
        }

        void ShowSummon(LocalizedString text)
        {
            if (shownSummon != text)
            {
                shownSummon = text;
                text.RefreshString();
            }

            summonLabel.style.display = DisplayStyle.Flex;
        }

        void HideSummon()
        {
            held = 0f;
            sent = false;
            shownSummon = null;
            Hide(summonLabel);
        }

        static void Hide(VisualElement element) => element.style.display = DisplayStyle.None;
    }
}
