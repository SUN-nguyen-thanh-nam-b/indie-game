using Game.Core;
using Game.Exploration;
using Game.Player;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class SwapPanelHud : MonoBehaviour
    {
        const float MaxDistance = 3f;

        readonly Button[] slots = new Button[ItemBag.Capacity];
        readonly LocalizedString[] slotTexts = new LocalizedString[ItemBag.Capacity];
        VisualElement panel;
        Button keep;
        LocalizedTextBindings bindings;
        ContainerView target;
        string expectedCardId;

        public bool IsOpen => target != null;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            panel = root.Q("swap-panel");
            keep = root.Q<Button>("swap-keep");
            panel.style.display = DisplayStyle.None;
            bindings = new LocalizedTextBindings();
            bindings.Bind(root.Q<Label>("swap-title"), "swap.title");
            bindings.Bind(keep, "swap.keep");
            keep.clicked += Close;
            for (var slot = 0; slot < ItemBag.Capacity; slot++)
            {
                var button = slots[slot] = root.Q<Button>($"swap-slot-{slot}");
                var index = slot;
                slotTexts[slot] = bindings.Bind("hud.bag_slot_empty", value => button.text = $"{index + 1}. {value}");
                button.clicked += () => Choose(index);
            }

            ContainerView.SwapRequested += Show;
        }

        void OnDisable()
        {
            ContainerView.SwapRequested -= Show;
            keep.clicked -= Close;
            bindings?.Dispose();
        }

        void Update()
        {
            if (target == null)
            {
                return;
            }

            var player = LocalPlayer();
            var tooFar = player == null || Vector3.Distance(player.transform.position, target.transform.position) > MaxDistance;
            var escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            if (tooFar || escape)
            {
                Close();
            }
        }

        void Show(ContainerView view)
        {
            var player = LocalPlayer();
            if (player == null || ExplorationNetwork.Instance == null || !ExplorationNetwork.Instance.TryFind(view.Cell, view.Spot, out var data))
            {
                return;
            }

            target = view;
            expectedCardId = data.Card;
            var items = player.GetComponent<PlayerBag>().Items;
            for (var slot = 0; slot < ItemBag.Capacity; slot++)
            {
                slotTexts[slot].TableEntryReference = slot < items.Count ? CardText.TitleKey(items[slot]) : "hud.bag_slot_empty";
                slotTexts[slot].RefreshString();
            }

            panel.style.display = DisplayStyle.Flex;
            SetControls(player, false);
        }

        void Choose(int slot)
        {
            if (target != null && ExplorationNetwork.Instance.TryFind(target.Cell, target.Spot, out var data))
            {
                ExplorationNetwork.Instance.RequestSwapRpc(data.Id, (byte)slot, new FixedString32Bytes(expectedCardId));
            }

            Close();
        }

        void Close()
        {
            if (target == null)
            {
                return;
            }

            target = null;
            panel.style.display = DisplayStyle.None;
            var player = LocalPlayer();
            if (player != null)
            {
                SetControls(player, true);
            }
        }

        static void SetControls(NetworkObject player, bool enabled)
        {
            player.GetComponent<FirstPersonController>().enabled = enabled;
            player.GetComponent<PlayerInteractor>().enabled = enabled;
            UnityEngine.Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
            UnityEngine.Cursor.visible = !enabled;
        }

        static NetworkObject LocalPlayer()
        {
            var manager = NetworkManager.Singleton;
            return manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
        }
    }
}
