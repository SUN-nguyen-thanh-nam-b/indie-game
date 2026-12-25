using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class RespawnQueueTests
    {
        [Test]
        public void One_comes_back_after_the_delay_and_only_once()
        {
            var queue = new RespawnQueue(10);
            queue.Fallen(5);
            Assert.That((queue.TakeDue(14.9), queue.TakeDue(15), queue.TakeDue(16)), Is.EqualTo((0, 1, 0)));
        }

        [Test]
        public void Each_fallen_one_keeps_its_own_clock()
        {
            var queue = new RespawnQueue(10);
            queue.Fallen(0);
            queue.Fallen(1);
            Assert.That((queue.TakeDue(10), queue.TakeDue(11)), Is.EqualTo((1, 1)));
        }

        [Test]
        public void Two_that_fell_together_come_back_together()
        {
            var queue = new RespawnQueue(10);
            queue.Fallen(0);
            queue.Fallen(0);
            Assert.That(queue.TakeDue(10), Is.EqualTo(2));
        }

        [Test]
        public void One_at_a_time_spaces_them_by_the_delay()
        {
            var queue = new RespawnQueue(20, oneAtATime: true);
            queue.Fallen(0);
            queue.Fallen(1);
            Assert.That((queue.TakeDue(20), queue.TakeDue(39), queue.TakeDue(40)), Is.EqualTo((1, 0, 1)));
        }

        [Test]
        public void One_at_a_time_starts_fresh_after_a_quiet_spell()
        {
            var queue = new RespawnQueue(20, oneAtATime: true);
            queue.Fallen(0);
            queue.TakeDue(20);
            queue.Fallen(100);
            Assert.That((queue.TakeDue(119), queue.TakeDue(120)), Is.EqualTo((0, 1)));
        }
    }
}
