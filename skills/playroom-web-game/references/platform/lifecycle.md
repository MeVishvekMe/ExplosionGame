# Focus, visibility, and recovery

Use the active game mode to decide what happens when the game loses focus, the tab is hidden, or the player switches apps. Handle both window blur and document visibility changes. Make repeated events safe. Moving focus between controls inside the game or resizing the iframe alone is not a background transition.

| Active mode | On focus loss or backgrounding | On return |
| --- | --- | --- |
| Single-player | Immediately pause gameplay, including physics, timers, spawns, input, scoring, and gameplay audio. | Keep the game paused until Resume. Reset elapsed time so nothing advances during the pause. Preserve any earlier manual pause. |
| Local multiplayer | Keep the match running. Clear held actions without triggering an automatic pause. | Restore elapsed match time and advance relevant game state before accepting input. Respect an explicit shared pause that already existed. |
| Online multiplayer | Keep the match running. Never send an automatic pause request. Release held actions and keep synchronization active while the browser allows it. | Reconcile with the current match state. Handle disconnections, expired turns, and completed matches before accepting input. |

## Browser constraints

Use the [Page Visibility API](https://developer.mozilla.org/en-US/docs/Web/API/Page_Visibility_API) alongside focus events. A browser can throttle timers or suspend [animation callbacks](https://developer.mozilla.org/en-US/docs/Web/API/Window/requestAnimationFrame) in a hidden tab. Keep multiplayer match progression independent of rendered frames. For online play use the authoritative match clock. For local play record time and reconstruct elapsed events, turns, and outcomes if execution was suspended. Avoid replaying every missed render frame or a burst of old sounds.

For example, after ten seconds away from a running 30-second countdown, solo play should still show 30 seconds. Multiplayer should show about 20 seconds or the updated authoritative outcome. A turn-based game without a clock remains available to other players under its normal rules.

## Shared handling

- On Play, focus the game surface and unlock audio from the gesture. Consume menu input before activating gameplay bindings.
- On blur, release keys, pointers, virtual sticks, and charge actions. On pointer cancellation or capture loss, clear the affected input even if focus stays inside the game.
- When hidden, suppress local audio without changing the saved volume and suspend unnecessary rendering. Reset the render clock on return. Keep multiplayer simulation time separate.
- When the iframe is resized, refit the display without restarting the game. A CSS-hidden iframe can still belong to a visible document. Do not depend on an unimplemented Playroom SDK.
- Save at meaningful checkpoints. A browser may dispose of a background tab. On Home, restart, or disposal, release scene-owned resources and listeners. Keep a single shared mixer until full teardown.
