using Game.Core;

namespace Game.Player
{
    public interface IHitRuled
    {
        HitRuling RuleHitServer(PlayerLife attacker);
    }
}
