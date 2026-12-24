# Local saves and the future cloud provider

Run persistence in the game document on its own domain. Use browser `localStorage` now. Route reads and writes through one provider so game logic does not depend on a particular backend. Titles with no progression still need preferences and first-run state.

## Data ownership

The following keys and fields are examples. Keep existing compatible identifiers stable. Use a stable title ID and a non-sensitive profile or slot ID if one exists.

| Example key | Example value | Intended scope |
| --- | --- | --- |
| `playroom:orbit:device:settings` | `{"version":1,"masterVolume":0,"lastNonZeroVolume":60,"muted":false,"touchControls":true}` | Local device preferences |
| `playroom:orbit:guest:onboarding` | `{"version":1,"tutorialSeen":true}` | Local profile and title |
| `playroom:orbit:guest:progress` | `{"version":1,"level":4,"best":820}` | Progress eligible for future sync |

A missing touch preference means use the device default. Explicit false and zero are meaningful. Never store credentials, session secrets, or authoritative competitive results as trusted local data.

## Replaceable provider

Use an asynchronous boundary even though the initial browser store is synchronous. The following is illustrative pseudocode. Keep the placeholder outside normal execution.

```text
SaveProvider
  load(key)          -> Missing | Loaded(record) | Unavailable | Invalid | NewerVersion
  save(key, record)  -> Saved | MemoryOnly | Protected | Unavailable

local = LocalStorageProvider(memoryFallback)
settingsStore = local
tutorialStore = local
progressStore = local

CloudSaveProvider implements SaveProvider
  load(key)          -> Unavailable
  save(key, record)  -> Unavailable
  status             = disabled
```

Keep the cloud placeholder disabled and unregistered. Implement the same result contract for both providers when enabling it. Decide identity, migration, offline retries, conflicts, and deletion policy before switching progress. Do not initiate network traffic, ask for a login, or show “synced” today.

## Failure behavior

1. Catch failures accessing the storage object itself, reading a key, parsing JSON, and writing a record. Validate the schema, ranges, and version before use.
2. Distinguish missing data from unreadable data. Initialize only missing records. Migrate known older records after successful validation. Preserve malformed and newer records until an explicit recovery decision. Avoid clearing all storage.
3. On blocked access or quota failure, retain current data in memory for the running game, including later reads. Protect existing progress from blind replacement. Tell players when progress is temporary. A fresh iframe load can repeat the tutorial when durable storage is unavailable.
4. Save at checkpoints, results, committed settings changes, and the first useful tutorial cue. Keep snapshots small. Avoid saving on every frame or relying solely on unload.
5. Test from the actual Playroom embed. [Web Storage](https://developer.mozilla.org/en-US/docs/Web/API/Web_Storage_API) belongs to the child origin and may be restricted in a third-party iframe. A direct visit to the game URL does not prove that embedded persistence works.

Unity and Godot web exports need a browser bridge if their normal persistence backend differs. See the [Unity](../engines/unity.md) and [Godot](../engines/godot.md) guides.
