# Audio normalization, mixing, and master volume

## Normalize every raw source before import

Normalize each individual source file to **−16 LUFS integrated** before engine import or packing. This applies to background music (BGM), sound effects (SFX), UI sounds, voice, and ambience. Keep untouched originals separately. The target applies to each prepared asset before runtime gain, independently of the final mix.

1. Measure the full file with a BS.1770 integrated loudness meter. Keep channel layout and meter settings consistent. Record the input reading and true peak.
2. Calculate the initial gain in dB as `−16 − measured LUFS`. A file measuring −21 LUFS needs +5 dB. If that gain would cause clipping, control peaks or revise the source, then remeasure. Never blindly amplify silence or an invalid reading.
3. Apply the gain offline to the source copy. Measure the prepared file again, verify −16 LUFS integrated and check for clipping. Record the file, measured value, true peak, and any special handling. Recheck decoded exports for clipping and broken loops.
4. For very short effects, [ITU-R BS.1770](https://www.itu.int/dms_pubrec/itu-r/rec/bs/R-REC-BS.1770-5-202311-I%21%21PDF-E.pdf#page=8) uses 400 ms measurement blocks. For clips shorter than one block, use the Playroom convention of appending silence to 400 ms **only in the meter input** before and after gain adjustment. Apply the gain to the original duration. Flag unmeasurable or silent files for review.

For example, this read-only FFmpeg command measures integrated loudness and true peak. The temporary padding leaves longer files unchanged. Read the final summary.

```sh
ffmpeg -hide_banner -nostats -i input.wav -af "apad=whole_dur=0.4,ebur128=peak=true" -f null -
```

## Mix inside the game

Route each sound through its own source gain, then an independent category gain, then one master control. Separate **SFX** and **BGM** at minimum when both exist. Use the engine's mixer groups, buses, or equivalent shared gain values. Tune individual sounds within each category. Lower music under important cues and check simultaneous effects at peak action. Restore any temporary changes when gameplay returns to normal.

Check at master 100 that the combined mix is clear and free of clipping. Changing BGM gain must leave SFX levels unchanged and vice versa. Category gains are mix settings. The player-facing slider remains Master volume.

## Player control

The Home **Master volume** slider is optional. Every Home layout without it must provide a one-click mute/unmute icon button. Always show both a slider and a mute toggle in Settings and a slider directly in the game and pause menus. Adjust game audio only.

Persist `masterVolume`, explicit `muted` (default false), and `lastNonZeroVolume` together. Show Unmute whenever muted or at zero.

- Remember each positive committed slider value, including changes made while explicitly muted. Keep explicit mute active during slider edits. Ignore intermediate drag positions when a drag ends at zero.
- Muting, setting zero, and temporary suspension preserve the remembered value. Raising the slider from zero restores sound unless explicitly muted.
- Unmuting from any control clears explicit mute and sets every slider and the output to the remembered level. For missing or invalid history, use the current positive level or the game's documented nonzero fallback. Never raise a saved zero on load.

 Label each slider. Display the current numeric value and make the control work with the input methods supported by the title.

## Allowed values

```text
0   10   20   30   40   50   60   70   80   90   100
```

Configure min 0, max 100, step 10. For engines with integer sliders, 11 positions numbered 0 to 10 work if the displayed and saved value is position × 10.

- Validate loaded values first. Use a documented game default for missing or non-finite values. Preserve a saved zero.
- For finite numbers use `10 * floor(clamp(value, 0, 100) / 10 + 0.5)`. This rounds midpoint ties upward. Apply the same rule to taps, drags, key presses, and restored data.
- Apply changes immediately. Refresh all visible controls without firing a second change event. Save on commit or coalesce writes during dragging.
- Route music, effects, ambience, UI clicks, and sounds created after a scene change through the same master level. Preserve the relative mix. While muted use zero gain. Otherwise for linear gain use `value / 100`. For decibel controls convert positive gain with `20 * log10(gain)` and explicitly mute at zero.

## Startup and interruptions

Restore the preference before playing any sound. Attempt to unlock browser audio on a player gesture inside the game, such as Play. [Browser autoplay restrictions](https://developer.mozilla.org/en-US/docs/Web/Media/Guides/Autoplay) can prevent sound even when the parent site already received a click. Allow silent play and retry on a subsequent gesture if needed.

Keep temporary suspension separate from the saved value. Hiding the tab, losing audio focus, or pausing music must never overwrite the player's preference. Verify that returning at zero remains silent and that repeatedly entering Home never layers music loops.

**Test sequence** — Set 30 in Settings, open the menu, change to 0, trigger UI and game sounds, reload, then set 70 in pause. Check each surface and a newly spawned sound source.
