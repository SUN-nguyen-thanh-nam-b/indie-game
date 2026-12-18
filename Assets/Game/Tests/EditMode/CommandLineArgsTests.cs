using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class CommandLineArgsTests
    {
        [Test]
        public void Returns_value_after_flag()
        {
            var args = new[] { "Game", "-authProfile", "p2", "-other" };
            Assert.AreEqual("p2", CommandLineArgs.ValueOf(args, "-authProfile"));
        }

        [Test]
        public void Returns_null_when_flag_missing()
        {
            Assert.IsNull(CommandLineArgs.ValueOf(new[] { "Game" }, "-authProfile"));
        }

        [Test]
        public void Returns_null_when_flag_is_last()
        {
            Assert.IsNull(CommandLineArgs.ValueOf(new[] { "Game", "-authProfile" }, "-authProfile"));
        }

        [Test]
        public void Returns_null_when_next_token_is_another_flag()
        {
            Assert.IsNull(CommandLineArgs.ValueOf(new[] { "-authProfile", "-batchmode" }, "-authProfile"));
        }
    }
}
