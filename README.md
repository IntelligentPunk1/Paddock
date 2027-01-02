# Paddock Punk Edition

Paddock Punk Edition is an unofficial fork of [Paddock](https://github.com/HappyDane/Paddock), a free Windows desktop icon organizer originally developed by [HappyDane](https://github.com/HappyDane). This edition is developed by Intelligent Punk and published by Intelligent Punk Prod. under the MIT License.

Create styled zones on your desktop to group and organize icons. Clean, minimal, and fast.

---

## Punk Edition changes

- Desktop groups stay off the taskbar after you open a shortcut.
- Settings → New Paddocks lets you set the full appearance for newly created groups.
- Settings → General → Language lets you choose English or Russian. Restart the app to apply the choice.
- Version 1.0.2 adds manual shortcut ordering and the edition icon. Automatic sorting remains available.
- Drag a shortcut to any full cell inside its group. Empty spaces stay empty. Drop onto another shortcut to swap positions or drag a selection together. Sorting by name, type, date or size temporarily packs the grid. Choose manual order to restore the saved cells. Dragging while sorted starts a new layout from the visible order.
- [Protect a group](#protect-a-group) with a PIN or password. The group opens as soon as the entry matches.

See the [changelog](CHANGELOG.md) for version 1.1.0. Release numbers use MAJOR.MINOR.PATCH. Patch IDs are numbered independently.

## Protect a group

1. Right-click the group title and choose **Set password or PIN**. Enter the same value twice and confirm. A PIN accepts only digits 0-9. A password can also include letters and symbols or consist entirely of digits. Both require at least four characters and use the same verification method.
2. Double-click the title and type your PIN or password. A match opens the group automatically. After the first successful PIN entry, Paddock remembers its length in memory and starts checking without a typing pause. You can correct a typo in place or press Enter to check immediately.
3. Double-click the title again to lock the group. Quick Hide, locking Windows and restarting Paddock also lock it. Protected groups never open on hover. A key marks protection. The padlock means the position is fixed.
4. To change or remove protection, right-click the title, enter the current PIN or password and confirm.

**Where protection ends.** Paddock hides the shortcuts and blocks launching them from the locked group. File Explorer, direct paths and the standalone recovery command still work. Paddock does not encrypt files or change Windows permissions. To keep files out of sight, you can mark the original folder as hidden and turn off **Hidden items** in Explorer. Anyone can turn that view back on. For confidential files, use separate Windows accounts with appropriate folder permissions or encryption.

## Features

**Zones** — Create resizable zones ("paddocks") to group your desktop icons. Hold the right mouse button on an empty part of the desktop, drag out an area and choose **Create paddock here** — then just type its name. (Or use the tray icon → **New Paddock...**.) Drag the title strip to move, drag any edge or corner to resize, right-click for everything else — including **Lock Position and Size** and **Close Paddock**, which puts its icons back on the desktop. Zones snap to each other and to the screen edges; hold **Alt** to place one freely.

**Selection & keyboard** — Icons in a zone behave like icons on the desktop: click to select, Ctrl+click and Shift+click for several, Ctrl+A for all. The arrow keys move between them, **Enter** opens what is selected, **Esc** lets go, **F2** renames the zone. Drag a selection out and all of it goes.

**Appearance** — Right-click a zone → **Appearance…** for a small panel beside it: a row of soft colours, an opacity slider, icon size (small / medium / large), font (system, compact, serif, mono) and when to show the title. Every change shows immediately; **Reset** goes back to the standard look. Text picks light or dark by itself so labels stay readable on any colour, and transparency applies to the panel only, so icons and labels stay crisp. Menus and tooltips follow the dark or light theme.

**Frosted glass** — Set a zone's background to **Frosted glass** and the wallpaper shows through it, blurred, under the zone's colour — the Windows 11 look. The opacity slider then sets how strong the tint over the glass is. Settings can make it the default for new zones.

**Icon tint & eyedropper** — Give every icon in a zone one hue (blue, teal, mono, …) while each keeps its own light and shade, with a strength slider. The eyedropper at the end of each row of colours picks any colour straight off your screen — click a spot on the wallpaper and the zone (or its icons) takes that colour. Arrow keys nudge it one pixel at a time; Esc cancels.

**Auto-Organize** — Rules put new desktop items into zones by themselves: by file type (`.pdf, .docx`), kind (images, installers, archives…), name (`Screenshot*` or a regular expression), where it came from (downloaded from the internet, or moved out of your Downloads folder), or — for shortcuts — the kind of app it starts (games, creative tools, development, office, browsers, chat, media). Rules run top to bottom, first match wins, and a catch-all can take whatever is left. Ready-made rules (*Installers → Installers*, *PDFs → Documents*, *Images → Screenshots*, *Anything from Downloads → Downloads*, *Game shortcuts → Games*, …) create their zone if you don't have it. **Organize Desktop Now** applies the rules to what is already there, after showing what will move. Open it from the tray, Settings, or a zone's menu → **Auto-Organize…**. An item you drag out of a zone always stays where you put it, and nothing is moved while it is still downloading or being renamed.

**Sorting** — Sort icons within any zone by name, date modified, file type, or file size. Ascending or descending, persisted per zone.

**Titles** — Name your zones. Set title visibility to always visible, on hover (the title fades in while the pointer is on the zone), or hidden. Right-click → Rename, or F2, edits the title in place.

**Roll-Up** — Double-click a zone's title bar to collapse it to just the title strip. The state is remembered across restarts. With **Open rolled-up paddocks → On hover** in Settings, a rolled-up zone opens while the pointer rests on it and closes again when you move away.

**Drag & Drop** — Drag desktop icons into a zone (one at a time or a whole selection) and they leave the desktop. Drag them between zones, or back out onto the desktop where you drop them.

**Quick Hide** — Double-click an empty spot on the desktop to hide all zones *and* the desktop's own icons; double-click again to bring them back. The tray icon (double-click it) and a hotkey (`Ctrl+F12` by default) do the same. Mark specific zones as "always visible" to exclude them, or turn off hiding the desktop icons in Settings. If Paddock ever stops while they are hidden, the desktop icons come back the next time it starts.

**Intelligent Spacing** — Zones auto-maintain consistent gaps between each other and screen edges. Configurable spacing distance.

**Shell Integration** — Right-click any icon for the native Windows context menu (Open, Open With, Properties, etc.). Real file icons extracted via Shell32.

**Lives on the desktop** — Zones sit above the wallpaper and desktop icons but always below every application window: they never cover what you are working on, even when you click them. Show Desktop (Win+D) brings them along with the desktop. The bare desktop keeps behaving normally — right-click, rubber-band selection and icon dragging are untouched, because Paddock puts no overlay there.

**Settings & Quick Guide** — Tray icon → **Settings…**: most changes apply as you make them. Set the hide/show shortcut by clicking it and pressing the keys you want; Settings tells you if another program already uses them. The **Quick Guide** — shown once when Paddock first runs, and always in the tray menu — explains every gesture on one page.

**Language** — Choose **English** or **Русский** under **Settings → General → Language**, then restart Paddock. The initial language follows Windows when its display language is Russian and defaults to English otherwise.

**Startup** — Optionally runs on Windows startup, and only ever one copy at a time: starting Paddock again while it is running simply opens Settings.

**Stays responsive** — Icons are pulled from the shell on a background thread, so
a zone full of network shortcuts opens instantly instead of freezing; bulk moves
are written to disk once rather than once per file.

---

## How icons work

Windows only draws the *top level* of your Desktop folder, so the only reliable
way to take an icon off the desktop is to move the file. Paddock does exactly
that, and keeps it close to home:

- Each zone owns a folder at `%USERPROFILE%\Desktop\.Paddock\<zone-id>` (hidden,
  so it is not itself a desktop icon).
- Dropping a desktop item into a zone **moves** it there — that is why the icon
  disappears from the desktop.
- Dragging it out onto the desktop puts it back where you drop it; removing the
  zone **moves everything straight back**. Nothing is ever deleted, and no name
  is ever overwritten (`file (2).txt`).
- Shortcuts that Windows shows on *every* account's desktop
  (`C:\Users\Public\Desktop` — where most installers put theirs) are copied into
  the zone and the original is removed. That folder belongs to the whole PC, so
  Windows asks for administrator permission once per drop; say no and the icon
  is only *referenced* in the zone (it stays on the desktop too). Taken out of a
  zone again, such a shortcut lands on your own desktop.
- Items dragged in from somewhere other than the desktop (a folder in Explorer)
  are only *referenced* — Paddock never relocates files from outside your desktop,
  and dragging such an item out only ever copies it.
- Tray menu → **Restore All Icons to Desktop** empties every zone in one go.
- **While Paddock is closed, icons in zones are not on the desktop** — they wait
  in `Desktop\.Paddock` and are back the moment Paddock starts (it starts with
  Windows by default). Tray → **Exit** says so and offers to put every icon back
  on the desktop first; tray → **Troubleshooting → Open Icons Folder** shows where they are.
- **If Paddock crashes or freezes, it starts again by itself** — not after you
  exit it or end it in Task Manager. If it keeps failing, it stops trying, puts
  every icon back on the desktop and tells you, rather than leave them hidden.
- **Nothing is left out of sight.** Each zone's folder also keeps a small hidden
  description of the zone (`.paddock.json`: its name, place and look). If
  `settings.json` is ever lost or damaged, Paddock rebuilds your zones from their
  folders; a folder with no description comes back as a zone called **Recovered**.
- **Getting everything back without Paddock**: run `Paddock.exe --restore-all`
  and every icon in `Desktop\.Paddock` goes back on the desktop, whatever state
  Paddock's settings are in. The `README.txt` in that folder says the same.

Because the files really are on disk, zones survive restarts, and anything you
drop into a zone's folder from Explorer shows up in the zone.

### Getting icons into a zone

Draw a zone over icons that are already on the desktop and they go straight into
it: right-drag from an empty spot so the area covers them, then **Create paddock
here**. (Icons count as covered when their centre is inside the zone.) After
that, drag more icons in, or use the zone's right-click menu → **Fill from
Desktop**, which can move everything or just one kind of thing: shortcuts,
folders, documents, images, media, archives, or everything else. The count is
always confirmed before anything moves.

---

## Quick Start

### Download
Download the Windows x64 package from the [Punk Edition releases](https://github.com/IntelligentPunk1/Paddock/releases). Extract the ZIP and run `Paddock.exe`. The executable is self-contained. Windows
SmartScreen may warn about an unsigned app the first time: *More info → Run
anyway*. Paddock says hello with a one-page Quick Guide; then hold the right
mouse button on an empty part of the desktop, drag out an area and pick
**Create paddock here** (or use the tray icon → **New Paddock...**).

Want the very latest? Every push also builds a ready-to-run exe: open the
latest successful run of the
[**windows** workflow](https://github.com/IntelligentPunk1/Paddock/actions/workflows/windows.yml)
and download the **Paddock-win-x64** artifact.

The same run also contains `desktop-smoke-*` artifacts: screenshots of the
end-to-end test driving that exact exe on Windows Server 2022 and 2025.

### Requirements (to build)
- Windows 10 (1903+) or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build & Run
```bash
git clone https://github.com/IntelligentPunk1/Paddock.git
cd Paddock
dotnet build
dotnet run --project src/Paddock.App
```

### Publish (single exe)
```bash
dotnet publish src/Paddock.App -c Release -p:PublishProfile=win-x64
```
The output directory contains the self-contained `Paddock.exe` and the full `LICENSE`. Keep the license with the executable when sharing the build.

### Edition icon

The original artwork for this edition is [Paddock-Punk-Edition.svg](assets/Paddock-Punk-Edition.svg). The approved multi-size ICO is used directly by Windows and by the tray. Run `python tools/make-icon.py` to refresh the in-app PNG from the largest frame of that ICO.

### Releasing

Add a section for the version to [CHANGELOG.md](CHANGELOG.md), then open **Actions → release → Run workflow** and enter the version, for example `1.1.0`. Select the source ref for that package and confirm it contains the intended numbered patches. The workflow verifies the EXE metadata and embedded license, runs the unit and desktop smoke tests, and creates a draft with the EXE and LICENSE together in a ZIP. Review the draft and its SHA-256 before publishing.

---

## Project Structure

```
src/
  Paddock.App/       WPF application (Views, ViewModels, Themes)
  Paddock.Core/      Core logic (Models, Services) — no UI dependency
  Paddock.Shell/     Windows shell integration (P/Invoke, COM interop)
  Paddock.Installer/ MSIX packaging project
tests/
  Paddock.Core.Tests/   Unit tests (xUnit)
  Paddock.DesktopSmoke/ End-to-end test of the real exe on a Windows desktop (runs in CI)
```

---

## Configuration

Settings are stored at `%AppData%/Paddock/settings.json` — reachable from the
tray menu via **Troubleshooting → Open Settings Folder**, which is also where `paddock.log` lives
if you ever need to see what the app thought it was doing. Settings include:

- Theme (dark, light, or match Windows)
- Default opacity and corner radius for new zones
- Quick Hide toggle and hotkey; double-click desktop to hide; hide the desktop icons too
- Frosted glass for new zones
- Draw on Desktop (right-drag to create a zone; on by default)
- Snap-to-edge and intelligent spacing
- Roll-up expand mode (click/hover)
- Layout profiles (corrals)
- Auto-organize rules and their on/off switch

---

## Known limitations

- **All-users desktop items** (`C:\Users\Public\Desktop`) need administrator
  permission to take off the desktop, and taking them off removes them for every
  account on the PC. Folders there are only ever referenced.
- **Zones cover the desktop area they occupy.** Desktop icons behind a zone are
  hidden by it, exactly as a real fence would be.
- **Per-monitor DPI**: Paddock is system-DPI aware, so on a mixed-DPI setup zones
  are sized from the primary monitor's scale factor.
- **No free placement inside a zone** — icons sit in a grid ordered by the zone's
  sort setting. Deleting is left to the icon's own right-click menu; the Delete
  key does nothing in a zone, on purpose.
- **Layout profiles** (saving and switching whole layouts) exist in the settings
  format but have no user interface yet.
- **Auto-Organize watches your own desktop only.** Shortcuts an installer puts on
  the all-users desktop are not routed (that would mean a permission prompt out of
  nowhere); drag those in by hand. Items that arrived while Paddock was closed
  wait until you choose **Organize Desktop Now**, which likewise covers only your
  own desktop.
- **Frosted glass corners** are cut by a window region, which has no
  anti-aliasing, so the rounded edge of a frosted zone is a touch crisper than a
  solid one's.
- **App categories for shortcuts** come from a built-in list of well-known
  programs and game libraries (Steam, Epic, GOG, Battle.net, Adobe, JetBrains,
  Office, …). An app it does not know is not categorised; a name or folder rule
  can still route it.

---

## Roadmap

Version [1.1.0](https://github.com/IntelligentPunk1/Paddock/releases/tag/v1.1.0) adds group protection and free placement of shortcuts on a grid. The long-term goal is **Paddock Punk Edition 2.0.0**. The original project's plans are available in the [upstream roadmap](https://github.com/HappyDane/Paddock/blob/v1.0.1/ROADMAP.md).

---

## Tech Stack

| | |
|-|-|
| Language | C# 12 / .NET 8 |
| UI | WPF |
| Shell | Win32 P/Invoke + COM |
| Tests | xUnit |
| Installer | MSIX + single-file exe |

---

## License

[MIT](LICENSE). Copyright (c) 2026 Paddock Contributors. Punk Edition modifications by Intelligent Punk.
