"""Download the CC0 ambientCG texture sets used by the house and write docs/art-credits.md.

Usage: python3 tools/art/fetch_cc0_textures.py
"""
import io
import json
import sys
import urllib.request
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TEXTURES = ROOT / "Assets/Game/Art/Textures"
CREDITS = ROOT / "docs/art-credits.md"
API = "https://ambientcg.com/api/v2/full_json?id={id}&include=downloadData"
LICENSE_URL = "https://docs.ambientcg.com/license/"
RESOLUTION = "1K-JPG"
KEEP = ("_Color.jpg", "_NormalGL.jpg", "_Roughness.jpg")

ROLES = {
    "floor_wood": ("WoodFloor041", "sàn đa số phòng"),
    "floor_tiles": ("Tiles141", "bếp, phòng tắm"),
    "wall_paper": ("Wallpaper002B", "tường phòng ở, phòng ngủ"),
    "wall_plaster": ("Plaster007", "trần, tường sảnh, kho"),
    "wood_dark": ("Wood051", "cửa, khung cửa, chân tường, đồ gỗ"),
    "fabric": ("Fabric087", "ghế bọc, giường, rèm"),
    "leather": ("Leather037", "sách, ghế da"),
    "metal_old": ("Metal064", "tay nắm, chân đèn, bộ đàm"),
    "stone": ("Bricks113A", "nhà nguyện, lò sưởi"),
    "paper": ("Paper006", "bản đồ, sách mở, nhật ký"),
}


def fetch(url):
    request = urllib.request.Request(url, headers={"User-Agent": "indie-game-texture-fetch"})
    with urllib.request.urlopen(request, timeout=120) as response:
        return response.read()


def download_link(asset_id):
    data = json.loads(fetch(API.format(id=asset_id)))
    assets = data.get("foundAssets") or []
    if not assets:
        raise RuntimeError(f"{asset_id}: not found on ambientCG")
    downloads = assets[0]["downloadFolders"]["default"]["downloadFiletypeCategories"]["zip"]["downloads"]
    for entry in downloads:
        if entry["attribute"] == RESOLUTION:
            return entry["downloadLink"], assets[0].get("shortLink", "")
    raise RuntimeError(f"{asset_id}: no {RESOLUTION} download")


def extract(role, asset_id, archive):
    target = TEXTURES / role
    target.mkdir(parents=True, exist_ok=True)
    kept = []
    with zipfile.ZipFile(io.BytesIO(archive)) as bundle:
        for name in bundle.namelist():
            if name.endswith(KEEP) and "/" not in name:
                (target / name).write_bytes(bundle.read(name))
                kept.append(name)
    for stale in target.glob("*.jpg"):
        if stale.name not in kept:
            stale.unlink()
            stale.with_name(stale.name + ".meta").unlink(missing_ok=True)
    missing = [suffix for suffix in KEEP if not any(name.endswith(suffix) for name in kept)]
    if missing:
        raise RuntimeError(f"{asset_id}: archive lacks {missing}")
    return kept


def write_credits(rows):
    lines = [
        "# Nguồn hình ảnh",
        "",
        "## Texture",
        "",
        f"Mọi texture lấy từ [ambientCG](https://ambientcg.com), giấy phép **CC0 1.0 Universal**"
        f" (xác nhận trên [trang giấy phép]({LICENSE_URL}): \"All ambientCG assets are provided under the"
        " Creative Commons CC0 1.0 Universal License.\"). Không bắt buộc ghi nguồn; vẫn ghi lại để biết gốc.",
        "",
        f"Bản tải: `{RESOLUTION}`, chỉ giữ ảnh màu, normal (OpenGL) và roughness. Tải lại bằng"
        " `python3 tools/art/fetch_cc0_textures.py`.",
        "",
        "| Vai trò | Asset | Dùng cho |",
        "|---|---|---|",
    ]
    for role, asset_id, use, link in rows:
        lines.append(f"| `{role}` | [{asset_id}]({link or 'https://ambientcg.com/view?id=' + asset_id}) | {use} |")
    lines += [
        "", "## Texture dẫn xuất", "",
        "| File | Gốc | Cách làm |",
        "|---|---|---|",
        "| `Textures/survivor/survivor_atlas.png` | Fabric087, Leather037 (CC0) | `tools/blender/survivor_atlas.py` ghép 4 ô:"
        " áo và quần (vải nhuộm màu), da (giày, tóc), màu da trơn |",
        "| `Textures/seal/seal_circle.png` | Tự vẽ, không dùng nguồn ngoài | `Assets/Game/Editor/SealTexturePainter.cs` vẽ bằng code:"
        " 2 vòng tròn, sao 7 cánh, ký hiệu hình học |",
        "| `Materials/wall_paper_red`, `_green`, `_navy` | Wallpaper002B (CC0) | Cùng texture với `wall_paper`, nhuộm đỏ sẫm, xanh rêu, xanh đen"
        " trong `tools/unity/CreateArtMaterials.cs`. ambientCG chỉ có giấy dán tường sần (Wallpaper001–002), không có hoa văn |",
        "| `Materials/wall_plaster_stained` | Plaster007 (CC0) | Cùng texture với `wall_plaster`, nhuộm vàng ố |",
        "| `Materials/window_glow` | Không dùng texture | Màu tối, phát sáng xanh lạnh yếu, đặt trong `CreateArtMaterials.cs` |",
        "", "## Model", "", "Mọi model tự dựng bằng script Blender trong `tools/blender/`.", "",
    ]
    CREDITS.write_text("\n".join(lines), encoding="utf-8")


def main():
    rows = []
    for role, (asset_id, use) in ROLES.items():
        link, page = download_link(asset_id)
        kept = extract(role, asset_id, fetch(link))
        print(f"{role}: {asset_id} -> {', '.join(sorted(kept))}")
        rows.append((role, asset_id, use, page))
    write_credits(rows)
    print(f"wrote {CREDITS.relative_to(ROOT)}")


if __name__ == "__main__":
    sys.exit(main())
