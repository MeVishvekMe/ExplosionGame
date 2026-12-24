# Home, menus, and HUD

Keep each game's visual identity. Standardize what players can find and how it behaves. Apply the same [fixed frame](../platform/aspect-ratio.md) from loading through results.

## Required surfaces

| Surface | Player-facing behavior |
| --- | --- |
| Home | Prominent **Play**, visible **How to Play**, and small corner icons for **Credits** and **Settings**. The Master volume slider is optional. If absent, a mute/unmute icon button is required on Home. |
| Multiplayer Home only | Show an editable [Player name](player-modes.md) prefilled with `Player` or a generated nickname. Starting with the default must work. |
| Settings | Always show a Master volume slider with its value and a separate mute toggle. Provide Back. |
| Credits | Show [asset credits and AI disclosures](../assets/credits.md), source links, license details, and an accessible Back action. |
| How to Play | Launch a [playable mini-game](tutorials.md) covering the goal, controls, rules, and outcomes. Provide a clear route back to Home. Keep it available after automatic instruction ends. |
| Game menu | Show the same Master volume slider with the current value. Keep the path back to the previous screen clear. |
| Pause menu | Show Master volume directly. Offer Resume for pausable play. In a live match label the surface as a menu and explain whether play continues. |

A shared menu can serve more than one role. Keep sliders directly accessible in game and pause menus even when Settings is separate. Read and update a single [audio state](../systems/audio.md).

For games supporting both desktop and mobile, include a compact [Touch controls](controls.md) icon button on Home and a labeled toggle in Settings. Show the same on/off state on both. Keep both reachable by touch even when gameplay touch controls are off.

## Home hierarchy

Give Play the strongest contrast and leave clear space around it. Keep How to Play secondary. Place Credits and Settings in either corner inside the safe area. Use a consistent icon style and generous hit areas around small glyphs. Give buttons accessible names, hover and focus labels, visible focus rings, and distinct muted and unmuted states.

Look for icons at [Game-icons.net](https://game-icons.net/), [Google Material Symbols](https://fonts.google.com/icons), or another source. Check each icon against the [commercial-use rules](../assets/licensing.md) and record its attribution before shipping.

## Layout examples

- **Landscape** — Put the primary action in the central area and secondary actions in a compact row or side column. Reserve bottom corners for thumbs. Keep status information away from the player's forward view.
- **Portrait** — Stack primary actions, use a horizontal track if showing a slider, and group touch controls within reach near the bottom. Keep the path ahead and upcoming hazards visible.
- **Small displayed frame** — Preserve the primary action, help, Credits, Settings, audio, and any applicable name field and touch toggle. Reduce decorative art and secondary stats before shrinking labels or hit targets. Long help and credits can paginate inside the frame.

Use the example matching the title's fixed ratio. Reflow spacing and text as available size changes. Never relocate menu items into the bars.

## Transitions

Consume the click that closes a menu so it cannot fire a weapon or make a move underneath. Restore keyboard focus to the originating control on back navigation. Reopen pause after a volume change and verify the value matches Settings. If Resume is unavailable after a match ends, show results instead.
