# Changelog

## [4.33.2] - 2026-12-13

### Changed
- docs: point Buy Me a Coffee link to profile

## [4.33.1] - 2026-12-12

### Changed
- docs: add Buy Me a Coffee link

## [4.33.0] - 2026-12-11

### Added
- show the debug overlay through the shared Debug Kit

## [4.32.3] - 2026-12-11

### Fixed
- debug overlay theme warning, dead conflict dialog buttons and tester writing the real save without asking

## [4.32.2] - 2026-12-10

### Fixed
- rounded corners on canvases with another Reference Pixels Per Unit

## [4.32.1] - 2026-12-10

### Fixed
- account deletion also deletes the cloud save data

## [4.32.0] - 2026-12-10

### Added
- link the account on any platform sign-in (CloudLinkWatcher)

## [4.31.8] - 2026-12-10

### Fixed
- allow signing in to an existing account after a failed platform link

## [4.31.7] - 2026-11-28

### Changed
- chore: re-slot menu under Tools/Wagenheimer

## [Unreleased]

### Changed
- menu: the package's items now sit on a fixed alphabetical slot under **Tools ▸ Wagenheimer** (Package Hub first, Check for Updates last); internal order unchanged

## [4.31.6] - 2026-11-12

### Changed
- chore: ignore Git Bash crash dumps (*.stackdump)
- chore: add issue and pull request templates [skip ci]
- chore: add issue/PR templates and ecosystem footer [skip ci]

## [4.31.5] - 2026-10-29

### Changed
- chore(deps): use the unpinned Package Hub git URL

## [4.31.4] - 2026-10-29

### Changed
- docs: update install pin and version badge to the current release

## [4.31.3] - 2026-10-19

## [4.31.1] - 2026-10-19

### Fixed
- show validation error message in step card and guard Play Mode requirement

## [4.31.0] - 2026-10-19

## [4.30.3] - 2026-10-19

### Added
- add AccountDeletionUI component, design-time prefab generation and checker integration
- in-place accordion toggle, scroll preservation, and store compliance detectors

### Fixed
- recognize NativeSocial and LinkProvider in Apple Game Center detector; bump to 4.30.2
- add meta file for AccountDeletionUI.cs and qualify SetupRegistry.Ids

### Changed
- refactor(menu): streamline Cloud Save menus, add auto-init debug overlay, and document AccountDeletionUI
- Fix syntax errors in AccountDeletionUI and add missing meta file

## [4.30.1] - 2026-10-19

### Fixed
- use unique GUIDs for the new runtime assets

## [4.30.0] - 2026-10-19

### Added
- platform link, auto-flush and pre-start MarkDirty queue

## [4.29.0] - 2026-10-19

### Added
- add one-call bidirectional SyncAsync

## [4.28.6] - 2026-10-08

### Fixed
- standard debug-button layout so floating buttons never overlap (bottom-right: Console, Rate, Social; bottom-left: IAP, Build, CloudSave)

## [4.28.5] - 2026-10-08

### Fixed
- remove unsupported :last-child selector from CloudSaveCommon.uss

## [4.28.4] - 2026-10-06

### Fixed
- separate leading icons from button text

## [4.28.3] - 2026-09-26

### Fixed
- resolve CloudSaveHubWindow API and access level compilation errors

## [4.28.2] - 2026-09-26

## [4.28.1] - 2026-09-26

### Fixed
- Fixed compilation errors in `CloudSaveDebugOverlay.cs` by handling `CloudSyncResult` enum values and calling `CloudSync.DeleteCloudSaveAsync()`.

## [4.28.0] - 2026-09-26

### Added
- Add runtime in-game CloudSaveDebugOverlay and scene menu helper

## [4.27.2] - 2026-09-26

### Fixed
- Add missing .meta files for Editor/UI assets

## [4.27.1] - 2026-09-26

### Fixed
- Remove extra brace in IntegrationGuideWindow.cs

## [4.27.0] - 2026-09-26

## [4.26.0] - 2026-09-26

