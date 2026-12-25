using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(AdaNpc))]
    public sealed class AdaHand : Interactable
    {
        static readonly string TakeHandKey = HauntText.ScenarioKey(HauntScenarios.Sleepwalker, "take_hand");

        AdaNpc ada;

        public override string PromptKey =>
            HauntNetwork.Instance.Phase == HauntPhase.Haunt && ada.LeaderId.Value != NetworkManager.Singleton.LocalClientId ? TakeHandKey : null;

        void Awake() => ada = GetComponent<AdaNpc>();

        public override void Interact() => ada.TakeHandRpc();
    }
}
