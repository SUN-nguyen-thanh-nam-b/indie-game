using Game.Core;
using UnityEngine;

namespace Game.Player
{
    public sealed class PlayerStamina : MonoBehaviour
    {
        PlayerLife life;
        PlayerTraits traits;
        StaminaState state = Stamina.Full;

        public float Fraction => state.Fraction;
        public bool Exhausted => state.Exhausted;

        void Awake()
        {
            life = GetComponent<PlayerLife>();
            traits = GetComponent<PlayerTraits>();
        }

        void Update()
        {
            if (life.IsGhost.Value || life.AwaitingReturn.Value)
            {
                state = Stamina.Full;
            }
        }

        public bool TrySprint(bool wantSprint, bool moving)
        {
            var sprinting = wantSprint && moving && Stamina.CanSprint(state);
            state = Stamina.Tick(state, wantSprint, moving, traits.Level(Trait.Speed), Time.time, Time.deltaTime);
            return sprinting;
        }
    }
}
