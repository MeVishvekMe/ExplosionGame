# Per-game asset register

Keep one record per asset or group in the game repository. This Markdown template is a starting point. A structured manifest is also suitable when the game generates its Credits screen. Keep private evidence out of the public build.

## Copy for each entry

| Field | What to record |
| --- | --- |
| Asset ID and usage | Stable ID, pack or item name, category, and where players see or hear it |
| Shipped files | Source paths, build aliases or atlas regions, and which subset of a pack ships |
| Creator and source | Creator's credited name, platform, and direct public item URL, or original team ownership |
| License and evidence | License name and version, public terms link where available, access date, and internal location of the license file or evidence |
| Commercial permission | Confirm zero required payment, zero royalties, permitted commercial web distribution, and conditions for the actual use |
| Modifications | Cropping, recoloring, remixing, or other edits and the original source for each component |
| AI asset work | Asset or part affected, generated or assisted, operation, responsible party, and tool if known. Record team use and creator disclosures separately. Use unknown when evidence is missing. |
| Public credit | Display text, required notices, source and license links, plus any notices bundled separately |
| Release status | Approved, pending evidence, or excluded. Record unresolved conditions and the decision for this version. |

## Reconcile before export

1. Compare the register with the assets actually included, including fonts, loader art, menu sounds, remotely loaded files, and files packed into atlases or audio banks.
2. Split entries when creators, license terms, or AI usage differ. Exclude pending or rejected items from the build. Remove unused entries from public Credits while retaining relevant release evidence.
3. Compare the final [Credits screen](credits.md) with approved records. Check attribution, source destinations, AI descriptions, and required notices. Keep private account details, licensing evidence, and local file paths out of the screen.

A missing AI disclosure from a source is different from a missing license. Record the former as unknown. Resolve the latter before shipping under the [commercial-use rules](licensing.md).
