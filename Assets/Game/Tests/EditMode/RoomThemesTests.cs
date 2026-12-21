using System;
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

        [TestCaseSource(nameof(Rooms))]
        public void Every_room_has_a_theme_of_known_roles(string roomId)
        {
            var theme = RoomThemes.For(roomId);
            Assert.That(ArtMaterials.IsRole(theme.Floor), Is.True, $"floor '{theme.Floor}'");
            Assert.That(ArtMaterials.IsRole(theme.Wall), Is.True, $"wall '{theme.Wall}'");
            Assert.That(ArtMaterials.IsRole(theme.Ceiling), Is.True, $"ceiling '{theme.Ceiling}'");
        }

        [TestCase("kitchen")]
        [TestCase("bathroom")]
        public void Wet_rooms_use_tiles(string roomId)
        {
            Assert.That(RoomThemes.For(roomId).Floor, Is.EqualTo("floor_tiles"));
        }

        [Test]
        public void Chapel_has_stone_walls()
        {
            Assert.That(RoomThemes.For("chapel").Wall, Is.EqualTo("stone"));
        }

        [Test]
        public void Bedroom_has_wallpaper_and_a_plaster_ceiling()
        {
            var theme = RoomThemes.For("bedroom");
            Assert.That(theme.Wall, Is.EqualTo("wall_paper"));
            Assert.That(theme.Ceiling, Is.EqualTo("wall_plaster"));
        }

        [Test]
        public void Unknown_room_throws()
        {
            Assert.Throws<ArgumentException>(() => RoomThemes.For("attic"));
        }
    }
}
