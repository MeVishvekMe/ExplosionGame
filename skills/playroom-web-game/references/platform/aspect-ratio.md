# Aspect ratio and coordinates

Choose based on gameplay. A side-scroller with long sight lines may suit landscape. A vertical lane game may suit portrait. Keep this decision in one title configuration shared by all scenes. A second orientation is never a device fallback.

## Fit inside the iframe

Use a fixed logical size such as 1280 × 720 **or** 720 × 1280. These are examples of design units. Actual render resolution may differ. For positive child root dimensions W and H and logical dimensions D and E, use CSS pixels for the following layout math.

```text
scale  = min(W / D, H / E)
width  = D * scale
height = E * scale
left   = (W - width) / 2
top    = (H - height) / 2
```

Center the frame at that offset on solid #000. Allow fractional CSS pixels. Round only where the renderer needs integer buffers. Use one scaling owner, either the engine or its wrapper. Never apply a second fit or use cover, stretch, or a wider camera to fill unused space.

A 1280 × 720 game in a 390 × 844 iframe occupies 390 × 219.375 CSS pixels with about 312.31 pixels of black above and below. Expanding the iframe may enlarge the frame, but a tall phone still cannot show a full-height landscape game without breaking the rule.

## Map input

For a borderless frame, use its current displayed bounding rectangle. Subtract its viewport offset from client coordinates. Compute normalized coordinates and reject new presses outside the half-open unit square.

```text
u = (clientX - rect.left) / rect.width
v = (clientY - rect.top) / rect.height
inside = 0 <= u < 1 and 0 <= v < 1
logicalX = u * D
logicalY = v * E
```

Skip zero-size rectangles. Apply the camera's inverse transform only for world coordinates. Use the engine's existing conversion when it already handles this. Never multiply client coordinates by pixel density twice. A drag that began inside still needs an end or cancel when released over a bar.

## Preserve phone usability

Design for the smallest expected displayed frame. Scale text and hit areas independently of world sprites, collapse secondary information, and move controls inward around cutouts while preserving world bounds. Use the space inside the frame for every visual and interactive element. If space is still tight, suggest turning the phone briefly inside the frame, leaving play and dismissal available.
