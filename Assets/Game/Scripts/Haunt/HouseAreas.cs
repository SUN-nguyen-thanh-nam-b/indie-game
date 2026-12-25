using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using UnityEngine;

namespace Game.Haunt
{
    public static class HouseAreas
    {
        public static string AreaKey(this HouseNetwork house, GridCell cell) =>
            house.Layout.TryGet(cell, out var room) ? HauntText.AreaKey(room.Id) : "";

        public static string AreaKey(this HouseNetwork house, Vector3 position) => house.AreaKey(HouseGrid.ToCell(position));

        public static List<GridCell> Cells(this HouseNetwork house) => house.Layout.Rooms.Select(room => room.Cell).ToList();
    }
}
