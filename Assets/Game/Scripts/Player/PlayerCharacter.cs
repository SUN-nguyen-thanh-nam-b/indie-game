using Game.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Which character this player is: chosen on their own machine, dressed on everyone's.</summary>
    [RequireComponent(typeof(HitFlash))]
    public sealed class PlayerCharacter : NetworkBehaviour
    {
        [SerializeField] CharacterCatalog catalog;
        [SerializeField] CharacterBody body;

        public readonly NetworkVariable<FixedString32Bytes> Id =
            new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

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
            body.Dress(profile, profile.Outfit);
        }
    }
}
