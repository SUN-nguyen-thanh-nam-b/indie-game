using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class VoiceChannelNamesTests
    {
        [Test]
        public void Proximity_prefixes_session_id()
        {
            Assert.That(VoiceChannelNames.Proximity("abc"), Is.EqualTo("prox_abc"));
        }

        [Test]
        public void Radio_prefixes_session_id()
        {
            Assert.That(VoiceChannelNames.Radio("abc"), Is.EqualTo("radio_abc"));
        }

        [Test]
        public void Proximity_and_radio_never_share_a_channel()
        {
            Assert.That(VoiceChannelNames.Proximity("abc"), Is.Not.EqualTo(VoiceChannelNames.Radio("abc")));
        }

        [Test]
        public void Ghost_prefixes_session_id()
        {
            Assert.That(VoiceChannelNames.Ghost("abc"), Is.EqualTo("ghost_abc"));
        }

        [Test]
        public void Ghost_never_shares_a_channel_with_proximity_or_radio()
        {
            Assert.That(VoiceChannelNames.Ghost("abc"), Is.Not.EqualTo(VoiceChannelNames.Proximity("abc")));
            Assert.That(VoiceChannelNames.Ghost("abc"), Is.Not.EqualTo(VoiceChannelNames.Radio("abc")));
        }

        [Test]
        public void Characters_vivox_rejects_become_underscores()
        {
            Assert.That(VoiceChannelNames.Proximity("a:b c/d"), Is.EqualTo("prox_a_b_c_d"));
        }

        [Test]
        public void Characters_vivox_accepts_are_kept()
        {
            Assert.That(VoiceChannelNames.Radio("Ab9=+-_.!~()%"), Is.EqualTo("radio_Ab9=+-_.!~()%"));
        }

        [Test]
        public void Names_are_cut_to_vivox_length_limit()
        {
            Assert.That(VoiceChannelNames.Radio(new string('x', 300)).Length, Is.EqualTo(VoiceChannelNames.MaxLength));
        }

        [TestCase(null)]
        [TestCase("")]
        public void Missing_session_id_is_rejected(string sessionId)
        {
            Assert.Throws<ArgumentException>(() => VoiceChannelNames.Proximity(sessionId));
            Assert.Throws<ArgumentException>(() => VoiceChannelNames.Radio(sessionId));
            Assert.Throws<ArgumentException>(() => VoiceChannelNames.Ghost(sessionId));
        }
    }
}
