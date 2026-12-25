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
        public bool Sprinting { get; private set; }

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
                Sprinting = false;
            }
        }

        public bool TrySprint(bool wantSprint, bool moving)
        {
            Sprinting = wantSprint && moving && Stamina.CanSprint(state);
            state = Stamina.Tick(state, wantSprint, moving, traits.Level(Trait.Speed), Time.time, Time.deltaTime);
            return Sprinting;
        }
    }
}
