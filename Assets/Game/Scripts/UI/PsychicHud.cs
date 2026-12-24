using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class PsychicHud : MonoBehaviour
    {
        Label label;
        LocalizedTextBindings bindings;
        LocalizedString cooldown;
        string readyText = "";
        string cooldownText = "";
        int shownSeconds = -1;
        PlayerLife life;
        PlayerBag bag;
        PsychicCaster caster;

        void OnEnable()
        {
            label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("psychic-status");
            label.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            bindings.Bind("hud.psychic_ready", value => readyText = value);
            cooldown = bindings.Bind("hud.psychic_cooldown", value => cooldownText = value);
            cooldown.Arguments = new object[] { 0 };
        }

        void OnDisable()
        {
            bindings?.Dispose();
            life = null;
        }

        void Update()
        {
            if (life == null && !FindLocalPlayer())
            {
                return;
            }

            if (!life.IsAlive || !life.CanFight.Value || !PsychicRules.HasAttack(caster.Granted.Value, bag.Items))
            {
                label.style.display = DisplayStyle.None;
                return;
            }

            var left = caster.ReadyAt.Value - NetworkManager.Singleton.ServerTime.Time;
            var seconds = left > 0 ? Mathf.CeilToInt((float)left) : 0;
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                cooldown.Arguments = new object[] { seconds };
                cooldown.RefreshString();
            }

            label.text = seconds > 0 ? cooldownText : readyText;
            label.style.display = DisplayStyle.Flex;
        }

        bool FindLocalPlayer()
        {
            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            if (player == null)
            {
                return false;
            }

            life = player.GetComponent<PlayerLife>();
            bag = player.GetComponent<PlayerBag>();
            caster = player.GetComponent<PsychicCaster>();
            return true;
        }
    }
}
