using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Wagenheimer.CloudSave
{
    /// <summary>
    /// Links the anonymous account whenever the player signs in to the platform (Google Play Games /
    /// Game Center), including long after launch, e.g. from an achievements button. Linking only once at
    /// startup leaves a late sign-in unlinked until the next launch, and an uninstall in between loses the save.
    /// <code>
    /// CloudLinkWatcher.Watch(() => NativeSocial.IsAuthenticated, controller.LinkPlatformAsync);
    /// </code>
    /// </summary>
    [AddComponentMenu("")]
    public sealed class CloudLinkWatcher : MonoBehaviour
    {
        const string LinkedKey = "ucs_linked_player";

        Func<bool> _isPlatformSignedIn;
        Func<Task<CloudLinkResult>> _link;
        Action<CloudLinkResult> _onLinked;
        bool _wasSignedIn;
        bool _attempted;

        static CloudLinkWatcher _instance;

        /// <summary>True while a link is running. Hold your uploads until it ends: the player id may change.</summary>
        public static bool IsLinking { get; private set; }

        /// <summary>Human-readable state, shown by the debug overlay.</summary>
        public static string Status { get; private set; } = "Not watching (CloudLinkWatcher.Watch was not called)";

        /// <summary>
        /// Starts watching. Calling it again replaces the previous callbacks.
        /// </summary>
        /// <param name="isPlatformSignedIn">True once the platform sign-in succeeded. May also return false
        /// while your game is not ready for the account to change.</param>
        /// <param name="link">Usually <see cref="CloudSaveController.LinkPlatformAsync"/>.</param>
        /// <param name="onLinked">Called after a successful link: sync again here, the player id may now be
        /// the one that already owns a save.</param>
        public static void Watch(Func<bool> isPlatformSignedIn, Func<Task<CloudLinkResult>> link,
            Action<CloudLinkResult> onLinked = null)
        {
            if (isPlatformSignedIn == null) throw new ArgumentNullException(nameof(isPlatformSignedIn));
            if (link == null) throw new ArgumentNullException(nameof(link));

            if (_instance == null)
            {
                var go = new GameObject("CloudLinkWatcher");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<CloudLinkWatcher>();
            }

            _instance._isPlatformSignedIn = isPlatformSignedIn;
            _instance._link = link;
            _instance._onLinked = onLinked;
            _instance._wasSignedIn = false;
            _instance._attempted = false;
            Status = "Waiting for the platform sign-in";
        }

        void Update()
        {
            if (IsLinking || _link == null) return;

            bool signedIn = _isPlatformSignedIn();
            // One attempt per sign-in: a failure is retried after signing in again, or on the next launch.
            if (signedIn && !_wasSignedIn) _attempted = false;
            _wasSignedIn = signedIn;

            if (signedIn && !_attempted && CloudAuth.IsReady) _ = LinkAsync();
        }

        async Task LinkAsync()
        {
            _attempted = true;
            if (PlayerPrefs.GetString(LinkedKey) == CloudAuth.PlayerId)
            {
                Status = "Linked";
                return;
            }

            IsLinking = true;
            Status = "Linking...";
            CloudLinkResult result;
            try
            {
                result = await _link();
            }
            catch (Exception e)
            {
                result = CloudLinkResult.Fail(e.Message);
            }
            finally
            {
                IsLinking = false;
            }

            if (result.Status == CloudLinkStatus.Failed)
            {
                Status = "Link failed: " + result.Message;
                Debug.LogWarning($"[CloudLinkWatcher] {Status}");
                return;
            }

            PlayerPrefs.SetString(LinkedKey, CloudAuth.PlayerId);
            PlayerPrefs.Save();
            Status = "Linked";
            _onLinked?.Invoke(result);
        }
    }
}
