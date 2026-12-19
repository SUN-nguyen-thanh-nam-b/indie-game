using System;
using System.Threading.Tasks;
using Game.Core;
using Game.Net;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Voice
{
    public sealed partial class VoiceService : MonoBehaviour
    {
        public const string UnavailableKey = "status.voice_unavailable";

        [SerializeField] VoiceSettings settings;

        public static VoiceService Instance { get; private set; }

        public VoiceState State { get; private set; }
        public bool IsAvailable => State == VoiceState.Connected;
        public bool HasMicrophone => Microphone.devices.Length > 0;
        public string ProximityChannel { get; private set; }
        public string RadioChannel { get; private set; }

        public event Action<VoiceState> StateChanged;

        bool initialized;
        string sessionId;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void Start()
        {
            if (Instance == this && SessionService.Instance != null)
            {
                SessionService.Instance.SessionStarted += OnSessionStarted;
            }
        }

        void OnDestroy()
        {
            if (Instance != this)
            {
                return;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (SessionService.Instance != null)
            {
                SessionService.Instance.SessionStarted -= OnSessionStarted;
            }

            Instance = null;
        }

        public async Task StartAsync(string sessionId)
        {
            SetState(VoiceState.Connecting);
            try
            {
                await EnsureLoggedInAsync();
                var channel = VoiceChannelNames.Proximity(sessionId);
                await VivoxService.Instance.JoinPositionalChannelAsync(channel, ChatCapability.AudioOnly, settings.ToChannel3DProperties());
                if (SessionService.Instance.CurrentSessionId != sessionId)
                {
                    await VivoxService.Instance.LeaveChannelAsync(channel);
                    return;
                }

                this.sessionId = sessionId;
                ProximityChannel = channel;
                SetState(VoiceState.Connected);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Voice unavailable: {e.Message}");
                ClearChannels();
                SetState(VoiceState.Failed);
            }
        }

        public async Task StopAsync()
        {
            ClearChannels();
            SetState(VoiceState.Off);
            try
            {
                if (initialized && VivoxService.Instance.IsLoggedIn)
                {
                    await VivoxService.Instance.LeaveAllChannelsAsync();
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Leaving voice failed: {e.Message}");
            }
        }

        public void UpdatePosition(Transform ears)
        {
            if (!IsAvailable)
            {
                return;
            }

            var position = ears.position;
            VivoxService.Instance.Set3DPosition(position, position, ears.forward, ears.up, ProximityChannel);
        }

        async Task EnsureLoggedInAsync()
        {
            if (!initialized)
            {
                await VivoxService.Instance.InitializeAsync();
                VivoxService.Instance.ConnectionFailedToRecover += OnConnectionLost;
                initialized = true;
            }

            if (!VivoxService.Instance.IsLoggedIn)
            {
                await VivoxService.Instance.LoginAsync();
            }
        }

        async void OnSessionStarted(string sessionId)
        {
            await StartAsync(sessionId);
        }

        async void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == SessionService.MenuScene && State != VoiceState.Off)
            {
                await StopAsync();
            }
        }

        void OnConnectionLost()
        {
            ClearChannels();
            SetState(VoiceState.Failed);
        }

        void ClearChannels()
        {
            ProximityChannel = null;
            RadioChannel = null;
            GhostChannel = null;
        }

        void SetState(VoiceState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
