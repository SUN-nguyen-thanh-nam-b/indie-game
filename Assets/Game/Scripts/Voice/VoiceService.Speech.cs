using System.Linq;
using Unity.Services.Vivox;

namespace Game.Voice
{
    public sealed partial class VoiceService
    {
        public bool HearsSelf() =>
            IsAvailable && VivoxService.Instance.ActiveChannels.TryGetValue(ProximityChannel, out var people)
            && people.Any(person => person.IsSelf && person.SpeechDetected);
    }
}
