# Combat effects and interface motion

In Unity, open each prefab in Prefab Mode. The sprite children show the full-size artwork. Use the Inspector to change their Transform, Sprite Renderer color, opacity, material and sorting order. Enter Play Mode for timing. Changes made only during Play Mode revert on exit.

| Effect | Edit | Behavior |
| --- | --- | --- |
| Gold round | [Bullet](../Assets/Prefabs/Bullet.prefab) | Two Bolt layers, Taper and Glow travel with the projectile. Keep the root collider, scale and rigidbody unchanged for visual-only edits. |
| Cyan dash | [Twin jets](../Assets/CombatFX/Twin%20jets.prefab) | Each jet sheds six reusable cyan sparks as it travels. The sparks fade with the jets and stay visible with Bloom off. Child Y coordinates are relative to trail length. Set engine offset, maximum length, release lifetime and opacity on Combat Effect. Dash duration and movement stay in PlayerMechanics. |
| Watcher explosion | [Watcher break](../Assets/CombatFX/Watcher%20break.prefab) | Adjust flash fraction, lifetime, opacity, expansion and spin. Move fragments to set their final spread. Add new debris to Fragments. Up to 14 bursts are reused per scene. |

The Player in GameScene holds the dash and burst prefab references. The Halos array identifies which renderers to hide when Bloom is off. Settings also controls URP Bloom in GameVolumeProfile. Solid shapes remain readable with glow disabled. The project uses original procedurally authored sprites under Assets/CombatFX.

## Slash weapons

Every run starts with **Frost Edge**. Solar Cleaver and Twin Fangs are implemented for future upgrades and are excluded from the live draft. To preview them, enter Play Mode, select Player in GameScene, change **Player Mechanics → Slash Style** and press F. The next attack uses the new style. Exit Play Mode to restore the default.

| Style | Slash effect | Impact after pressing F | Radius | Cooldown |
| --- | --- | --- | --- | --- |
| Frost Edge | Quick cyan crescent with a bright leading edge | One immediate hit | 5 | Drone base |
| Solar Cleaver | Short gold windup arc followed by a broad sweep | Two damage at 0.20 s, with no block during windup | 5.75 | Base × 1.55 |
| Twin Fangs | Coral and cyan trails sweep in opposite directions | One hit immediately and another at 0.16 s | 4.25 per strike | Base × 1.25 |

Each impact clears hostile shots and checks each enemy once, even with multiple colliders. Aim locks on F. Each strike centers its hit area four units ahead of the player's position at impact, so movement can reposition the second fang. Wide Arc replaces the base radius of 5 with 6.5 before the weapon multiplier. Orbit uses a 0.5 s base cooldown, other drones use 0.67 s.

[PlayerMechanics.Slash.cs](../Assets/Scripts/PlayerMechanics.Slash.cs) draws tapered trails with a soft halo and 12 drifting sparks per sweep. Turning Bloom off hides the halo. Sparks fade with the trail and remain visible with Bloom off. DOTween uses scaled combat time. Pause freezes the sweep and pending impacts. Clearing a wave cancels any remaining strikes. The legacy SwordSlashAnimation clip is no longer triggered.

## UI

Home Canvas → Home Carousel controls selection duration, hover height and frequency. Button feedback uses UiButtonMotion on the secondary menu buttons. These DOTween transitions use unscaled time. Gameplay HUD → Announcement Duration controls the fade-in of temporary messages using combat time.

DOTween 1.3.045 by Daniele Giardini / Demigiant comes from the [official distribution](https://dotween.demigiant.com/download.php). The project includes the runtime DLL, UI, physics and utility modules and the [vendor readme](../Assets/Plugins/DOTween/readme.txt). Archive SHA-256 `32eba5c48520a541775d00cb396e18975b83587ba79175dbb878d753725ba5d9`.

## Staged Unity captures

[With bloom](screens/effects.png) · [Without bloom](screens/effects-off.png)
