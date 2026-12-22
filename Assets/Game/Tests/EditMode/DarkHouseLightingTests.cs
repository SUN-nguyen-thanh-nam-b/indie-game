using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class DarkHouseLightingTests
    {
        static IEnumerable<string> RoomIds() => Catalog().AllRooms.Select(r => r.Id);

        [TestCaseSource(nameof(RoomIds))]
        public void Only_landmark_rooms_have_a_light(string roomId)
        {
            var lights = Prefab(roomId).GetComponentsInChildren<Light>(true);
            if (!LandmarkLights.Rooms.Contains(roomId))
            {
                Assert.That(lights, Is.Empty, roomId);
                return;
            }

            Assert.That(lights, Has.Length.EqualTo(1), roomId);
            var light = lights[0];
            Assert.That(light.type, Is.EqualTo(LightType.Point));
            Assert.That(light.useColorTemperature, Is.True);
            Assert.That(light.colorTemperature, Is.EqualTo(2000f));
            Assert.That(light.intensity, Is.EqualTo(1.5f).Within(1e-4f));
            Assert.That(light.range, Is.EqualTo(5f).Within(1e-4f));
            Assert.That(light.shadows, Is.EqualTo(LightShadows.None));
            Assert.That(light.GetComponent<LightFlicker>(), Is.Not.Null);
        }

        [TestCaseSource(nameof(LandmarkRooms))]
        public void Landmark_light_sits_on_its_lantern(string roomId)
        {
            var anchor = LandmarkLights.Anchor(roomId);
            Assert.That(anchor.HasValue, Is.True, $"{roomId}: no lantern or candle in the main area");
            var source = anchor.Value;
            var light = Prefab(roomId).GetComponentInChildren<Light>(true).transform.localPosition;
            Assert.That(new Vector2(light.x - source.Position.x, light.z - source.Position.y).magnitude, Is.LessThan(0.05f));
            Assert.That(light.y - source.Elevation, Is.InRange(0f, RoomDressing.Size(source.Prop).y + 0.1f));
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Every_area_still_hangs_a_dark_lamp(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var room = Prefab(roomId).transform;
            var lit = plan.Areas.Count(a => Area(RoomPlanWalls.Usable(plan, a.Id)) >= LampMountBuilder.MinLitArea);
            var mounts = room.Cast<Transform>().Where(t => t.name.StartsWith("LampMount_")).ToList();
            Assert.That(mounts, Has.Count.EqualTo(lit), roomId);

            var lamps = room.GetComponentsInChildren<Transform>(true).Count(t => t.name.StartsWith("pendant_lantern"))
                + room.Cast<Transform>().Count(t => t.name == "chandelier_02");
            Assert.That(lamps, Is.EqualTo(roomId == "stairs_lower" ? 0 : lit), roomId);

            if (RoomShellDresser.MainLampOf(roomId) != null)
            {
                var chandelier = room.Cast<Transform>().Single(t => t.name == "chandelier_02");
                Assert.That(chandelier.position.y, Is.EqualTo(HouseGrid.RoomHeight).Within(0.01f));
                var main = room.Find($"LampMount_{plan.Main.Id}").position;
                Assert.That(new Vector2(chandelier.position.x - main.x, chandelier.position.z - main.z).magnitude, Is.LessThan(0.01f));
            }
        }

        [Test]
        public void Flicker_stays_between_sixty_and_full()
        {
            Assert.That(LandmarkLights.Flicker(-1f), Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(LandmarkLights.Flicker(0f), Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(LandmarkLights.Flicker(0.5f), Is.EqualTo(0.8f).Within(1e-4f));
            Assert.That(LandmarkLights.Flicker(2f), Is.EqualTo(1f).Within(1e-4f));
        }

        static IEnumerable<string> LandmarkRooms() => new[] { "hall", "kitchen", "chapel", "library", "bedroom" };

        static float Area(Rect rect) => rect.width * rect.height;

        static GameObject Prefab(string roomId) => Catalog().Find(roomId).Prefab;

        static RoomCatalog Catalog() => AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
    }
}
