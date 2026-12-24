---
name: playroom-web-game
description: Build, adapt, or review games embedded in the Playroom website. Apply Playroom's web game standards to Unity, Godot, Phaser, HTML5, and other engines across desktop, mobile, single-player, and multiplayer.
---

# Playroom web games

Identify the engine and version, existing integrations, title ID, target devices, player modes, and save needs. Preserve the game's art direction and existing valid choices. For a new title, use the [game brief](references/quality/game-brief.md) to resolve consequential gaps. For a scoped fix, change only the relevant systems and report any other gaps separately.

## Ask before changing the game

Before applying any UI change or major change prompted by this skill, compare the proposed work with the developer's request and the current game. This includes moving a button, redesigning a menu, changing gameplay or controls, migrating saves, and restructuring core systems. Adding the skill alone does not authorize those changes.

For decisions the developer has not already approved, briefly describe what would change, why, and what players or existing systems would be affected. Group related questions, recommend an option, and offer to keep the current behavior. Wait for explicit approval before implementing those changes. Continue independent work within the agreed scope. Preserve declined choices and report any remaining gaps.

When building or adapting a game, include these questions before designing Home where applicable. Skip decisions already answered for this title. Record the agreed scope and choices in the game brief.

1. What should players practice in the How to Play mini-game? Propose a short playable round specific to the game that covers its core mechanics and outcomes.
2. Can we put a Master volume slider on Home so desktop players can adjust just the game? If the developer declines or space is tight, use a one-click mute/unmute icon.
3. For games supporting desktop and mobile, where should the Home touch icon and Settings toggle fit in the existing layout?

## Playroom requirements

- Each game runs on its own domain inside a Playroom iframe. Playroom expands that same iframe for fullscreen. Fit the game to the space the child actually receives, including on return from fullscreen. Preserve the current session.
- Choose **one** aspect ratio per title, **16:9 landscape** or **9:16 portrait**. Contain and center the whole game, with opaque black bars everywhere else. Use the same ratio for every screen, device, player count, and mode. Never rotate, stretch, crop, or switch ratios to fill a device.
- Make **Play** the primary Home action. Keep **How to Play** visible and use small corner icon buttons for **Credits** and **Settings**. Verify commercial rights for every icon. Games targeting both desktop and mobile also show a **Touch controls** icon button on Home and a labeled toggle in Settings. Both change and display the same saved on/off state. Keep touch navigation usable when gameplay controls are off.
- Only multiplayer games show an editable **Player name** on Home. Prefill it with `Player` or a generated nickname. Allow play without typing.
- For AI opponents or bots, provide selectable difficulty and [human-like play](references/gameplay/player-modes.md#ai-opponents-and-bots). Ask the developer to approve the selector UI and any major changes to AI behavior, balance, or architecture before implementation. Verify each level in actual play.
- When focus is lost or the game goes into the background, automatically pause solo play. Local and online multiplayer matches continue. Clear held inputs in every mode.
- Mobile games must pass all eight [mobile input requirements](references/gameplay/controls.md), including touch-only navigation and recovery from interrupted touches.
- Use only assets cleared for commercial web-game use without fees or royalties. Verify rights per asset and keep evidence. Credits must identify assets, creators, original source links, licenses, and any AI-generated or AI-assisted asset work. Exclude coding assistance from AI disclosure.
- Automatically teach during the first playable run. Put timely cues in the game world without pausing, stealing input, or requiring acknowledgement. Later sessions skip automatic teaching. Make **How to Play** a replayable [mini-game](references/gameplay/tutorials.md) teaching the full game through player actions. Text, videos, or GIFs alone are insufficient.
- Normalize each raw audio file to **−16 LUFS integrated** before import. Balance individual sources and mix SFX and background music independently. The Home **Master volume** slider is optional. Without it, Home must show a one-click mute/unmute icon button. Settings must always include a **Master volume** slider and a mute toggle. Keep sliders in the game and pause menus. Synchronize all controls. Snap to 0 through 100 in steps of 10. Zero silences every game sound. Remember the last nonzero volume across sessions and restore it on unmute, even from zero.
- Persist preferences and tutorial state locally. Use browser `localStorage` behind a replaceable provider for saved progress. Include a future cloud provider placeholder where needed. Keep cloud sync disabled.
- Target **60 FPS** during active foreground gameplay on every supported desktop and mobile device. Pool reusable objects. Bound work, allocations, and rendering cost. Profile actual web builds and distinguish measured results from targets.

## Choose the relevant guides

For a new game, cover all applicable categories. For a focused task, read only the affected guides and the matching engine notes. The requirements above apply throughout. Defaults and suggestions in the guides may be adapted to the game.

| Task | Read |
| --- | --- |
| Integrate with Playroom | [Iframe and fullscreen](references/platform/iframe-fullscreen.md) · [Frame and coordinates](references/platform/aspect-ratio.md) · [Focus and lifecycle](references/platform/lifecycle.md) |
| Design screens and play | [Menus and HUD](references/gameplay/menus-hud.md) · [Input and touch](references/gameplay/controls.md) · [Tutorials](references/gameplay/tutorials.md) · [Player modes](references/gameplay/player-modes.md) |
| Source or credit assets | [Commercial-use rules](references/assets/licensing.md) · [Credits and AI disclosure](references/assets/credits.md) · [Asset register](references/assets/asset-register.md) |
| Implement shared systems | [Master audio](references/systems/audio.md) · [Saves and cloud boundary](references/systems/saves.md) · [Object pooling](references/systems/object-pooling.md) · [Performance](references/systems/performance.md) |
| Integrate the engine | [Unity Web](references/engines/unity.md) · [Godot Web](references/engines/godot.md) · [Phaser](references/engines/phaser.md) · [HTML5](references/engines/html5.md) · [Other engines](references/engines/general.md) |
| Improve or verify a release | [Standard test matrix](references/quality/testing.md) · [Release checklist](references/quality/release-checklist.md) · [Deferred recommendations](references/quality/recommendations.md) |

Keep SDK integration and other deferred proposals on hold. For reviews, give reproducible findings and separate required fixes from recommendations. For implementation, run the applicable checks in the embedded game when available. Report the chosen ratio, modes and inputs, what was verified, and remaining device, host, or performance gaps. Never count a standalone build or editor preview as verification inside Playroom.
