using System.Linq;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Which character this player is: chosen on their own machine, dressed on everyone's. A traitor can be put into the form of a haunt.
    /// </summary>
    [RequireComponent(typeof(HitFlash), typeof(PlayerLife))]
    public sealed class PlayerCharacter : NetworkBehaviour
    {
        [SerializeField] CharacterCatalog catalog;
        [SerializeField] CharacterBody body;

        public readonly NetworkVariable<FixedString32Bytes> Id =
            new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        TraitorForm form;
        int stage;
        bool isTurning;

        public bool IsTransformed { get; private set; }

        /// <summary>In a form or about to take it, and so not painted dark.</summary>
        public bool KeepsColours => IsTransformed || isTurning;

        /// <summary>The friend everybody knows stays to be seen until the form is put on.</summary>
        public void StartTurning()
        {
            isTurning = true;
            GetComponent<PlayerLife>().RefreshLook();
        }

        /// <summary>Puts on a form, or the own clothes for null; twice is as good as once.</summary>
        /// <returns>False when a model of the form is missing: the own clothes stay on, in the dark look.</returns>
        public bool Wear(TraitorForm next, int nextStage)
        {
            if (next != form || (next != null && nextStage != stage))
            {
                (form, stage, isTurning) = (next, nextStage, false);
                Dress();
            }

            return form == null || IsTransformed;
        }

        void Awake()
        {
            GetComponent<HitFlash>().SetRenderers(body.Parts);
        }

        public override void OnNetworkSpawn()
        {
            Id.OnValueChanged += OnIdChanged;
            if (IsOwner)
            {
                Id.Value = Saved();
            }
            else if (!Id.Value.IsEmpty)
            {
                Dress();
            }
        }

        public override void OnNetworkDespawn()
        {
            Id.OnValueChanged -= OnIdChanged;
        }

        static string Saved()
        {
            var saved = PlayerPrefs.GetString(CharacterChoice.PlayerPrefsKey, "");
            var id = CharacterChoice.Resolve(saved, Random.Range(0, CharacterRoster.All.Count));
            if (saved.Length == 0)
            {
                PlayerPrefs.SetString(CharacterChoice.PlayerPrefsKey, id);
                PlayerPrefs.Save();
            }

            return id;
        }

        void OnIdChanged(FixedString32Bytes previous, FixedString32Bytes current) => Dress();

        void Dress()
        {
            var profile = catalog.Drawable(CharacterRoster.For(Id.Value.ToString()));
            var outfit = form?.Outfit(profile, stage);
            IsTransformed = outfit != null && !catalog.Missing(profile, outfit).Any();

            var flash = GetComponent<HitFlash>();
            flash.EndFlash();
            flash.IsPale = IsTransformed && form.IsPale;
            body.GetComponent<LivingFace>().MouthShut = IsTransformed;
            body.Dress(profile, IsTransformed ? outfit : profile.Outfit);
            GetComponent<PlayerLife>().RefreshLook();
        }
    }
}
