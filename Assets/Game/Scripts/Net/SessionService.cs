using System;
using System.Threading.Tasks;
using Game.Core;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Net
{
    [RequireComponent(typeof(NetworkManager))]
    public sealed partial class SessionService : MonoBehaviour
    {
        public const int MaxPlayers = 5;
        public const string MenuScene = "MainMenu";
        public const string GameScene = "GreyboxHouse";

        public const string CreateFailedKey = "status.create_failed";
        public const string JoinFailedKey = "status.join_failed";
        public const string HostLeftKey = "status.host_left";

        public static SessionService Instance { get; private set; }

        public ISession Current { get; private set; }
        public string CurrentSessionId => Current?.Id;
        public string CurrentCode => Current?.Code;
        public bool IsBusy { get; private set; }

        public string PendingStatusKey { get; private set; }

        public event Action<string> Failed;
        public event Action<string> SessionStarted;

        bool leavingOnPurpose;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            var manager = GetComponent<NetworkManager>();
            manager.OnClientStopped += OnClientStopped;
            WatchMembers(manager);
        }

        void OnDestroy()
        {
            if (Instance != this)
            {
                return;
            }

            var manager = GetComponent<NetworkManager>();
            manager.OnClientStopped -= OnClientStopped;
            StopWatchingMembers(manager);
            Instance = null;
        }

        public string TakePendingStatusKey()
        {
            var key = PendingStatusKey;
            PendingStatusKey = null;
            return key;
        }

        public async Task<string> CreateAsync()
        {
            return await RunAsync(CreateFailedKey, async () =>
            {
                var options = new SessionOptions { MaxPlayers = MaxPlayers }.WithRelayNetwork();
                Current = await MultiplayerService.Instance.CreateSessionAsync(options);
                NetworkManager.Singleton.SceneManager.LoadScene(GameScene, LoadSceneMode.Single);
                return Current.Code;
            });
        }

        public async Task JoinAsync(string rawCode)
        {
            if (!JoinCode.TryNormalize(rawCode, out var code))
            {
                Failed?.Invoke(JoinFailedKey);
                return;
            }

            await RunAsync(JoinFailedKey, async () =>
            {
                Current = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);
                return Current.Code;
            });
        }

        public async Task LeaveAsync()
        {
            if (Current == null)
            {
                return;
            }

            leavingOnPurpose = true;
            try
            {
                await Current.LeaveAsync();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                Current = null;
                SceneManager.LoadScene(MenuScene);
            }
        }

        async Task<string> RunAsync(string failedKey, Func<Task<string>> action)
        {
            if (IsBusy)
            {
                return null;
            }

            IsBusy = true;
            leavingOnPurpose = false;
            try
            {
                if (!await PlayerAuthentication.SignedIn)
                {
                    Failed?.Invoke(failedKey);
                    return null;
                }

                PrepareMembers();
                var code = await action();
                SessionStarted?.Invoke(Current.Id);
                return code;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Session operation failed: {e.Message}");
                Current = null;
                Failed?.Invoke(failedKey);
                return null;
            }
            finally
            {
                IsBusy = false;
            }
        }

        void OnClientStopped(bool wasHost)
        {
            if (leavingOnPurpose || wasHost || Current == null)
            {
                return;
            }

            Current = null;
            PendingStatusKey = HostLeftKey;
            SceneManager.LoadScene(MenuScene);
        }
    }
}
