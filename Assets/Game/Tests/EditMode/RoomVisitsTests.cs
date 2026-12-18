using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class RoomVisitsTests
    {
        [Test]
        public void Cell_is_visited_only_once()
        {
            var visits = new RoomVisits();

            Assert.That(visits.TryFirstVisit(new GridCell(1, 2, 0)), Is.True);
            Assert.That(visits.TryFirstVisit(new GridCell(1, 2, 0)), Is.False);
        }

        [Test]
        public void Each_cell_has_its_own_first_visit()
        {
            var visits = new RoomVisits();
            visits.TryFirstVisit(new GridCell(1, 2, 0));

            Assert.That(visits.TryFirstVisit(new GridCell(1, 2, 1)), Is.True);
            Assert.That(visits.TryFirstVisit(new GridCell(2, 2, 0)), Is.True);
        }
    }
}
