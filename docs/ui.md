# One interface for Blast n Dash

[Refactor guide](README.md) / Proposed UI · [Open the screen study](preview.html)

Build the interface around the round characters. Give controls a bold silhouette and a shallow lower edge, keep the center clear for aiming and use cyan to tell the player what is ready. The repeating arena rings on Home and the round cooldown marks should look like they came from the same drawing.

## Palette contract

Keep the existing colors. Put these named values in one theme consumed by the scene HUD and the runtime menu. Keep artwork colors intact. The two near-identical sets of highlight shades already exist, so assign them to different surfaces.

| Current source | Values | Use |
| --- | --- | --- |
| GameMenu Ink / Night | `#020921` / `#020719` | Opaque HUD plates and menu background / outside edge and shadow |
| Arena illustration | `#0B203D` / `#194462` | Raised cards and decorative rings |
| SliderTrack / ToggleOff / ToggleOn | `#203352` / `#263953` / `#069DAD` | Secondary buttons, tracks, switched-on track and primary lower edge |
| Cream / Muted / TipSoft | `#FFFAF0` / `#B0C7E7` / `#CCDCF8` | Primary copy, secondary values, help |
| Cyan / PrimaryText | `#60E6EF` / `#10142B` | Primary action with dark text, keyboard focus on dark, ready abilities |
| Yellow / title accent | `#FFCF40` / `#FF7175` | Rewards and meaningful deltas / title, danger and warnings |
| Scene HP fill | `#FF6868` | Health fill with separate numeric HP on Ink |
| PlayerMechanics floor | `#0F192D` / `#1B2B45` / `#314D6C` | Floor, lines, crosses. Keep quieter than projectiles. |
| PlayerMechanics HUD | `#53EBFF` / `#FFD24E` / `#A2BDD6` | Retain for in-world pings, hit sparks and trails. Route interface labels through the theme. |

Use a word, shape or count alongside every state color. A broken ring and “Rescues off” replace the rescue icon at 10:00. Hostile paths use stripes or expanding rings. Friendly tracers are short, solid lines. Test without bloom, motion and sound. Target 4.5:1 body text contrast and 3:1 large display contrast against the final backing. Keep labels off translucent scenery and colored fills.

## Layout and type

* Use the existing uGUI and TMP. Keep separate HUD and menu canvases for sorting, both using Scale With Screen Size, **1920 × 1080, Expand**. Anchor to actual edges. The desktop web fallback is 960 × 540, so the values below are halved there. The preview uses that smaller coordinate system.
* Start at a 36-unit outer margin, with gaps of 8, 16, 24 and 32. Use 24 padding on compact plates and 40 on cards. Standard button height 88, primary 108. Use 24-unit radii and an 8-unit lower lip on buttons. Keep icon targets at least 88 square. Give focus enough room outside the visual. Use unit transform scale for layout.
* Use [Liberation Sans SDF](../Assets/TextMesh%20Pro/Resources/Fonts%20%26%20Materials/LiberationSans%20SDF.asset) throughout. Use 26 for uppercase tags, 30–32 for body and key hints, 40 for actions, 48–52 for counters and item names, 76 for headings. Treat the italic two-line wordmark as art. Test TMP glyphs for arrows, minus signs and every numeral. Use fixed-width numeric slots to prevent the clock and ammo shifting.
* Keep the middle 60% of the screen width between 22% and 77% of height free of persistent interface. Reserve that space for the reticle, enemies and warnings. A wave announcement lasts at most 1 s before control returns. Use a short line below the clock during play.

## Screen decisions

| Screen | What the player needs | Layout and behavior |
| --- | --- | --- |
| Home | What am I trying to do? | Left column with title, rule in two lines, Start run, Controls, Settings and local best. Right half keeps the sprite encounter. Move master volume to Settings. Keep mute and fullscreen available from Settings or utilities. |
| Combat | Can I survive, fire or escape? | Top left shows HP and numeric max, score and rescue state. Top center shows wave, elapsed time and seconds left. Top right groups the 2:1 minimap and pause. Bottom left shows weapon, magazine and reload. Bottom center holds up to seven small item icons, each with a rank mark. Bottom right shows dash and F slash, always present. |
| Rush / objective | Where should I move? | Change the wave label to Rush, point toward incoming flanks and put the optional six-kill counter under the clock. Hide the counter when inactive. Never cover the reticle. |
| Draft | What changes if I choose this? | Freeze the world, darken the arena and place three 528 × 528 cards in one centered row with 32 between. Show category, icon, name, effect in at most four short lines and one yellow number or delta. Give each the same space. Show pick number, healing and keyboard help. |
| Pause | What do I have and how do I get back? | Resume first, build names with ranks and effects on focus, Settings, Controls, Main menu. Confirm abandoning an active run. Restore the exact parent and previous focus on Back. |
| Settings / controls | Can I adjust this without losing progress? | Align labels left, controls right. Keep master, music, effects, mute, shake, render scale, bloom and vignette. Keep fullscreen reachable. Show on/off words, values and focus. Add the item selection row to existing bindings. Tip reads “Every kill restores dash. Slash incoming shots to block them.” |
| Boss | When is it safe to commit? | Replace the wave countdown with BigBig and a segmented HP bar. Keep elapsed time. Distinguish lane charge, fan wind-up and phase change by shape as well as color. |
| Victory / loss | What happened and what can I do next? | Show time, wave, score, best, build, seed and rescues. Victory offers Go endless and Bank & finish. On death, name the last damage source and focus Play again. R retries on defeat only. Enter activates the focused action. |

## Interaction contract

| State | Treatment |
| --- | --- |
| Normal | One cyan primary action. Rail-colored secondary actions with Cream text. Static dark plates have no button lip. |
| Hover / keyboard focus | Lift the visual 4 units on hover. A 4-unit cyan outline with a gap follows keyboard focus, Cream on cyan. Never move the hit target. |
| Press / disabled | Press the face down 4 units in 100 ms. Disabled controls stay still, use Muted text and give a reason when relevant. |
| Empty / recovering | Keep ammo at 0 until reload finishes. Replace the hint with duration and a filling track. Use the same track and tenths of a second for dash and slash. A kill snaps the dash indicator to Ready once movement finishes. |
| Hurt / healed | Briefly show the value lost or restored beside HP. Below 25% show a low-health label. No full-screen flashing. A plate block consumes a pip with a distinct cue. |
| Picked | Confirm once with a 160 ms highlight, a short sound and an icon in the tray. Use unscaled UI time. No automatic choice or time limit. |

Use one EventSystem, one active input surface per state, explicit selectable neighbors, and a visible initial selection. Disable raycasts on labels, art and passive HUD plates. Block weapon polling while the pointer activates pause. Freeze combat before showing a draft. Require a fresh input after release so a click cannot buy a card or fire through it. Left / right select, Enter or click commits. Esc / P opens pause over the draft and resumes to that same draft. Tab loss never chooses an item.

## Before approving the art

Check 960 × 540, 1280 × 720, 1920 × 1080, 1024 × 768 and 2560 × 1080 in the actual player, including an iframe. Compare with 50% and 100% render scale. Verify one-digit HP, 130 max HP, 0 ammo, seven icons, a long name, six-digit score, 100-minute clock, rush warning and focus outlines. Inspect the screen with an incoming shot behind each corner. Move threats or add an edge cue if the HUD hides them. Do a second pass after adjusting the tightest layout.

The HTML study samples the main screens. Its navigation bar and clickable item tray are review controls. Settings are local to the page, the arena is illustrative, and the results are an independent sample. The Unity implementation still needs the full state and input checks above.
