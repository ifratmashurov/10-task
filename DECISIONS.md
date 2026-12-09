# DECISIONS.md

## Week 11: Data and Saves

2026-11-17  Moved player and boss balance numbers (health, damage, blink time, shoot interval, hit flash) out of PlayerHealth.cs and Boss.cs into PlayerStats.asset and BossStats.asset. Current HP stays in the script, not in the asset, because the asset is shared.
2026-11-17  After moving HP to one PlayerStats asset, Level 2 got 3 lives instead of 1. Made a separate PlayerStats asset for that level and dragged it into the player's Stats field.
2026-11-17  Boss tried to load "Level4" after death and Unity printed a build settings error. The old scene name was saved inside the scene (Inspector value beats the code value). Replaced the public string with const NextScene = "WinScene" and checked the scene name in Build Profiles.
2026-11-18  Added volume to save.json (musicVol) and made Reset progress restore it. Load() clamps musicVol and removes level numbers outside 1-3, so a hand-edited file cannot break the game.

## Week 12: Sound Pass

2026-11-25  Asked the agent to add sounds to the game. Some sounds were silent because the AudioSource components were not set up: no clip was assigned and the output was not routed to the mixer group. I selected the Player object in Unity, checked its audio components, added the missing clips, routed them to the SFX group and tested in gameplay.
2026-11-25  Repeated sounds felt flat. Added variation by assigning different clips and changing playback settings (pitch) on the Player, then played the level to confirm the difference is audible.

## Week 13: Juice Pass

2026-12-02  Integrated JuiceFx calls into Boss.cs, Player2D.cs, PlayerShooter.cs, and PlayerHealth.cs, and added HitFlash and DissolveOnDeath fields to Boss.cs. Changed Boss.cs death handling so it waits for the dissolve animation to finish before loading WinScene instead of disabling the SpriteRenderer immediately.
2026-12-02  Moved CameraFollow onto CameraRig alongside CameraShake (with Main Camera nested under CameraRig and player assigned as Target) and linked CameraRig to JuiceManager.Shake so camera follow and shake do not conflict.
2026-12-02  Created the BossFlashDissolve Shader Graph and BossMat with _FlashAmount, _Dissolve, _EdgeWidth, and _EdgeColor, wired Step1 into both Alpha and the edge highlight (Subtract between Step1 and Step2 added to the hit-flash Lerp in Base Color), and saved the Shader Graph asset directly.
2026-12-02  Added the FX toggle button, EFFECTS: ON/OFF label, and FPS counter on the Canvas connected to JuiceDebug (JuiceSwitch and FpsCounter) and Global Volume, and ignored an editor-only MissingReferenceException on a destroyed UI.Image preview when changing selection in the Inspector.

## Week 14
2026-12-08  Asked AI to generate AdMob manager script. Verified every ad unit ID starts with Google's test prefix `ca-app-pub-3940256099942544` so no live ads are requested during testing.
2026-12-08  Checked rewarded ad callback flow: ensured revive/+1 life is triggered ONLY inside `rewardedAd.Show(reward => ...)` via `MobileAdsEventExecutor.ExecuteInUpdate`, never inside `OnAdFullScreenContentClosed`.
2026-12-08  Configured UMP ConsentManager to run before `AdsManager.Init()` and created Privacy Policy HTML hosted on GitHub Pages instead of a PDF.

## Week 15
2026-12-09  Replaced `Instantiate`/`Destroy` on projectiles with `UnityEngine.Pool.ObjectPool<PooledProjectile>`. Added an `isReleased` guard to prevent double-release errors on simultaneous collisions.
2026-12-09  Profiled on Android device via USB: GC Alloc spikes during shooting dropped to 0 B after enabling the pool.
2026-12-09  Built TMP Font Asset with custom Kazakh characters (ӘәҒғҚқҢңӨөҰұҮүҺһІі) because default SDF font rendered missing glyphs as boxes (`□`).
