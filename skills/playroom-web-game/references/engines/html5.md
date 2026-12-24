# HTML5, Canvas, and WebGL

Use this approach for native browser games without an engine scale manager. The example assumes a borderless full-iframe root, one fitted frame containing the canvas and all overlays, and a fixed landscape design. Pick one design pair for the title.

## Layout example

```css
html, body, #root {
  width: 100%;
  height: 100%;
  margin: 0;
  overflow: hidden;
  background: #000;
}
#root { display: grid; place-items: center; }
#frame { position: relative; overflow: hidden; }
#frame > canvas { display: block; width: 100%; height: 100%; }
```

```js
const root = document.querySelector("#root")
const frame = document.querySelector("#frame")
const design = { width: 1280, height: 720 }
const observer = new ResizeObserver(([{ contentRect: box }]) => {
  if (box.width <= 0 || box.height <= 0) return
  const s = Math.min(box.width / design.width, box.height / design.height)
  frame.style.width = design.width * s + "px"
  frame.style.height = design.height * s + "px"
})
observer.observe(root)
// Call observer.disconnect() when disposing of this game.
```

The snippet covers display layout only. Keep a black loading state until the first fit. Recompute render buffers and input bounds when the frame changes. Avoid changing the observed root from inside the callback.

## Rendering and input

- Canvas 2D can use a fixed design-size buffer or a density-adjusted buffer. For the latter, set buffer dimensions only on change and restore the transform with [setTransform](https://developer.mozilla.org/en-US/docs/Web/API/CanvasRenderingContext2D/setTransform) using the buffer-to-design scales. Avoid accumulating scale operations.
- In WebGL update the viewport to match the drawing buffer, keep the camera at the title ratio, and handle context restoration. Cap pixel density based on measured cost.
- Use [getBoundingClientRect](https://developer.mozilla.org/en-US/docs/Web/API/Element/getBoundingClientRect) on the displayed frame and the [input mapping](../platform/aspect-ratio.md). Use pointer capture for held controls and release on cancellation. Keep touch gesture suppression scoped to the gameplay surface.

## Shared systems

Use labeled native range inputs with min 0, max 100, and step 10. Bind the input event to one master gain and update the other views. Follow [Web Audio startup guidance](https://developer.mozilla.org/en-US/docs/Web/API/Web_Audio_API/Best_practices). Save committed preferences via the [guarded provider](../systems/saves.md). Reuse entity arrays and free lists. Keep a single animation loop across restarts.
