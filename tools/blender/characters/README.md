# Dựng lại nhân vật

Một lệnh dựng lại mọi thứ, từ texture đến prefab người chơi:

```bash
tools/blender/characters/build_all.sh                        # mọi bước, cho các dáng đã có nhân vật
tools/blender/characters/build_all.sh --build m --only items # một dáng (f hoặc m), một vài bước
tools/blender/characters/build_all.sh --out /tmp/thu         # thử ra thư mục khác, không đụng vào game
```

Script dừng ở lỗi đầu tiên và in đoạn lỗi. Blender chạy tối đa 4 phần cùng lúc.

## Cần có

| Thứ | Phiên bản | Để ở đâu (mặc định) | Đổi chỗ bằng biến |
|---|---|---|---|
| Blender | 5.3.x (đã chạy với 5.3.1) | có trong `PATH` | `BLENDER` |
| MPFB và bộ hình CC0 | 2.0.18 | `.cache/characters/mpfb`, tạo bằng `tools/blender/characters/mpfb_setup.sh .cache/characters/mpfb` | `BLENDER_USER_RESOURCES` |
| `UAL1_Standard.glb` | bản miễn phí "Standard" | `.cache/characters/` | `UAL1_GLB` |
| `UAL2_Standard.glb` | bản miễn phí "Standard" | `.cache/characters/` | `UAL2_GLB` |
| Ảnh vải Poly Haven (chỉ bước `textures`) | 1k | `.cache/polyhaven`, tải bằng `python3 tools/art/fetch_polyhaven.py` | |
| Unity Editor đang mở dự án (chỉ bước `unity`) | 6000.7.1f1 | lệnh `unity` có trong `PATH` | `UNITY` |

Git bỏ qua `.cache/`. Hai file GLB tải tay trên itch.io, giải nén rồi lấy trong thư mục `Unreal-Godot` (không lấy bản có đuôi `_RM`):

| Gói | SHA-256 của file zip | SHA-256 của file GLB |
|---|---|---|
| [Universal Animation Library](https://quaternius.itch.io/universal-animation-library) | `cc73fc4e495b82958207316596317a3f40b9fa38065bde1027937452da537724` | `69591853d817488edaa8fd9bf8fc1d821eaeaf789f8627b3cd23b41c4ed67997` |
| [Universal Animation Library 2](https://quaternius.itch.io/universal-animation-library-2) | `4008ea208a604773a2b2177d965f0f5d3195498b5bf838c3f5785d68e95f2a68` | `8cee20ab1bc55130092447e810e26df22dd2803eccc54f52137a7d54d7ab88a8` |

Script kiểm SHA-256 của GLB, sai bản thì dừng.

## Thứ tự các bước

| Bước | Script | Kết quả |
|---|---|---|
| `textures` | mọi file `*_textures.py` | `Art/Textures/characters/` |
| `bodies` | `build_body.py`, mỗi nhân vật một lần | `Models/Characters/Bodies/<id>.fbx` |
| `items` | `build_wardrobe.py` | `Models/Characters/Items/<món>_<f hoặc m>[_<biến thể>].fbx` |
| `clips` | `convert_clips.py` | `Art/Animation/clips_<f hoặc m>.fbx` |
| `held` | `build_held_items.py` | `Models/Characters/Held/`: đèn pin, bộ đàm |
| `unity` | `CreateCharacterMaterials`, `CreateCharacterCatalog`, `CreatePlayerAndHouseScene`, `CreateAtmosphere` | vật liệu, danh mục, prefab `Player`, scene nhà |

Bước `unity` dựng lại scene `GreyboxHouse`: lưu việc đang làm và thoát Play Mode trước. Không có Editor thì script báo và bỏ qua bước này.

## Thêm một món đồ

1. Viết hàm dựng trong `wardrobe_tops.py`, `wardrobe_bottoms.py`, `wardrobe_accessories.py` hoặc `wardrobe_hair.py`, rồi thêm một dòng vào bảng cuối file. Id bắt đầu bằng `top_`, `bottom_`, `shoes_`, `hat_`, `scarf_`, `gloves_` hoặc `hair_`: `build_wardrobe.py` và `render_combos.py` dựa vào đó.
   Tóc ôm theo đầu của một người: ghi người đó vào `OWNER`, tóc chỉ được dựng cho dáng của họ. Váy chỉ có cỡ nữ.
2. Dựng cho cả hai dáng: `build_all.sh --build f --only items`, rồi `--build m`.
3. Xem ảnh ghép với đồ khác bằng `render_combos.py` (cách gọi ở đầu file).
4. Chạy `build_all.sh --only unity`. Danh mục lấy mọi FBX trong thư mục `Items`, nên đổi tên hay bỏ món nào thì xóa file cũ.
5. Ai mặc món nào ghi ở `Assets/Game/Scripts/Core/CharacterRoster.cs`.

## Thêm một màu

Xem `outfit_palette.json`.

## Thêm một khuôn mặt

1. Thêm một mục vào `FACES` trong `character_builds.py`: dáng, chủng tộc, tuổi, các chỉnh sửa trên mặt, da, màu mắt, lông mày.
   Màn che sau khoang miệng được tính riêng cho từng mặt (`face_fit.py`), màu da pha từ nhiều ảnh (`skin_paint.py`). Đường chân tóc `hairline` phải khớp với `edge` của kiểu tóc.
2. Thêm vào `outfit_palette.json` vải `skin_<id>` và các vật liệu `chr_skin_<id>`, `chr_eye_<màu mắt>`, vật liệu lông mày. Thiếu thì `build_body.py` dừng.
3. Chạy `build_all.sh --only textures,bodies,unity`, rồi xem mũ và tóc có lún vào đầu không: `render_combos.py --faces`.
