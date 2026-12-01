# Changelog

Every release, newest first. Game version: Slay the Spire 2 v0.114.0.
中文版本见 [CHANGELOG.zhs.md](CHANGELOG.zhs.md).

---

## 0.8.7 — 2026-12-01

### The shipped build carries no diagnostic tooling
Everything that existed only to diagnose bugs is gone: the probe classes (`MapProbe`, `GenProbe`,
`ShopProbe` and the stroke probe), the log file, the switch file that turned logging on, and every
diagnostic string. Logging is no longer compiled into the DLL at all — `MapLayout.Diag` is a
`[Conditional("ACF_LOG")]` no-op, a symbol release builds never define, so the calls and their text
disappear from the assembly.

### No build-machine paths and no secrets
The release build now sets `DebugType=none` / `DebugSymbols=false`, because the debug directory of a
normally built DLL embeds the absolute path of the builder's `.pdb` — that is, the local user name and
folder layout. The shipped DLL was scanned afterwards for the private and diagnostic strings this
project ever used (`ghp_`, `github_pat_`, `api.github`, `Bobojo`, `C:\Users`, `setMap begin`,
`lobby: sent`, `bindNewRun`, `diag`, …) and contains none of them.

### Two reported issues traced outside this mod
- Ink that looked offset from the cursor was drawn in the correct map position, but the ink was drawn
  seconds behind the cursor because the frame rate had collapsed (an unrelated investigation found the
  cause; the drawing probe showed committed position == cursor position).
- The shop stutter could not be reproduced. This mod hooks nothing in a shop; a runtime dump of every
  Harmony patch on shop/merchant members showed all of them owned by other mods.

---

## 0.8.6 — 2026-12-01

### Compatible with game v0.114.0 and BaseLib v3.4.9
No code changes were needed. Everything this mod touches still exists in the new assemblies: all 63
game and BaseLib members it patches or reads by reflection were audited one by one, the mod compiles
against the new `sts2.dll` and `BaseLib.dll` with no warnings, and the full test suite (128 cases,
including the instruction-pattern checks on the map screen) passes on the new build. The manifest now
declares `min_game_version` 0.114.0 and BaseLib 3.4.9.

### Feedback section on the Workshop pages
Both language versions of the Workshop description now ask players to report bugs in the comments.

---

## 0.8.5 — 2026-11-24

### The treasure-map marker is back on the special chest
The treasure map card stores its "X marks the spot" coordinate by taking the first map point whose
type is `Treasure`. With the bonus treasure rows of a stretched act, that first point is a bonus row
holding several chests, and the marker ended up there while the real chest row stayed unmarked. A map
restored from a save is worse: it arrives as a `SavedActMap`, so the earlier "is this the spoils map"
check no longer identified it at all.

The marker now uses the deepest treasure row — the vanilla chest row, seven rows above the boss,
which every bonus row sits above — so it works for a freshly generated map and for a loaded one. A
second pass moves the quest marker itself (the red X is drawn from `MapPoint.Quests`) onto that chest
when the card had already placed it elsewhere, which also repairs a run saved with the old marker.

---

## 0.8.4 — 2026-11-23

### The quill covers the whole stretched map
The map drawing layer (`NMapDrawings`) was still sized like one vanilla screen of parchment, so on a
stretched act only a band of the sheet accepted ink. The layer is now grown to the full sheet height
and its half-resolution drawing sub-viewport is resized with it; strokes are still stored in
normalised map coordinates, so both players of a co-op run agree on where a line is. Rolling back to a
normal-length act restores the vanilla size.

### Crash investigation notes
A reported freeze ending in a black screen was a graphics device removal (`DXGI_ERROR_DEVICE_HUNG`,
D3D12) that followed eleven `SAMPLERS descriptors heap` warnings — far too many distinct textures in
one frame. The log shows the frame time collapsing under another mod's per-frame card evaluation
(thousands of `Localization formatting error` exceptions) before the device was lost, and this mod
adds no per-frame work to that path. If a D3D12 device hang happens again, the game's own
`launch_vulkan.bat` runs it on Vulkan instead.

---

## 0.8.3 — 2026-11-23

### Links to the repository
The Workshop pages (English base and 简体中文) now start with a **Links** section pointing at the
repository and at the releases page, and the mod description shown by the in-game mod list ends with
`github.com/Icantfindone/Act-Floor-Customizer`, so players who find the mod in game or on Steam can
reach the source, the changelog and the manual-install packages.

