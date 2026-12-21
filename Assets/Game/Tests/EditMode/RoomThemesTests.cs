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
        public void Chapel_has_stone_walls()
        {
            Assert.That(RoomPlans.For("chapel").Main.Theme.Wall, Is.EqualTo("stone"));
        }

        [Test]
        public void Bedroom_has_wallpaper_and_a_plaster_ceiling()
        {
            var theme = RoomPlans.For("bedroom").Main.Theme;
            Assert.That(theme.Wall, Is.EqualTo("wall_paper"));
            Assert.That(theme.Ceiling, Is.EqualTo("wall_plaster"));
        }
    }
}
