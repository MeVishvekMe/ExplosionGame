# Iframe and fullscreen

Playroom owns the outer page. Each title loads from its own domain into an iframe. Clicking fullscreen expands that iframe. A change of available space is sufficient for the game to respond.

## Ownership

| Playroom page | Game document |
| --- | --- |
| Allocate the slot, control expansion and restore its previous size. | Fill the child viewport with a black root and fit the selected game frame inside it. |
| Keep the same iframe element and URL during expansion. | Keep the same engine, scene, input bindings, saved state, and network connection. |
| Keep site controls clear of gameplay and account for site chrome or device cutouts. | Keep the canvas, all overlays, loader, errors, and touch hit targets inside the selected frame. |
| Configure embedding permissions and allowed game origins. | Serve an embeddable HTTPS page. Check that frame restrictions permit the actual Playroom origin. |

## Resize sequence

1. In the child, remove document margins and scrollbars. Size the root to the available width and height. Measure that root after layout. Do not use the physical screen, the parent's dimensions, or an assumed phone size.
2. Observe the root with [ResizeObserver](https://developer.mozilla.org/en-US/docs/Web/API/ResizeObserver) or the engine equivalent. Observe the container that receives space, avoiding a feedback loop with the canvas being resized.
3. Coalesce repeated changes during expansion into one update per animation frame. Ignore duplicate sizes. If either dimension is zero, preserve state and wait for the next positive size.
4. Apply [one fit calculation](aspect-ratio.md) to rendering, HUD, and input. Refresh pointer bounds if the frame moved. Cancel held actions that can no longer be mapped safely.
5. Handle shrinking, rotation, split view, and browser chrome changes through the same path. Disconnect observers on teardown.

A CSS expansion can occur without a browser fullscreen event. Leave fullscreen ownership with Playroom. Avoid a second engine fullscreen button, top-level navigation, a reload, or a second game instance.

## Cross-origin boundaries

Sizing needs no parent DOM access or custom host message. Use a documented host bridge only when one exists. For [postMessage](https://developer.mozilla.org/en-US/docs/Web/API/Window/postMessage), configure the exact recipient origin, verify sender origin and window identity, and validate message type and payload before acting. Do not infer new platform events or send local save contents to the parent.

**Acceptance test** — Enter fullscreen mid-jump or mid-turn, exit while a menu is open, then repeat during loading. The game remains in the same session. Focus returns predictably, audio is single, and the next tap lands where drawn.
