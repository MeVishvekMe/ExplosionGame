# Seven choices, nine items

**Future slash upgrades** — [Solar Cleaver and Twin Fangs](effects.md#slash-weapons) are playable through the Inspector. Keep Frost Edge as the starting weapon. When the draft gains weapon upgrades, apply one replacement style for the run through PlayerMechanics. The current draft offers Wake Mine, Quick Hands, Wide Arc and Wide View.

> The current prototype uses only the drone pistol. References below to shotgun perks, pellets and weapon switching are historical design notes and are excluded from the current build.

> [Current prototype](prototype.md) · Endless waves, one choice after the first clear, separate best. The timed schedule and seven picks are deferred.

[Refactor guide](README.md) / Proposed run items

Replace Overdrive with a choice after waves **1, 2, 4, 6, 8, 10 and 12**. Stop combat, show three distinct items, take one, then resume. Nothing carries into a fresh run. Drop the fifth-kill trigger entirely. Every kill still gives one point and restores dash. The most satisfying item should change where you aim or when you move.

## Starting values for testing

Each pick unlocks rank 1 or advances an owned item to rank 2. Rank 2 replaces the first value. All nine items are eligible from the start. No rarity tiers, inventory management or new action keys. Keep the same symbol wherever an item appears.

| Item · ID | Offer text at rank 1 | Rank 2 | Trigger and limits |
| --- | --- | --- | --- |
| **Wake Mine** · `wake` | Leave a mine where your dash starts. | Radius 4 → 6. | Arms after 0.35 s, triggers on enemy entry or occupancy, expires after 3 s. One hit per target. Replace the previous mine on dash. |
| **Slipstream** · `slip` | Dashing loads one round into your held gun. | Load 2 instead. | Once per dash start, respect capacity. A running reload still finishes on schedule. A full gun banks nothing. |
| **Wide Arc** · `arc` | Slash farther and block more shots. | Radius 6.5 → 8. | Base radius 5, center stays 4 units forward. Draw the real area. One hit per enemy per slash regardless of collider count. |
| **Return Fire** · `return` | Block a shot to fire it back along your aim. | Fire a pair at ±6°. | One activation per slash, even when several shots are erased. Friendly shots travel at 22 units/s for 1.5 s. Each deals one hit and stops on impact. |
| **Parting Shot** · `parting` | Your last pistol round can hit a second enemy. | Hit up to 3 total. | Check ammo before spending the round. Each target once, one hit per target. Requires a piercing projectile path. |
| **Buckshot** · `buck` | Fire 7 pellets per shell instead of 5. | Fire 9. | Same ±15° spread, 0.25 s lifetime and one shell cost. Roll each pellet separately. Multiple pellets may hit the same enemy. |
| **Quick Hands** · `quick` | Cut reload time by 20%. | Cut time by 35% total. | Multiply base duration by 0.80 or 0.65. Scale animation and progress together. Equipping is unchanged. |
| **Blast Plate** · `plate` | Block the first damaging hit each wave. | Block the first 2. | Refill at wave or boss start. Check invulnerability first. A block gives the usual 0.75 s protection. No recharge on a rescue. |
| **Field Kit** · `kit` | Gain 15 max HP and heal 15 now. | Gain another 15 and heal 15. | Max 115 / 130. Cap all healing at current max. Show both numbers, even if previously full. |

For Quick Hands show the new duration for the active gun. For upgrades, show the exact old and new value on every card. Use the same data to generate the text and the effect.

## Make the draw fair and reproducible

* Group IDs into movement (wake, slip), slash (arc, return), guns (parting, buck, quick) and defense (plate, kit). Draw from a sorted list with a run-specific seed independent of spawn and pellet randomness. Log the seed, draft index and catalog version for tests.
* At the first draft draw one movement, one gun and one slash item. On later drafts, reserve one slot for an owned upgrade if eligible, one for an unowned item if possible and fill from the rest. Sample uniformly without replacement within each pool. Shuffle the final positions. If both gun-specific items appear, the third must work with either weapon.
* A maximum of seven picks from nine two-rank items always leaves enough choices. For a smaller debug catalog, show the actual number remaining. If empty, award 10 HP capped and advance. A missing icon uses the item name. Avoid blank cards or a spin until a valid ID appears.
* Commit once by draft ID, then dismiss. Opening controls, losing focus, or returning from pause preserves the same three IDs, order and focus. Holding fire, Space or Enter across the transition must never select a card. Allow click or arrows and Enter after release. Keep 1 / 2 for weapons.
* Use the same seven-pick build for the boss and endless. Later rewards are score and the usual healing. Keep the run seed and item list on the results screen for discussion. No permanent damage upgrades in the first release.

## Playtests that reveal whether a build is fun

**Bait and escape.** Choose Wake Mine, Slipstream and Buckshot. Lead a pack toward a wall, dash through a gap, turn and shoot the front enemy. The mine catches the tail. Any kill can reset dash, but only the next deliberate dash can plant another mine. Watch for a player turning back to check the detonation.

**Play the volley.** Choose Wide Arc, Return Fire and Blast Plate. Wait for the heavy and birds to line up. Slash through the fan and aim the return at a bird. Check that a well-timed block reads differently from a plate absorbing damage. A reflected shot can score, never reflect again.

**Line up the last round.** Choose Parting Shot and Quick Hands. Funnel chasers into a line for the sixth shot. Slipstream can postpone that shot by topping up the magazine. Show that tradeoff on the next offer if both are present.

All damage sources enter one hit/death path with attacker, source and unique target IDs. Award kills once even when a pellet, slash and mine arrive together. Despawns, end-of-wave cleanup and destroyed hostile projectiles grant nothing. Clear mines and transient projectiles before opening a draft.