### Added
- **UI Toolkit Dashboard**: Brand new modern dashboard (`Tools/Wagenheimer/Cloud Save/Dashboard...`) matching the Wagenheimer open-source ecosystem style with tabbed navigation:
  - **Overview**: Live health status, project setup metrics, quick launcher actions.
  - **Diagnostics & Checker**: Comprehensive system audit checking UGS dependencies, auth providers, project ID, conflict handling, and setup health.
  - **Helper & Tools**: Interactive live data test tools, UI prefab generators (Cloud Save UI, Sync Status UI, Cloud Auth UI), and 1-click bootstrap code generator.
  - **Guides & Snippets**: Ready-to-copy code snippets for initialization, save/load, conflict resolution, and provider linking.
  - **About**: Ecosystem directory and author bio.
- **Fail-safe Dual Styling**: Inline flex styling paired with `CloudSaveCommon.uss` ensuring robust rendering across all Unity Editor versions.

### Changed
- Reorganized menu priorities: `Dashboard...` is now the primary item (`priority = 0`), followed by setup, tools, audit, and prefab helpers.

## [4.25.0] - 2026-09-18

## [4.24.1] - 2026-09-18

### Changed
- **Centralized Update Management**: Replaced standalone update checker with dependency on `com.wagenheimer.packagehub` (`UnityPackageHub`). Updates, changelogs, and package management are now handled centrally through the unified Wagenheimer Package Hub.

## [4.24.0] - 2026-09-06

### Added
- pluggable art skin (CloudSaveUISkin) + full-screen backdrop hook

## [4.23.0] - 2026-09-06

### Added
- let the built-in UIs use the game's existing Canvas

## [4.22.0] - 2026-09-06

### Added
- redesign SyncStatusUI + CloudAuthUI to match (theme, rounded, shadow, fade)

## [4.21.1] - 2026-09-06

### Fixed
- FontStyles.SemiBold does not exist in TMP — use FontStyles.Bold

## [4.21.0] - 2026-09-06

### Added
- CloudSaveUI theme, font-free icons, reduced-motion, toast queue, diff summary

## [4.20.0] - 2026-09-06

### Added
- redesign CloudSaveUI — rounded, animated, safe-area aware

## [4.19.1] - 2026-09-06

### Fixed
- prefab generator MissingReferenceException + polish the UI tab

## [4.19.0] - 2026-09-06

### Added
- Hub "UI" tab — see, generate, preview and drive every Cloud Save UI

## [4.18.0] - 2026-09-06

### Added
- CloudSaveController — one drop-in object replaces the manual glue

## [4.17.0] - 2026-09-05

### Added
- fold the 19 audit checks into the step catalog (Phase 1, push 1)

## [4.16.1] - 2026-09-05

### Fixed
- exclude verification steps from Integration meter; surface real UGS init error

## [4.16.0] - 2026-09-05

### Added
- guided setup & verification hub foundation (Phase 0)

## [4.15.3] - 2026-09-05

### Fixed
- update service accounts URL to /settings/service-accounts

## [4.15.2] - 2026-09-05

### Fixed
- resolve numeric genesis org id 22730, correct service accounts URL without project path, show breadcrumbs and URL text fields

## [4.15.1] - 2026-09-05

### Changed
- docs/ui: clarify Service Accounts vs Secrets tab with direct links and instructions

## [4.15.0] - 2026-09-05

### Added
- update UGS URLs to cloud.unity.com player-authentication/identity-providers

## [4.14.0] - 2026-09-05

### Added
- add UGS DashboardCredentialsHelper to detect IDs and auto-configure UGS

## [4.13.2] - 2026-09-05

### Fixed
- make RunAuditMenuItem return void per Unity MenuItem convention

## [4.13.1] - 2026-09-05

### Changed
- perf(audit): cache cs files in memory for 70x faster audit execution

## [4.13.0] - 2026-09-05

### Added
- add RunAuditFromCli menu item, automated CLI report and AI prompt

## [4.12.1] - 2026-09-05

### Added
- add CloudMigration, save reset, delete save, and store compliance audit checks (v4.11.0)

### Fixed
- replace manual YAML stubs with valid 64-bit serialized prefabs (v4.11.1)

## [4.12.0] - 2026-09-05

### Fixed
- Replaced hand-crafted UI prefabs (`CloudAuthUI.prefab`, `SyncStatusUI.prefab`, `CloudSaveUI.prefab`) in `Runtime/Resources/` with properly serialized Unity prefabs using 64-bit file IDs, resolving "unexpected file IDs and is likely to be corrupt" warnings upon project import.

