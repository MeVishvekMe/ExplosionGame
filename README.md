# Blast n Dash

[Development handoff and setup](docs/handoff.md) · [Editable VFX and DOTween](docs/effects.md)

Survive waves in a top-down arena. Each kill scores one point and restores your dash. Clear wave one to choose Wake Mine, Quick Hands, Wide Arc or Wide View for the rest of the run. The prototype saves a separate local best.

[First-clear playtest and upgrade details](docs/prototype.md)

## Play in a browser

Use a desktop browser with WebGL 2, a mouse and a keyboard. Click **Play** to load the game. Your best score is stored in that browser for the current site.

## Pick a drone

[Unity Home preview and editing guide](docs/ui.md)

Click a drone, use the Home arrows or press Left and Right. Play starts a fresh run with the displayed drone. After defeat, return to Home and choose again. Every drone can still take a wave-one upgrade.

| Drone | Starting perk |
| --- | --- |
| Dart | Dash recharges in 2.4 seconds instead of 3 |
| Orbit | Slash every 0.5 seconds instead of 0.67 |
| Bastion | Start with 125 HP and heal up to 125 |

## Endless survival

Clear all enemies to advance. The red Watcher chases you. A yellow cannon marks the ranged Watcher from wave two. Armored Watchers join on wave four. Every fifth wave is a rush from alternating directions. Clearing a wave restores 12 health, or 25 after a rush. Enemy speed, numbers and arrival frequency increase gradually, with up to 14 active enemies.

Open Settings from the title or pause menu to adjust music and sound effects separately, mute everything or toggle camera shake. The browser stores these preferences locally. Leaving the browser tab pauses a run. Returning to the main menu ends it.

## Build and host

1. Open the project in Unity 6000.7.0f1 with Web Build Support installed.
2. Open **File > Build Profiles**, select **WebGL**, then choose **Switch Profile** if needed.
3. Choose **Build And Run** to preview, or **Build** and select `Builds/Web` for a static site. The profile uses the global scene list with only `Assets/Scenes/GameScene.unity`.
4. Publish the entire generated folder with its relative paths intact. The Explosion template loads Unity directly. Unity manages menus and music.

For local testing after a build, run `python -m http.server 8765 --bind 127.0.0.1 --directory Builds/Web` from the repository root and visit [the local game](http://127.0.0.1:8765/). Opening the HTML file directly skips the HTTP server Unity needs.

To test in the editor, open `Assets/Scenes/GameScene.unity` and press Play.

## Iframe embedding

The current template fills the supplied viewport. Use a 16:9 iframe for the prototype. Automatic letterboxing remains pending.

```html
<iframe src="/game/index.html" title="Blast n Dash" allowfullscreen
        style="display:block;width:100%;aspect-ratio:16/9;border:0;background:#000"></iframe>
```

## Controls

| Action | Control |
| --- | --- |
| Move | WASD or arrow keys |
| Aim and shoot | Mouse and hold left click |
| Dash toward the pointer | Right click or Space |
| Slash nearby enemies and block shots | F |
| Reload | R or empty the magazine |
| Pick upgrade | Click a card or use left/right arrows and Enter |
| Return to drone selection after defeat | R or Enter |
| Pause or resume | Esc or P |

The drone fires from its nose with a six-round pistol. Shots are 0.2 seconds apart. Reloading takes 1 second or 0.8 seconds with Quick Hands. The [gameplay HUD](docs/ui.md#gameplay-hud) shows ammunition, reload progress and ability cooldowns.
