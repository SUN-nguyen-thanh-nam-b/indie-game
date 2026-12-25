using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork))]
    public sealed class KeeperStrandView : MonoBehaviour
    {
        const float Width = 0.02f;
        const float Height = 1f;
        const float KeeperGap = 0.9f;

        [SerializeField] Material material;

        HauntNetwork haunt;
        LineRenderer strand;
        PlayerLife keeper;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
        }

        void LateUpdate()
        {
            var active = haunt.IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == HauntScenarios.MastersKeeper;
            var boss = active ? Monster.Active.FirstOrDefault(monster => monster.Kind == MonsterKind.Boss) : null;
            if (active && keeper == null)
            {
                keeper = FindObjectsByType<PlayerLife>().FirstOrDefault(life => life.OwnerClientId == haunt.TraitorClientId);
            }

            var shown = boss != null && keeper != null && KeeperRules.Shields(keeper.IsAlive, keeper.transform.position, boss.transform.position);
            if (shown && strand == null)
            {
                strand = CreateStrand();
            }

            if (strand == null)
            {
                return;
            }

            strand.enabled = shown;
            if (shown)
            {
                var from = keeper.transform.position + Vector3.up * Height;
                var to = boss.transform.position + Vector3.up * Height;
                strand.SetPosition(0, Vector3.MoveTowards(from, to, KeeperGap));
                strand.SetPosition(1, to);
            }
        }

        LineRenderer CreateStrand()
        {
            var line = new GameObject("KeeperStrand").AddComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.sharedMaterial = material;
            line.widthMultiplier = Width;
            line.positionCount = 2;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return line;
        }
    }
}
