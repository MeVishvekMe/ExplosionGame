# Explosion Game

Survive waves in a top-down arena. Each kill scores one point and restores your dash. Every fifth kill gives six seconds of Overdrive with unlimited ammunition and double fire rate. Your best completed run is saved locally.

## Play in a browser

Use a desktop browser with WebGL 2, a mouse and a keyboard. Click **Play** to load the game. Your best score is stored in that browser for the current site.

## Endless survival

Clear all enemies to advance. Ranged enemies enter on wave two and heavies on wave four. Every fifth wave is a rush from alternating directions. Clearing a wave restores 12 health, or 25 after a rush. Enemy speed, numbers and arrival frequency increase gradually, with up to 14 active enemies.

Open Settings from the title or pause menu to adjust music and sound effects separately, mute everything or toggle camera shake. The browser stores these preferences locally. Leaving the browser tab pauses a run. Returning to the main menu ends it.

## Build and host

1. Open the project in Unity 6000.7.0f1 with Web Build Support installed.
2. Open **File > Build Profiles**, select **WebGL**, then choose **Switch Profile** if needed.
3. Choose **Build And Run** to preview, or **Build** and select `Builds/Web` for a static site. The profile uses the global scene list with only `Assets/Scenes/GameScene.unity`.
4. Publish the contents of `Builds/Web` together, with `index.html`, `menu.css`, `menu.js`, `arena.jpg` and `music.m4a` beside the `Build` directory. The Web template includes the controls and loading screen. Decompression fallback is enabled.

For local testing after a build, run `python -m http.server 8765 --bind 127.0.0.1 --directory Builds/Web` from the repository root and visit [the local game](http://127.0.0.1:8765/). Opening the HTML file directly skips the HTTP server Unity needs.

The shared PC quality preset uses the built-in render pipeline. Windows uses Direct3D 11. To test in the editor, open `Assets/Scenes/GameScene.unity` and press Play.

## Iframe embedding

The default `PROJECT:Explosion` WebGL template fits a centered 16:9 game inside the iframe and fills unused space with black. Set the iframe height using the parent page’s layout. For a borderless player with no bars, give the iframe itself a 16:9 aspect ratio.

```html
<iframe src="/game/index.html" title="Explosion Game" allowfullscreen
        style="display:block;width:100%;aspect-ratio:16/9;border:0;background:#000"></iframe>
```

## Web audio

The Explosion web template starts the full stereo track after Unity initializes. Serve `music.m4a` as `audio/mp4` with byte-range support for efficient buffering. The browser pauses music when the tab is hidden. If autoplay is blocked, the next click or keypress starts it.

The WebGL build processor excludes the original music from the game data for this template. The editor and desktop builds use the original MP3. If the track changes, update the web copy with FFmpeg from the project root before rebuilding.

```sh
ffmpeg -i Assets/Sound/backgroundMusic.mp3 -vn -c:a aac -ar 32000 -ac 2 -b:a 64k -movflags +faststart Assets/WebGLTemplates/Explosion/music.m4a
```

## Controls

| Action | Control |
| --- | --- |
| Move | WASD or arrow keys |
| Aim and shoot | Mouse and hold left click |
| Dash toward the pointer | Right click or Space |
| Slash nearby enemies and block shots | F |
| Pistol / shotgun | 1 / 2 |
| Reload | R or empty the magazine |
| Play again after defeat | R or Enter |
| Pause or resume | Esc or P in the browser, Esc on desktop |

The pistol holds six rounds. The shotgun holds two shells and fires five pellets per shell.
