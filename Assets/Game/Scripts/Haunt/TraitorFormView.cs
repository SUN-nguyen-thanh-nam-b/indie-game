using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>
    /// Every machine dresses the traitor by itself, in the form and at the stage the haunt has come to. Whoever was there before the
    /// haunt sees all torches go dark for a moment, and the traitor changes while they are.
    /// </summary>
    [RequireComponent(typeof(HauntNetwork))]
    public sealed class TraitorFormView : MonoBehaviour
    {
        const float SearchSeconds = 0.25f;

        HauntNetwork haunt;
        TraitorForm form;
        IFormStage stages;
        PlayerLife traitor;
        PlayerCharacter character;
        bool sawExploring;
        float sinceDip = float.PositiveInfinity;
        float sinceSearch = float.PositiveInfinity;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            haunt.StateChanged += OnStateChanged;
        }

        void OnDestroy()
        {
            haunt.StateChanged -= OnStateChanged;
        }

        void OnStateChanged()
        {
            if (haunt.Phase == HauntPhase.Exploring)
            {
                sawExploring = true;
                return;
            }

            form = TraitorForms.For(haunt.ScenarioId);
            stages = GetComponents<IFormStage>().FirstOrDefault(scenario => scenario.Id == haunt.ScenarioId);
        }

        void LateUpdate() => Step(Time.deltaTime);

        public void Step(float seconds)
        {
            sinceDip += seconds;
            sinceSearch += seconds;
            if (form == null || !FindTraitor())
            {
                return;
            }

            var isWorn = TraitorForms.IsWorn(haunt.Phase, traitor.OwnerClientId == haunt.TraitorClientId, traitor.IsHere, traitor.IsFalling);
            if (isWorn && sawExploring)
            {
                sawExploring = false;
                Dip();
            }

            if (isWorn && sinceDip < FlashlightRules.DipSeconds / 2f)
            {
                return;
            }

            character.Wear(isWorn ? form : null, stages?.FormStage ?? 0);
        }

        void Dip()
        {
            sinceDip = 0f;
            character.StartTurning();
            foreach (var torch in FindObjectsByType<PlayerFlashlight>())
            {
                torch.Dip();
            }
        }

        bool FindTraitor()
        {
            if (traitor == null && sinceSearch >= SearchSeconds)
            {
                sinceSearch = 0f;
                traitor = FindObjectsByType<PlayerLife>().FirstOrDefault(life => life.OwnerClientId == haunt.TraitorClientId);
                character = traitor != null ? traitor.GetComponent<PlayerCharacter>() : null;
            }

            return traitor != null;
        }
    }
}
