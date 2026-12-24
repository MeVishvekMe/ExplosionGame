# Unity Web

These examples target Unity 6 web exports. Check the project's Editor version and existing Web template before adapting them. Test a deployed build inside Playroom.

## Fit the entire player

- Start with a black, margin-free Web template root filling the child viewport. Place the Unity canvas and loading UI in one centered wrapper sized by the [fit calculation](../platform/aspect-ratio.md). Remove template behavior that independently forces a mobile canvas to cover the window.
- Let Unity synchronize its render target to the fitted canvas unless the project explicitly manages both sizes. Profile pixel density in expanded mode. See [Configure a Web Canvas size](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-canvas-size.html).
- Use the title's logical dimensions for UI scaling. Keep HUD and menu roots within the canvas. A camera viewport adjustment alone can leave screen-space overlays extending into the bars.
- Handle the parent changing the iframe size through the wrapper. Avoid a second Unity fullscreen request or recreating the Unity instance. Test [keyboard focus](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-input.html) when switching between the game and site controls.

## Shared systems

| Concern | Unity implementation |
| --- | --- |
| Menus | Bind the required Settings slider and mute toggle, game and pause menu sliders, and Home audio controls to one settings model. If Home omits the optional slider, require a mute/unmute button there. Whole numbers 0–10 map to displayed steps of ten. Keep paused UI interactive. |
| Audio | Apply normalized gain through one verified Web-compatible path such as [AudioListener.volume](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioListener-volume.html). Check sources that bypass the listener and any HTML audio. |
| Saves | Call guarded browser storage functions through a [JavaScript plug-in](https://docs.unity3d.com/6000.0/Documentation/Manual/web-interacting-browser-js.html) such as a `.jslib` bridge. Return missing, invalid, and unavailable outcomes distinctly. Unity Web [PlayerPrefs](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerPrefs.html) uses IndexedDB, so it does not satisfy the localStorage requirement on its own. |
| Pooling | Use [ObjectPool&lt;T&gt;](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Pool.ObjectPool_1.html) or the existing pool. Its Get method can allocate when empty. Bound active demand separately. Reset physics, coroutines, subscriptions, trails, and owners before reuse. |

## Browser checks

Inspect the actual download for failed assets, duplicated compression, and incorrect response headers. Match compressed build files to the server's [Web deployment settings](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-deploying.html). Profile a busy scene and repeated restarts in the browser. Recheck mobile touch, audio unlock, persistence, and iframe expansion outside the Editor.
