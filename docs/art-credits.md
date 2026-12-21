# Nguồn hình ảnh

## Texture ambientCG

<!-- ambientcg:start -->
Lấy từ [ambientCG](https://ambientcg.com), giấy phép **CC0 1.0 Universal** (xác nhận trên [trang giấy phép](https://docs.ambientcg.com/license/): "All ambientCG assets are provided under the Creative Commons CC0 1.0 Universal License."). Không bắt buộc ghi nguồn; vẫn ghi lại để biết gốc.

Bản tải: `1K-JPG`, chỉ giữ ảnh màu, normal (OpenGL) và roughness. Tải lại bằng `python3 tools/art/fetch_cc0_textures.py`.

| Vai trò | Asset | Dùng cho |
|---|---|---|
| `floor_wood` | [WoodFloor041](https://ambientcg.com/a/WoodFloor041) | sàn đa số phòng |
| `floor_tiles` | [Tiles141](https://ambientcg.com/a/Tiles141) | bếp, phòng tắm |
| `wall_paper` | [Wallpaper002B](https://ambientcg.com/a/Wallpaper002B) | tường phòng ở, phòng ngủ |
| `wall_plaster` | [Plaster007](https://ambientcg.com/a/Plaster007) | trần, tường sảnh, kho |
| `wood_dark` | [Wood051](https://ambientcg.com/a/Wood051) | cửa, khung cửa, chân tường, đồ gỗ |
| `fabric` | [Fabric087](https://ambientcg.com/a/Fabric087) | ghế bọc, giường, rèm |
| `leather` | [Leather037](https://ambientcg.com/a/Leather037) | sách, ghế da |
| `metal_old` | [Metal064](https://ambientcg.com/a/Metal064) | tay nắm, chân đèn, bộ đàm |
| `stone` | [Bricks113A](https://ambientcg.com/a/Bricks113A) | nhà nguyện, lò sưởi |
| `paper` | [Paper006](https://ambientcg.com/a/Paper006) | bản đồ, sách mở, nhật ký |
| `porcelain` | [Porcelain001](https://ambientcg.com/a/Porcelain001) | ấm chén, bình hoa, búp bê sứ |
<!-- ambientcg:end -->

## Poly Haven

<!-- polyhaven:start -->
Lấy từ [Poly Haven](https://polyhaven.com), giấy phép **CC0** (xác nhận trên [trang giấy phép](https://polyhaven.com/license): "Our assets are all licensed as CC0."). Danh sách ở `tools/art/polyhaven_assets.json`; tải lại bằng `python3 tools/art/fetch_polyhaven.py` (texture) và `tools/blender/import_polyhaven.py` (model).

| Asset | Loại | Độ phân giải | Dùng làm | Dùng cho |
|---|---|---|---|---|
| [herringbone_parquet](https://polyhaven.com/a/herringbone_parquet) | texture | 2k | `floor_parquet` | sàn phòng sang (theme Grand) |
| [velour_velvet](https://polyhaven.com/a/velour_velvet) | texture | 1k | `fabric_velvet` | ghế bọc nhung, rèm |
| [quatrefoil_jacquard_fabric](https://polyhaven.com/a/quatrefoil_jacquard_fabric) | texture | 1k | `fabric_jacquard` | sofa, gối, khăn trải |
<!-- polyhaven:end -->

## Texture dẫn xuất

| File | Gốc | Cách làm |
|---|---|---|
| `Textures/survivor/survivor_atlas.png` | Fabric087, Leather037 (CC0) | `tools/blender/survivor_atlas.py` ghép 4 ô: áo và quần (vải nhuộm màu), da (giày, tóc), màu da trơn |
| `Textures/seal/seal_circle.png` | Tự vẽ, không dùng nguồn ngoài | `Assets/Game/Editor/SealTexturePainter.cs` vẽ bằng code: 2 vòng tròn, sao 7 cánh, ký hiệu hình học |
| `Materials/wall_plaster_stained` | Plaster007 (CC0) | Cùng texture với `wall_plaster`, nhuộm vàng ố |
| `Textures/wall_damask_*`, `wall_damask_*_peeling` | Tự vẽ, không dùng nguồn ngoài | `tools/blender/paint_damask.py` vẽ hoa văn damask bằng hình học (lá, cánh hoa, xoắn) đối xứng gương, lặp half-drop; 3 phối màu; bản bong tróc để lộ lớp trát |
| `Materials/brass` | Metal064 (CC0) | Cùng texture với `metal_old`, nhuộm màu đồng thau, độ kim loại 0,9 |
| `Materials/window_glow` | Không dùng texture | Màu tối, phát sáng xanh lạnh yếu, đặt trong `CreateArtMaterials.cs` |

## Model

Mọi model tự dựng bằng script Blender trong `tools/blender/`.
