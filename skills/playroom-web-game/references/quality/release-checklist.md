# Playroom release checklist

Test the exported game on its own domain inside the Playroom iframe. Record the build, title ID, chosen ratio, modes, browser, iframe size, device, and input method. Mark each applicable check passed, failed, or untested. Include a reproduction step for failures. Use a disposable profile for storage tests.

## Embedded launch and fullscreen

- [ ] Open the title through Playroom. The game loads without blocked assets or frame errors. There are no unexpected scrollbars or unstyled flashes outside the frame.
- [ ] Use Playroom’s fullscreen button and exit repeatedly. The same iframe expands and shrinks. The current game, menu, or live connection survives. Check taps and keyboard focus after each transition.
- [ ] Test inside the iframe with third-party storage unavailable. Check that a player can still start, change preferences, and see when progress is temporary.

## Frame and interaction

- [ ] Run the [standard display matrix and stress tests](testing.md) on the exported game. Record each outcome, including 50 restarts, sustained play, and memory comparisons.
- [ ] For mobile titles, verify all [eight mobile requirements](../gameplay/controls.md) on a phone, including touch-only operation, gesture conflicts, interruption recovery, and thumb clearance.
- [ ] Inspect loading, Home, help, Credits, lobby, match, menu, pause, and results. Only black appears outside the frame. Check small screens for truncated labels, unreachable buttons, and HUD overlap.
- [ ] Rotate during play, change fullscreen, and resize the parent without resizing the window. Restore after a zero-sized host. The same run and view survive.
- [ ] Press near each corner and the center at normal and high pixel density. Pressing a bar does nothing. Dragging off the frame and releasing leaves no held action.
- [ ] Test simultaneous movement and action, then cancel a touch or switch apps. Verify no stuck input or unintended page scroll. Confirm that tapping a menu control never fires a gameplay action.

## Home and menus

- [ ] Home exposes Play, How to Play, and accessible Credits and Settings corner icons. Verify icon licenses and hit areas.
- [ ] Settings always contains a Master volume slider and mute toggle. At every supported size where Home lacks a slider, verify a visible Home mute/unmute button works in one click or tap and updates Settings.
- [ ] Play the How to Play mini-game with each supported input. Try mistakes, recovery, core actions and round outcomes. Exit early and replay. Confirm practice leaves progress and first-run cues intact.
- [ ] Multiplayer Home includes an editable Player name prefilled with `Player` or a generated nickname. Start without typing, edit it, try blank input, and verify the chosen name in the lobby and results. Confirm the field is absent on solo-only titles.
- [ ] For AI opponents, run the [difficulty tests](testing.md). Have players try each level without seeing its name and describe the differences, believable mistakes, and any unfair reactions. Record results and retest after tuning. Mark human feedback pending if unavailable.
- [ ] Open the game menu and pause menu. Both expose the master slider. Verify that pausing solo stops gameplay while leaving the menu usable.

## Asset rights and Credits

- [ ] Compare the exported assets with the [asset register](../assets/asset-register.md). Confirm every item is cleared for commercial web-game use at no cost and without royalties. Remove anything with unresolved rights.
- [ ] Open Credits from Home on desktop and mobile where supported. Check scrolling, Back, and focus in normal and expanded iframe sizes. Every game has Credits, even with entirely original assets.
- [ ] Verify every asset or group names the creator, explains its use, and includes applicable source and license links, modifications, and required notices. Check links without navigating away from Playroom. Test the fallback when new tabs are blocked.
- [ ] Confirm AI-generated and AI-assisted assets are individually identifiable. Check edits to third-party assets against the original credits. Omit coding assistance and avoid unsupported claims about upstream AI use.

## First run and preferences

- [ ] With fresh storage, open Home and reload before playing. Enter play and ignore every hint. Check that the game advances and accepts controls throughout, and that each cue expires.
- [ ] Act before a cue times out. Confirm it responds to success. Retry and reload after seeing the cue. Automatic teaching stays off. How to Play remains available and review does not reset progress.
- [ ] For desktop and mobile titles, turn Touch controls off via the Home icon and back on via Settings using touch alone. Repeat in reverse and verify both controls stay synchronized after reload. Confirm visible state, matching input hints, saved choice, working desktop controls, and touch access to turn controls back on.
- [ ] In Settings, game and pause menus, and on Home if a slider is present, use supported inputs to move through all 11 values. Verify each surface reflects the others. Mute at 30 in Settings, trigger UI and gameplay sounds, reload, and unmute from Home if available or Settings. Confirm the level returns to 30. Drag from 70 to zero, reload and confirm silence. Unmute once and verify all sliders and output return to 70. While explicitly muted, commit 40 then zero. Verify unmuting restores 40.
- [ ] Save progress, reopen, and check a second game or profile for isolation. Test blocked storage, invalid data, a newer save version, and a failed write. Play remains available. Verify any fallback warning and absence of cloud traffic.

## Audio preparation and mix

- [ ] Verify [−16 LUFS integrated](../systems/audio.md) for every raw audio file prepared for import. Record short-effect measurement handling, investigate invalid readings, and check decoded exports for clipping.
- [ ] Adjust individual source gains and verify SFX and BGM can be balanced independently. At master 100, trigger overlapping sounds and check that critical cues remain clear and the output does not clip.

## Modes and performance

- [ ] Blur the focused game while still visible, then separately hide the tab during solo play. Both must pause immediately. On Resume verify no jump in simulation time or audio burst. Leave and re-enter repeatedly, checking for duplicate loops, input handlers, and sounds.
- [ ] For local and online multiplayer, verify the match continues on blur and while hidden. Check elapsed time or turn state on return. For local multiplayer, check every player's controls and HUD simultaneously. For online games, connect two clients with different host sizes. Open one menu, background one client, and reconnect. Verify pause semantics, independent settings and cues, and correct shared state.
- [ ] Verify [60 FPS](../systems/performance.md) during typical and busy foreground play at both iframe sizes on supported devices. Record device, duration, sustained FPS, median and 95th-percentile frame time, peak pool use, and misses.
- [ ] Stress peak spawns and repeat several restarts. Released objects have no stale callbacks, hitboxes, or player IDs. Check that gameplay spawns remain reliable and retained memory stabilizes after warm-up. Report emulation separately from measurements on physical hardware.
