using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class UnwittingHeirScenario
    {
        const float MarkLift = 0.02f;

        [SerializeField] GameObject markPrefab;

        readonly Dictionary<GridCell, GameObject> marks = new();
        SealData? order;

        bool IsHeir => haunt.TraitorClientId == NetworkManager.LocalClientId;

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void OrderRpc(SealData area, RpcParams rpcParams) => order = area;

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            yield return Line("tally", Done.Value, HeirRules.Orders, Falls.Value, HeirRules.MaxFalls);
            if (!IsHeir)
            {
                for (var i = 0; i < areas.Count; i++)
                {
                    yield return Line(areas[i].Broken ? "area_done" : "area_open", house.AreaKey(areas[i].Cell));
                }

                yield break;
            }

            if (order is { } area && Done.Value < HeirRules.Orders)
            {
                yield return Line($"order_{Done.Value + 1}", house.AreaKey(area.Cell));
            }

            if (Rite.Value > 0f)
            {
                yield return Line("rite", Mathf.FloorToInt(Rite.Value / HeirRules.RiteSeconds * 100f));
            }
        }

        void LateUpdate()
        {
            if (!IsSpawned || (!IsActive && marks.Count == 0))
            {
                return;
            }

            var shown = IsActive ? ShownAreas().ToList() : new List<GridCell>();
            foreach (var cell in marks.Keys.Except(shown).ToList())
            {
                Destroy(marks[cell]);
                marks.Remove(cell);
            }

            foreach (var cell in shown.Where(cell => !marks.ContainsKey(cell)))
            {
                marks[cell] = Instantiate(markPrefab, HouseGrid.ToWorld(cell) + Vector3.up * MarkLift, Quaternion.identity, transform);
            }
        }

        IEnumerable<GridCell> ShownAreas()
        {
            if (IsHeir)
            {
                if (order is { } area)
                {
                    yield return area.Cell;
                }

                yield break;
            }

            for (var i = 0; i < areas.Count; i++)
            {
                if (!areas[i].Broken)
                {
                    yield return areas[i].Cell;
                }
            }
        }

        StatusLine Line(string line, params object[] args) => new(HauntText.ScenarioKey(Id, line), args);
    }
}
