# Changelog

What changed for people who use Paddock. Newest first.

## 1.1.0

Includes patches 01-11. This release adds four changes to 1.0.2.

- **08** - Protect individual groups with a password or PIN. Double-click to unlock. Protection applies only to the Paddock interface.
- **09** - Place shortcuts in individual cells, leave gaps, swap occupied cells and restore the saved grid after automatic sorting.
- **10** - Unlock a group automatically after typing the correct PIN or password. Enter still works. Changing or removing protection still requires confirmation.
- **11** - Start verifying repeated PIN entries immediately at the known length. Each unlock still verifies the full PIN.

## 1.0.2

Includes patches 01-07. This release adds two changes to 1.0.1.

- **04** - Drag shortcuts into a custom order inside each group. New groups use manual ordering. Existing groups keep their selected sort until you reorder a shortcut.
- **07** - Use the Paddock Punk Edition icon in Windows and throughout the app.

## 1.0.1

- **01** - Keep desktop groups off the taskbar when opening shortcuts.
- **02** - Set the full default appearance for new groups.
- **03** - Choose English or Russian in Settings.
- **05** - Paddock Punk Edition branding and credits.
- **06** - Embed the full MIT license in the executable and include it with downloadable builds.

## 1.0.0

The first numbered release: everything Paddock already did, with the way it
is used day to day brought up to the same standard.

### Paddocks
- **Resize from any edge or corner**, not only the bottom-right grip. Edges
  snap to the screen and to neighbouring paddocks; hold **Alt** while moving
  or resizing to place a paddock freely.
- **Select icons** as on the desktop: click, Ctrl+click, Shift+click, Ctrl+A.
  The arrow keys move between icons, **Enter** opens what is selected, **Esc**
  lets go, and a whole selection can be dragged out at once.
- **F2** renames the paddock the pointer was last used in.
- **Titles "on hover" now work**: the title fades in while the pointer is on
  the paddock. (Paddocks that had this setting keep showing their title, as
  they always did in practice. New paddocks show it too.)
- **Rolled-up paddocks can open on hover** (Settings → Open rolled-up
  paddocks): rest the pointer on one and it opens until you move away.
- A locked paddock shows a small padlock and no longer offers to resize.
- A thin scroll bar that floats over the icons instead of taking a column.

### Around the paddocks
- **Settings is rebuilt**: one window, every change applies immediately,
  the hide/show shortcut is set by pressing it, and Settings says so when
  another program already owns that shortcut.
- **Quick Guide**: shown once the first time Paddock runs, and available from
  the tray menu and Settings.
- **Starting Paddock again** while it is running opens Settings (and brings
  hidden paddocks back) instead of doing nothing.
- Questions and notices appear in Paddock's own look rather than grey system
  boxes. Windows have dark title bars in the dark theme.
- **Theme → Match Windows** follows the light/dark setting of Windows.
- The tray menu is drawn in the theme, shows the hide/show shortcut, and
  gathers the folders and the log under **Troubleshooting**.
- Paddock has an icon of its own.

### Under the hood
- `settings.json` is at version 2; older files are upgraded when read.
- Releases are built from a version tag by `.github/workflows/release.yml`,
  after the same unit and desktop tests every push gets.
