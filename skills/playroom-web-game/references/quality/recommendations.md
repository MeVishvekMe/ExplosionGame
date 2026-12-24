# Recommended additions

These proposals are on hold, including SDK and host integration. Follow the existing [release checklist](release-checklist.md) and [standard tests](testing.md) independently of these ideas.

## Prioritize across the catalog

1. **A shared iframe test page.** Load a staging game from its real origin. Include small phone, landscape, desktop, and expanded modes with repeated resizing of the same iframe. Show actual frame dimensions and a way to test focus transfer. This catches issues a game preview can miss.
2. **A small physical-device test set.** Choose a lower-end Android phone, an iPhone, and a desktop browser representative of Playroom users. Measure time to first input, busy-scene frame times, and memory after retries against the existing 60 FPS standard.
3. **Accessible controls and cues.** Provide visible keyboard focus, readable labels, enough spacing for thumbs, and an alternative to color-only or audio-only signals. Offer reduced camera shake and reduced motion where effects are intense. Check the smallest displayed frame.
4. **Recovery without losing progress.** Show a compact loading failure with Retry, distinguish temporary saves from persistent saves, and explain reconnect outcomes. Keep any destructive reset separate from ordinary retry and ask before clearing progress.

## Add when the platform is ready

- **Host lifecycle messages.** If Playroom hides a still-mounted iframe, define an authenticated origin-checked visibility or suspension contract. Document both sides and version it before games depend on it. Ordinary expansion already works from size changes.
- **Game metadata.** Store the title ID, fixed ratio, supported inputs, mode, and build version with the catalog entry so the site can reserve suitable space before loading. Keep game and catalog metadata consistent.
- **Cloud migration.** Decide which profile owns existing guest progress, how offline changes merge, and how players recover a conflict. Keep device-specific controls local unless there is a reason to sync them.

For a title that feels cramped in the opposite phone orientation, consider a small, dismissible in-frame rotation suggestion. Never lock out play or switch the selected ratio.
