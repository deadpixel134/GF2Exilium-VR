# Changes

[한국어](../ko/RELEASE_NOTES.md) | [English](../en/RELEASE_NOTES.md) | [日本語](../ja/RELEASE_NOTES.md) | [简体中文](../zh-CN/RELEASE_NOTES.md)

## 1.3.25

Fixed the apparent arc in the background when turning your head left or right. Clean and Dirty now ignore the game camera’s pitch, including after scene changes and viewpoint resets. Returning the viewpoint clears manual stick pitch. If you press the left stick while looking down, the view will be level again when you straighten your head. [#23](https://github.com/deadpixel134/GF2Exilium-VR/issues/23)

## 1.3.24

The guide now opens with a controller diagram, followed by default controls, the VR settings panel and special controls. Button bindings and saved settings are unchanged. Separate diagrams show normal VR controls and game input while holding left Trigger. The guide covers both Clean and Dirty.

## 1.3.23

- In both Clean and Dirty, hold Grip on the panel hand for 0.8 seconds to open VR settings or return to the game panel. A short press toggles the auxiliary panel on release. The updated guides cover editing settings and resolving conflicts.

## 1.3.21

- Dirty reduces repeated vertex and surface calculations near the character. Hand range, physics update frequency and eye resolution are unchanged. Clean receives only a version and package refresh. Choose the ZIP for your existing variant.
- In the HAOPLAY Springfield home, v1.3.20 and a pre-release build with this Dirty contact code delivered **51.55 → 62.66** new stereo pairs/s with hands near the hips without contact. A repeat run reached **62.22**.
- Face 53.11 → 59.03, both sides of the chest 79.12 → 83.01, both hips 56.80 → 64.93, both hands far away 96.57 → 99.57 pairs/s.
- Estimates use timestamps every 100 new stereo submissions in XR-Toolkit at a virtual 120 Hz, 2064×2208 per eye, RTX 5070 Ti. This test excluded physical headset display rates, haptics and motion quality.

## 1.3.19

- For chest and buttock contact, Dirty finds the closest triangle first and computes surface normals at just its three vertices. It falls back to the full calculation if the fast path cannot be used safely. Contact range and physics settings are unchanged.
- We compared the v1.3.18 and v1.3.19 Dirty packages on the HAOPLAY home screen with Springfield. Figures estimate fresh stereo pairs per second, excluding repeated submissions.
- Both sides of the chest 75.88 → 76.97, both sides of the buttocks 50.95 → 56.47, chest and buttocks together 51.04 → 60.00, near the buttocks without contact 46.72 → 51.30.
- One hand on the face 53.53 → 52.34, both hands away 84.39 → 85.98, after release 85.83 → 86.82.
- One interval per condition on one PC using XR-Toolkit at a simulated 90 Hz and 2064×2208 per eye. A separate instrumented run checked contact detection in all seven conditions. Small changes may be measurement noise. Physical headset performance, vibration and motion quality were outside this test.
- Clean gets a version and packaging update only. Keep your existing flavor when updating.

## 1.3.18

- Dirty reduces repeated surface calculations as hands approach or touch the character. It reuses bone transforms when facial expressions change and updates the parts of the mesh affected by pressure. Contact range and physics settings are unchanged.
- We compared the v1.3.17 and v1.3.18 Dirty packages on the HAOPLAY home screen with Springfield. Figures estimate fresh stereo pairs per second, excluding repeat submissions.
- One hand on the face 18.34 → 53.53, both sides of the chest 71.38 → 75.88, both sides of the buttocks 38.44 → 50.95, chest and buttocks together 43.76 → 51.04.
- Near the buttocks without contact 34.36 → 46.72, both hands away 85.66 → 84.39, after release 86.88 → 85.83. Proximity checks still cost frame time.
- One interval per condition on one PC, using XR-Toolkit at a simulated 90 Hz and 2064×2208 per eye. Small differences may be measurement noise. Physical headset performance, haptics and the appearance of motion were outside this test.
- Clean gets a version and packaging update only. Keep your existing flavor when updating.

## 1.3.17

- Dirty skips detailed surface calculations when both hands are safely out of range. The full calculation still runs nearby or when a reliable bound is unavailable.
- In the HAOPLAY 3D lobby, XR-Toolkit measured 36.64 → 72.82 fresh stereo pairs/s at a simulated 90 Hz and 36.09 → 92.36 at 120 Hz, comparing v1.3.16 with v1.3.17.
- These figures exclude repeated submissions. They cover one PC at 2064×2208 per eye. Physical headset performance and close interactions were not tested.
- Clean receives a version and packaging update. The performance change applies only to Dirty. Keep your current flavor when updating.

## 1.3.16

- Updates can be downloaded on slow connections. The three-minute total limit is gone; the download stops only when nothing arrives for 60 seconds.
- The download shows its progress and can be cancelled. A failure now states its reason.
- Turning logging on while the game runs now saves the main records right away.
- Temporary files of finished updates are removed automatically, and only the three newest backups of each settings file are kept.
- Entering an unusable value in the VR settings panel shows a message instead of closing the panel.
- Fixed update, repair and removal possibly being refused when the install folder was entered with different letter case.

[1.3.16](../release-notes/1.3.16.en.md)

## 1.3.15

- Fixed update notices not appearing when a new version was available. As releases were added, the update list had grown past the program's size limit.
- A failure to read the update list is no longer described as a damaged ZIP.
- A slow server response is now reported as a connection failure instead of staying on “Checking”.

[1.3.15](../release-notes/1.3.15.en.md)

## 1.3.14

- On the Bilibili client (resources 4.0.5142), stereo now connects by retrying once per second when the game loads its rendering code late.
- Recognizes the Bilibili Home screen structure as well. The existing recognition rules for the global clients are kept.
- Records Dirty contact-vibration requests and their results in the diagnostic log, only when logging is enabled.

[1.3.14](../release-notes/1.3.14.en.md)

## 1.3.13

- Replaced general VR and game-input illustrations with official Meta Quest 3 Touch Plus artwork.
- Clarified buttons, sticks, Trigger/Grip and normal/game-input modes in Korean, English, Japanese and Simplified Chinese.
- Updated related controls documentation and artwork source/rights notices.
- Adjusted wrapping and spacing so control labels and instructions fit inside their cards.

[1.3.13](../release-notes/1.3.13.en.md)

## 1.3.12

- The installer finds game locations using Windows installation records and Steam libraries. A unique location is filled in; multiple locations can be selected from a list. Manual Browse remains available.
- When the settings GUI discovers a newer version, its existing popup shows up to five release highlights in the current language. Once-per-version notices and the skip option are retained.

[1.3.12](../release-notes/1.3.12.en.md)

## 1.3.11

- Added face and both thighs to the default Dirty contact regions.
- Face and thigh surfaces indent near the touching hand and return to their original shape after release. Default maximum depths are 8 mm for the face and 6 mm for thighs.
- Fixed butt contact remaining inside the body by including surface geometry with small but genuine skinning influence.
- Preserved contact markers, active color changes, and PC/VR live settings. Contact visualization defaults to OFF; existing saved values are retained.

[1.3.11](../release-notes/1.3.11.en.md)

## 1.3.10

- Improved character contact judgment to reflect body and clothing surfaces.
- Fixed contact releasing while pressing the hand inward.
- Added live contact visualization. Cyan means idle and orange means active contact. Toggle it from PC or VR settings. Its default is OFF.
- Changed the world-drag default to ON while preserving existing saved settings.
- Added four-language illustrations covering general VR controls.

### ① General VR controls

![① General VR controls](../images/vr-controls-en.png)

### ② Left Trigger game-input mode

![② Left Trigger game-input mode](../images/vr-game-input-en.png)

While holding the left index Trigger, the default movement stick sends WASD to the game instead of moving the VR viewpoint. Up W, down S, left A, right D; X/A sends F and Y/B sends Escape. Release Trigger to return to normal VR movement.

Explanatory illustration using default hand roles. Distinguish the index Trigger from the side Grip. Press a stick down to click it. Stick-click functions remain on their physical left/right hands.

**Hold the right side Grip and move your hand to grab the world and move the viewpoint. Release Grip to stop.**

### X / Y / A / B buttons

These are the default hand-role and button settings. Game-input mode lasts **while holding the left index Trigger**. Use the panel-hand Trigger if the panel hand was changed.

| Button | Normal UI | Game-input mode |
|---|---|---|
| X | No additional binding | F key |
| Y | No additional binding | Escape key |
| A | Click / drag | F key |
| B | Back / cancel | Escape key |

Swapping panel/pointer hands moves normal UI click to X and back to Y. The click/back button-swap setting exchanges normal UI actions. Game-input mode retains physical X/A → F and Y/B → Escape.


[1.3.10](../release-notes/1.3.10.en.md)

## 1.3.9 — In-game VR settings

Hold the auxiliary-panel hand’s side Grip for 1 second to open in-game VR settings and apply edits without restarting the game. The PC configurator also supports live application. Restoring VR stereo after a render-scale change may take about **5–10 seconds**. Please wait for recovery.

![In-game VR settings panel](../images/vr-settings-en.png)

UI example captured from the actual VR settings panel renderer while editing render scale 0.75. The footer asks the user to wait about 5–10 seconds for recovery.


Dirty runtime acceptance covers the requested VR settings controls, render-scale changes and stereo recovery flows on Steam and Haoplay. Clean was validated through the shared-code build and package checks.

[1.3.9](../release-notes/1.3.9.en.md)

## 1.3.8 — Improved resilience to game updates

Reduces obfuscated class and field-name dependencies in Home scene/camera binding. Validates unique metadata shapes, current-scene registry identity and scene-owned camera relationships. Ambiguous or changed structures are rejected rather than guessed.

The shipped Dirty DLL is byte-identical to the file hardware-tested by the user on Steam and Haoplay. Home VR and the requested character-background transitions passed. Clean shares the core changes and passed build/package checks; it has no separate HMD acceptance. Primary-camera ownership resolution was observed, but separate live fallback-camera VR publication was not verified. Compatibility with every future game update is not guaranteed.

[1.3.8](../release-notes/1.3.8.en.md)

## 1.3.7 — Home viewpoint and game-update compatibility fixes

Restores Home VR entry and character-background preview viewpoints on current Steam and Haoplay builds. Uses the active camera owned by the current background timeline instead of always choosing its fixed scene camera. Removes Dirty contact admission dependencies on obsolete game helper names.

Dirty Home viewpoints passed user hardware tests on Steam and Haoplay. Clean shares the core changes and passed build/package checks; it has no separate HMD acceptance. Export renames are supported only under the validated unchanged engine-loader contract; future game updates may still require fixes. No new Crewdeck or no-HMD stability validation is claimed.

[1.3.7](../release-notes/1.3.7.en.md)

## 1.3.6 — Protect startup without an HMD

Defers VR render hooks and private bridge initialization until OpenXR reports an available HMD system. The game can continue waiting for a later HMD connection. Once VR has activated, existing cleanup and recovery continue through later loss. Includes the v1.3.5 Crewdeck cleanup fix.

Addresses a Steam report of startup failure or crashes after minutes when no HMD is connected. No crash stack was supplied, and resolution in the affected game environment is not yet confirmed. Validation covers 21 bootstrap boundary checks, existing recovery/clock/Crewdeck tests, and Clean/Dirty builds and packages.

[1.3.6](../release-notes/1.3.6.en.md)

## 1.3.5 — Crewdeck scene-transition cleanup fix

Fixes blocked camera-group retirement after scene unloading destroys private VR UI cameras, as observed in the Steam/Darkwinter Crewdeck failure log. A failed disable call is tolerated only for the exact object verified destroyed. Live/unknown safety checks and existing settings are preserved.

Actual Crewdeck recovery has not yet been confirmed in the game/HMD. Validation includes 27 modeled regression checks plus Clean/Dirty build and package checks.

[1.3.5](../release-notes/1.3.5.en.md)

## 1.3.4 — Game update compatibility

Adds API-name bindings for Haoplay 3.0.5388 and Steam 3.0.5400. The updated games renamed internal APIs, so the previous bindings could no longer find APIs required for VR initialization.

The actual game/HMD has NOT been tested. Bindings were checked against both game DLLs through static analysis, with automated API lookup, hook safety, build and package checks. Additional runtime compatibility issues may remain.

[1.3.4](../release-notes/1.3.4.en.md)

## 1.2.0 — Steam support and hand/contact compatibility fixes

Supports the Steam executable folder and existing Haoplay layout. Fixes compatibility after the game update that removed white hand indicators and character contact. Dirty handles each simultaneously visible supported Activity character independently. Clean excludes contact deformation.

Hardware validation covers Dirty hands/contact in Haoplay Main and Activity, and Steam Main launch/stereo. All Steam contexts and the new Clean DLL have not received separate HMD acceptance. Turn OFF in-game anti-aliasing.

An intact managed 1.1.6 installation can update to 1.2.0 by approving the Settings GUI notification, without GitHub CLI or sign-in. Flavor and user settings are preserved. For 1.1.4 or earlier, or old clients unable to check updates, extract the entire desired ZIP into a fresh folder and run its GF2VR.Installer.exe once. Close the game first.

The release version is 1.2.0. Internal native build IDs retaining 130 identify the exact validated DLLs from an earlier unpublished candidate. The normal Installer does not silently overwrite manually replaced or unowned files.

## 1.1.6 — Automatic update fix

The settings GUI checks public GitHub releases at startup. Approve **Update** in the notification to download, verify and install. Starting with 1.1.6, GitHub CLI and sign-in are no longer required.

Fixed rejection of new native builds by the old clients frozen allowlist. The client verifies release/file hashes, build flavor and current ownership; the verified incoming Installer owns final native validation, backups and installation. Clean/Dirty flavor and settings are preserved.

For 1.1.4 or earlier, extract the complete desired Clean/Dirty ZIP into a new folder and run its new GF2VR.Installer.exe once. Existing 1.1.5 installations with working update checks can use the GUI updater. Users whose old version lacks its required GitHub CLI also need this one-time ZIP installation. After installing 1.1.6, GUI updates need neither CLI nor sign-in.

This release retains the exact 1.1.5 VR DLLs. Logging remains OFF by default; explicit ON and its permanent initial-cleanup exemption, panel and contact settings are preserved. Close the game and settings window before installation.

## 1.1.5 — Logging controls

Added **Diagnostics → Automatically record logs** to the settings GUI in both Clean and Dirty. The default is **OFF**, including when older settings omit this option. Save and restart the game to apply.

On the first update installation, previous automatic VR logs are cleaned once for users with logging OFF. **Users with logging ON keep their existing logs and are excluded from this initial cleanup.** Switching OFF later does not trigger a deferred deletion. Settings, other mods and manually collected evidence are preserved.

Enable logging when troubleshooting. With logging ON, the same build log is appended and may grow over time.

For 1.1.5, extract the entire desired Clean or Dirty ZIP into a new folder and use its new GF2VR.Installer.exe. Older settings programs may reject the new native profile. Existing settings are preserved.

## 1.1.4

**Common**

- Added manual auxiliary panel settings

**Dirty build**

- Added vibration on character contact
- Added character-contact jiggle and settings


## 1.1.3

Updating to 1.1.3: extract the complete Clean or Dirty ZIP into a new folder and use its GF2VR.Installer.exe with your existing game location. The old 1.1.2 Configurator rejects automatic staging because it cannot validate the new native profile, preserving the current installation. Do not copy only the DLL or mix package files.

1.1.3 delivers the default-wrapper 3DMigoto interoperability changes from PR #1 in both Clean and Dirty. Game wrappers remain intact; VR copies and OpenXR use the native D3D11 device/context. Matching Configurator and Installer metadata ships with the DLLs.

Use the default wrapper mode, with the [System] `hook` entry omitted or commented out. `hook=recommended` and `hook=all` are outside the supported configuration. `calls` and `crash` control logging/dumps and are not required by this fix. Skin INI syntax and duplicate-rule warnings are separate issues.

> **Required before using VR: Turn OFF anti-aliasing in the game's settings.**

The PR author reported simultaneous VR and skin rendering on three consecutive launches of a Dirty development build. That is contributor evidence, not HMD acceptance of these new 1.1.3 binaries. This release verifies both native builds, COM identity/failure paths using the actual changed source, desktop builds and package integrity. No new game/HMD run was performed.

Contribution: [rgbtl1248](https://github.com/rgbtl1248), [PR #1](https://github.com/deadpixel134/GF2Exilium-VR/pull/1).

## 1.1.2

> **Required before using VR: Turn OFF anti-aliasing in the game's settings.**

1.1.2 adds a requirement to turn off anti-aliasing in game settings to the initial Installer screen and README. Both Clean and Dirty show the same guidance. Game settings are not changed automatically. VR DLLs, Configurator and contact behavior are unchanged from 1.1.1.

The reported binocular misalignment on Quest 3 and Galaxy XR was confirmed to be caused by anti-aliasing. Turn OFF anti-aliasing in the game's settings before using VR.

## 1.1.1


1.1.1 distributes separate Clean and Dirty ZIPs. Both include white hand spheres; contact deformation is Dirty-only. Ordinary functionality shares source, version and update contracts. Explicit same-version flavor switching preserves settings. Projection correction eligibility now accepts a sufficient vertical-axis witness as well as the existing horizontal witness.

The new Installer passed 160 variant/switch/rollback checks, 525 ownership checks and 175 layout checks. Shared projection policy passed 183,984 offline assertions plus existing-path regression. Rebuilding both native DLLs from the published source reproduces their exact release bytes. Installer and Configurator bundle the required .NET 10.0.12 runtime. Offline and installation checks are separate from actual game/HMD acceptance.

The reported binocular misalignment on Quest 3 and Galaxy XR was confirmed to be caused by anti-aliasing. Turn OFF anti-aliasing in the game's settings before using VR.

[1.0.2](https://github.com/deadpixel134/GF2Exilium-VR/releases/tag/v1.0.2) · [1.0.1](https://github.com/deadpixel134/GF2Exilium-VR/releases/tag/v1.0.1) · [1.0.0](https://github.com/deadpixel134/GF2Exilium-VR/releases/tag/v1.0.0)
