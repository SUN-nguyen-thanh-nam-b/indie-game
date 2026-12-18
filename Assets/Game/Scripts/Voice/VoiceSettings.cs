using Unity.Services.Vivox;
using UnityEngine;

namespace Game.Voice
{
    [CreateAssetMenu(menuName = "Game/Voice Settings")]
    public sealed class VoiceSettings : ScriptableObject
    {
        [SerializeField] int audibleDistance = 14;
        [SerializeField] int conversationalDistance = 3;
        [SerializeField] float audioFadeIntensity = 1f;
        [SerializeField] AudioFadeModel fadeModel = AudioFadeModel.InverseByDistance;

        public Channel3DProperties ToChannel3DProperties()
        {
            return new Channel3DProperties(audibleDistance, conversationalDistance, audioFadeIntensity, fadeModel);
        }
    }
}
