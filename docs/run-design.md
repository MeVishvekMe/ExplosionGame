# A twelve-minute run with an open end

> The current prototype uses only the drone pistol. References below to shotgun perks, pellets and weapon switching are historical design notes and are excluded from the current build.

> [Current prototype](prototype.md) · Endless waves, one choice after the first clear, separate best. The timed schedule and seven picks are deferred.

[Refactor guide](README.md) / Proposed game rules

Give players a reason to dash **toward** danger. A kill refunds dash, a slash can turn a volley around, and a good item can turn an escape route into an attack. Every two waves the player should have a new trick to try or a new pattern to read.

## The promise to the player

> Survive twelve waves. Choose an item between fights. Defeat BigBig to bank your score or keep going for a new record.

The proposed default guarantees **at least 10 minutes of active play** for a player who stays in the run. A successful run reaches the boss at **12:00**. Aim for 45–90 seconds to win that fight. Seven picks averaging 8 seconds each put a typical clear around **13:41–14:26** of wall time plus short transitions. Reading longer is fine. The boss has no hard timeout. A voluntary exit can always end the session early. These are design targets, not measured completion times.

* Count only unpaused simulation time while controlling the character in waves, the boss fight or endless. Display elapsed time and derive wave time from that same clock. Freeze both during drafts, countdowns, rescue transitions, focus loss, pause and results. Never add background-tab time on return.
* **Before 10:00** lethal damage breaks the current streak, removes up to 10 points without going below zero and records one rescue. Clear nearby hostile shots, move to the safest sampled open position, restore 60 HP and dash, and grant 2 seconds of protection. Keep items, wave time and enemy HP. Show “Rescued · −N score” with the actual deduction. Suppress input during the short rescue transition. No rescue can farm kills or refill plates.
* **At 09:30** warn “Rescues end in 30s.” At 10:00, after wave 10, say “No more rescues” on the draft and replace the lifeline indicator with a broken ring. From the first wave 11 tick onward zero HP ends the run. Explain this on Home and Pause. A zero-rescue clear earns a clean-run stamp, with no stat advantage.
* Test whether players become careless because of rescues. Compare rescue counts, risky dash attempts and first-ten-minute engagement. Keep meaningful consequences by tracking clean waves and the high score. Never force someone to wait for the clock to quit.

## Combat schedule

Start with the following data. The end times are cumulative combat time. Gap is seconds between individual spawn attempts while under the cap. C, B and H mean chaser, bird and heavy. Cycle the listed pattern in order. Each wave opens immediately with up to three staggered entries 0.4 s apart, then uses the regular gap. A pick happens **after** the listed wave.

| Wave | Length (s) | End | Cap | Gap (s) | Pattern | What changes | Pick |
| --- | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | 45 | 00:45 | 4 | 2.00 | C C C | Teach hold to fire, then kill to dash again. | 1 |
| 2 | 55 | 01:40 | 5 | 1.90 | C C B | One shooter teaches the slash. | 2 |
| 3 | 60 | 02:40 | 6 | 1.80 | C B C C B | Split opposing packs so a gap stays open. | — |
| 4 | 60 | 03:40 | 7 | 1.70 | C C B H C C | First heavy. Telegraph the slower rocket. | 3 |
| 5 | 65 | 04:45 | 8 | 1.35 | C B C | Rush. Alternate sides in groups of three. | — |
| 6 | 65 | 05:50 | 9 | 1.55 | H C C B C | Push a lane open through chasers to reach the heavy. | 4 |
| 7 | 60 | 06:50 | 9 | 1.45 | B C C B C H | Two birds approach on one flank. | — |
| 8 | 65 | 07:55 | 10 | 1.40 | C H C C B B | Combine a heavy lane and a bird flank. | 5 |
| 9 | 65 | 09:00 | 11 | 1.35 | C B C H C B | Rotate spawn side every 15 seconds. | — |
| 10 | 60 | 10:00 | 12 | 1.05 | C C B | Rush. Switch flanks after every pair. End rescue coverage. | 6 |
| 11 | 60 | 11:00 | 12 | 1.25 | C C H B C | Open with a readable chaser lane after the warning. | — |
| 12 | 60 | 12:00 | 14 | 1.15 | C H C B C B | Rehearse the boss fan with staggered pairs of birds. | 7 |

