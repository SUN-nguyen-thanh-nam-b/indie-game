using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>What a monster looks like: the block it is born with, or the figure its haunt gives it. The volume that takes hits stays the same.</summary>
    [RequireComponent(typeof(HitFlash), typeof(Monster))]
    public sealed class MonsterBody : MonoBehaviour
    {
        [SerializeField] MonsterBodyCatalog catalog;
        [SerializeField] GameObject block;
        [SerializeField] MonsterRemains remains;

        MonsterFigure model;

        public MonsterFigure Figure { get; private set; }

        void Awake()
        {
            GetComponent<Monster>().Died += OnDied;
            if (TryGetComponent<PlayerGestures>(out var gestures))
            {
                gestures.Played += OnGesture;
            }
        }

        void OnDestroy()
        {
            GetComponent<Monster>().Died -= OnDied;
            if (TryGetComponent<PlayerGestures>(out var gestures))
            {
                gestures.Played -= OnGesture;
            }
        }

        public void Wear(MonsterSkin skin)
        {
            var next = catalog.Figure(skin);
            if (next == model)
            {
                return;
            }

            if (Figure != null)
            {
                TakeOff();
            }

            model = next;
            Figure = next == null ? null : Instantiate(next, transform, false);
            block.SetActive(next == null);
            var flash = GetComponent<HitFlash>();
            flash.SetRenderers(next == null ? null : Figure.Flashing);
            flash.IsPale = next != null && MonsterSkins.IsPale(skin);
        }

        /// <summary>Null for a monster that wears its block: that one is simply gone.</summary>
        public MonsterRemains LeaveRemains()
        {
            if (Figure == null)
            {
                return null;
            }

            GetComponent<HitFlash>().SetRenderers(null);
            var left = Instantiate(remains);
            left.Take(Figure);
            Figure = null;
            return left;
        }

        void OnDied() => LeaveRemains();

        void OnGesture(Gesture gesture)
        {
            if (Figure != null)
            {
                Figure.Act(gesture);
            }
        }

        void TakeOff()
        {
            var old = Figure.gameObject;
            old.transform.SetParent(null);
            old.SetActive(false);
            MeltingParts.Remove(old);
        }
    }
}
