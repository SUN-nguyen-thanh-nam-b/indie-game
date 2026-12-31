using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>What a monster looks like: the block it is born with, or the figure its haunt gives it. The volume that takes hits stays the same.</summary>
    [RequireComponent(typeof(HitFlash))]
    public sealed class MonsterBody : MonoBehaviour
    {
        [SerializeField] MonsterBodyCatalog catalog;
        [SerializeField] GameObject block;

        MonsterFigure model;

        public MonsterFigure Figure { get; private set; }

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

        void TakeOff()
        {
            var old = Figure.gameObject;
            old.transform.SetParent(null);
            old.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(old);
            }
            else
            {
                DestroyImmediate(old);
            }
        }
    }
}
