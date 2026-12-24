# Standard test matrix

Run these tests against an exported game on its own domain inside the Playroom iframe. Pair the results with the [release checklist](release-checklist.md). Record the build, mode, device, browser, iframe size, input method, and whether a real device or emulation was used. Mark each case passed, failed, untested, or inapplicable with a reason.

## Display tests

Set the iframe's available content area to each size in CSS pixels. Use only the expected frame column matching this game's fixed ratio. Values assume no insets. Repeating decimals are rounded to two places. Allow for renderer pixel rounding.

| Scenario | Iframe | 16:9 frame | 9:16 frame |
| --- | --- | --- | --- |
| Small mobile | 360 × 640 | 360 × 202.5 | 360 × 640 |
| Modern mobile | 390 × 844 | 390 × 219.375 | 390 × 693.33 |
| Landscape mobile | 844 × 390 | 693.33 × 390 | 219.375 × 390 |
| Tablet | 768 × 1024 | 768 × 432 | 576 × 1024 |
| Laptop | 1366 × 768 | 1365.33 × 768 | 432 × 768 |
| Desktop | 1920 × 1080 | 1920 × 1080 | 607.5 × 1080 |
| Ultrawide | 2560 × 1080 | 1920 × 1080 | 607.5 × 1080 |
| Square iframe | 800 × 800 | 800 × 450 | 450 × 800 |
| Reference landscape | 1280 × 720 | 1280 × 720 | 405 × 720 |

At each size, inspect Home, help, Credits, applicable player-name entry, lobby, gameplay, menus, and results. Confirm centered black bars, readable controls, no clipping, and accurate corner and center input. Test the chosen ratio through both orientations. On phones, verify all [eight mobile input rules](../gameplay/controls.md).

## Stress and recovery tests

Use a disposable save profile. Record failures with the exact action sequence and observed outcome.

| Case | Exercise | Pass condition |
| --- | --- | --- |
| Restarts | Restart **50 times** in the same iframe, including mid-action and from results. | Each run starts cleanly. No duplicated callbacks, audio, stale collisions, or accumulated input. |
| Fullscreen | Expand and restore the iframe repeatedly while loading, playing, and in menus. | No reload, lost session, or displaced pointer targets. |
| Focus and tabs | Lose focus while visible, switch tabs, and switch apps during play. Repeat with a held input. | Solo immediately pauses. Local and online multiplayer continue. No held action persists. Compare time or turn state using the [focus guide](../platform/lifecycle.md). |
| Rotation | Turn a phone both ways during a run and while editing a multiplayer name. | The ratio stays fixed and the run, field value, and controls remain usable. |
| Blocked storage | Deny access and simulate failed writes. | Play continues with in-memory preferences and a temporary-save warning where applicable. |
| Corrupted save | Insert malformed data and test a newer schema separately. | No startup crash or silent destruction of recoverable progress. |
| Slow network | Throttle the connection on a cold load and while fetching later assets. | No double initialization. Loading can finish or surface a recoverable failure. |
| AI difficulty, if present | Select each level, start and retry. Repeat matched scenarios across several seeds and swap sides where possible. Include an unexpected player move and a recovery opportunity. | Verify the active level and compare decisions, response times, errors, and outcomes against the same baseline. Stronger levels should perform better overall. Check for stalls, loops, and unfair knowledge. |
| Muted audio | Set zero, reload, change scenes, pause, and resume. | UI, music, and effects remain silent until the player raises the volume without explicit mute or selects Unmute to restore the last nonzero level. |
| Multi-touch | Hold movement, perform another action, then interrupt one touch. | Independent actions behave correctly. No scrolling, selection, or stuck controls. |
| Sustained play | Run a prolonged session spanning repeated busy waves or rounds. Record duration and compare early and late samples. | Foreground play sustains [60 FPS](../systems/performance.md) on supported devices. No progressive input lag, broken simulation, or audio buildup. |
| Multiplayer reconnect | Disconnect one client, allow the match to advance, and reconnect. Repeat when the match ends during absence. | Other players continue. The returning player sees current state or results, without duplicated rewards. |
| Memory | Capture comparable samples after warm-up, during restarts, after restart 50, and after prolonged play. | Retained memory and live object counts stabilize. Investigate sustained growth or pool exhaustion. |

## Evidence to retain

Record sustained FPS and frame-time distribution for typical and busy play, in both regular and expanded embeds. Note the duration, refresh rate, and any power restrictions. Record memory, pool counts, and the restart number at which any regression appeared. Keep real-device results separate from simulated sizes. A test that could not run remains untested.