### Added
- `CloudMigration` universal class (`TryMigrateAsync`) for seamless import from legacy backends (PlayFab, Firebase, custom servers) into UGS Cloud Save.
- `CloudSync.DeleteCloudSaveAsync()` to delete cloud save keys from UGS.
- `CloudSync.ResetProgressAsync(onClearLocalSave, getCleanSaveBytes)` for progress reset preserving linked account identity.
- `CloudSync.OnSaveReset` event fired on progress reset.
- `CloudSync.LoadRawCloudDataAsync()` exposed for raw data queries without conflict flow.
- `CloudAuth.OnAccountDeleted` event fired on account deletion.
- `CloudAuth.CopyPlayerIdToClipboard()` utility method.
- Complete Store Compliance audit checks in `CloudSaveAudit`: Apple Guideline 5.1.1(v) In-App Deletion, Google Play Data Safety URL check, Meta Data Deletion URL, Save Game Reset check, and Legacy Migration detector.
- Integration Guide cards for Account Deletion compliance, Save Reset, and Legacy Migration.
- Localized strings for Account Deletion, Reset Progress, and Store Compliance.

### Fixed
- Replaced hand-crafted UI prefabs (`CloudAuthUI.prefab`, `SyncStatusUI.prefab`, `CloudSaveUI.prefab`) in `Runtime/Resources/` with properly serialized Unity prefabs using 64-bit file IDs, resolving "unexpected file IDs and is likely to be corrupt" warnings upon project import.

## [4.11.0] - 2026-09-02

### Added
- Facebook and Google sign-in providers, account deletion, sign-out and unlink.

## [4.10.0] - 2026-09-01

### Added
- `CloudAuth.LinkFacebookAsync(accessToken)` and `SignInWithFacebookAsync` fallback for Facebook login.
- `CloudAuth.LinkGoogleAsync(idToken)` and `SignInWithGoogleAsync` fallback for Google ID token login.
- `CloudAuth.DeleteAccountAsync()` for GDPR / Store compliance account deletion in Unity Gaming Services.
- `CloudAuth.SignOut(clearCredentials)` and `CloudAuth.UnlinkAsync(provider)`.
- `CloudAuthProvider.Facebook` and `CloudAuthProvider.Google` enum entries.
- Localized strings and convenience methods for Facebook and Google sign-in.

## [4.9.1] - 2026-07-15

### Changed
- chore: translate UI, docs and comments to English

## [4.9.0] - 2026-07-09

### Added
- show dialog on manual check (up to date / errors), redesign update popup

## [4.8.1] - 2026-07-08

### Fixed
- null guard for _detailText in UpdateDetail (old prefabs without the new field)

## [4.8.0] - 2026-07-08

### Added
- add detail tooltip to SyncStatusUI showing PlayerId, Provider, and last sync result

## [4.7.5] - 2026-07-08

### Fixed
- SyncStatusUI stuck on Offline if created after sync completed — check LastResult

## [4.7.4] - 2026-07-08

### Changed
- refactor: remove deprecated .mm bridge option, Apple.GameKit is the only supported iOS path

## [4.7.3] - 2026-07-07

### Changed
- docs: add full Dashboard sign-in method prerequisites and platform console setup steps to guide, audit, and editor window

## [4.7.2] - 2026-07-07

### Fixed
- proper UTF-8 encoding for INTEGRATION.md (was corrupted by Add-Content)

## [4.7.1] - 2026-07-07

### Changed
- docs: clarify auth 3-step flow, add logging reference table to guide, audit, and window

## [4.7.0] - 2026-07-07

### Added
- add Android GPGS and iOS native bridge detection to audit tool

## [4.6.1] - 2026-07-07

### Changed
- refactor: redesign audit with progress bar, file-level details, manual checks, and cards

## [4.6.0] - 2026-07-07

### Added
- redesign Integration Guide with modern card layout, copy buttons, and links

## [4.5.1] - 2026-07-07

### Fixed
- add missing AGENTS.md.meta and document .meta requirement in AGENTS.md

## [4.5.0] - 2026-07-07

### Added
- Add AGENTS.md, integration guide, audit tool, and instructions window

## [4.4.0] - 2026-07-07

