using System;
using System.Threading.Tasks;
using UnityEngine;
#if WAGENHEIMER_DEBUGKIT
using System.Collections.Generic;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine.UIElements;
using Wagenheimer.DebugKit;
#endif

namespace Wagenheimer.CloudSave.UI
{
    /// <summary>
    /// Cloud Save page of the shared Wagenheimer debug overlay (<c>com.wagenheimer.debugkit</c>):
    /// UGS authentication status, cloud sync inspection, Unity Dashboard Identity Provider
    /// verification (Google Play Games, Apple Game Center), test actions and a live event log.
    /// Without the DebugKit package this component compiles but does nothing.
    /// </summary>
    [AddComponentMenu("Wagenheimer/Cloud Save/Cloud Save Debug Overlay")]
    [DisallowMultipleComponent]
    public class CloudSaveDebugOverlay :
#if WAGENHEIMER_DEBUGKIT
        DebugModule
#else
        MonoBehaviour
#endif
    {
        public enum ProviderCheckState
        {
            NotChecked,
            Checking,
            ActiveOnDashboard,
            MissingOnDashboard,
            Error
        }

        /// <summary>
        /// Creates or returns the single runtime instance of CloudSaveDebugOverlay.
        /// </summary>
        public static CloudSaveDebugOverlay EnsureOverlay()
        {
            var existing = FindFirstObjectByType<CloudSaveDebugOverlay>();
            if (existing != null) return existing;
            var go = new GameObject("[CloudSaveDebugOverlay]");
            DontDestroyOnLoad(go);
            return go.AddComponent<CloudSaveDebugOverlay>();
        }

#if WAGENHEIMER_DEBUGKIT
        private struct LogEntry
        {
            public string Time;
            public string Category; // Sync, Auth, Error, General
            public string Message;
            public Color TextColor;
        }

        private const int MaxHistoryCount = 60;
        private static readonly string[] LogFilters = { "All", "Sync", "Auth", "Errors" };

        // Status & Details
        private Label _statusBanner;
        private Label _statusSubtext;
        private Label _playerIdLabel;
        private Label _providerLabel;
        private Label _authTypeLabel;
        private Label _syncStateLabel;
        private Label _linkStateLabel;
        private Label _lastSyncTimeLabel;
        private Label _slotLabel;

        // Identity Providers Verification (Dashboard)
        private ProviderCheckState _gpgsState = ProviderCheckState.NotChecked;
        private string _gpgsDetail = "Not probed yet. Click 'Probe GPGS' to verify Unity Dashboard.";
        private Label _gpgsStatusBadge;
        private Label _gpgsDetailLabel;

        private ProviderCheckState _gameCenterState = ProviderCheckState.NotChecked;
        private string _gameCenterDetail = "Not probed yet. Click 'Probe Game Center' to verify Unity Dashboard.";
        private Label _gameCenterStatusBadge;
        private Label _gameCenterDetailLabel;

        // Event log
        private VisualElement _eventLogContainer;
        private readonly List<LogEntry> _eventHistory = new List<LogEntry>();
        private string _logFilter = "All";

        public override string Title => "Cloud Save";

        public override string Hint => "UGS sign-in, cloud sync, identity providers";

        public override int Order => 50;

        public override float PreferredWidth => 470f;

        public override string Badge
        {
            get
            {
                var errors = 0;
                foreach (var entry in _eventHistory)
                    if (entry.Category == "Error") errors++;
                return errors > 0 ? errors.ToString() : null;
            }
        }

        public override Color BadgeColor => DebugUi.Red;

        public CloudSaveDebugOverlay()
        {
            toggleKey = KeyCode.F6;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInitialize()
        {
            // Full name: inside this namespace "DebugKit" alone means the kit's namespace.
            if (Wagenheimer.DebugKit.DebugKit.IsStripped) return;
            if (!Debug.isDebugBuild && !Application.isEditor)
                return;

            EnsureOverlay();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            CloudSync.OnSyncStarted += HandleSyncStarted;
            CloudSync.OnSyncCompleted += HandleSyncCompleted;
            CloudSync.OnSaveReset += HandleSaveReset;
            CloudAuth.OnLinked += HandleAuthLinked;
            CloudAuth.OnAccountSwitched += HandleAccountSwitched;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            CloudSync.OnSyncStarted -= HandleSyncStarted;
            CloudSync.OnSyncCompleted -= HandleSyncCompleted;
            CloudSync.OnSaveReset -= HandleSaveReset;
            CloudAuth.OnLinked -= HandleAuthLinked;
            CloudAuth.OnAccountSwitched -= HandleAccountSwitched;
        }

        #region Content

        protected override void BuildContent(VisualElement content)
        {
            BuildStatusSection(content);
            BuildInfoSection(content);
            BuildProvidersSection(content);
            BuildActionsSection(content);
            BuildLogSection(content);
        }

        private void BuildStatusSection(VisualElement content)
        {
            var card = DebugUi.Card(content, "System Health & Status");

            _statusBanner = DebugUi.Label(card, "CHECKING...", 13, DebugUi.Amber);
            _statusBanner.style.unityFontStyleAndWeight = FontStyle.Bold;

            _statusSubtext = DebugUi.Label(card, "Inspecting UGS Authentication and Cloud Sync...", 10, DebugUi.Muted);
            _statusSubtext.style.marginTop = 2;
        }

        private void BuildInfoSection(VisualElement content)
        {
            var card = DebugUi.Card(content, "UGS & Auth Details");

            _playerIdLabel = DebugUi.Row(card, "Player ID:");
            _providerLabel = DebugUi.Row(card, "Provider:");
            _authTypeLabel = DebugUi.Row(card, "Identity:");
            _slotLabel = DebugUi.Row(card, "Cloud Slot:");
            _syncStateLabel = DebugUi.Row(card, "Last Sync:");
            _lastSyncTimeLabel = DebugUi.Row(card, "Timestamp:");
            _linkStateLabel = DebugUi.Row(card, "Auto Link:");
        }

        private void BuildProvidersSection(VisualElement content)
        {
            var card = DebugUi.Card(content, "Unity Dashboard Identity Providers (Verification)");

            DebugUi.Label(card,
                "Probes the UGS Authentication backend to verify if Identity Providers are active in dashboard.unity3d.com:",
                10, DebugUi.Muted).style.marginBottom = 6;

            var callout = DebugUi.Card(card);
            callout.style.borderLeftColor = DebugUi.Cyan;
            callout.style.borderLeftWidth = 3;

            var calloutTitle = DebugUi.Label(callout, "Game Services vs Web Logins (Dashboard Tip):", 10, DebugUi.Cyan);
            calloutTitle.style.unityFontStyleAndWeight = FontStyle.Bold;
            calloutTitle.style.marginBottom = 2;

            DebugUi.Label(callout,
                "• Jogos Mobile usam Google Play Games e Apple Game Center (login 100% automático, zero telas e linkado com Achievements).\n" +
                "• No Unity Dashboard (Add Identity Provider):\n" +
                "   -> Escolha 'Google Play Games' (NÃO use 'Google' web)\n" +
                "   -> Escolha 'Apple Game Center' (NÃO use 'Sign in with Apple')", 9.5f);

            BuildProviderBlock(card, "Google Play Games (Android - Game Service):",
                out _gpgsStatusBadge, out _gpgsDetailLabel);
            BuildProviderBlock(card, "Apple Game Center (iOS - Game Service):",
                out _gameCenterStatusBadge, out _gameCenterDetailLabel);
            UpdateProviderBadges();

            var probeRow = DebugUi.ButtonRow(card);
            DebugUi.Button(probeRow, "Probe GPGS", () => _ = ProbeGooglePlayGamesAsync());
            DebugUi.Button(probeRow, "Probe Game Center", () => _ = ProbeAppleGameCenterAsync());
            DebugUi.Button(probeRow, "Probe All", () => _ = ProbeAllProvidersAsync());

            DebugUi.Button(DebugUi.ButtonRow(card), "Copy Dashboard URL (cloud.unity.com)", () =>
            {
                GUIUtility.systemCopyBuffer = "https://cloud.unity.com/";
                LogEvent("Dashboard URL copied to clipboard: https://cloud.unity.com/", "Auth", DebugUi.Cyan);
            });
        }

        private static void BuildProviderBlock(VisualElement card, string title, out Label badge, out Label detail)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.alignItems = Align.Center;
            row.style.marginBottom = 2;

            var titleLabel = DebugUi.Label(row, title, 10);
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.flexShrink = 1;
            titleLabel.style.marginRight = 6;

            badge = DebugUi.Badge(row, "NOT CHECKED", Color.gray);
            badge.style.alignSelf = Align.Center;
            card.Add(row);

            detail = DebugUi.Label(card, string.Empty, 10, DebugUi.Muted);
            detail.style.marginBottom = 8;
        }

        private void BuildActionsSection(VisualElement content)
        {
            var card = DebugUi.Card(content, "Interactive Test Actions");

            var authRow = DebugUi.ButtonRow(card);
            DebugUi.Button(authRow, "Sign In Anon", () =>
            {
                LogEvent("Triggered EnsureSignedInAsync()...", "Auth");
                _ = CloudAuth.EnsureSignedInAsync();
            }, DebugButtonStyle.Primary);
            DebugUi.Button(authRow, "Sign Out", () =>
            {
                LogEvent("Triggered CloudAuth.SignOut()", "Auth", DebugUi.Amber);
                CloudAuth.SignOut();
            });

            var syncRow = DebugUi.ButtonRow(card);
            DebugUi.Button(syncRow, "Force Sync Now", () =>
            {
                LogEvent("Triggered InitAndSyncAsync()...", "Sync");
                _ = CloudSync.InitAndSyncAsync(DateTimeOffset.UtcNow.ToUnixTimeSeconds(), bytes =>
                {
                    LogEvent($"Cloud save downloaded ({bytes.Length} bytes).", "Sync", DebugUi.Green);
                });
            }, DebugButtonStyle.Primary);
            DebugUi.Button(syncRow, "Delete Cloud Data", () =>
            {
                LogEvent("Triggered DeleteCloudSaveAsync()...", "Sync", DebugUi.Red);
                _ = CloudSync.DeleteCloudSaveAsync();
            }, DebugButtonStyle.Danger);
        }

        private void BuildLogSection(VisualElement content)
        {
            var card = DebugUi.Card(content, "Live Event Log & Console");

            var filterRow = DebugUi.Filters(card, LogFilters, _logFilter, SetLogFilter);
            DebugUi.Button(filterRow, "Clear", () =>
            {
                _eventHistory.Clear();
                RefreshLogUI();
            }, DebugButtonStyle.Mini).style.marginLeft = StyleKeyword.Auto;

            _eventLogContainer = DebugUi.LogBox(card);
            RefreshLogUI();
        }

        #endregion

        #region Provider Probes & Verification

        public async Task ProbeGooglePlayGamesAsync()
        {
            _gpgsState = ProviderCheckState.Checking;
            UpdateProviderBadges();
            LogEvent("Probing Google Play Games on Unity Dashboard...", "Auth");

            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();

                await AuthenticationService.Instance.LinkWithGooglePlayGamesAsync("probe_dashboard_check");
                _gpgsState = ProviderCheckState.ActiveOnDashboard;
                _gpgsDetail = "ACTIVE: Provider accepted by Unity Authentication on Dashboard.";
                LogEvent("GPGS Provider is ACTIVE on Dashboard!", "Auth", DebugUi.Green);
            }
            catch (AuthenticationException ex) when (ex.ErrorCode == AuthenticationErrorCodes.InvalidProvider)
            {
                _gpgsState = ProviderCheckState.MissingOnDashboard;
                _gpgsDetail = "MISSING: Error 10008 (InvalidProvider). Configure Google Play Games in Unity Dashboard -> Authentication -> Identity Providers.";
                LogEvent($"GPGS NOT configured on Dashboard (Error 10008): {ex.Message}", "Error", DebugUi.Red);
            }
            catch (AuthenticationException ex)
            {
                _gpgsState = ProviderCheckState.ActiveOnDashboard;
                _gpgsDetail = $"ACTIVE on Dashboard. (Token rejected as expected: {ex.Message})";
                LogEvent($"GPGS Provider is ACTIVE on Dashboard! (Server reached Google)", "Auth", DebugUi.Green);
            }
            catch (Exception ex)
            {
                _gpgsState = ProviderCheckState.Error;
                _gpgsDetail = $"Error during probe: {ex.Message}";
                LogEvent($"GPGS probe error: {ex.Message}", "Error", DebugUi.Red);
            }
            finally
            {
                UpdateProviderBadges();
            }
        }

