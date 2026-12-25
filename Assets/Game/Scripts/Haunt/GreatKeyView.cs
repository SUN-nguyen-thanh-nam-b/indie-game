using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed class GreatKeyView : Interactable
    {
        LastWayOutScenario scenario;

        public override string PromptKey
        {
            get
            {
                var player = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClient?.PlayerObject : null;
                var near = scenario != null && scenario.IsActive && player != null && player.GetComponent<PlayerLife>().IsAlive
                    && Vector3.Distance(player.transform.position, transform.position) <= LastWayOutScenario.Reach;
                return near ? HauntText.GreatKeyPromptKey : null;
            }
        }

        public void Bind(LastWayOutScenario owner) => scenario = owner;

        public override void Interact() => scenario.TakeKeyRpc();
    }
}