### Added
- show changelog excerpt and one-click update in the popup

## [4.3.3] - 2026-07-07

### Fixed
- pass commit message via env to avoid shell breakage/injection

### Changed
- refactor: unify Editor menus under Tools/Wagenheimer/Cloud Save

## [4.3.2] - 2026-07-07

### Fixed
- add missing .meta files for CHANGELOG.md, LICENSE, README.md, docs/

## [4.3.1] - 2026-07-07

### Fixed
- resolve CS0104 ambiguous PackageInfo reference

## [4.3.0] - 2026-07-07

### Added
- auto-generate CHANGELOG.md entry on version bump

## [4.2.0] - 2026-07-07

### Added
- add self-update checker and CI version auto-bump workflow — Editor checker compara a versão instalada com a do branch `main` e avisa quando há uma nova; GitHub Actions agora faz bump automático de versão, tag e release a cada push

## [4.1.1] - 2026-06-25

### Fixed
- `TextAlignmentOptions.TopCenter` → `TextAlignmentOptions.Top` (compilation error no TMP)

### Added
- `CloudSaveUI.Instance` — singleton property; `Create()` é idempotente
- `SyncStatusUI.Instance` e `SyncStatusUI.Status` — singleton + status readonly
- `_sortOrder` serializado nas 3 UIs (CloudSaveUI=200, SyncStatusUI=150, CloudAuthUI=250)
- Conflict dialog com timeout de 30s (fallback para UseCloud)
- `CloudAuthUI.OnDismissed` — evento ao fechar o dialog
- Overlay click-to-close no CloudAuthUI
- `CloudSync.DataKey` e `CloudSync.LastResult` públicos

### Changed
- `SyncStatusUI` agora inicia como `Offline` (antes `Synced`)
- `SyncStatusUI` e `CloudSaveUI` usam `DontDestroyOnLoad` + singleton guard
- Editor generator cria diretório `Assets/Resources/` automaticamente se não existir

### Removed
- Duplicação de `BuildDefaultUI()` e `SetupReferencesFromChildren()` no CloudAuthUI

## [4.1.2] - 2026-06-26

### Fixed
- `#if UNITY_EDITOR` test helpers posicionados fora da classe causando CS8803/CS0106/CS1022

### Added
- `CloudSaveTester` — Editor window para testar todas as UIs e eventos sem UGS
  - Menu: **Tools → Cloud Save → Test Window**
  - Simula sync, toast, conflito, auth link, account switch
  - Painel de estado com todos os valores atuais
- `CloudSync.TestFireSyncStarted()` / `TestFireSyncCompleted()` — helpers para teste de eventos
- `CloudAuth.TestFireLinked()` / `TestFireAccountSwitched()` — helpers para teste de eventos

## [4.1.0] - 2026-06-25

### Added
- `CloudSaveLocale` — localization delegate + string table with English fallback
  - `CloudSaveLocale.Translate` — assign to integrate I2 Localization or any other system
  - Convenience accessors for all string keys (e.g. `CloudSaveLocale.Synced()`)
  - All CloudSaveUI strings now use `CloudSaveLocale` instead of hardcoded text
- `SyncStatusUI` — persistent sync status indicator
  - 4 states: Synced (green), Syncing (blue), Offline (yellow), Error (red)
  - Auto-listeners on `CloudSync.OnSyncStarted` / `OnSyncCompleted`
  - Last-sync time tooltip
  - Factory: `SyncStatusUI.Create()`
- `CloudAuthUI` — modal dialog for linking anonymous account to a platform provider
  - Shows correct button for current platform (`#if UNITY_ANDROID` / `#if UNITY_IOS`)
  - Factory: `CloudAuthUI.Create()`, call `.Show()` to display
- Editor generator now supports all 3 UIs via `Tools > Cloud Save > Setup UI Prefabs` menu

## [4.0.0] - 2026-06-25

### Added
- `CloudSaveUI` component (in-package) — replaces game-project version
  - Serialized `[SerializeField]` fields for all UI elements — assign references in the Inspector
  - `CloudSaveUI.Create()` — static factory, creates a fully working UI instance
  - `BuildDefaultUI()` — builds UI hierarchy programmatically when no prefab references assigned
  - Context menu "Setup References from Children" in Editor
