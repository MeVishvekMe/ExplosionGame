# Object pooling

Use pooling for high-churn objects. Good candidates include projectiles, enemies, collectible items, effects, road segments, cards, and floating labels. In a fixed board game, allocate cells and pieces once and reuse them across rounds. Avoid adding meaningless pools for one-time objects.

## Size each pool

Estimate peak concurrency from the maximum spawn rate and lifetime, then include bursts and verify with profiling. At 12 shots per second and a two-second lifetime, expect about 24 active shots before burst fire. Measure the busiest wave, including multiple players. Prewarm during loading or a quiet transition. Avoid allocating the theoretical maximum of every effect on low-memory phones.

| Stage | Responsibilities |
| --- | --- |
| Create | Allocate reusable resources, cache component references, and establish permanent bindings once. |
| Acquire | Claim one inactive instance, assign a new lifetime ID, initialize ownership, transform, health, velocity, visuals, and timers before enabling interaction. |
| Active | Iterate live instances only. Count peak usage and failed acquisitions. |
| Release | Remove the instance from active lists, cancel callbacks and tweens, clear subscriptions and references, disable physics, rendering, and input, and return it once. |
| Teardown | Release outstanding instances, free scene-owned resources, and detach callbacks. Keep shared assets only while still needed. |

Guard delayed callbacks with a lifetime ID or cancellation token. A timer from an old projectile must never despawn a newly reused one.

## Exhaustion

- **Cosmetic** — Skip a new effect or deliberately recycle the oldest expendable one. Count misses.
- **Gameplay-critical** — Reserve enough slots for the legal gameplay maximum or use measured, bounded growth up to that maximum. Separate simulation state from visual effects where useful. Do not silently drop damage, enemies, or player actions.
- **Persistent growth** — Check missed returns, active timers, and stale references before increasing capacity. An engine's limit on stored inactive objects may leave active allocations unbounded.

**Stress test** — Spawn at peak rate, force simultaneous expiry, restart during a burst, and repeat. Check for double returns, stale player IDs, phantom collisions, invisible active objects, and retained memory. Compare counts after each reset against the same baseline.
