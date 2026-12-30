using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Unity.Netcode;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// What nobody asked about anybody may send. Every message says who may: orders of the server come from the server alone, and
    /// what a player does comes from that player, or from everybody on purpose.
    /// </summary>
    public sealed class RpcPermissionTests
    {
        static (MethodInfo method, RpcAttribute rule, CustomAttributeData written)[] Messages => System.AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name.StartsWith("Game.") && !assembly.GetName().Name.Contains("Tests")).SelectMany(assembly => assembly.GetTypes()).SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Where(method => method.IsDefined(typeof(RpcAttribute)))
            .Select(method => (method, method.GetCustomAttribute<RpcAttribute>(), method.CustomAttributes.First(data => data.AttributeType == typeof(RpcAttribute)))).ToArray();

        [Test]
        public void Every_message_says_who_may_send_it()
        {
            var silent = Messages.Where(message => message.written.NamedArguments.All(argument => argument.MemberName != nameof(RpcAttribute.InvokePermission)));

            Assert.That(Messages, Has.Length.GreaterThan(20));
            Assert.That(silent.Select(message => $"{message.method.DeclaringType!.Name}.{message.method.Name}"), Is.Empty);
        }

        [Test]
        public void Nobody_speaks_to_all_players_in_the_name_of_the_server()
        {
            var toPlayers = Messages.Where(message => !message.written.ConstructorArguments[0].Value.Equals((int)SendTo.Server));

            Assert.That(toPlayers.Where(message => message.rule.InvokePermission == RpcInvokePermission.Everyone)
                .Select(message => $"{message.method.DeclaringType!.Name}.{message.method.Name}"), Is.Empty);
        }
    }
}
