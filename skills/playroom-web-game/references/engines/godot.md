# Godot Web

These examples use Godot 4 terminology. Confirm the target version and web export preset.

## Project and export

1. In Display → Window, set the viewport width and height to the title's fixed logical dimensions. Use a stretch mode such as `canvas_items` for scalable 2D UI or `viewport` for fixed internal rendering.
2. Choose stretch aspect **keep** for the whole title. Other modes can extend the visible world on one axis. Use black behind the viewport and check that the exported loader matches. See [Multiple resolutions](https://docs.godotengine.org/en/stable/tutorials/rendering/multiple_resolutions.html).
3. Let the Web export resize its canvas to the iframe viewport when Godot owns fitting. A custom shell that already fits the canvas needs a matching resize policy. Avoid double scaling.
4. Check [Web export requirements](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html) for the chosen renderer and thread configuration. Threaded builds require cross-origin isolation. Confirm support across the embedding site and game before enabling them. Consider a compatible single-threaded export when available.

## Scene and browser boundaries

- Use anchored Control nodes for Home, pause, HUD, and help inside the stretched viewport. Route keyboard and touch buttons to shared Input Map actions. Confirm the pause menu can process input while offline gameplay is paused.
- Connect HSlider controls with min 0, max 100, and step 10 to one settings owner. Use [AudioServer](https://docs.godotengine.org/en/stable/classes/class_audioserver.html) for the Master bus. Mute at zero and verify the selected Web audio playback mode with UI and effects.
- Expose a small guarded browser wrapper through [JavaScriptBridge](https://docs.godotengine.org/en/stable/classes/class_javascriptbridge.html) for the [localStorage provider](../systems/saves.md). Catch storage access failures in JavaScript and return a status to Godot. A file under `user://` alone does not implement that provider.
- Reuse nodes for high-churn entities. When returning them, stop timers, tweens, processing, collision participation, and temporary signals. Hiding a node alone can leave gameplay work active.

**Export test** — Resize mid-run, tap near the corners, background the tab, then restore. Verify the same viewport bounds, no doubled input, and no unexpected physics catch-up.
