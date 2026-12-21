"""Download the CC0 Poly Haven assets listed in tools/art/polyhaven_assets.json and update their credits.

Textures go to Assets/Game/Art/Textures/<role>/. Models are fetched by tools/blender/import_polyhaven.py.
Usage: python3 tools/art/fetch_polyhaven.py
"""
import json
import re
import sys
import urllib.request
from pathlib import Path

from credits_section import replace_section

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "tools/art/polyhaven_assets.json"
TEXTURES = ROOT / "Assets/Game/Art/Textures"
FILES_API = "https://api.polyhaven.com/files/{id}"
LICENSE_URL = "https://polyhaven.com/license"
LICENSE_QUOTE = "Our assets are all licensed as CC0"
MAPS = {"Diffuse": "_Color.jpg", "nor_gl": "_NormalGL.jpg", "Rough": "_Roughness.jpg"}


def fetch(url):
    request = urllib.request.Request(url, headers={"User-Agent": "indie-game-texture-fetch"})
    with urllib.request.urlopen(request, timeout=180) as response:
        return response.read()


def check_license():
    page = re.sub(r"<[^>]+>", " ", fetch(LICENSE_URL).decode("utf-8", "replace"))
    if LICENSE_QUOTE not in re.sub(r"\s+", " ", page).replace(" ,", ","):
        raise RuntimeError(f"{LICENSE_URL} no longer says '{LICENSE_QUOTE}'; check the licence before using these assets")


def fetch_texture(entry):
    files = json.loads(fetch(FILES_API.format(id=entry["id"])))
    target = TEXTURES / entry["role"]
    target.mkdir(parents=True, exist_ok=True)
    for key, suffix in MAPS.items():
        url = files[key][entry["res"]]["jpg"]["url"]
        (target / f"{entry['id']}{suffix}").write_bytes(fetch(url))
    print(f"{entry['role']}: {entry['id']} {entry['res']}")


def write_credits(entries):
    lines = [
        f"Lấy từ [Poly Haven](https://polyhaven.com), giấy phép **CC0** (xác nhận trên [trang giấy phép]({LICENSE_URL}):"
        f" \"{LICENSE_QUOTE}.\"). Danh sách ở `tools/art/polyhaven_assets.json`; tải lại bằng"
        " `python3 tools/art/fetch_polyhaven.py` (texture) và `tools/blender/import_polyhaven.py` (model).",
        "",
        "| Asset | Loại | Độ phân giải | Dùng làm | Dùng cho |",
        "|---|---|---|---|---|",
    ]
    for e in entries:
        name = e.get("role") or e.get("prop")
        lines.append(f"| [{e['id']}](https://polyhaven.com/a/{e['id']}) | {e['kind']} | {e['res']} | `{name}` | {e['use']} |")
    replace_section("polyhaven", lines)


def main():
    check_license()
    entries = json.loads(MANIFEST.read_text(encoding="utf-8"))
    for entry in entries:
        if entry["kind"] == "texture":
            fetch_texture(entry)
    write_credits(entries)
    print("updated the Poly Haven section of docs/art-credits.md")


if __name__ == "__main__":
    sys.exit(main())
