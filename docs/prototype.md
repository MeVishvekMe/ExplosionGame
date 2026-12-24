# First-clear playtest

[Design guide](README.md) · Unity 6000.7.0f1 · Single player · Desktop mouse and keyboard · 16:9 target

The developer chose to keep endless clear-all waves and replace Overdrive with one permanent-for-the-run choice. The first four chasers trigger the draft when all are dead. There is no timer. Kills still score one and refund dash. Normal clears restore up to 12 HP and rush clears up to 25. The selected drone sets max HP independently of the HUD.

The Home and result screens read the prototype best from `ExplosionGame.RunV2.PrototypeBest`. The original `ExplosionGame.BestScore` is untouched. Settings use the existing keys. Retry reloads the scene with no item.

## Drone selection

See the [starting perks](../README.md#pick-a-drone). The [editable Home Canvas](ui.md) previews Dart by default. Arrows cycle without starting a run. Play commits the displayed selection. Retry returns to Home without a saved pick. The confirmed perks stack with the first-clear upgrade. Dart recharges dash in 2.4 seconds, Orbit slashes every 0.5 seconds and Bastion starts with 125 maximum HP.

All three drones face the same Watcher variants. The basic red Watcher chases, the yellow-marked shooter fires bullets from wave two and the armored heavy fires rockets from wave four. Each keeps its original attack and collider.

Check that cycling in either direction wraps, Settings preserves the preview and Play equips the displayed hull. Verify a Dart kill bypasses its recharge, Orbit can combine the shorter cooldown with Wide Arc, and Bastion can heal back to 125. After defeat press R and check that a fresh Dart starts at 100. Check the ranged and heavy hit areas against their new art.

## Combat display

The [bottom console](ui.md#gameplay-hud) is editable in GameScene. Firing uses a fixed emitter at the drone nose. The shotgun, weapon switching, weapon animations and visible gun have been removed from play. Legacy source assets remain in the project.

## Try four runs

Open GameScene, press Play and start a run. Clear wave one. Choose with a click or left/right and Enter. Try a different card each run.

| Pick | What to try in wave two |
| --- | --- |
| Wake Mine | Lead a wounded chaser toward you and dash away. The white circle arms yellow after 0.35 s. It hits once per enemy within 4 units when triggered. A new dash replaces it. It expires 3 s after placement. |
| Quick Hands | Empty the six-round magazine. The pistol reloads in 0.8 s instead of 1 s. Try R after firing one shot. |
| Wide Arc | Aim toward a ranged Watcher shot and press F. The hit area stays centered 4 units ahead and grows from radius 5 to 6.5 for hits and blocks. |
| Wide View | Check that the view smoothly widens by 40% after selection and returns to the original zoom on retry. |

Check that moving, stopping and dashing keep the same zoom before and after each pick. Hold fire through the first clear. Confirm the draft waits for release. Pause with Esc, enter Settings, return, switch tabs and resume. Check that the focused card survives. Hold the selecting click and verify no shot fires on return. Clear wave two without another pick. Retry after defeat and verify the item is gone.

## Verification and feedback

Run `dotnet run --project Tests/RunChecks.csproj` with .NET 10 for health, retry isolation, one-pick and stat checks. Unity batch Play Mode checks covered Home, both wrap directions, selecting Orbit, Settings and Back, Help, Credits and starting with Orbit via button callbacks. A separate batch run exercised the HUD, pistol shots, empty reload, pause and resume, Quick Hands, damage, kill score and draft visibility via scripted calls. The HUD preview uses a forced upgrade and damage to show the layout. Physical input and gameplay playtesting are still pending for physics, card readability, held input, pause, focus loss, audio and saving. No embedded browser or performance measurements yet.

Record which pick changed your tactics, whether the mine was readable, and when you wanted another choice. Decide on pacing before expanding the catalog or switching to timed waves. The [browser study](preview.html) illustrates the longer proposal.
