# Phaser

Use the project's installed Phaser version. The following example shows one landscape game. A portrait title would define its own fixed width and height once.

## Fit through the Scale Manager

Give the parent element a definite size filling the iframe document and a black background. Keep padding and borders off the measured element. Configure [Phaser's Scale Manager](https://docs.phaser.io/phaser/concepts/scale-manager) as the only fit owner.

```js
const config = {
  parent: "game-root",
  width: 1280,
  height: 720,
  scale: {
    mode: Phaser.Scale.FIT,
    autoCenter: Phaser.Scale.CENTER_BOTH
  }
}
```

Keep the logical dimensions stable. If the parent changes size without Phaser updating its bounds, observe the parent and call `game.scale.refresh()` after layout. Detach that observer when destroying the game. Verify pointer alignment after Playroom expands and shrinks the iframe. Do not add a second CSS transform to the fitted canvas.

## Scenes and services

- Share settings and save access across scenes. Keep Home, HUD, tutorial cues, and help within logical coordinates. For HTML overlays, anchor them to the displayed canvas bounds.
- Map pointer and keyboard events to common actions. Enable enough simultaneous pointers for the actual controls. Remove listeners when scenes shut down, especially those attached to persistent events or the global window.
- Bind all volume sliders and mute controls to the same normalized [sound manager](https://docs.phaser.io/api-documentation/class/sound-basesoundmanager) volume. Keep menu audio responsive when pausing a solo gameplay scene.
- Use a prewarmed [Group](https://docs.phaser.io/api-documentation/class/gameobjects-group) with a capacity. Use `getFirstDead(false)` to acquire an inactive member without creating another. Handle an empty result. For physics groups, reset position and velocity and restore body participation on acquire. Disable the body, activity, visibility, and expired callbacks on release.
- Keep localStorage access in the [save provider](../systems/saves.md). Restarting a scene must not recreate defaults over existing settings.

**Check** — Repeatedly restart a scene, then press jump once. Only one action should fire. Confirm inactive pooled bodies cannot collide and that the pause scene still receives slider input.
