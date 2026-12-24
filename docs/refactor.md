# Implementation order and acceptance checks

> The current prototype uses only the drone pistol. References below to shotgun perks, pellets and weapon switching are historical design notes and are excluded from the current build.

> [Current prototype](prototype.md) · Endless waves, one choice after the first clear, separate best. The timed schedule and seven picks are deferred.

[Refactor guide](README.md) / Engineering handoff

Start with **45 seconds of combat → one real choice → the next fight**. That short slice tests the three riskiest changes together, including input through a paused menu, buying an effect that changes combat and surviving the loss of free ammunition. Make each step independently reviewable. The following plan covers the future timed mode.

## 1. Establish a baseline

- [ ] In [GameScene](../Assets/Scenes/GameScene.unity) record HP, shot cadence, one full reload per weapon, a dash reset, a successful block, current damage, settings and replay. Capture Home, HUD and a rush at 960 × 540 and 1920 × 1080. Record a desktop browser frame-time baseline on the intended test machine.
- [ ] Preserve the editor scene references, existing audio/graphics keys, mouse aim, controls and the scene's EventSystem. Keep the old score under `ExplosionGame.BestScore`. Use a distinct `ExplosionGame.RunV2` prefix for score, clean clears and endless wave. Label the old value Classic best if shown.

## 2. Give the run a single owner

| Boundary | Responsibilities and existing handoff |
| --- | --- |
| RunSession | Plain per-run state for seed, score, rescues, wave, elapsed combat time, HP, max HP and item ranks. Initialize at Start run or Retry. Keep it out of static fields and persistent music. |
| RunDirector | One component owns transitions, time scale and gameplay input permission. Replace competing pause, death and reload writes in [GameMenu](../Assets/Scripts/GameMenu.cs) and [PlayerMechanics](../Assets/Scripts/PlayerMechanics.cs). Keep public integration methods as adapters until callers are verified. |
| Wave schedule | Store the [12 rows](run-design.md) as serialized data. [EnemySpawnManager](../Assets/Scripts/EnemySpawnManager.cs) accepts a wave specification and a stop signal. Keep its placement search, track live instances and reject stale spawn callbacks. Stop waiting for the last kill. |
| Combat | Player owns movement, protection and slash. [Weapon](../Assets/Scripts/Weapon.cs) owns both magazines, action lock and reload progress. [Enemy1Behaviour](../Assets/Scripts/Enemy1Behaviour.cs) reports exactly one death with source and target ID. Spawner cleanup must never call the death reward path. |
| Draft and effects | Keep definitions read-only. Seed the draw independently and store ranks in RunSession. Recompute derived values from base stats on commit. Give triggered items explicit dash, block, shot or wave events. Unsubscribe on disposal. |
| Presentation | A HUD presenter reads snapshots and state changes. [GameMenu.Ui](../Assets/Scripts/GameMenu.Ui.cs) builds screens, [GameMenu.Widgets](../Assets/Scripts/GameMenu.Widgets.cs) supplies shared styles, GameMenu routes commands. Neither view owns combat values. |

First remove the dependency on `healthSlider.maxValue`. Use 100 initial HP, then bind the slider to model values. Move floor creation and disposal into a scene component when moving the HUD out of the player. Preserve the floor texture cleanup. Keep [CameraManager](../Assets/Scripts/CameraManager.cs) movement blending and shake preference working.

### Transition rules

| Event | Required result |
| --- | --- |
| Home → Start run | Initialize once, begin wave 1 after the short lead-in. Do not start the old spawner coroutine behind Home. |
| Wave deadline | Resolve the last active tick, stop attacks and spawn requests, clear entities without scoring, heal and ready weapons. Open the scheduled draft or a short transition. After pick 7 start the boss. |
| Lethal damage | Classify by the active tick's **start** time. Before 600 s rescue, otherwise end. Never apply the next heal to undo lethal damage. If the boss dies on that tick, victory wins. |
| Pause or lost focus | Store the previous state including Draft or countdown and its data. Freeze simulation, timer and gameplay audio. Retain independent music and the mute preference. Resume explicitly to the stored state. No background catch-up. |
| Item selection | Accept only the active draft ID and one eligible ID. Mark committed before applying effects. Clear UI selection and wait for the selecting inputs to be released before arming combat. |
| Boss clear | Save once, then show the bank / endless choice. In endless update best wave on clear and allow banking at a wave break. Do not grant a second clean-run record on rematches. |
| Defeat, abandon or retry | Save eligible results once on defeat or bank. Abandon confirms and returns Home without awarding a new best. Dispose subscriptions and pending actions. Restore time and audio before scene reload. Retry uses a fresh seed, full HP, empty item list and no lingering projectiles. |

Use a fixed-step clock or integer ticks, with a single conversion for the HUD. A wave owns the half-open span from its start up to its deadline. Clamp to that deadline, carry no modal time across it and close the wave exactly once. If testing very large time steps, process crossed events in chronological order. A paused draft must stop advancement even when there is time left in the test step.

## 3. Remove Overdrive in one change

