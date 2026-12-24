# Playable How to Play and first-run cues

## How to Play mini-game

Let players practice a complete round at any time from Home. Agree on a short scenario with the developer. Map each essential rule to an action and visible feedback. Reuse the real controls, timing, and gameplay rules in a forgiving practice space.

- Show the goal, let players try each core action, then combine those actions to score or progress. Demonstrate hazards, failure and recovery, and how the round ends. Cover distinct mode rules with extra practice steps where needed.
- Give immediate feedback and quick retries. Brief prompts or clips can support practice. Watching or clicking Next alone cannot complete the lesson.
- Offer Back throughout and Replay and Play at the end. Use local stand-ins for teammates or rivals. Keep practice out of live matches, scores, rewards, saved progress, and the first-run flag.
- For a climbing game, let players jump a gap, recover from a fall at a checkpoint, then time a moving platform jump to reach the goal. Test that each step responds to actual input.

## First playable run

Teach the first playable run automatically. **How to Play** on Home remains available on every launch for players who want to review the rules.

### When to teach

A suggested policy for interrupted runs is to mark teaching seen when the first actionable cue actually becomes visible. This prevents a visit to Home, a failed load, or a lobby disconnect from consuming the first lesson. Do not wait for a successful action or a completed run.

1. Load the local profile's tutorial flag before entering play. Capture a separate `teachThisRun` decision once for this run.
2. Introduce one cue just before its action becomes useful. Give the player time to notice it. Keep physics, input, timers, and other players running.
3. On the first visible cue, persist `tutorialSeen = true` via the [save provider](../systems/saves.md). Continue this run's sequence using the captured decision. A write failure should still suppress repeats while the game remains loaded.
4. Retire a cue on success, after a brief opportunity, or as it leaves view. Skip cues for actions already learned. Ignoring every cue must leave the game playable.
5. On retry and later launches, omit automatic cues. Manual help or an optional replay must not erase progress or change a teammate's state.

## Examples by genre

| Game | First cue | When it disappears |
| --- | --- | --- |
| Endless runner | Paint a jump glyph and the active binding on a wall before a forgiving gap. Repeat on the next wall only if useful. | The player jumps or passes the wall. |
| Racing | Place braking markers on the approach to the first bend. | The car exits the bend. |
| Puzzle or board | Briefly outline one legal move while accepting every legal choice. | Any move or a short timeout. |
| Twin-stick action | Pulse the movement control once, then show an aim direction near a harmless target. | Movement or aim is detected, or the prompt expires. |
| Live multiplayer | Show a personal cue at spawn or on a local HUD edge. | The player acts or leaves spawn. No shared countdown waits. |

Match current bindings. A touch player should see a gesture or button glyph, while keyboard users see the mapped key. Keep essential hazards, board cells, and other players visible. Avoid modal tips, forced slow motion, mandatory swipes, and full-screen overlays during active play.

**Review test** — Play once without following the hints and once while acting earlier than expected. Both runs should proceed normally. Reopen How to Play afterward and confirm the objective and inputs are still easy to find.
