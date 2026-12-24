# Web performance

The Playroom standard is **60 FPS** during active foreground gameplay on every supported desktop and mobile device, in both normal and expanded iframe sizes. Budget about **16.67 ms per frame**. Object pooling addresses repeated creation and destruction. It does not fix excessive pixel cost, oversized assets, or duplicated work.

## Diagnose by symptom

| Symptom | First measurements | Likely changes to try |
| --- | --- | --- |
| Slow first play | Cold transferred bytes, decode time, shader or engine startup, time to first input | Load the first playable scene first, compress assets, defer optional audio and later levels, reuse decoded assets. |
| Periodic hitches | Frame-time spikes, allocations, garbage collection, main-thread storage writes | [Pool short-lived objects](object-pooling.md), reuse buffers and vectors, move serialization to checkpoints, spread large setup work across frames. |
| Fullscreen slowdown | Render dimensions, pixel density, fill rate, overdraw, GPU time | Cap backing resolution, reduce transparent layers and expensive effects, batch compatible draws, cull off-screen rendering. |
| High simulation cost | Active bodies, collision pairs, update count, repeated pathfinding | Disable inactive bodies, use collision layers or spatial queries, stagger expensive AI work, cache repeated lookups. |
| Slower after retries | Live entities, listeners, timers, audio voices, retained heap | Remove duplicate loops and stale references. Dispose per-scene resources and verify pool returns. |

## Keep gameplay stable

Use one engine loop. For time-dependent movement use elapsed time. For deterministic simulation or physics where needed, use fixed steps with bounded catch-up. Reset the render clock after interruptions. Recover multiplayer match time independently of the render clock. Avoid changing game speed, hitboxes, player visibility, or spawn rules when lowering visual quality.

Avoid layout reads and writes in the hot loop. Cache display bounds on resize. Reduce rendering and sound when hidden. Ensure online state remains correct after throttling. See [lifecycle](../platform/lifecycle.md).

## Measurement record

Measure delivered frames over elapsed foreground play time in the exported game. Test typical and busy play after loading. Record sustained FPS, frame-time spikes, and missed frames. A configured frame limit or physics tick rate alone cannot prove the target. Higher refresh rates are fine if simulation speed stays correct.

If gameplay falls short, reduce rendering cost and retest. Report sustained shortfalls as failures. Flag device refresh limits, power-saving restrictions, or missing hardware as verification gaps when they prevent a valid 60 FPS test. Exclude hidden-tab rendering from the measurement. Check match continuity separately in the [standard tests](../quality/testing.md).

Record the device, browser, build, iframe dimensions, and scene. Repeat the same busy sequence before and after a change. Compare cold start, median and 95th-percentile frame time, peak active objects, pool misses, and memory after several retries. Include expanded mode on a real phone. Report untested hardware and unavailable metrics explicitly.