- `CloudSaveUI.prefab` — minimal default prefab (procedural fallback builds the full UI)
- `CloudSaveUIPrefabGenerator` — Editor tool via `Tools > Cloud Save > Generate UI Prefab` to create a fully-assigned prefab at `Assets/Resources/CloudSaveUI.prefab`
- Dependency on `com.unity.textmeshpro` (3.0.6+) — all text uses `TextMeshProUGUI`

### Changed
- `CloudSaveUI` migrated from legacy `Text` to `TextMeshProUGUI`
- Package assembly (`Wagenheimer.CloudSave`) now references `Unity.TextMeshPro`
- Added `Wagenheimer.CloudSave.Editor` assembly for Editor scripts

### Removed
- All `using UnityEngine.UI.Text` references — text is 100% TextMeshPro now

---

## [3.1.0] - 2026-06-25

### Added
- `CloudSyncEvent.cs` — event types for UI integration (`CloudSyncResult`, `CloudConflictData`, `CloudConflictChoice`, `CloudConflictReason`)
- `CloudSync.OnSyncStarted` — fires when sync begins
- `CloudSync.OnSyncCompleted` — fires with `CloudSyncResult` when sync ends
- `CloudSync.ConflictResolver` — `Func<CloudConflictData, Task<CloudConflictChoice>>` delegate for custom conflict UI (cloud wins by default when null)
- `CloudAuth.OnAccountSwitched` — fires when `SignedInExisting` (player recovered a previous account); PlayerId has changed

### Changed
- `CloudSync.InitAndSyncAsync` now fires events and invokes `ConflictResolver` when cloud is newer
- `CloudAuth.FinalizeLink` now fires `OnAccountSwitched` when status is `SignedInExisting`

---

## [3.0.0] - 2026-06-25

### Added
- `CloudAuth` — full authentication manager:
  - Anonymous sign-in at startup (automatic, via `EnsureSignedInAsync`)
  - `LinkGooglePlayGamesAsync(serverAuthCode)` — upgrade to GPGS on Android
  - `LinkAppleAsync(identityToken)` — upgrade via Sign in with Apple on iOS
  - `LinkAppleGameCenterAsync(...)` — upgrade via Game Center on iOS (requires native bridge)
  - Automatic fallback: if credential already linked to another account, signs in to that account (`SignedInExisting`) and re-syncs cloud save
  - `IsAnonymous`, `IsLinked`, `Provider`, `PlayerId` state properties
  - `OnLinked` event (fires after first link or existing-account sign-in)
- `CloudAuthProvider` enum: `Anonymous`, `GooglePlayGames`, `Apple`, `AppleGameCenter`
- `CloudLinkResult` / `CloudLinkStatus` — typed result for all link operations
- `.meta` files for all package assets (required for Unity to recognise the package)

### Changed
- `CloudSync` now delegates authentication to `CloudAuth` (no breaking changes to `CloudSync` public API)
- `CloudSync.IsAvailable` now reflects `CloudAuth.IsReady`
- `package.json` version bumped to 3.0.0

### Removed
- `CloudSync`'s private `InitAsync` method (logic moved to `CloudAuth.EnsureSignedInAsync`)

---

## [2.0.0] - 2026-06-25

### Added
- Full rewrite using Unity Cloud Save (UGS) — replaces GPGS Saved Games and iCloud KV Store
- `CloudSync` static class: `Configure`, `InitAndSyncAsync`, `SaveAsync`, `IsAvailable`
- Anonymous authentication via Unity Authentication SDK
- Timestamp-based conflict resolution (last-write-wins using `long` UTC ticks)
- Package declares UGS dependencies so consumers get them automatically

### Removed
- `GooglePlayCloudSaveService`, `iCloudSaveService`, native iOS plugin, `iOSPostBuildProcessor`

---

## [1.0.0] - 2026-06-25

### Added
- `GooglePlayCloudSaveService` — Android cloud save via GPGS Saved Games API
- `iCloudSaveService` — iOS cloud save via NSUbiquitousKeyValueStore
- `iCloudSavePlugin.mm` — native Objective-C bridge for iCloud KV Store
- `iOSPostBuildProcessor` — PostProcessBuild script that adds iCloud capability to Xcode automatically
