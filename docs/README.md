# Blast n Dash · Refactor guide

**[Continue on another PC](handoff.md)** · Current implementation, decisions, checks and open work. [Combat effects and DOTween](effects.md)

> [Current prototype](prototype.md) · Endless waves, one choice after the first clear, separate best. The timed schedule and seven picks are deferred.

**Deferred design study with seven choices across a run.** The first time a player dashes away from a pack, the enemies chase them. With Wake Mine, the next dash leaves a trap. A kill from that trap restores dash and gives them an opening to dive back in.

[Open the interactive UI study](preview.html) in a desktop browser from the local checkout. Choose **Start run → item icons → one card → Pause** to see a sample build change. The tabs jump to individual examples. The study uses repository sprites and works offline. Its settings and illustrative combat never touch the Unity project.

![Proposed item selection showing Wake Mine, Quick Hands II and Blast Plate](screens/draft.png)

## Start here

| Question | Page |
| --- | --- |
| What exists and what currently depends on the HUD? | [Source audit and current controls](current-game.md) |
| How long should a session last? | [Wave schedule, rescues, boss and endless](run-design.md) |
| What replaces Overdrive? | [Nine items, draw rules and example builds](items.md) |
| How should each screen look and respond? | [Palette, layout and input](ui.md) |
| Which art and audio can we use commercially? | [Asset shortlist and license checks](assets.md) |
| What should change first and how do we verify it? | [Implementation order, tests and playtest sheet](refactor.md) |

## Proposed first release

| Combat time | Player experience |
| --- | --- |
| 0:00–0:45 | Learn the pistol and dash reset. Take the first item. |
| 0:45–3:40 | Block a bird's shot, fight a heavy and complete a three-pick build. |
| 3:40–10:00 | Survive two rushes. Take three more items. Early knockouts cost up to 10 points and grant a rescue. |
| 10:00–12:00 | Rescues end. Survive two final waves and make the seventh pick. |
| 12:00 onward | Beat BigBig, bank the run or keep the build in endless. |

The working assumption is a **ten-minute minimum for uninterrupted runs**. Voluntary exits remain available. Menus, drafts and lost focus do not advance combat. The proposed successful session is about 13–15 minutes including ordinary choice time. These are starting values to playtest. The prototype retains endless waves and offers one upgrade.

## Visual direction

Keep the navy grid, cyan actions, coral characters and yellow rewards. Use one font family for interface text, one button family and one set of spacing rules. The [Unity hangar](ui.md) uses the existing Akira Expanded Demo font across the prototype. Confirm rights to retained project assets before commercial release. No external packs are bundled here.

![Proposed Home using the original characters](screens/home.png)

![Proposed combat HUD with readable health, wave time, ammunition, dash and slash states](screens/arena.png)

## Proposed timed milestone (deferred)

Build only waves 1 and 2 first. Remove the fifth-kill effect, keep the dash refund, offer three working choices at 45 seconds and carry the chosen effect into the bird encounter. Test a held mouse button, a tab switch and a retry. Expand to the remaining waves once each choice feels distinct.

The source audit records the original game. The prototype notes track implementation. The screens are browser mockups, not Unity captures. No runtime scripts, scenes, project settings or builds need to change to review these documents.
