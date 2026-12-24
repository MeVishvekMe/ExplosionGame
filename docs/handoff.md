# Blast n Dash development handoff

**Resume here.** The current build is an endless Unity prototype. The next milestone is a playtest of the new combat effects and UI motion on the destination PC. Get feedback before expanding gameplay or redesigning another screen.

## Open on another PC

1. Extract the whole source archive into a new folder. If using Git instead, first confirm all changes and new files have been committed and pushed from the source machine. A checkout of main alone may be older. Preserve every Unity .meta file.
2. Install Unity **6000.7.0f1** in Unity Hub. Add Web Build Support for browser builds. Add the folder containing Assets, Packages and ProjectSettings as a project. Allow time for package restore and the first import. Unity regenerates Library, Temp and IDE files.
3. Open [GameScene](../Assets/Scenes/GameScene.unity), select a 16:9 Game view and enter Play Mode. DOTween is included under Assets/Plugins. Avoid importing a second copy. Best score and settings are local to each player installation.
4. Read the [controls](../README.md#controls), [prototype rules](prototype.md), [Canvas guide](ui.md) and [effects guide](effects.md). With .NET 10 installed, run `dotnet run --project Tests/RunChecks.csproj` from the project root for standalone rules checks. These do not exercise scene wiring.

## Agreed and implemented

| Area | Current behavior |
| --- | --- |
| Run | Clear all enemies to advance. Each kill adds one point and refreshes dash. Overdrive is replaced by a single untimed choice after wave one. The best uses ExplosionGame.RunV2.PrototypeBest and leaves the original record intact. |
| Upgrade | Wake Mine leaves a dash trap, Quick Hands cuts reload from 1 to 0.8 seconds, Wide Arc increases slash radius from 5 to 6.5, and Wide View increases orthographic size from 25 to 35. The item stacks with the drone perk and expires on restart. |
| Camera | Both views follow the interpolated player in LateUpdate with 0.55 damping on both axes. Movement keeps the same zoom. |
| Home | Option B refined using the supplied reference. Dark grid, cyan highlights, Akira Expanded Demo, large preview, arrows, three thumbnails and visible Play. Choose each run. Dart has a 2.4 s dash cooldown, Orbit a 0.5 s slash cooldown and Bastion 125 HP. |
| Enemies | One red Watcher family. Chasers start on wave one, marked shooters join on two and armored rocket heavies on four. Existing attacks remain. Enemy1, Birb and BigBig are legacy prefab names. |
| Combat and HUD | Six-round pistol fires from the nose. Shotgun, switching and gun model removed from play. Top score, wave, remaining count, minimap and pause. Bottom HP, ammo, dash, slash and upgrade. Home and HUD are native editable Unity Canvas objects. HTML files are historical studies only. |
| Effects | Option A with bloom. Gold rounds, twin cyan dash trails and a Watcher burst with flash, broken ring and debris. Custom editable prefabs, no Asset Store pack required. Settings → Bloom also toggles halo layers. |
| Motion | DOTween 1.3.045 animates [slash weapons](effects.md#slash-weapons), the Home selector, drone hover, secondary button feedback and HUD announcement fades. Menu motion continues while combat time is paused. |

## Validation and remaining work

The last Unity Play Mode check ran in an isolated project copy. It exercised selection at zero time scale, Play, simultaneous effects, glow on and off, cleanup and bounded burst reuse. See [glow on](screens/effects.png) and [glow off](screens/effects-off.png). These are staged frames. The temporary capture harness is excluded. Editor search indexing and package manager shutdown errors appeared in the temporary run. Check the Console on a clean import.

- [ ] On the new PC, cycle all three drones, start each, clear wave one, test each item across separate runs and verify retry clears the item. Check pause, settings and keyboard focus.
- [ ] Dash into a wall, chain kills and watch a crowded rush with Bloom both ways. Check that enemy shots stay legible. Get feedback on brightness, duration and menu motion.
- [ ] Build and test WebGL in a browser and iframe. Check performance, audio, input, persistence, small resolutions and ultrawide layouts. The latest effects pass has only been checked in the Editor.
- [ ] Review draft, pause, settings, instructions and defeat screens for consistency and Inspector editability. Confirm which screen to refine next. Additional DOTween transitions and effects for mines and enemy weapons are possible follow-ups.
- [ ] Before distribution, review [asset rights](assets.md), especially Akira Expanded Demo and bundled third-party files.

## Scope and collaboration

Keep changes incremental. Show visual alternatives before building a new screen, ask for decisions on major changes, report what passed and update docs with each pass. Use the [Playroom skill](../skills/playroom-web-game/SKILL.md). Keep the UI in Unity and expose tuning through the Inspector.

[Current-game](current-game.md) records the old baseline. [Run design](run-design.md), [item pool](items.md) and [refactor plan](refactor.md) include future proposals. Timed waves, seven picks, rescues, a boss finale and banking a win are deferred. Do not treat those proposals as the current implementation or an approved backlog.
