# Asset choices and commercial-use checks

[Refactor guide](README.md) / Art and sound

**Use Kenney UI Pack as the single source for controls.** Start with one plain rounded panel, button, slider and knob. Match the existing oval characters and bold silhouettes. Apply the [game palette](ui.md) after removing baked color from tintable surfaces. Keep the existing sprites in Unity during concept review and check their provenance. The [preview](preview.html) uses local art and original interface shapes. It does not contain downloaded packs.

## Combat drones · selected direction

Explore one cyan player and one coral chaser on the dark grid. [Compare three pairs](screens/drones.png) or open the [editable SVG](screens/drones.svg). The lower row illustrates aim at small scale. Players will choose between Dart, Orbit and Bastion. [Try the selection preview](drones.html) with the arrow keys or buttons. This offline study resets on reload. Watcher is the selected enemy. The existing shooter and heavy use marked Watcher variants. In-game scale is pending review.

The comparison board is an original AI-assisted vector study. [Kenney’s Top-down Tanks Redux](https://kenney-assets.itch.io/top-down-tanks-redux) is a CC0 reference. No pack files were imported or used in the drawings. The Unity prototype uses transparent 432 px PNG exports of the project’s AI-assisted vectors. Include this artwork disclosure in release credits. Source files and exports share names under `docs/screens` and `Assets/Sprites`.

| Hull | Source | Use |
| --- | --- | --- |
| Dart, Orbit, Bastion | [Dart](screens/dart.svg), [Orbit](screens/orbit.svg), [Bastion](screens/bastion.svg) | Home and player, 100 pixels per unit |
| Watcher | [Chaser](screens/watcher.svg), [Ranged](screens/watcher-ranged.svg), [Heavy](screens/watcher-heavy.svg) | Enemy prefabs, 96 / 84 / 50 pixels per unit respectively |

## Shortlist

These are specific creator pages, checked on 2026-12-23. Each Kenney listing below identifies its game assets as CC0. [Kenney's FAQ](https://kenney.nl/support) confirms commercial use and optional attribution. [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) permits modification and commercial distribution. It does not grant trademark rights or imply endorsement. Leave out Kenney's logo and platform branding. A voluntary credit could read “UI and effects by Kenney (kenney.nl)” once those assets are actually used.

| Source | What to take | Where to use it and how to decide |
| --- | --- | --- |
| [Kenney UI Pack](https://kenney.nl/assets/ui-pack) · CC0 | One button family and panel, slider parts | First priority. Use a neutral face, retain one lower lip, set slice borders inside the straight edges. Test at a square pause target and a wide Play button. If the corners distort, adjust the border in Sprite Editor. |
| [Kenney Input Prompts](https://kenney.nl/assets/input-prompts) · CC0 | Keyboard and mouse subset only | Controls rows, short tutorial prompts, draft instructions. Keep text equivalents. Use one keycap style. Verify right and left click at 960 × 540. |
| [Kenney Game Icons](https://kenney.nl/assets/game-icons) · CC0 | Evaluate monochrome utility symbols | Compare a complete set against the existing [menu icons](../Assets/UI/Sprites). Keep the current family if the pack lacks a matching symbol. Use the original item symbols in the preview as drawing references. |
| [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) · CC0 | Audition a quiet tick, confirm and back | One tick per real focus change, rate limited to 8/s. Reserve the brighter confirmation for a locked choice. Route through effects and master volume, including while time is frozen. |
| [Kenney Particle Pack](https://kenney.nl/assets/particle-pack) · CC0 | Evaluate a simple spark and soft ring | Dash departure, successful block, boss wind-up. Start with one small burst per event, pool it, verify that disabling bloom preserves the warning. Keep hostile shot cores opaque. |

Only the listings and terms were reviewed. Treat the shape and sound descriptions as selection criteria until the archives have been inspected. A storefront's “free” filter alone does not establish commercial rights.

## Existing assets to resolve

| Asset | Decision before shipping |
| --- | --- |
| [Liberation Sans](../Assets/TextMesh%20Pro/Fonts/LiberationSans.ttf) | Former menu font. If bundled, ship the [bundled OFL 1.1 notice](../Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt) and copyright with desktop and web distributions. Review reserved names if modifying the font. See the [OFL FAQ on game bundling](https://openfontlicense.org/ofl-faq/). |
| [Akira Expanded Demo](../Assets/Font) | No commercial permission was established from the project files. The prototype uses the existing Akira Expanded Demo SDF across Home, menus, HUD and draft. Confirm distribution rights or replace before commercial release. |
| [Player and enemy art](../Assets/Sprites) | Record authorship or licenses. Prioritize a redrawn bird using two swept wings, the existing yellow crest, a coral body, dark eyes and a cyan rim. Use the current four poses as timing references if cleared. Check both sprite renderers in [Birb.prefab](../Assets/Prefabs/Birb.prefab), the animation, muzzle, minimap and collider. Keep the hit area unchanged. |
| [Sound folder](../Assets/Sound) | Confirm the origin and commercial distribution rights for the background track, both weapon clips, dash and enemy death. Replacement menu clicks do not clear the existing music. Keep proof for each retained file or commission/record replacements. |
| Old menu buttons and [background](../Assets/UI/Art/MenuBackground.jpg) | Check actual references, source ownership and build inclusion before cleanup. Retire redundant files only after the new screens pass comparison. |

## Import handoff

1. Download from the linked creator page at implementation time. Save the pack version, included license and archive hash with the project's records. Check the license against the exact archive. Keep unselected source files outside Unity's import tree.
2. Store selected source assets by creator and pack, for example `Assets/Art/ThirdParty/Kenney/UIPack/`. Keep project-specific derivatives in `Assets/UI/Theme/`. Record the original filename, crop, tint or outline changes and every runtime use.
3. For smooth UI, start with Sprite (2D and UI), full rect, alpha, bilinear, no mipmaps, no lossy compression on small icons. Inspect on WebGL. Set 9-slice geometry on panels, preserve icon aspect, atlas only frequently co-visible UI. Keep a single copy of each tintable face.
4. Add a row per shipped selection to the release log below. Verify the built player and hosted files contain the required notices. Test with the browser cache empty. Do not assume a text file under Assets is automatically distributed.

| Shipped file | Creator / page | Version / date / hash | License file and required notices | Changes | Used by | Reviewer |
| --- | --- | --- | --- | --- | --- | --- |
| _Pending import_ | — | — | — | — | — | — |
