# Input and touch controls

Map hardware and on-screen inputs to the same game actions. A keyboard jump, gamepad jump if supported, and touch jump should share the same cooldown, buffering, and simulation rules.

## Touch toggle placement

| Supported devices | Toggle behavior |
| --- | --- |
| Desktop and mobile | Show a **Touch controls** icon button on Home and a labeled toggle in Settings, even with a mouse connected. |
| Mobile only | Make all required actions touch-accessible. A toggle is optional. |
| Desktop only | Keep keyboard and pointer controls usable. A touch toggle is optional. |

Tapping the Home icon toggles gameplay touch controls immediately. Give it an accessible name and pressed state, plus a visible on/off cue that works without color. Keep both controls synchronized in both directions.

Use a saved choice first. A reasonable initial default is on for touch-first input and off for a fine pointer. A touchscreen laptop can have both. Avoid repeatedly switching modes based on the last event. Persist an explicit choice and update cues and control visibility together.

Disabling touch controls hides the virtual gameplay layer and clears its held actions. Keep menu taps working, especially Home, pause, and the toggle itself. For direct-manipulation games, explain what the toggle changes, such as displaying control handles, and preserve a usable route back to settings. Avoid a toggle with no effect.

## Eight mobile requirements

Apply all eight to every title supporting mobile, including its menus and help.

1. Offer a tap or visible alternative for every essential hover action.
2. Provide a touch alternative for every action bound to right-click.
3. Allow the complete game flow without a hardware keyboard. Name editing can use the on-screen keyboard, and the default name must allow immediate play.
4. Support simultaneous touches wherever actions can overlap, such as steering while firing.
5. Prevent accidental page scrolling while handling gameplay gestures. Preserve deliberate scrolling in help and Credits.
6. Prevent accidental text selection on gameplay surfaces. Preserve editing and selection in intentional text fields.
7. Clear interrupted touches on cancellation, capture loss, app switch, and focus loss. Never leave a virtual button pressed.
8. Keep essential gameplay information, hazards, and targets visible outside the areas normally covered by thumbs. Verify both thumbs in use on a real phone.

## During play

- Track each active pointer separately. Test movement plus jump or aim plus fire. Bind local players to distinct input regions or devices.
- Reject presses in black bars. Track each accepted drag through release, even when the finger crosses a boundary. Handle cancellation, focus loss, scene exit, and toggle-off as release paths.
- Suppress browser gestures only where they conflict with play. Avoid duplicate mouse events from a touch and prevent the same press from triggering both UI and gameplay.
- Check actual CSS-sized targets on a phone, spacing between neighboring actions, and whether a thumb obscures hazards. A larger invisible hit region is useful if it stays inside the frame and does not overlap another action.
- Limit keyboard capture to the focused game. Keep keyboard navigation, the volume slider, and text entry in a lobby usable without moving a character.

See [coordinate mapping](../platform/aspect-ratio.md) and [focus recovery](../platform/lifecycle.md).
