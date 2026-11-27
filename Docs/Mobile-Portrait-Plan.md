# Phone portrait layout: what it would take

The `feature/new-layout` branch implements the 1280×720 desktop/WebGL layout. The phone mock (390×844 portrait) isn't
implemented. It isn't a rescale of the desktop screen. It's a second layout, and the canvas can't switch between
layouts yet.

## Why it doesn't work today

- **Canvas scaling.** `scn_Gameplay`'s Canvas uses Scale With Screen Size, 1920×1080, matching width. On a 390 px wide
  portrait screen the scale factor is 0.2, so 1 px of the mock becomes 0.3 px on the phone and nothing is readable.
  Matching height instead would make the 1920-wide layout overflow the screen.
- **Layout.** The desktop screen is three columns. The phone mock is one column with different pieces.

## What the phone mock changes

| Area | Desktop (done) | Phone mock |
|---|---|---|
| Top bar | one 88 px row: menu, total, buy selector, achievements, mute | two rows: menu, centred total, achievements; then a "Powering a Home · next Street" strip with a bar |
| Powering ladder | right column | not on screen; the strip is a button that "opens the Powering ladder" |
| Clickers | left column, large click buttons with Upgrade buttons | 2 compact click buttons side by side, **no upgrade buttons** |
| Buy amount | in the top bar | next to the "Generators" heading, smaller |
| Generator cards | 2-column grid, 96 px, pulse bar | 1 column, 80 px, 52 px icon, no pulse bar, 96 px button |
| Next unlock, discover tile, locked card, mute | shown | not in the mock |

## Work needed

1. **Responsive canvas.** A small component on the Canvas that picks the CanvasScaler reference resolution by aspect
   ratio, for example 1920×1080 (match width) for landscape and 585×1266 (the mock ×1.5, match width) for portrait.
   It raises an "orientation changed" event.
2. **Second layout root.** A `LayoutPortrait` hierarchy next to `Layout`, toggled by that event. The data views can be
   reused as they are, because every view reads from the data stores: `TotalAmountView`, `TotalPerSecondView`,
   `BuyMultipleSelectorView`, `FactoriesPanel` with a compact card prefab variant, and `ProgressionPanel` for the strip.
   Both roots could stay alive, or only the active one could, so views don't refresh off-screen.
3. **Compact prefabs.** A `GeneratorCardCompact` prefab variant (80 px, no pulse) and a compact clicker button.
4. **Ladder sheet.** A window (WindowManager) or bottom sheet that holds the full Powering ladder, opened from the strip.
5. **WebGL on phones.** Check how the itch.io embed behaves on phones: fullscreen button, viewport size and the
   orientation it reports. Unity WebGL on mobile browsers works in Unity 6 but needs a play-test on real devices.

Rough size: 1 to 2 days, most of it the second layout and the ladder sheet.

## Decisions needed before building it

- **Clicker upgrades on phones.** The mock has no Upgrade button for clickers. Long-press, a small "Lv N ↑" chip,
  or put clickers into the generator list?
- **Missing pieces.** Should phones show mute, Next unlock, the locked card and the discover tile? Where?
- **Ladder.** A full-screen window or a bottom sheet?
- **Landscape phones.** Use the desktop layout scaled down, or the portrait layout?
- **Priority.** Is mobile web a target for this release, or later?
