using UnityEngine;

namespace Game.Haunt
{
    /// <summary>Keeps everything from the lowest vertebra up at one place over the feet: only the legs of a boss are alive.</summary>
    [DefaultExecutionOrder(-10)]
    public sealed class SteadyTorso : MonoBehaviour
    {
        [SerializeField] Transform spine;
        [SerializeField] Vector3 place;
        [SerializeField] Quaternion hips;

        Quaternion animated;
        Quaternion held;

        void LateUpdate() => Hold();

        /// <summary>To be called after the animator. The animator leaves the bones alone while nobody sees them: then the pose it wrote last still counts.</summary>
        public void Hold()
        {
            if (!spine.localRotation.Equals(held))
            {
                animated = spine.localRotation;
            }

            spine.SetPositionAndRotation(transform.TransformPoint(place), transform.rotation * hips * animated);
            held = spine.localRotation;
        }
    }
}
