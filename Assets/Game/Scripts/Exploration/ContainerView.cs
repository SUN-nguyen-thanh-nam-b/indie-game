using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Exploration
{
    public sealed class ContainerView : Interactable
    {
        const float OpenSeconds = 0.3f;
        const float DrawerSlide = 0.35f;
        const float SwingDegrees = 100f;
        const float LidDegrees = 75f;

        [SerializeField] int spot;
        [SerializeField] ContainerKind kind;
        [SerializeField] Transform lid;
        [SerializeField] Transform content;
        [SerializeField] PickupModelCatalog models;

        ExplorationNetwork exploration;
        Vector3 closedPosition;
        Quaternion closedRotation;
        float openAmount;
        bool bound;
        bool open;
        GameObject shown;
        string shownCard;

        public int Spot => spot;
        public ContainerKind Kind => kind;
        public Transform Lid => lid;
        public GridCell Cell => HouseGrid.ToCell(transform.parent.position);
        public bool IsOpen => open;
        public string ShownCard => shownCard;

        public override string PromptKey
        {
            get
            {
                if (!bound || !exploration.TryFind(Cell, spot, out var data))
                {
                    return null;
                }

                var player = LocalPlayer();
                var bagCount = player != null ? player.GetComponent<PlayerBag>().Items.Count : 0;
                var hasWalkie = player == null || player.GetComponent<PlayerWalkie>().HasWalkie.Value;
                return ContainerPrompt.KeyFor(data.Open, data.Card, bagCount, hasWalkie);
            }
        }

        public static event System.Action<ContainerView> SwapRequested;

        public override void Interact()
        {
            if (PromptKey == ContainerPrompt.Swap)
            {
                SwapRequested?.Invoke(this);
                return;
            }

            if (ContainerPrompt.SendsOpenRequest(PromptKey) && exploration.TryFind(Cell, spot, out var data))
            {
                exploration.RequestOpenRpc(data.Id);
            }
        }

        void Awake()
        {
            closedPosition = lid.localPosition;
            closedRotation = lid.localRotation;
        }

        void OnDestroy()
        {
            if (exploration != null)
            {
                exploration.ContainersChanged -= Refresh;
            }
        }

        void Update()
        {
            if (!bound && ExplorationNetwork.Instance != null)
            {
                exploration = ExplorationNetwork.Instance;
                exploration.ContainersChanged += Refresh;
                bound = true;
                Refresh();
                openAmount = open ? 1f : 0f;
                Pose(openAmount);
            }

            var target = open ? 1f : 0f;
            if (!Mathf.Approximately(openAmount, target))
            {
                openAmount = Mathf.MoveTowards(openAmount, target, Time.deltaTime / OpenSeconds);
                Pose(openAmount);
            }
        }

        void Refresh()
        {
            var found = exploration.TryFind(Cell, spot, out var data);
            open = found && data.Open;
            Show(ContainerContent.ShownCard(open, found ? data.Card : null));
        }

        void Show(string card)
        {
            if (card == shownCard)
            {
                return;
            }

            if (shown != null)
            {
                Destroy(shown);
            }

            shownCard = card;
            shown = card != null ? Instantiate(models.PrefabFor(card), content, false) : null;
        }

        void Pose(float amount)
        {
            switch (kind)
            {
                case ContainerKind.Drawer:
                    lid.localPosition = closedPosition + Vector3.forward * (DrawerSlide * amount);
                    break;
                case ContainerKind.Cupboard:
                case ContainerKind.Wardrobe:
                    lid.localRotation = closedRotation * Quaternion.Euler(0f, -SwingDegrees * amount, 0f);
                    break;
                default:
                    lid.localRotation = closedRotation * Quaternion.Euler(-LidDegrees * amount, 0f, 0f);
                    break;
            }
        }

        static NetworkObject LocalPlayer()
        {
            var manager = NetworkManager.Singleton;
            return manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
        }
    }
}
