using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class RoomThemesTests
    {
        static readonly string[] Rooms =
        {
            "hall", "stairs_lower", "stairs_upper", "parlor", "kitchen", "dining_room", "pantry",
            "library", "study", "bathroom", "chapel", "gallery", "bedroom", "nursery", "sewing_room",
        };

        [Test]
        public void Named_themes_use_known_roles()
        {
            foreach (var theme in RoomThemes.All)
            {
                Assert.That(ArtMaterials.IsRole(theme.Floor), Is.True, $"floor '{theme.Floor}'");
                Assert.That(ArtMaterials.IsRole(theme.Wall), Is.True, $"wall '{theme.Wall}'");
                Assert.That(ArtMaterials.IsRole(theme.Ceiling), Is.True, $"ceiling '{theme.Ceiling}'");
            }
        }

        [TestCaseSource(nameof(Rooms))]
        public void Heavy_rooms_show_decayed_surfaces(string roomId)
        {
            if (RoomAging.For(roomId) != Aging.Heavy)
            {
                return;
            }

            var roles = RoomPlans.For(roomId).Areas.SelectMany(a => new[] { a.Theme.Floor, a.Theme.Wall, a.Theme.Ceiling }).Distinct();
            var plain = roles.Where(role => !ArtMaterials.Load(role, Aging.Heavy).GetTexture("_BaseMap").name.Contains("peeling")).ToList();
            Assert.That(plain, Is.Empty, $"{roomId}: cracked, stained or peeling surfaces");
        }

        [TestCaseSource(nameof(Rooms))]
        public void Every_area_uses_a_named_theme(string roomId)
        {
            var unnamed = RoomPlans.For(roomId).Areas.Where(area => !RoomThemes.All.Contains(area.Theme)).Select(area => area.Id);
            Assert.That(unnamed, Is.Empty);
        }

        [TestCase("kitchen")]
        [TestCase("bathroom")]
        public void Wet_rooms_use_tiles(string roomId)
        {
            Assert.That(RoomPlans.For(roomId).Main.Theme.Floor, Is.EqualTo("floor_tiles"));
        }

        [Test]
        public void Grand_rooms_have_parquet_floors()
        {
            Assert.That(RoomThemes.Grand.Floor, Is.EqualTo("floor_parquet"));
        }

        [Test]
        public void Chapel_has_stone_walls()
        {
            Assert.That(RoomPlans.For("chapel").Main.Theme.Wall, Is.EqualTo("stone"));
        }

        [Test]
        public void Bedroom_has_wallpaper_and_a_plaster_ceiling()
        {
            var theme = RoomPlans.For("bedroom").Main.Theme;
            Assert.That(theme.Wall, Does.StartWith("wall_damask_"));
            Assert.That(theme.Ceiling, Is.EqualTo("wall_plaster"));
        }

        [Test]
        public void Wallpapered_themes_are_panelled_and_others_are_not()
        {
            foreach (var theme in RoomThemes.All)
            {
                Assert.That(theme.Panelled, Is.EqualTo(theme.Wall.StartsWith("wall_damask_")), theme.Wall);
            }
        }

        [Test]
        public void Service_rooms_use_stained_plaster()
        {
            Assert.That(RoomThemes.Service.Wall, Is.EqualTo("wall_plaster_stained"));
            Assert.That(RoomPlans.For("pantry").Area("root_cellar").Theme, Is.EqualTo(RoomThemes.Service));
        }

        [Test]
        public void Grand_rooms_have_coffered_ceilings_and_others_do_not()
        {
            var grand = new[] { "library", "parlor", "dining_room" };
            foreach (var roomId in Rooms)
            {
                var plan = RoomPlans.For(roomId);
                foreach (var area in plan.Areas)
                {
                    var expected = grand.Contains(roomId) && area.Id == plan.Main.Id;
                    Assert.That(area.Theme.Coffered, Is.EqualTo(expected), $"{roomId}:{area.Id}");
                }
            }
        }

        [Test]
        public void Wallpapered_areas_use_all_three_colours()
        {
            var walls = Rooms.SelectMany(id => RoomPlans.For(id).Areas).Select(a => a.Theme.Wall).Distinct().ToList();
            Assert.That(walls, Is.SupersetOf(new[] { "wall_damask_red", "wall_damask_green", "wall_damask_navy" }));
        }
    }
}
