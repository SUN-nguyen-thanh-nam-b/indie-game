using System.Text;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class SessionMembersTests
    {
        [Test]
        public void Registered_player_is_removed_once_when_its_client_disconnects()
        {
            var members = new SessionMembers();

            Assert.That(members.TryRegister(3, SessionMembers.EncodePlayerId("player-abc")), Is.True);

            Assert.That(members.TryRemove(3, out var playerId), Is.True);
            Assert.That(playerId, Is.EqualTo("player-abc"));
            Assert.That(members.TryRemove(3, out _), Is.False);
        }

        [Test]
        public void Each_client_keeps_its_own_player()
        {
            var members = new SessionMembers();
            members.TryRegister(1, SessionMembers.EncodePlayerId("first"));
            members.TryRegister(2, SessionMembers.EncodePlayerId("second"));

            members.TryRemove(2, out var playerId);

            Assert.That(playerId, Is.EqualTo("second"));
            Assert.That(members.TryRemove(1, out var other), Is.True);
            Assert.That(other, Is.EqualTo("first"));
        }

        [Test]
        public void Unknown_client_has_nothing_to_remove()
        {
            Assert.That(new SessionMembers().TryRemove(7, out var playerId), Is.False);
            Assert.That(playerId, Is.Null);
        }

        [Test]
        public void Missing_or_empty_payload_is_not_registered()
        {
            var members = new SessionMembers();

            Assert.That(members.TryRegister(1, null), Is.False);
            Assert.That(members.TryRegister(2, new byte[0]), Is.False);
            Assert.That(members.TryRegister(3, Encoding.UTF8.GetBytes("   ")), Is.False);
            Assert.That(members.TryRemove(1, out _) || members.TryRemove(2, out _) || members.TryRemove(3, out _), Is.False);
        }

        [Test]
        public void Payload_longer_than_the_limit_is_not_registered()
        {
            var members = new SessionMembers();
            var atLimit = new string('a', SessionMembers.MaxPlayerIdBytes);
            var overLimit = new string('a', SessionMembers.MaxPlayerIdBytes + 1);

            Assert.That(members.TryRegister(1, Encoding.UTF8.GetBytes(atLimit)), Is.True);
            Assert.That(members.TryRegister(2, Encoding.UTF8.GetBytes(overLimit)), Is.False);
        }

        [Test]
        public void Clear_forgets_players_from_the_previous_session()
        {
            var members = new SessionMembers();
            members.TryRegister(1, SessionMembers.EncodePlayerId("old"));

            members.Clear();

            Assert.That(members.TryRemove(1, out _), Is.False);
        }
    }
}
