using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed class LeverView : Interactable
    {
        const float UpAngle = -40f;
        const float DownAngle = 50f;
        const float SwingSpeed = 360f;

        [SerializeField] Transform handle;
        [SerializeField] GameObject ghostGlow;

        FalseFrequencyScenario scenario;
        int index;

        public int Index => index;

        public override bool AllowsGhost => Bound && scenario.Lever(index).Summoned;

        public override string PromptKey
        {
            get
            {
                var life = LocalLife();
                if (!Bound || !scenario.IsActive || life == null || Vector3.Distance(life.transform.position, transform.position) > LeverRules.Reach)
                {
                    return null;
                }

                var state = scenario.Lever(index).State;
                var now = NetworkManager.Singleton.ServerTime.Time;
                if (life.Side == CombatSide.Traitor)
                {
                    return life.IsAlive && LeverRules.CanJam(state, now, true) ? HauntText.LeverJamPromptKey : null;
                }

                return !life.AwaitingReturn.Value && LeverRules.CanPull(state, now, life.Side == CombatSide.Hero, life.IsGhost.Value)
                    ? HauntText.LeverPromptKey
                    : null;
            }
        }

        bool Bound => scenario != null && index < scenario.Count;

        public void Bind(FalseFrequencyScenario owner, int lever)
        {
            scenario = owner;
            index = lever;
        }

        public override void Interact()
        {
            var key = PromptKey;
            if (key == HauntText.LeverJamPromptKey)
            {
                scenario.JamRpc(index);
            }
            else if (key == HauntText.LeverPromptKey)
            {
                scenario.PullRpc(index);
            }
        }

        void Update()
        {
            if (!Bound || NetworkManager.Singleton == null)
            {
                return;
            }

            var state = scenario.Lever(index).State;
            var down = LeverRules.IsDown(state, NetworkManager.Singleton.ServerTime.Time);
            var goal = Quaternion.Euler(down ? DownAngle : UpAngle, 0f, 0f);
            handle.localRotation = Quaternion.RotateTowards(handle.localRotation, goal, SwingSpeed * Time.deltaTime);
            if (ghostGlow.activeSelf != state.Summoned)
            {
                ghostGlow.SetActive(state.Summoned);
            }
        }

        static PlayerLife LocalLife()
        {
            var network = NetworkManager.Singleton;
            var player = network != null ? network.LocalClient?.PlayerObject : null;
            return player != null ? player.GetComponent<PlayerLife>() : null;
        }
    }
}
