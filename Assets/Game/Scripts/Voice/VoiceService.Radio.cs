using System;
using System.Threading.Tasks;
using Game.Core;
using Unity.Services.Vivox;
using UnityEngine;

namespace Game.Voice
{
    public sealed partial class VoiceService
    {
        public async Task SetRadioJoinedAsync(bool joined)
        {
            if (!IsAvailable || joined == (RadioChannel != null))
            {
                return;
            }

            try
            {
                if (joined)
                {
                    var channel = VoiceChannelNames.Radio(sessionId);
                    await VivoxService.Instance.JoinGroupChannelAsync(channel, ChatCapability.AudioOnly);
                    RadioChannel = channel;
                }
                else
                {
                    var channel = RadioChannel;
                    RadioChannel = null;
                    await VivoxService.Instance.LeaveChannelAsync(channel);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Radio channel change failed: {e.Message}");
            }
        }

        public async Task SetTransmitAsync(VoiceTarget target)
        {
            if (!IsAvailable)
            {
                return;
            }

            try
            {
                if (target == VoiceTarget.Silent)
                {
                    await VivoxService.Instance.SetChannelTransmissionModeAsync(TransmissionMode.None);
                    VivoxService.Instance.MuteOutputDevice();
                    return;
                }

                VivoxService.Instance.UnmuteOutputDevice();
                if (target == VoiceTarget.Ghost)
                {
                    await TransmitToGhostsAsync(GhostChannel);
                }
                else if (target == VoiceTarget.ProximityAndRadio && RadioChannel != null)
                {
                    await VivoxService.Instance.SetChannelTransmissionModeAsync(TransmissionMode.All);
                }
                else
                {
                    await VivoxService.Instance.SetChannelTransmissionModeAsync(TransmissionMode.Single, ProximityChannel);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Voice transmission change failed: {e.Message}");
            }
        }
    }
}
