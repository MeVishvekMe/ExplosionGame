# Combat effects and interface motion

In Unity, open each prefab in Prefab Mode. The sprite children show the full-size artwork. Use the Inspector to change their Transform, Sprite Renderer color, opacity, material and sorting order. Enter Play Mode for timing. Changes made only during Play Mode revert on exit.

| Effect | Edit | Behavior |
| --- | --- | --- |
| Gold round | [Bullet](../Assets/Prefabs/Bullet.prefab) | Two Bolt layers, Taper and Glow travel with the projectile. Keep the root collider, scale and rigidbody unchanged for visual-only edits. |
| Cyan dash | [Twin jets](../Assets/CombatFX/Twin%20jets.prefab) | Child Y coordinates are relative to trail length. Set engine offset, maximum length, release lifetime and opacity on Combat Effect. Dash duration and movement stay in PlayerMechanics. |
| Watcher explosion | [Watcher break](../Assets/CombatFX/Watcher%20break.prefab) | Adjust flash fraction, lifetime, opacity, expansion and spin. Move fragments to set their final spread. Add new debris to Fragments. Up to 14 bursts are reused per scene. |

The Player in GameScene holds the dash and burst prefab references. The Halos array identifies which renderers to hide when Bloom is off. Settings also controls URP Bloom in GameVolumeProfile. Solid shapes remain readable with glow disabled. The project uses original procedurally authored sprites under Assets/CombatFX.

## UI

Home Canvas → Home Carousel controls selection duration, hover height and frequency. Button feedback uses UiButtonMotion on the secondary menu buttons. These DOTween transitions use unscaled time. Gameplay HUD → Announcement Duration controls the fade-in of temporary messages using combat time.

DOTween 1.3.045 by Daniele Giardini / Demigiant comes from the [official distribution](https://dotween.demigiant.com/download.php). The project includes the runtime DLL, UI, physics and utility modules and the [vendor readme](../Assets/Plugins/DOTween/readme.txt). Archive SHA-256 `32eba5c48520a541775d00cb396e18975b83587ba79175dbb878d753725ba5d9`.

## Staged Unity captures

[With bloom](screens/effects.png) · [Without bloom](screens/effects-off.png)