        public async Task ProbeAppleGameCenterAsync()
        {
            _gameCenterState = ProviderCheckState.Checking;
            UpdateProviderBadges();
            LogEvent("Probing Apple Game Center on Unity Dashboard...", "Auth");

            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();

                await AuthenticationService.Instance.LinkWithAppleGameCenterAsync(
                    "probe_sig", "probe_team", "https://apple.com/key", "probe_salt", 1234567890);
                _gameCenterState = ProviderCheckState.ActiveOnDashboard;
                _gameCenterDetail = "ACTIVE: Provider accepted by Unity Authentication on Dashboard.";
                LogEvent("Game Center Provider is ACTIVE on Dashboard!", "Auth", DebugUi.Green);
            }
            catch (AuthenticationException ex) when (ex.ErrorCode == AuthenticationErrorCodes.InvalidProvider)
            {
                _gameCenterState = ProviderCheckState.MissingOnDashboard;
                _gameCenterDetail = "MISSING: Error 10008 (InvalidProvider). Configure Apple Game Center in Unity Dashboard -> Authentication -> Identity Providers.";
                LogEvent($"Game Center NOT configured on Dashboard (Error 10008): {ex.Message}", "Error", DebugUi.Red);
            }
            catch (AuthenticationException ex)
            {
                _gameCenterState = ProviderCheckState.ActiveOnDashboard;
                _gameCenterDetail = $"ACTIVE on Dashboard. (Signature rejected as expected: {ex.Message})";
                LogEvent($"Game Center Provider is ACTIVE on Dashboard! (Server checked signature)", "Auth", DebugUi.Green);
            }
            catch (Exception ex)
            {
                _gameCenterState = ProviderCheckState.Error;
                _gameCenterDetail = $"Error during probe: {ex.Message}";
                LogEvent($"Game Center probe error: {ex.Message}", "Error", DebugUi.Red);
            }
            finally
            {
                UpdateProviderBadges();
            }
        }

        public async Task ProbeAllProvidersAsync()
        {
            await ProbeGooglePlayGamesAsync();
            await ProbeAppleGameCenterAsync();
        }

        private void UpdateProviderBadges()
        {
            // Probes can run before the page was ever opened.
            if (_gameCenterDetailLabel == null) return;

            ApplyProviderState(_gpgsStatusBadge, _gpgsState);
            _gpgsDetailLabel.text = _gpgsDetail;
            ApplyProviderState(_gameCenterStatusBadge, _gameCenterState);
            _gameCenterDetailLabel.text = _gameCenterDetail;
        }

        private static void ApplyProviderState(Label badge, ProviderCheckState state)
        {
            switch (state)
            {
                case ProviderCheckState.NotChecked:
                    DebugUi.SetBadge(badge, "NOT CHECKED", Color.gray);
                    break;
                case ProviderCheckState.Checking:
                    DebugUi.SetBadge(badge, "CHECKING...", DebugUi.Amber);
                    break;
                case ProviderCheckState.ActiveOnDashboard:
                    DebugUi.SetBadge(badge, "ACTIVE ON DASHBOARD", DebugUi.Green);
                    break;
                case ProviderCheckState.MissingOnDashboard:
                    DebugUi.SetBadge(badge, "MISSING (ERR 10008)", DebugUi.Red);
                    break;
                case ProviderCheckState.Error:
                    DebugUi.SetBadge(badge, "ERROR", DebugUi.Red);
                    break;
            }
        }

        #endregion

        #region Data Refresh & Event Handlers

        protected override void RefreshContent()
        {
            bool isReady = CloudAuth.IsReady;
            bool isSignedIn = CloudAuth.IsSignedIn;
            bool isAnon = CloudAuth.IsAnonymous;
            var provider = CloudAuth.Provider;
            var playerId = CloudAuth.PlayerId;

            if (!isReady)
            {
                _statusBanner.text = "UGS NOT INITIALIZED";
                _statusBanner.style.color = DebugUi.Red;
                _statusSubtext.text = "Unity Services is initializing or offline.";
            }
            else if (!isSignedIn)
            {
                _statusBanner.text = "NOT SIGNED IN";
                _statusBanner.style.color = DebugUi.Amber;
                _statusSubtext.text = "Unity Authentication ready. Waiting for player sign-in.";
            }
            else
            {
                _statusBanner.text = "READY & SIGNED IN";
                _statusBanner.style.color = DebugUi.Green;
                _statusSubtext.text = $"Authenticated via {provider} ({(isAnon ? "Anonymous" : "Linked")}).";
            }

            _playerIdLabel.text = string.IsNullOrEmpty(playerId) ? "None" : playerId;
            _providerLabel.text = provider.ToString();
            _authTypeLabel.text = isAnon ? "Anonymous (Device-Bound)" : "Linked (Cross-Device)";
            _slotLabel.text = string.IsNullOrEmpty(CloudSync.DataKey) ? "default" : CloudSync.DataKey;
            _linkStateLabel.text = CloudLinkWatcher.Status;

            var lastResult = CloudSync.LastResult;
            if (lastResult.HasValue)
            {
                _syncStateLabel.text = lastResult.Value.ToString();
                _syncStateLabel.style.color = IsSuccess(lastResult.Value) ? DebugUi.Green : DebugUi.Red;
                _lastSyncTimeLabel.text = DateTime.Now.ToString("HH:mm:ss");
            }
            else
            {
                _syncStateLabel.text = "No sync yet";
                _syncStateLabel.style.color = Color.gray;
                _lastSyncTimeLabel.text = "-";
            }
        }

        private static bool IsSuccess(CloudSyncResult result) =>
            result == CloudSyncResult.CloudApplied ||
            result == CloudSyncResult.NoCloudSave ||
            result == CloudSyncResult.LocalNewer;

        private void HandleSyncStarted() => LogEvent("Cloud Sync started...", "Sync");

        private void HandleSyncCompleted(CloudSyncResult result) =>
            LogEvent($"Sync completed: {result}", "Sync", IsSuccess(result) ? DebugUi.Green : DebugUi.Red);

        private void HandleSaveReset() => LogEvent("Save data reset triggered.", "Sync", DebugUi.Orange);

        private void HandleAuthLinked(CloudAuthProvider provider) =>
            LogEvent($"Account linked to: {provider}", "Auth", DebugUi.Green);

        private void HandleAccountSwitched(CloudAuthProvider provider) =>
            LogEvent($"Account switched to existing: {provider}", "Auth", DebugUi.Amber);

        private void LogEvent(string msg, string category = "General", Color? color = null)
        {
            Color c = color ?? (category == "Error" ? DebugUi.Red :
                               category == "Sync" ? DebugUi.Cyan :
                               category == "Auth" ? DebugUi.Green :
                               DebugUi.Text);

            _eventHistory.Insert(0, new LogEntry
            {
                Time = DateTime.Now.ToString("HH:mm:ss"),
                Category = category,
                Message = msg,
                TextColor = c
            });

            if (_eventHistory.Count > MaxHistoryCount)
                _eventHistory.RemoveAt(_eventHistory.Count - 1);

            RefreshLogUI();
        }

        private void SetLogFilter(string filter)
        {
            _logFilter = filter;
            RefreshLogUI();
        }

        private void RefreshLogUI()
        {
            if (_eventLogContainer == null) return;
            _eventLogContainer.Clear();

            foreach (var ev in _eventHistory)
            {
                bool visible = _logFilter == "All" ||
                               (_logFilter == "Errors" ? ev.Category == "Error" : ev.Category == _logFilter);
                if (visible)
                    DebugUi.LogLine(_eventLogContainer, $"[{ev.Time}] [{ev.Category}] {ev.Message}", ev.TextColor);
            }

            if (_eventLogContainer.childCount == 0)
                DebugUi.LogLine(_eventLogContainer, "No log events for filter: " + _logFilter, DebugUi.Muted);
        }

        #endregion
#else
        // com.wagenheimer.debugkit is not installed: same public members, no behaviour.
        [Tooltip("Hot key that opens and closes this overlay. Needs com.wagenheimer.debugkit.")]
        public KeyCode toggleKey = KeyCode.F6;

        [Tooltip("Also run in release builds. Keep off for production.")]
        public bool enableInReleaseBuilds;

        public void SetOpen(bool open) { }

        public Task ProbeGooglePlayGamesAsync() => Task.CompletedTask;

        public Task ProbeAppleGameCenterAsync() => Task.CompletedTask;

        public Task ProbeAllProvidersAsync() => Task.CompletedTask;
#endif
    }
}