- [ ] In PlayerMechanics remove `charge`, `overdriveUntil`, `Overdrive`, `power`, the Power label creation, the fifth-kill branch and all per-frame timer/label logic. Keep scoring and dash reset. Replace `remaining` and `UpdateStatus` with the timed wave snapshot. Wave-end cleanup belongs to the director.
- [ ] In Weapon remove the cadence multiplier and the `if (!player.Overdrive)` guard around ammo spending. Spend exactly one round **per trigger**, outside the pellet loop. Preserve 0.20 / 0.42 s shot intervals, empty reload and R. Drop the player lookup only if no new dependency needs it. Separate temporary action state from item-derived reload duration.
- [ ] Replace the tip in `BuildControlsPanel`. Update the [root README](../README.md) on the implementation branch, including wave rules, new inputs and the current web template files. Search `rg -ni "overdrive|fifth kill|rapid fire|unlimited ammo" Assets/Scripts Assets/WebGLTemplates README.md`. Expect no stale player-facing instructions. Historical design notes can retain the term.
- [ ] Test kills 4, 5, 6 and 10 with both guns. No free shot, hidden multiplier, meter or stale countdown. One shell still creates five base pellets.

## 4. Build outward from the first choice

1. Prototype a fixed first offer of Wake Mine, Quick Hands and Wide Arc. Verify a visible difference by wave 2 with each choice. Then enable the seeded [full catalog](items.md). For piercing, replace the current unconditional bullet destroy on first contact with a per-projectile unique-target budget. Keep ordinary bullets single-use.
2. Apply the [shared theme](ui.md) to one button, one numeric stat and one item card. Compare to the [preview](preview.html) over the actual arena. Migrate remaining widgets, old scene HUD and focus states. Keep the old HUD view disabled until the replacement handles every binding. Remove it only after checking scene references.
3. Add all timed waves, challenge counter, rescue warning and phase-specific death rules. Reuse regular enemy prefabs. Build a separate boss variant with its own hit processing and warnings. Keep the boss outside standard spawn selection.
4. Add banking, results and endless. Profile at the 14-enemy cap with nine pellets, return shots and particles. Consider pooling projectiles and effects if profiling points there. Verify spawned audio honors mute and sliders on WebGL, where the current effects list is cached.
5. Import only the [approved selections](assets.md) with their records. Check current asset rights and update distributions and notices. Compare new and baseline frame times, build size, loading and controls on a clean browser run.

## Verification matrix

| Test | Pass condition |
| --- | --- |
| Schedule, simulated clock | 45 s triggers the first pick, 600 s closes wave 10, 720 s closes wave 12. Exactly seven distinct drafts. No extra wave on double-submit. A 60 s pause and a hidden browser tab contribute zero. |
| Rescue boundary | Force 0 HP at 599.98 s and 600.00 s during active combat. First rescues with a bounded score loss. Second ends the run. Verify rescue with score 3 gives score 0. |
| Determinism and limits | Replay 100 seeds with the same picks. Offers repeat independent of shooting. Three distinct eligible IDs per normal draw, no rank above two. Empty mock catalog advances. A fresh run has no prior items. |
| Hit interactions | Dash through a pellet kill, block overlapping shots, hit one enemy with several colliders and stack mine + slash. Exactly one reward per enemy. Invulnerability does not spend a plate. Boss shotgun damage never exceeds three per trigger. |
| State and input | Hold fire over a draft, click Pause, switch tabs during selection, return through Settings, close a countdown and retry ten times. No accidental selection, skipped pick, movement under menus, free ammo, double music or frozen restart. |
| Rendering | Run the [size and accessibility checks](ui.md). Verify no missing glyphs or duplicate EventSystem. Check hostile warnings with bloom and shake off. Verify mute while paused and after retry. |
| Records | Old best stays intact. A bank, loss and endless clear each update the correct keys once. Confirm a refresh on the same origin retains saved preferences. |

## Playtest before locking the numbers

Use at least five first-time players and five returning shooter players for a first tuning pass. Give each two seeds and alternate their order. Keep anonymized notes locally. Record the row below per run and ask which decision changed how they played, where they lost track of danger and whether they wanted another try.

| Seed / experience | Combat / wall time | Draft seconds / picks | Rescues / wave | First death or boss time | Build / favorite moment | Quit or replay reason |
| --- | --- | --- | --- | --- | --- | --- |
| _To test_ | | | | | | |

* No involuntary early ending before 10:00. Report voluntary exits separately. Track how many players reach the boss, median boss time (target 45–90 s) and median wall time of successful runs (target 13–15 min). Separate reading time from combat. Never add dead time to meet a duration goal.
* Watch for a cluster of deaths just after 10:00. If players miss the warning, fix communication first. If they understand it and still die immediately, reduce wave 11's initial shooter count. If repeated rescues make the first ten minutes feel disposable, test stronger clean-wave incentives.
* If one item wins over 70% of at least 20 offers, compare by weapon and experience before tuning it. If players take longer than 12 s per draft, shorten the descriptions and highlight the delta. If players kite without engaging, test the optional challenge reward.
* Change one variable per comparison and replay the same seed. Record results alongside the schedule before promoting any target to a promise.
