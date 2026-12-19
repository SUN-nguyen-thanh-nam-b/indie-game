using System;
using System.Threading.Tasks;
using Game.Core;
using Unity.Services.Vivox;
using UnityEngine;

namespace Game.Voice
{
    public sealed partial class VoiceService
    {
        public string GhostChannel { get; private set; }

        public async Task SetGhostJoinedAsync(bool joined)
        {
            if (!IsAvailable || joined == (GhostChannel != null))
            {
                return;
            }

            try
            {
                if (joined)
                {
                    var channel = VoiceChannelNames.Ghost(sessionId);
                    await VivoxService.Instance.JoinGroupChannelAsync(channel, ChatCapability.AudioOnly);
                    GhostChannel = channel;
                }
                else
                {
                    var channel = GhostChannel;
                    GhostChannel = null;
                    await VivoxService.Instance.LeaveChannelAsync(channel);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Ghost channel change failed: {e.Message}");
            }
        }

        static Task TransmitToGhostsAsync(string ghostChannel) => ghostChannel == null
            ? VivoxService.Instance.SetChannelTransmissionModeAsync(TransmissionMode.None)
            : VivoxService.Instance.SetChannelTransmissionModeAsync(TransmissionMode.Single, ghostChannel);
    }
}