### Every release ships an installable zip
The GitHub release for 0.8.3 and every later version carries
`ActFloorCustomizer-v<version>-sts2-v0.113.1.zip` as a release asset: it contains the
`ActFloorCustomizer` folder (dll, json, settings, readmes, changelog, install guides), so manual
install is unzip + copy into `mods\`. Releases are produced by `tools/release.ps1` (build, tests,
package, zip) and `tools/publish-release.py` (create or update the release and upload the asset); the
order is documented in `workshop/README.md`.

### Mod description
The manifest description now ends with the GitHub address, which is the only link the in-game mod
list can show (it renders plain text).

---

## 0.8.2 — 2026-11-23

### Treasure map: the marker points at the real chest
The treasure map card remembers its special chest by taking the first point of type "treasure" in
the map. With bonus treasure rows, that was the first chest of an ordinary bonus row, so the
"X marks the spot" marker appeared on a row that also had other chests, while the real special
chest sat alone without a marker.

The card is now pointed back at the treasure map's own chest row: the marker sits on the special
chest, that row holds nothing but the special chest, and the ordinary treasure rows keep their
whole row of chests.

---

## 0.8.1 — 2026-11-23

### Config page: collapsible sections
The page used to be one flat list of eight sliders. It now uses BaseLib's own section mechanism, so
it reads like BaseLib's page:

- **Floors per act** (expanded) — the three floor sliders.
- **Treasure rows** (folded) — the "one row of treasure rooms every N rows" slider.
- **Room mix** (folded) — unknown / shop / rest / elite percentages.

Section titles are translated with the rest of the config page (English and Chinese).

### Treasure map act: one chest per chest row
In the act generated by the treasure map card, the special chest sits in the middle of its row and
every other room of that row is rerouted through it. The bonus treasure rows now leave that row
alone, and any stray chest that ends up there is turned back into a normal fight, so the special
chest is the only chest of its row. The other bonus treasure rows of that act are unchanged.

### Docs
`README.md` now only describes the mod and the current release; the full history lives here. Both
README and changelog exist in English and Chinese.

---

## 0.8.0 — 2026-11-23

### New: up to +50 floors per act
The three floor sliders now go to 50 (`FloorSettings.MaxFloors = 50`); `Act1ExtraFloors`,
`Act2ExtraFloors` and `Act3ExtraFloors` in `settings.cfg` accept 0–50 and are clamped on load.

### New: configurable room shares
Four new sliders set the share of unknown rooms, shops, rest sites and elites (0–100, step 5). The
remainder becomes a normal fight, so the five values always add up to 100.

- `0 / 0 / 0 / 0` keeps the vanilla mix and is the default, so existing configs behave exactly as before.
- Values that add up to more than 100 are scaled down proportionally.
- Only **changeable** rooms of acts that actually gained floors are re-rolled: the first row stays
  normal fights, and the treasure row, the starting rooms and the boss row are untouched.
- The vanilla pacing rules still apply: no elite above row 6, no rest site below row 5 or in the
  last three rows, no two rooms of the same special type next to each other, at most one
  shop/elite/rest per row.
- At least one shop and one rest site are kept when their share is above zero; elites are capped at 14.
- Randomness comes from a stream derived from the map's own RNG (`Rng` has no public seed, so it is
  cloned through `mapRng.ToSerializable()`), so both co-op peers roll the same map.
- In co-op the host's four shares travel with the three floor values in `HostFloorsMessage`
  (the message grew from 3 to 7 bytes).

### Tests
Offline cases went from 112 to 128 (covering 0–50 floors). New `RoomMixHarness`: normalisation,
peer determinism, vanilla pacing rules, untouched vanilla-length acts.

### Config file
`settings.cfg` gained `UnknownPercent`, `ShopPercent`, `RestPercent`, `ElitePercent` (0–100).

---

## 0.7.2 — 2026-11-23

### Fixed: the treasure-map act froze the game
The treasure map event replaces act 2 with the hourglass-shaped `SpoilsActMap`, which calls
`MapPathPruning.PruneAndRepair` and enumerates **every possible route** of the map. Harmless at 16
rows, astronomically large at 45 — the CPU filled up, memory grew past 4 GB and the game stopped
responding (`actMap ms=1` followed by nothing, plus an `Application Hang` entry in Windows).

- New `LongMapPruningPatch`: maps longer than 20 rows skip that pass entirely.
- New `LongMapRule.Scaled` in `MapCompat.cs`: with the pruning skipped, the unknown/shop/rest/elite
  budget is scaled by `rooms/(rooms-extra)`, elites capped at 14.
- Side effect: very long maps no longer prune duplicate-looking segments, so two paths may look
  identical (connectivity and boss reachability are unaffected).

### Fixed: the treasure-map act ignored the extra floors
`SpoilsActMap` takes its length from `act.GetNumberOfRooms(isMultiplayer) + 1`, and that call is
inlined in the constructor, so the harmony postfix never saw it and the act stayed at 14 rows.

- A transpiler on the `SpoilsActMap` constructor rewrites the call to
  `RoomCountPatch.EffectiveRooms`, so the act now grows with the setting (45 rows at +30).

### Fixed: the golden compass ignored the extra floors
`GoldenPathActMap` is a hard-coded 16-room straight line.

- New `GoldenPathPatch`: a transpiler inserts `GoldenPathPatch.Types` after `ToList()` and stretches
  the 16-room template to the configured length — monster first, rest site last, treasure ×2,
  shop ×1, elite ×2, rest site ×4 distributed proportionally, everything else monster/unknown; the
  multiplayer "drop one room at the start" behaviour is kept.

### Added: a row of treasure rooms every N rows
- New `TreasureEveryRows` setting (0–30, default **7**), for stretched maps only: the vanilla
  treasure row counts as the first of the series and every N rows above it becomes a treasure row.
  `0` disables it.
- Editable on the config page, in `settings.cfg`, or by editing the file before starting the game.
- Vanilla-length acts keep the vanilla chest count.

### Improved: how the parchment background is stretched
Scaling the whole sheet vertically blew up the two rolled ends and left the middle narrower than
the rolls (the texture is 2036×1440 and vanilla keeps the aspect inside a 1920×1080 box, so the
paper is drawn 1527×1080).

- The two rolled ends are now **completely untouched**; the middle keeps the vanilla width and is
  stacked as strips (each about 6% taller than vanilla), so the sheet grows upward between the rolls.
- The bottom edge stays pinned, which also removed the overhang at the bottom of act 2.
- Width, side margins and paper texture now match vanilla exactly.

### Other
- Diagnostics are **opt-in**: the log only exists while `%APPDATA%\SlayTheSpire2\ActFloorCustomizer-test.txt`
  is present. A normal install writes no log file.
- New `CHANGELOG.md` (this file).

### Known issue: other map mods can drop the frame rate
- The **minimap overview** of the "Map Enhance" mod rebuilds a large map preview: on a 46-row act
  the map screen dropped to about 6 FPS (memory swinging between 0.5 and 3.2 GB). Turning the
  minimap overview off, or disabling that mod, restores the frame rate. Its **route analysis** is
  worse — keep each act at 15 floors or below while it is enabled.
- This mod's own drawing cost grows linearly with the row count; lowering the floor setting is the
  reliable fix when another mod slows down.

---

## 0.7.1 — 2026-11-22

- The mod list entry is plain English (`Act Floor Customizer`) and follows the game language.
- New `ModNameLocalization`: the name and description in the mod list switch between Simplified
  Chinese, Traditional Chinese and English; only this mod's own text is touched.
- New English description key `Desc`.
- The Chinese Workshop title and description are published through Steamworks
  `SetItemUpdateLanguage("schinese")`; the tool lives in `workshop/localizer/`.

## 0.7.0 — 2026-11-22

- Co-op now follows **the host's settings**: the host sends its three values when the run starts and
  the clients ignore their own sliders, so the maps cannot desync.
- New custom network message `HostFloorsMessage` (reliable, ordered) plus the send/receive/cache
  logic in `HostSync`.
- Changing a value during a run only affects the next run's maps.

## 0.6.0 — 2026-11-22

- The diagnostic log moved from the mod folder into the user data folder (the Workshop folder is
  not writable).
- Preparation for the Workshop release: metadata, cover image, upload script.

## 0.5.5 — 2026-11-22

- With a route-analysis mod installed, keep each act at 15 floors or below; an in-game hint says so.

## 0.5.0 — 2026-11-22

- New vertical map stretch: the map is laid out with the vanilla row spacing and the canvas height
  becomes `2325 × (rows-1)/(vanillaRows-1)`, with the boss and second boss markers moved up and the
  scroll limit extended.

## 0.4.0 — 2026-11-22

- Base feature: 0–30 extra floors per act through BaseLib's in-game config page, three sliders.
- Automatic migration from the old BonModConfig file.
- 112 test cases (four acts × 0–30 settings × single/multiplayer × determinism, boss placement,
  reachability, save/load).