Apply a base speed multiplier of `min(1.35, 1 + 0.03 × (wave − 1))`. No extra rush multipliers on top of this table. Limit concurrent shooters including heavies to 1 in waves 1–2, 2 in 3–5, 3 in 6–9 and 4 thereafter. Replace excess shooters with chasers. Stagger muzzle releases by at least 0.25 s and preserve the full warning. Keep a safe travel lane and never skip a spawn-distance check to fill the cap.

**Pacing rules.** When capped, drop the attempt. Never accumulate spawn debt. When the arena has been empty for 0.75 s, advance one regular attempt and restart the gap. If the player is near a boundary, rotate an unsafe spawn point to another valid flank or skip it. Show an edge warning for 0.6 s before entry. Rush and normal patterns share the same budgets.

**At the bell.** Stop queuing entries, cancel telegraphs and retire remaining enemies and shots without kill rewards. Clear lingering mines. Restore dash and 8 HP, or 15 HP after a rush. Refill both magazines and cancel any pending reload or equip cleanly. Use a 1 s unscaled transition into the next fight. On draft waves, hold indefinitely for [one of three items](items.md) before that transition. Pause and focus loss freeze the transition too.

**Keep kills worthwhile.** The timer lets someone kite, so add a visible optional challenge in waves 3, 6, 9 and 12. Score **six kills in the final 20 seconds without taking damage** for +5 bonus points. Start counting at 20 s remaining. A damaging hit resets the counter until completed. A plate block is safe. Pay once and lock the checkmark. Keep the counter near the clock, with no modal. No challenge changes the wave length. If players routinely ignore it, test a larger reward before adding more mechanics.

## BigBig showdown

Reuse the recognizable heavy silhouette with an extra ring and a separate boss bar. Prototype **90 hit points**. Count each projectile or slash as a hit and cap a single shotgun trigger at three boss hits. Disable normal heavy growth and speed-on-hit. Retain ordinary contact and shot damage for the first test.

1. **Above half HP** alternate a marked lane charge and a three-rocket fan. Lock aim on a 1 s striped lane, then move 18 units in 0.6 s and recover for 1.5 s. For a fan, light the muzzle for 0.8 s, then fire at −22°, 0° and +22° at speed 16. Leave 1.5 s after firing. The player can dash across the lane or slash the volley.
2. **At 45 HP** interrupt once for a 1 s double-ring pulse. Use two fans offset by 11° with a 0.7 s gap, then one charge. No invulnerability during recovery. Spawn a pair of chasers every 12 s while fewer than two adds are alive, up to two. These give dash resets even on a long fight.
3. **On defeat** clear remaining danger, award the usual kill point once and save the clear immediately. Offer **Bank & finish** or **Go endless**. If a lethal hit lands on the same tick as the winning hit, honor the win. Keep the earned clear if endless ends badly.

## Endless and replay

Continue at wave 13 with the same build and elapsed clock. Cycle the patterns of 11, 12 and a rush, with a boss rematch after every five endless waves. Use 60 s per wave. Keep 14 active enemies, four ordinary shooters, 0.55 s minimum ordinary shot warning and a 1.5× movement ceiling. Each completed five-wave block cuts the 1.15 s starting spawn gap by 0.05 s to a floor of 0.85 s and adds 10 boss HP up to 140. Alternate flank order on repeat blocks. Never shorten the boss warnings. Continue until death or voluntary banking between waves.

Keep local records for best score under these rules, best endless wave and clean clears. Preserve the old score separately because the scoring rules changed. Display the seed, build, elapsed combat time, rescues, cause of death or victory, and a single large **Play again**. Retry generates a fresh seed. No permanent power, currencies, shops or daily timers in this pass.
