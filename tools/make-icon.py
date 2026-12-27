#!/usr/bin/env python3
"""Refresh the WPF PNG from the approved multi-size ICO. No dependencies.

Keep Paddock-Punk-Edition.svg as the editable artwork. Use the approved ICO
directly for Windows and copy its largest PNG frame for the in-app artwork.
"""

from pathlib import Path
from struct import unpack_from


def main():
    assets = Path(__file__).resolve().parents[1] / "assets"
    icon = (assets / "paddock.ico").read_bytes()
    reserved, kind, count = unpack_from("<HHH", icon)
    if reserved != 0 or kind != 1 or count == 0:
        raise ValueError("Expected a Windows ICO with at least one frame")

    entries = (unpack_from("<BBBBHHII", icon, 6 + 16 * index) for index in range(count))
    width, height, _, _, _, _, size, offset = max(
        entries, key=lambda frame: (frame[0] or 256) * (frame[1] or 256)
    )
    png = icon[offset:offset + size]
    if len(png) != size or not png.startswith(b"\x89PNG\r\n\x1a\n"):
        raise ValueError("Expected the largest frame to be a complete PNG")
    if unpack_from(">II", png, 16) != (width or 256, height or 256):
        raise ValueError("The PNG dimensions do not match the ICO frame")

    (assets / "paddock.png").write_bytes(png)
    print(f"Extracted {width or 256}×{height or 256} PNG from paddock.ico")


if __name__ == "__main__":
    main()
