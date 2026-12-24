# Game brief

Use this as a short starting point for a new title or a record of decisions for an existing one. Fill in what is known. Resolve open questions only when they affect the implementation.

| Decision | Record for this title |
| --- | --- |
| Approved scope | UI and major changes approved by the developer, pending decisions, and existing behavior to preserve |
| Game | Title, stable game ID, engine and version, exported build location, and game origin |
| Playroom integration | Embed URL or test host, normal iframe sizes, fullscreen behavior, and any existing host messages |
| Frame | One ratio, design width and height, and the gameplay reason for that choice |
| Players | Solo, shared device, online, or a combination. Include maximum players, editable multiplayer Home name, and behavior on focus loss |
| AI opponents, if present | Approved levels, default, selector placement, behavior differences, target player skills, and playtest criteria |
| Controls | Device targets, bindings for each action, touch toggle behavior, and simultaneous input needs |
| Home and menus | Play placement, Credits and Settings corner icons, optional Home slider or required mute button if omitted, mandatory Settings slider and mute toggle, and placement of the Home touch icon and Settings toggle for dual-platform games |
| How to Play | Developer-approved practice scenario, actions, rules, feedback, outcomes, replay and exit |
| Assets and rights | Location of the [asset register](../assets/asset-register.md), commercial-use evidence, credits, source links, and which assets used AI |
| First playable moment | First action, cue placement, cue expiry, and how players revisit instructions |
| Audio | −16 LUFS source verification, independent SFX and music mix, initial volume, master routing, and browser audio startup |
| Persistence | Local keys, save version, checkpoint triggers, which progress might later sync, and fallback warning |
| Performance | Target devices, busy scenario, 60 FPS measurement at normal and expanded sizes, pool sizes and overflow policy, and loading goals |
| Verification | Embedded build tested, [standard test matrix](testing.md) results, device and browser coverage, recorded measurements, and remaining gaps |

## Example decision

A vertical climbing game uses **9:16** with a 720 × 1280 logical frame on every device. A marker painted on the first ledge shows the mapped jump input and fades when passed. The keyboard and touch button trigger the same action. Platforms recycle below the camera, while optional dust effects can be skipped if their pool is full. Expanding the iframe preserves the climb and visible ledges.
