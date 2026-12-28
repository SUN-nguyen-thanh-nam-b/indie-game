"""Download the CC0 Poly Haven assets listed in tools/art/polyhaven_assets.json and update their credits.

Textures go to Assets/Game/Art/Textures/<role>/; models (glTF) go to the untracked .cache/polyhaven/<id>/ for
tools/blender/import_polyhaven.py to convert; cloths go there too, for tools/blender/characters/outfit_textures.py.
Usage: python3 tools/art/fetch_polyhaven.py [model ids]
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
CACHE = ROOT / ".cache/polyhaven"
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
    target = CACHE / entry["id"] if entry["kind"] == "cloth" else TEXTURES / entry["role"]
    target.mkdir(parents=True, exist_ok=True)
    for key, suffix in MAPS.items():
        url = files[key][entry["res"]]["jpg"]["url"]
        (target / f"{entry['id']}{suffix}").write_bytes(fetch(url))
    print(f"{entry['role']}: {entry['id']} {entry['res']}")


def fetch_model(entry):
    gltf = json.loads(fetch(FILES_API.format(id=entry["id"])))["gltf"][entry["res"]]["gltf"]
    target = CACHE / entry["id"]
    target.mkdir(parents=True, exist_ok=True)
    (target / Path(gltf["url"]).name).write_bytes(fetch(gltf["url"]))
    for relative, item in gltf["include"].items():
        path = target / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        if not path.exists():
            path.write_bytes(fetch(item["url"]))
    print(f"{entry['prop']}: {entry['id']} {entry['res']} -> {target.relative_to(ROOT)}")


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
    wanted = set(sys.argv[1:])
    check_license()
    entries = json.loads(MANIFEST.read_text(encoding="utf-8"))
    for entry in entries:
        if entry["kind"] in ("texture", "cloth"):
            fetch_texture(entry)
        elif not wanted or entry["id"] in wanted:
            fetch_model(entry)
    write_credits(entries)
    print("updated the Poly Haven section of docs/art-credits.md")


if __name__ == "__main__":
    sys.exit(main())
