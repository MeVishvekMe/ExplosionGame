# Single-player and multiplayer

One title has one frame. The selected ratio applies to the lobby, player selection, play area, pause, reconnect, scoreboard, and results. Joining a second player never changes the outer frame.

## Player name on Home

For local and online multiplayer, show a labeled, editable **Player name** field directly on Home before joining or hosting. Omit it from single-player-only games. In mixed-mode games, make it available on Home when multiplayer is selected.

- Prefill a usable value such as `Player` or a generated nickname. Keep it stable while navigating menus. Players can start without typing or signing in.
- Allow editing by keyboard and touch. Trim surrounding whitespace on commit. Restore the default for blank input. Render names as plain text, and keep long names inside the frame.
- Use the chosen name consistently in the lobby, match, and results. Keep player identity separate from the display name so duplicate names are safe. For multiple local seats, distinguish defaults such as `Player 1` and `Player 2`.

Apply [focus behavior](../platform/lifecycle.md) according to the active mode, including in mixed-mode games.

## AI opponents and bots

When bots compete with players, ask the developer which skill levels and play styles fit the audience. Propose Easy, Normal, and Hard in match setup to keep Home uncluttered. Confirm the default and selector placement. Explain how proposed changes affect existing matches and wait for approval before changing UI or making major behavior, balance, or architecture changes.

- Apply the selected level to actual decisions on match start and retry. Label bots as AI. Give them the same information, legal actions, movement limits, and cooldowns available to a human in that role. No hidden input reading or instant counters.
- Give bots a coherent goal. Let them commit to a plan, respond to visible changes, and recover from mistakes. Vary timing and precision within believable limits. Avoid repetitive scripts, constant direction changes, and arbitrary mistakes.
- Easy can miss a setup or react late while still pursuing the objective. Normal should recognize common threats and recover. Hard should anticipate likely moves and execute more consistently while remaining fallible. Tune decision quality before changing stats.
- In a board game, vary planning depth and recognition of threats. In a racing game, vary braking consistency, line choice, and overtaking judgment. Compare against human play where available.

## Single-player

Pause gameplay clocks, spawns, input, and gameplay audio together when the player pauses, the game loses focus, or the document becomes hidden. Keep menu navigation and the volume slider responsive. Reset accumulated elapsed time on resume. At retry, release active pooled objects and clear run-specific state while retaining preferences and tutorial history.

## Local multiplayer

- Allocate each player's view and HUD inside the same outer rectangle. A shared board may need no split. For split-screen, compare side-by-side and stacked subdivisions inside the chosen ratio using actual phone sizes.
- Reserve distinct inputs per player. Check simultaneous presses, crossed touch regions, and disconnected controllers. Do not silently assign both players to the same controls.
- Use one device master volume. Only an explicit shared pause stops all local players together. Losing focus leaves the match running. Track teaching by profile when available. For guests sharing one anonymous save, use a single device flag and keep help available to everyone.

## Online multiplayer

- Use the same world bounds and fair sight lines at all display sizes. A larger iframe must not reveal extra opponents or walkable space.
- Separate local preferences and hints from shared rules, scores, and timers. Joining, opening help, or seeing a tutorial must not stall another client.
- If the session cannot pause globally, show a local menu with **Match continues** and the volume slider. Release held actions and prevent click-through. Keep the connection and required synchronization active. Losing focus never requests a match pause.
- After interruption, reconcile with the authoritative session before accepting new actions. Handle a match that ended during absence. Avoid awarding the same reward twice on reconnect.
- Treat local saves as player-owned convenience data. Validate competitive outcomes through the game's authority. The future cloud-save placeholder does not provide matchmaking, networking, or score validation.

**Two-client check** — Start one fresh profile in a small embed and one returning profile in an expanded frame. Change the first player's audio and open its menu. Confirm that only the first sees automatic cues, the other player's audio is unchanged, and both see the correct match state.
