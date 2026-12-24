# Other engines and custom runtimes

Use this mapping when the project has its own renderer, a different engine, or an exported runtime with limited browser access. Reuse existing features where they satisfy the Playroom requirements.

| Integration question | Expected implementation | Useful proof |
| --- | --- | --- |
| Who owns sizing? | One engine scale manager or one shell fits the complete title inside the child viewport. Include native UI and any HTML overlay. | Resize the iframe with a menu open. Confirm black bars and aligned controls. |
| Who converts input? | Convert from client to frame coordinates exactly once, then into camera or world space if needed. Map physical inputs to shared actions. | Tap corners, drag off the frame, and cancel two simultaneous touches. |
| Where do settings live? | One persistent state object outlives scenes. Screen components subscribe on entry and unsubscribe on exit. | Alternate menus and retries. Each event updates the state once. |
| How does the runtime reach browser storage? | Expose a narrow read/write bridge to the child document's guarded localStorage provider if direct JavaScript is unavailable. | Reload inside Playroom, then repeat with storage denied. |
| How is audio routed? | Connect every source to a single master gain. Keep temporary suspension separate from the saved level. | On Home, set the slider to zero or press mute and create new sounds after starting play. |
| What is recycled? | Use an engine pool or a free list. Define acquire, reset, release, exhaustion, and teardown behavior for each busy object type. | Force a burst, restart, and compare active counts. |
| What survives interruption? | Preserve run state across resize, clear held inputs on blur, and separate online session updates from local rendering. | Expand, shrink, and background the embedded game in the same match. |

For engines that regenerate their web shell, keep the iframe integration in a supported template or reproducible build step. Verify a clean re-export. If an export cannot meet a requirement, record the specific limitation and proposed integration point before declaring the title ready.
