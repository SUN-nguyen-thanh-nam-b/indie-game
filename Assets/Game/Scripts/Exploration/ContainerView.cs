using Game.Core;
using UnityEngine;

namespace Game.Exploration
{
    public sealed class ContainerView : MonoBehaviour
    {
        [SerializeField] int spot;
        [SerializeField] ContainerKind kind;
        [SerializeField] Transform lid;

        public int Spot => spot;
        public ContainerKind Kind => kind;
        public Transform Lid => lid;
    }
}
