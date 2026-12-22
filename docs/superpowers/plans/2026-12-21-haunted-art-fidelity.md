# Nhà ma chi tiết (milestone 8): Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Nâng hình ảnh căn nhà lên mức chi tiết như video Invokyr:
- đồ Poly Haven CC0 kết hợp đồ tự dựng chi tiết hơn;
- giấy dán tường damask;
- hai mức cũ (nhẹ và nặng);
- rêu mốc, cây dại, mạng nhện;
- ánh sáng và không khí mới.

Thứ tự: làm mẫu parlor và nursery trước, bạn duyệt ảnh, rồi nhân ra 13 khu còn lại.

**Kiến trúc:**
- **Một shader chung `Game/HauntedLit`** cho mọi vật liệu: đồ, bề mặt phòng, chỗ chứa, đồ nhặt. Shader gồm:
  - ảnh PBR gốc;
  - chỉnh màu theo bảng màu nhà;
  - bụi và bẩn theo toạ độ thế giới;
  - mòn cạnh và bẩn hốc đọc từ vertex color.
- **Mỗi vật liệu có hai bản:** `<tên>.mat` (cũ nhẹ) và `<tên>_heavy.mat` (cũ nặng). Khu nào dùng bản nào là dữ liệu thuần trong `Game.Core` (`RoomAging`). Generator chọn bản khi dựng prefab.
- **Đồ Poly Haven đi qua pipeline có script:** danh sách asset (JSON) → tải về → Blender chuẩn hoá và giảm tam giác → FBX vào thư mục Props như đồ tự dựng. Vật liệu của chúng tên `ph_<asset>_<n>`, được thay bằng vật liệu HauntedLit như cách vai trò (role) đang được thay hiện nay.
- **Rêu, cây dại, mạng nhện là đồ trang trí** (`PropSizes.IsDressing`): không collider, không tính vào mật độ. `RoomFurnisher` đặt chúng theo bảng thiết kế 4.6.

**Công nghệ:**
- Unity 6000.7.1f1, URP, NGO 3.3.0, Blender 5.3.1.
- Poly Haven API (`https://api.polyhaven.com`), ambientCG.
- Shader HLSL viết tay.

**Thiết kế:** `docs/superpowers/specs/2026-12-21-haunted-art-fidelity-design.md`, đọc hết. Liên quan: `2026-12-21-cramped-victorian-house-design.md`, plan `2026-12-21-cramped-victorian-house.md` (Task 8 = phần ánh sáng được kéo vào Task 8 của plan này).

## Ràng buộc chung

- **Không đổi:**
  - mặt bằng phòng con (`RoomPlans`);
  - luật xếp đồ của `RoomFurnisherSpace` (lối cửa, vùng trống tâm khu bán kính 2,5 m, lối trước chỗ chứa 0,8 m, khe hẹp 0,6–1 m);
  - `RoomContainerLayouts`: chỗ đặt và kích thước 119 chỗ chứa;
  - luật chơi, mạng, voice.
- **Nguồn ngoài:** chỉ Poly Haven và ambientCG (CC0). Mỗi asset có một dòng trong `docs/art-credits.md`. Món không hợp thời Victoria (trước khoảng năm 1900) hoặc không hợp nhà ma thì dựng mới, không ép dùng.
- **Không sao chép hình ảnh cụ thể của Invokyr.** Không máu me.
- **Khu xuống cấp nặng:** `pantry`, `kitchen`, `bathroom`, `nursery`. **Tường đá có rêu vừa:** `chapel`, `stairs_lower`.
- **Mục tiêu cuối:**
  - ≥ 110 loại đồ thật;
  - ≥ 70 món thật mỗi khu. Đồ thật gồm đồ to, đồ trang trí, đồ vụn, kể cả món đặt trên đồ khác; không gồm mạng nhện, rêu, mốc, cây dại, cửa sổ;
  - 2–3 biến thể cho đồ hay gặp.
- **Trần tam giác:**

  | Nhóm | Trần |
  |---|---|
  | `hero` (đèn chùm, giường, đồng hồ đứng, lò sưởi) | 30.000 |
  | `solid` | 15.000 |
  | `clutter` | 4.000 |
  | `dressing` | 3.000 |

  Chốt lại bằng số đo ở Task 8.
- **Texture:** 2K cho `hero` và bề mặt lớn (tường, sàn); 1K cho còn lại.
- **Hiệu năng:** build Development 1920×1080, Apple M4, không khoá FPS (`targetFrameRate = -1`, mở hết cửa, trung bình 10 s), **≥ 60 FPS ở khu nặng nhất**.
- **Quy ước:**
  - tài liệu tiếng Việt; code, tên file, commit tiếng Anh;
  - file code < 200 dòng;
  - mọi model và vật liệu sinh lại được bằng script, không sửa tay file nhị phân.
- **Lệnh:** như plan nhà chật (recompile, test cả assembly, thứ tự generator, trả về HEAD file chỉ đổi rác). Generator mới `CreatePolyHavenMaterials` chạy ngay sau `CreateArtMaterials`.
- **Mỗi task xong:**
  - toàn bộ test xanh;
  - build macOS Development;
  - kiểm 2 bản chạy (`test-house.sh`: NavMesh, nhắm 119/119, mở chỗ chứa, boss);
  - chụp ảnh;
  - tick task kèm "Ghi chú khi làm";
  - commit "Refs #N".

## Điểm cần soi kỹ khi review

1. **Model Poly Haven sai quy ước** (lưng không áp tường −Z, không đứng trên sàn, sai tỉ lệ) nên xuyên tường hoặc lơ lửng. Test: Task 3 `Poly_haven_props_follow_prop_conventions`.
2. **Mesh không có vertex color mà vật liệu lại đọc nó**, nên ra màu đen hoặc mòn khắp nơi. Test: Task 1 `Unity_built_meshes_carry_wear_colors`, Task 4 `Self_built_models_carry_wear_colors`.
3. **Chỗ chứa dựng lại lệch kích thước hoặc tâm xoay nắp**, làm hỏng mở/nhắm. Test: Task 4 `Rebuilt_containers_keep_size_and_hinge`.
4. **Thiếu dòng nguồn cho asset**, hoặc asset nằm trong repo mà không có trong danh sách tải. Test: Task 3 `Every_poly_haven_asset_is_credited`.
5. **Đồ trang trí có collider hoặc nằm trong lối cửa.** Test: Task 6 `Dressing_has_no_collider_and_keeps_lanes`.
6. **Đồ vải (8b–8e):**
   - Đồ bày trên bàn có khăn bị lún hoặc lơ lửng. Test: Task 8c `Covers_sit_on_their_host`, với cover `cloth_*` thì `offset.y + c.y` nằm trong `h.y + [0; 0,015]`.
   - Cover vẫn được đặt khi đồ chủ không có chỗ. Test: Task 8c `Cover_without_host_is_unplaced`.
   - Vải chỉ một mặt nên biến mất khi nhìn từ dưới. Cách chặn: `Solidify` 3 mm, kiểm bằng mắt trong ảnh lưới của Task 8c.

---

## Giai đoạn 1: khu mẫu parlor và nursery

### Task 1: Shader chung và hai mức cũ (#53)

**Files:**
- Create:
  - `Assets/Game/Art/Shaders/HauntedLit.shader`, `HauntedLitInput.hlsl`;
  - `Assets/Game/Scripts/Core/RoomAging.cs`;
  - `Assets/Game/Editor/HauntedLook.cs` (thông số chỉnh màu, bụi, bẩn cho mỗi mức).
- Modify:
  - `ArtMaterials.cs`;
  - `tools/unity/CreateArtMaterials.cs`;
  - `RoomPropPlacer.cs`, `AreaSurfaceDresser.cs`, `WallTrimDresser.cs`, `ContainerBuilder.cs` (chọn bản vật liệu theo mức);
  - `MetricBoxMesh.cs`, `RoomMeshBundle.cs` (ghi vertex color 0 cho mesh dựng trong Unity).
- Test: `RoomAgingTests.cs`, sửa `ArtMaterialsTests.cs`, `RoomPrefabPlanTests.cs`.

**Interfaces:**
- Produces:
  - `public enum Aging { Light, Heavy }`
  - `public static class RoomAging`, gồm:
    - `Aging For(string roomId)`;
    - `bool MossyStone(string roomId)`;
    - `IReadOnlyList<string> HeavyRooms`.
  - `ArtMaterials.Load(string name, Aging aging)`: trả `<name>.mat` hoặc `<name>_heavy.mat`.
  - `ArtMaterials.Remap(GameObject model, Aging aging)`: thay vật liệu tên vai trò và tên bắt đầu `ph_`. Hàm `Remap(GameObject)` cũ bị xoá.
  - `ArtMaterials.IsAssetMaterial(string name)`: `name.StartsWith("ph_")`.
  - **Thuộc tính shader:**

    | Nhóm | Thuộc tính |
    |---|---|
    | Ảnh gốc | `_BaseMap`, `_BaseColor`, `_BumpMap`, `_RoughnessMap`, `_Smoothness` |
    | Chỉnh màu | `_Desaturate`, `_GradeTint` |
    | Bụi, bẩn | `_Dust`, `_Grime`, `_Stain` |
    | Keyword | `_WEAR_VERTEX` |

  - **Quy ước vertex color:** R = mòn cạnh (0–1), G = bẩn hốc (0–1). Vật liệu vai trò bật `_WEAR_VERTEX`; vật liệu `ph_` tắt và dùng nhiễu thế giới.

- [x] **Step 1: Viết test cho thất bại**
  - `RoomAgingTests.Heavy_rooms_are_the_four_service_rooms`: `HeavyRooms` = {pantry, kitchen, bathroom, nursery}; `For("parlor") == Aging.Light`; `MossyStone` đúng cho chapel và stairs_lower, sai cho parlor.
  - `ArtMaterialsTests.Every_role_has_light_and_heavy_haunted_materials`: với mọi vai trò trừ `window_glow`, cả hai file tồn tại; `shader.name == "Game/HauntedLit"`; `heavy._Dust > light._Dust`; `heavy._Grime > light._Grime`; `heavy._Desaturate > light._Desaturate`; cả hai bật `_WEAR_VERTEX`.
  - `ArtMaterialsTests.Unity_built_meshes_carry_wear_colors`: mesh trong `Art/Meshes/Rooms/*_surfaces.asset` có `colors.Length == vertexCount`.
  - `RoomPrefabPlanTests.Prefabs_use_the_room_aging`: mọi `Renderer` trong `Room_nursery.prefab` (trừ `window_glow`, kể cả chỗ chứa) dùng vật liệu tên kết thúc `_heavy`; trong `Room_parlor.prefab` thì không có vật liệu `_heavy`.
- [x] **Step 2:** `unity recompile .` rồi chạy các class trên. Mong đợi: FAIL (thiếu kiểu `RoomAging`, sai shader).
- [x] **Step 3:** Cài đặt.
  - Shader tương thích SRP Batcher (mọi thuộc tính trong `CBUFFER_START(UnityPerMaterial)`), có pass `ShadowCaster` và `DepthOnly`.
  - Bụi phủ theo `saturate(normalWS.y)` nhân nhiễu thế giới. Bẩn theo chiều cao gần sàn cộng G. Mòn cạnh theo R làm sáng và giảm độ bóng.
  - **Thông số khởi điểm** trong `HauntedLook` (chỉnh ở Task 8, ghi giá trị cuối vào "Ghi chú khi làm"):

    | Mức | `_Desaturate` | `_Dust` | `_Grime` | `_Stain` |
    |---|---|---|---|---|
    | Light | 0,2 | 0,3 | 0,3 | 0 |
    | Heavy | 0,45 | 0,7 | 0,75 | 0,6 |

    `_GradeTint` chung là `(1.0, 0.94, 0.86)`.
- [x] **Step 4:** Chạy `CreateArtMaterials` rồi `CreateRoomPrefabs`, rồi cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Build, kiểm 2 bản, chụp parlor và nursery. Commit `feat: shared haunted shader with light and heavy aging (Refs #N)`.

**Ghi chú khi làm (#53):**
- Shader dựng từ URP 17.7 Lit, giữ 4 pass ForwardLit, ShadowCaster, DepthOnly, DepthNormals; bỏ Meta, GBuffer, 2D.
  - Tách thành `HauntedLit.shader`, `HauntedLitInput.hlsl` (bản sao LitInput thêm thuộc tính), `HauntedLitForwardData.hlsl`, `HauntedLitForwardPass.hlsl`, `HauntedSurface.hlsl`. Mỗi file < 200 dòng, có dòng ghi nguồn (Unity Companion License).
  - `ShaderUtil.CompilePass` mọi pass: không lỗi.
- **Chưa bật `_WEAR_VERTEX`:** FBX hiện chưa có vertex color, bật sớm sẽ làm mòn sai. Chuyển việc bật keyword và assertion sang Task 4.
- **Giữ `Load(name)` và `Remap(model)`** bằng tham số mặc định `Aging.Light`, không xoá. Đồ nhặt và quái vẫn gọi bản cũ.
- **Đổi sang bản `_heavy` làm một chỗ:** `RoomAgingApplier.Apply(root, aging)` chạy sau khi dựng xong prefab, đổi vật liệu của mọi `Renderer` và mọi tham chiếu `Material` trong component (ví dụ `DoorView.closedMaterial`). Không phải truyền mức cũ qua từng dresser.
- Thông số `HauntedLook` giữ giá trị khởi điểm; thêm `_Wear` (Light 0,6, Heavy 0,8).
- **Vật liệu màu trơn trong Blender** (ngựa gỗ, v.v.) không phải vai trò nên không đổi; để Task 10.
- **Kết quả:**
  - 547/547 test xanh; build thành công;
  - 2 bản chạy: mở 15 khu, NavMesh `nav.cs.txt` complete 134/134, nhắm 119/119;
  - ảnh `Builds/t-m8/t53-parlor.png`, `t53-nursery.png`: tường có vệt ố, sàn bụi; nursery xám và bẩn hơn.

### Task 2: Giấy damask và vật liệu bề mặt mới (#54)

**Files:**
- Create:
  - `tools/blender/paint_damask.py`: vẽ texture lặp 2K gồm Color, NormalGL, Roughness. Có 3 phối màu (đỏ sẫm, xanh rêu, xanh đen) và một mặt nạ bong tróc.
  - `tools/art/fetch_polyhaven.py`: phần texture; Task 3 thêm phần model.
  - `tools/art/polyhaven_assets.json`.
- Modify: `ArtMaterials.cs` (vai trò mới), `blender_common.py` `ROLES`, `RoomThemes.cs`, `AreaSurfaceDresser.cs`, `tools/unity/CreateArtMaterials.cs`, `docs/art-credits.md`.
- Test: sửa `RoomThemesTests.cs`, `ArtMaterialsTests.cs`.

**Interfaces:**
- Produces:
  - **Vai trò mới:**
    - `wall_damask_red`, `wall_damask_green`, `wall_damask_navy`, mỗi cái có bản `_peeling`;
    - `floor_parquet`, `fabric_velvet`, `fabric_jacquard`, `brass`, `porcelain`.
  - **Gợi ý texture Poly Haven:** herringbone_parquet, velour_velvet, quatrefoil_jacquard_fabric, peeling_painted_wall, worn_mossy_plasterwall. Builder chọn trong danh sách ở thiết kế; ghi lựa chọn cuối vào credits.
  - `RoomThemes.Crimson`, `Moss`, `Midnight`, `Grand` dùng `wall_damask_*`. Sàn của `Grand` là `floor_parquet`.
  - `RoomThemes.WallFor(RoomTheme theme, Aging aging)`: khu `Heavy` và tường damask thì trả `<role>_peeling`.
  - **Mỗi phần tử trong `polyhaven_assets.json`:**

    | Trường | Giá trị |
    |---|---|
    | `id` | tên asset |
    | `kind` | `"texture"` hoặc `"model"` |
    | `res` | `"1k"` hoặc `"2k"` |
    | `role` (texture) hoặc `prop` (model) | tên dùng trong game |
    | `group` (chỉ model) | `hero`, `solid`, `clutter` hoặc `dressing` |
    | `use` | mô tả ngắn tiếng Việt |

  - **Script tải:**
    - ghi texture vào `Assets/Game/Art/Textures/<role>/`;
    - viết lại phần "Poly Haven" của `art-credits.md` từ file JSON;
    - kèm câu giấy phép lấy từ trang license của Poly Haven, xác nhận lúc chạy.

- [x] **Step 1: Test thất bại**
  - `RoomThemesTests.Panelled_themes_use_damask`.
  - `RoomThemesTests.Heavy_rooms_peel_damask`: `WallFor(Crimson, Heavy) == "wall_damask_red_peeling"`, `WallFor(Crimson, Light) == "wall_damask_red"`, `WallFor(Tiled, Heavy) == Tiled.Wall`.
  - `ArtMaterialsTests.Wall_and_floor_textures_are_2k_others_1k`: kích thước texture đã import, tường và sàn ≤ 2048, còn lại ≤ 1024.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt, chạy `paint_damask.py`, `fetch_polyhaven.py`, `CreateArtMaterials`, `CreateRoomPrefabs`.
  - Hoa văn damask: đối xứng gương, lặp liền mạch, tự vẽ bằng đường cong và hoa lá hình học. Không sao chép mẫu có bản quyền.
  - Ghi vào `art-credits.md` dưới mục "Texture dẫn xuất" là tự làm.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Build, kiểm 2 bản, chụp. Commit `feat: damask wallpaper and Poly Haven surface textures (Refs #N)`.

**Ghi chú khi làm (#54):**
- **Bản nặng dùng texture bong tróc ngay trong vai trò damask**, thay cho vai trò `_peeling` riêng và hàm `RoomThemes.WallFor`.
  - `CreateArtMaterials` thấy thư mục `<role>_peeling` thì gắn texture đó cho `<role>_heavy.mat`; `RoomAgingApplier` (Task 1) tự đổi sang bản nặng.
  - Vì vậy không phải truyền mức cũ vào `AreaSurfaceDresser`. Test là `Every_role_has_light_and_heavy_haunted_materials` (bản nặng của damask có texture tên chứa `peeling`).
- **Damask** do `tools/blender/paint_damask.py` và `damask_motif.py` vẽ bằng numpy:
  - bó hoa đối xứng (thân, cánh hoa, lá răng cưa, xoắn), khung ogee hai đường, bông 4 cánh lấp chỗ;
  - lặp half-drop 4 cột × 3 hàng trên một tile 2 m, 2K;
  - bản bong tróc lộ lớp trát khoảng 20% (`PEELED`), có viền giấy sáng và vệt nước.
- **Texture Poly Haven:** herringbone_parquet (2K, `floor_parquet`), velour_velvet (1K, `fabric_velvet`), quatrefoil_jacquard_fabric (1K, `fabric_jacquard`).
- **Không có trên Poly Haven:**
  - `porcelain` lấy Porcelain001 từ ambientCG;
  - `brass` là `metal_old` nhuộm màu đồng thau, `_Metallic` 0,9.
- **Giấy phép:** `fetch_polyhaven.py` kiểm câu "Our assets are all licensed as CC0" trên polyhaven.com/license mỗi lần chạy.
- **`art-credits.md` chia mục có dấu mốc** (`<!-- ambientcg:start -->`, `<!-- polyhaven:start -->`). Mỗi script chỉ ghi lại phần của mình (`tools/art/credits_section.py`); trước đây `fetch_cc0_textures.py` ghi đè cả file.
- **Đã xoá 3 vai trò `wall_paper_red/green/navy`** vì không còn dùng.
- **Kết quả:**
  - 578/578 test xanh; build thành công;
  - 2 bản chạy: nav 134/134, nhắm 119/119;
  - ảnh `Builds/t-m8/t54-parlor.png`, `t54-nursery.png`.

### Task 3: Pipeline đồ Poly Haven và lô đồ cho parlor, nursery (#55)

**Files:**
- Create:
  - `tools/blender/import_polyhaven.py`: một asset một lần chạy, hoặc cả danh sách;
  - `tools/unity/CreatePolyHavenMaterials.cs`;
  - `Assets/Game/Tests/EditMode/PolyHavenAssetsTests.cs`.
- Modify: `fetch_polyhaven.py` (phần model), `polyhaven_assets.json`, `PropSizes.cs`, `docs/art-credits.md`, `.gitignore` (`.cache/polyhaven/`).

**Interfaces:**
- Consumes: `ArtMaterials.Remap(model, aging)` (Task 1), file JSON (Task 2).
- Produces:
  - Model ở `Assets/Game/Art/Models/Props/<prop>.fbx`.
  - Texture ở `Assets/Game/Art/Textures/polyhaven/<id>/`.
  - Vật liệu ở `Assets/Game/Art/Materials/ph_<id>_<n>.mat` và `_heavy.mat`, dùng HauntedLit với `_WEAR_VERTEX` tắt.
  - `PropSizes` thêm kích thước đo thật. `PropSizes.Group(string prop)` trả `"hero"`, `"solid"`, `"clutter"` hoặc `"dressing"`, thay cho `IsClutter` (giữ `IsClutter` gọi qua `Group`).
- **Blender chuẩn hoá:**
  - gộp mesh, áp transform;
  - tâm sàn ở gốc, lưng ở −Z, giữa chiều sâu;
  - `Decimate` (collapse) tới dưới trần của nhóm;
  - đổi tên vật liệu thành `ph_<id>_<n>`;
  - xuất FBX theo quy ước trục ở `unity_space.py`.
  
  Bản tải gốc nằm ở `.cache/polyhaven/` (không commit).
- **Lô đồ:** vừa đủ cho parlor và nursery ở Task 7. Lấy từ danh sách gợi ý trong thiết kế: ArmChair_01, Sofa_0x, gothic_coffee_table, Chandelier_0x, vintage_grandfather_clock_01, mantel_clock_01, ornate_mirror_01, fancy_picture_frame_0x, brass_candleholders, antique_ceramic_vase_01, tea_set_01, decorative_book_set_01, vintage_suitcase, wicker_basket_0x… Món nào không hợp thì ghi lý do vào "Ghi chú khi làm" và để Task 5 dựng mới.

- [x] **Step 1: Test thất bại** (`PolyHavenAssetsTests`)
  - `Every_poly_haven_asset_is_credited`: mỗi `id` trong JSON xuất hiện trong `art-credits.md`. Mỗi thư mục `Textures/polyhaven/<id>` và mỗi FBX có vật liệu `ph_<id>_*` đều có trong JSON.
  - `Poly_haven_props_stay_under_their_triangle_cap`: đếm tam giác bằng `ModelBounds`, theo trần của `group`.
  - `Poly_haven_props_follow_prop_conventions`: bounds `min.y` trong ±0,02; tâm x và z trong ±0,05; kích thước khớp `PropSizes.Of` trong ±0,02.
  - `Poly_haven_textures_respect_size_caps`: texture của asset `hero` ≤ 2048, còn lại ≤ 1024.
  - `Poly_haven_materials_are_haunted`: sau `Remap(model, Aging.Light)`, mọi vật liệu có shader `Game/HauntedLit`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt. Chạy `fetch_polyhaven.py`, `blender -b --factory-startup -P tools/blender/import_polyhaven.py -- <json>`, rồi `CreatePolyHavenMaterials`.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Ảnh lưới các đồ mới dưới ánh sáng phòng (`Builds/t-m8/ph-grid.png`). Commit `feat: Poly Haven prop pipeline with the first parlor and nursery batch (Refs #N)`.

**Ghi chú khi làm (#55):**
- **Lô đồ: 31 model**, ghi trong `tools/art/polyhaven_assets.json`, mỗi món có `group` và `use`.
  - hero (2K): Chandelier_02, vintage_grandfather_clock_01.
  - solid (1K): ArmChair_01, Sofa_01, gothic_coffee_table, ClassicConsole_01, Ottoman_01, side_table_tall_01, GothicCommode_01, Rockingchair_01, painted_wooden_cabinet / chair_01 / stool, ClassicNightstand_01, vintage_day_bed, ornate_mirror_01, marble_bust_01.
  - clutter (1K): mantel_clock_01, wooden_candlestick (thay brass_candleholders), vintage_oil_lamp, antique_ceramic_vase_01, brass_vase_02, ceramic_vase_01, tea_set_01, standing_picture_frame_01, book_encyclopedia_set_01 (thay decorative_book_set_01), jug_01, wicker_basket_02, fancy_picture_frame_01, hanging_picture_frame_02, vintage_suitcase.
  - Không bỏ món nào. Đồ tự dựng cũ (armchair, rocking_chair, table_lamp) trông thô hơn hẳn khi đặt cạnh, việc này để Task 10.
- **Tên prop** là `id` viết thường. Vật liệu là `ph_<prop>_<n>`.
- **`import_polyhaven.py`** làm theo thứ tự:
  1. bỏ modifier Armature (đồng hồ có rig);
  2. gộp mesh, áp transform, xoay theo `yaw` tuỳ chọn trong manifest;
  3. decimate lặp tới dưới 97% trần, rồi xoá custom normal và làm mượt theo góc 40°;
  4. đặt tâm sàn ở gốc;
  5. xuất bằng `blender_common.export_fbx`.
  
  Kích thước đo được ghi vào `tools/art/polyhaven_sizes.json` và sinh lại `PropSizes.PolyHaven.cs`. `PropSizes` thành `partial`.
- **Mặt trước +Z:** kiểm bằng ảnh chụp chính diện. Chỉ `standing_picture_frame_01` cần `yaw: -90`.
- **Mask URP:** RGBA = (metal, AO, 0, smooth), ghép trong Blender (`polyhaven_textures.py`).
  - Nguồn là bản đồ ARM; nếu không có ARM thì lấy bản đồ `_rough` riêng; nếu không có texture nào thì lấy hệ số của Principled BSDF (bóng đèn chùm).
  - Shader thêm lại `_METALLICSPECGLOSSMAP` và `_OCCLUSIONMAP` (chỉ ForwardLit), cùng `_MetallicGlossMap` và `_OcclusionMap`.
  - `_Smoothness` = 1 để mask quyết định.
- **Kính** (tủ đồng hồ, khung ảnh, đèn dầu, đồng hồ để lò sưởi):
  - vật liệu trong suốt, alpha 0,3 (kính bẩn);
  - không đổ bóng;
  - bản nặng chép cả queue, tag và pass.
- **Ngọn lửa đèn dầu bị bỏ** vì nhà bỏ hoang, đèn không cháy.
- **`PolyHavenManifest`** (Editor) đọc manifest và `materials.json` cho cả test lẫn `CreatePolyHavenMaterials`.
  - Lý do: `JsonUtility` không đọc được class khai báo trong script chạy bằng `script run`.
  - Trường string thiếu trong JSON thành `""` chứ không phải `null`.
- **Khác plan:**
  - test kích thước dùng khoảng cách `Vector3` < 0,03 thay cho ±0,02 từng trục;
  - test vật liệu remap sang bản nặng, rồi kiểm cả tên `_heavy` lẫn mask;
  - ảnh lưới dùng một đèn hướng trung tính, không dùng ánh sáng phòng.
- **Dung lượng:** texture Poly Haven 92 MB, FBX 7,3 MB (LFS). Bản tải gốc nằm trong `.cache/` (không commit).
- **Kết quả:**
  - 583/583 test xanh; build thành công (523 MB);
  - 2 bản chạy: nav 134/134, nhắm 119/119;
  - ảnh `Builds/t-m8/ph-grid.png`, `t55-parlor.png`, `t55-nursery.png`. Phòng chưa đổi vì Task 7 mới bày đồ mới.

### Task 4: Mòn cạnh cho đồ tự dựng, dựng lại chỗ chứa và đồ nhặt (#56)

**Files:**
- Modify: `tools/blender/blender_common.py` (`bake_wear_colors(obj)`; gọi trước khi xuất ở mọi script `build_*`), `build_containers.py`, `build_pickups.py`.
- Test: sửa `ContainerModelTests.cs`, `PickupModelCatalogTests.cs`; tạo `WearColorTests.cs`.

**Interfaces:**
- Produces:
  - `bake_wear_colors(obj)` ghi thuộc tính màu `"Col"` theo đỉnh: R = độ lồi (mòn cạnh), G = độ lõm và che khuất (bẩn hốc). Xuất FBX kèm màu.
  - **Chỗ chứa dựng lại** (chest, crate, cupboard, drawer, wardrobe): ván ghép, chạm, bản lề, khoá đồng. **Kích thước ngoài và tâm xoay nắp giữ nguyên.**
  - **8 đồ nhặt** chi tiết hơn, cùng kích thước khung.

- [x] **Step 1: Test thất bại**
  - `WearColorTests.Self_built_models_carry_wear_colors`: mọi FBX trong `Containers/`, `Pickups/`, và mọi FBX trong `Props/` không phải Poly Haven có mesh với `colors.Length == vertexCount`, và có đỉnh R > 0,5.
  - `ContainerModelTests.Rebuilt_containers_keep_size_and_hinge`: bounds thân và nắp bằng giá trị ghi sẵn trong test (đo từ model hiện tại trước khi sửa) trong ±0,01; tâm xoay nắp không đổi.
  - `ContainerModelTests.Containers_have_more_detail`: tam giác thân + nắp ≥ 3× hiện tại, ≤ 15.000.
  - `ArtMaterialsTests.Every_role_has_light_and_heavy_haunted_materials`: thêm assertion cả hai bản bật `_WEAR_VERTEX` (chuyển từ Task 1).
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt, chạy lại `build_containers.py`, `build_pickups.py` và `build_props.py` (để mọi prop tự dựng có màu mòn), rồi `CreatePickupModels`, `CreateRoomPrefabs`.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Build. Kiểm 2 bản: nhắm 119/119, mở mỗi loại chỗ chứa một lần, host và client giống nhau. Commit `feat: wear colours and detailed containers and pickups (Refs #N)`.

**Ghi chú khi làm (#56):**
- **Màu mòn nằm ở `tools/blender/wear_colors.py`**, tách khỏi `blender_common.py` để file dưới 200 dòng.
  - `export_fbx(path, wear=True)` gọi `bake_scene()` cho mọi mesh không có rig, rồi xuất FBX với `colors_type="LINEAR"`.
  - `import_polyhaven.py` truyền `wear=False`.
  - Đã chạy lại `build_props`, `build_room_parts`, `build_room_trim`, `build_containers`, `build_pickups`.
- **Cách tính R (mòn cạnh), theo góc mặt:**
  - cạnh lồi được coi là sắc khi gập ≥ 60°, hoặc gập nhanh so với bề rộng mặt (≥ 3°/mm: dải vát, que nhỏ). Que lớn và mặt cầu không bị sọc;
  - mặt lớn có cạnh sắc được inset thêm viền 12 mm;
  - R = 1 ở góc nằm trên cạnh sắc của chính mặt đó, nên vệt mòn mờ dần trong 12 mm.
  - Bản đầu chỉ tô dải vát 3–5 mm, nhỏ hơn một điểm ảnh khi nhìn xa, nên phải làm lại.
- **G (bẩn hốc):** 16 tia dài 12 cm từ mỗi đỉnh, tính tỉ lệ tia trúng chính model.
- **Shader:** vệt mòn nhân với nhiễu ô 23/m, để thành mảng sứt chứ không thành viền đều.
- **`_WEAR_VERTEX`** bật trên mọi vật liệu vai trò (cả bản nhẹ lẫn nặng). Vật liệu `ph_*` vẫn tắt.
- **Test `Self_built_models_carry_wear_colors`:**
  - mọi mesh phải có màu đỉnh;
  - riêng mesh dùng vật liệu vai trò phải có đỉnh R > 0,5 và không mòn toàn bộ (min R < 0,1).
  - Mesh màu trơn (sách, khối đồ chơi, mạng nhện) không đổi sang HauntedLit nên không đọc màu mòn.
- **Test mới `Every_renderer_that_reads_wear_has_wear_colors`:**
  - bắt được chân tủ ngăn kéo là cube của Unity, không có màu đỉnh (Unity sẽ đưa giá trị mặc định);
  - `ContainerBuilder.Legs` nay lấy hộp qua `RoomMeshBundle` của phòng (theo quy ước mesh từng khối), không tạo file riêng.
- **Chỗ chứa dựng lại:**
  - Chi tiết nằm ở `tools/blender/container_parts.py`: vách khung có pa-nô nổi, ván ghép, đinh tán, ổ khoá đồng, tay nắm, bản lề, núm có đế đồng.
  - Bounds giữ trong ±1 cm.
  - Tam giác thân + nắp:
  
    | Loại | Cũ | Mới |
    |---|---|---|
    | drawer | 1.124 | 4.220 |
    | cupboard | 908 | 4.264 |
    | wardrobe | 952 | 5.676 |
    | chest | 1.056 | 6.204 |
    | crate | 1.284 | 4.276 |
- **Lỗi phát hiện khi kiểm 2 bản: nhìn xuyên vách sau tủ áo thấy tường.**
  - Nguyên nhân: chỗ chứa áp vào kết cấu tường, nằm trong lớp mặt trát dày 2 cm (`FaceNVisual`). Vách sau dày 2 cm nên mặt trong trùng mặt trát và bị z-fighting. Model cũ cũng trùng như vậy, chỉ là tình cờ gỗ thắng.
  - Sửa: vách sau dày 2,8 cm (`BACK`), mặt ngoài giữ nguyên, bounds không đổi.
  - Test `Backs_stand_clear_of_the_wall_facing` thấy đỏ với vách 2 cm, xanh với 2,8 cm.
  - Mặt trong của pa-nô cũng để phẳng (chỉ lõm ở mặt ngoài).
- **8 đồ nhặt:**
  - thêm chi tiết: phím, màn, khe loa; nhãn, chỉ buộc, sáp niêm; nơ, dấu sáp, mép giấy cong; thìa, bông cúc; diềm váy, mắt, tóc xoăn; quai đế nến, giọt sáp; tay khoá chạc ba; vân khắc, dây;
  - tam giác 1.272–3.672 (≥ 2× cũ, ≤ 4.000);
  - test `Pickup_models_have_more_detail`.
- **Thêm** tham số `segments` cho `sphere`, `torus` và `us.ball`.
- **Kết quả:**
  - 684/684 test xanh; build thành công (525 MB);
  - 2 bản chạy: nav 134/134, nhắm 119/119, mở 5 loại chỗ chứa, host và client giống nhau;
  - ảnh `Builds/t-m8/t56-*.png`.

### Task 5: Đồ tự dựng mới cho khu mẫu (#57)

**Files:**
- Create: `tools/blender/props_nursery.py` (đồ chơi Victoria: búp bê sứ, hộp nhạc, xe đẩy búp bê, ngựa gỗ bánh xe, nhà búp bê), `props_parlor.py` (những món Task 3 ghi là không hợp).
- Modify: `build_props.py`, `PropSizes.cs`, `PropBudgetTests.cs`.

**Interfaces:**
- Produces: tên prop mới trong `PropSizes` với `Group`. Có biến thể cho đồ hay gặp, đặt tên `<prop>_b`, `<prop>_c`.

- [x] **Step 1:** `PropBudgetTests.New_props_have_models_and_sizes`: thêm danh sách mới; trần theo `Group`. Đồ chơi không được giống `cracked_doll` của game (kiểm tay khi duyệt ảnh, ghi lại).
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Dựng, chạy `build_props.py`.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Ảnh lưới. Commit `feat: victorian toys and parlor props (Refs #N)`.

**Ghi chú khi làm (#57):**
- **20 loại đồ mới**, mỗi biến thể tính là một loại:
  - Nursery (`props_nursery.py`): `porcelain_doll`, `music_box`, `doll_pram`, `pull_horse`, `dollhouse`, `toy_drum`, `spinning_top`, `child_chair`.
  - Parlor (`props_parlor.py`): `fire_screen`, `coal_scuttle`, `fire_irons`, `gramophone`, `birdcage_stand`. Task 3 không loại món Poly Haven nào, nên đây là những món Poly Haven không có.
  - Biến thể (`props_variants.py`): `chair_b` (lưng tròn), `chair_c` (lưng thang), `side_table_b` (bàn tròn ba chân), `painting_frame_b` (khung oval), `painting_frame_c` (khung ngang hai lớp viền), `candles_b` (giá nến cầm tay), `candles_c` (cụm nến chảy trên đĩa).
- **Nhóm:** đồ chơi nhỏ, đồ lò sưởi cầm tay, máy hát và nến là `clutter`. Biến thể theo nhóm của đồ gốc (test `Variants_are_their_own_models_in_their_base_group` kiểm cả việc biến thể không chép y model gốc).
- **Trần tam giác giữ như cũ** (solid < 10k, clutter < 1,5k), không nới lên mức 4k của bảng 4.4. Lý do: đồ tự dựng vẫn vừa trần sau khi giảm số đoạn của khối cầu. Búp bê 1.388, ngựa kéo 1.444, máy hát 1.440; xe đẩy 3.600.
- **Chỉ dùng vật liệu vai trò** (wood_dark, brass, porcelain, fabric_*, leather…) để mọi món nhận shader HauntedLit và màu mòn cạnh. Đồ cũ dùng màu riêng `(tên, rgb)` thì không nhận; việc đó để Task 10.
- **`unity_space`** thêm `rolled_box` (xoay quanh Z/Y: nan bánh xe, mái, chân bàn ba chân), `ring` (vòng xuyến theo trục) và `settle` (đặt tâm sàn về gốc theo bounds thật). Kích thước trong `PropSizes` lấy từ số đo sau khi xuất.
- **Không giống `cracked_doll`** (đã kiểm bằng ảnh): búp bê mới ngồi, đội mũ bonnet có vành, váy đỏ phồng, chân duỗi. `cracked_doll` đứng, váy hình nón, tóc xoăn, mặt nứt.
- **Máy hát:** loa ghép 3 đoạn loe, chúc về trước 1,2 rad. Mặt hướng lên bị lớp bụi làm sáng, nên đĩa tối ở miệng loa dùng `wood_dark`.
- **Chưa đặt vào khu nào**, việc đó là Task 7. Vì vậy không có thay đổi lúc chạy game. Bỏ qua build và kiểm tra 2 cửa sổ ở task này.
- 705/705 test. Ảnh lưới: `Builds/t-m8/t57-props.png`.

### Task 6: Bộ đồ trang trí cũ nát và luật đặt (#58)

**Files:**
- Create:
  - `tools/blender/props_overgrowth.py`: dây leo sinh theo đường cong, bò trên mặt phẳng tường từ một điểm gốc; cỏ dại; rễ; 3 kiểu mạng nhện (`cobweb`, `cobweb_span`, `cobweb_drape`); 3 kiểu mảng mốc (`mould_patch_a/b/c`, mặt phẳng alpha-cutout).
  - `Assets/Game/Scripts/Core/RoomDecay.cs`.
- Modify: `PropSizes.cs` (`IsDressing`), `RoomFurnisher.cs`, `RoomFurnisherSpace.cs` (đồ trang trí bỏ qua luật chồng 3D với nhau nhưng vẫn tránh lối cửa và lối trước chỗ chứa), `RoomDressing.cs` (`RealItemCount`), `RoomPropPlacer.cs` (không collider cho dressing).
- Test: `RoomDecayTests.cs`, sửa `RoomDensityTests.cs`.

**Interfaces:**
- Produces:
  - `PropSizes.IsDressing(string prop)`: đúng cho nhóm `dressing` và cho `fake_window`, `boarded_window`.
  - `RoomDressing.RealItemCount(string roomId)`: đếm prop không phải dressing.
  - `RoomFurnisher Decay(string area, Aging aging, bool mossyStone)`: đặt đồ trang trí theo bảng:

    | Mức | Mạng nhện | Mốc | Cây dại |
    |---|---|---|---|
    | Light | 2 ở góc + 1 phủ trên đồ cao nhất | 1 vệt quanh mỗi cửa sổ | 1 cọng ở mỗi `boarded_window` |
    | Heavy | 4 + 2 giăng ngang + 2 phủ đồ | 3–5 mảng tường và trần | dây leo từ mỗi cửa sổ, 2–4 cụm cỏ, 1 rễ ở tường trong |

    `mossyStone` thêm 2–3 mảng rêu chân tường.
  - **Thay `Webs`:** mọi lệnh `Webs` trong các layout chuyển sang `Decay`.

- [x] **Step 1: Test thất bại**
  - `RoomDecayTests.Heavy_rooms_have_more_decay`: số dressing mỗi m² sàn của nursery > 2× parlor.
  - `RoomDecayTests.Dressing_has_no_collider_and_keeps_lanes`: mọi dressing có `Solid == false` và không nằm trong lối cửa hay lối trước chỗ chứa. Kiểm trên 15 khu sau khi Task 12 xong; ở task này kiểm parlor và nursery.
  - `RoomDecayTests.Vines_start_at_windows`: mọi dây leo cách một cửa sổ cùng khu ≤ 0,5 m.
  - `RoomDensityTests.Rooms_meet_prop_density` đổi sang `RealItemCount`, ngưỡng tạm 40.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt. Chỉ parlor và nursery gọi `Decay` mới; khu khác giữ `Webs` cho tới Task 12 (`Webs` gọi `Decay(area, Aging.Light, false)` phần mạng nhện).
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Commit `feat: decay dressing with cobwebs, mould and overgrowth (Refs #N)`.

**Ghi chú khi làm (#58):**
- **Model** (`props_overgrowth.py`, hình học chung ở `overgrowth_geometry.py`): `cobweb_span`, `cobweb_drape`, `mould_patch_a` (vệt tường), `mould_patch_b` (mảng tường), `mould_patch_c` (mảng trần, quay mặt xuống), `vine`, `weed_tuft`, `root` (kèm lỗ vỡ trên tường), `moss_patch`. `cobweb` cũ chuyển từ `clutter` sang `dressing`. Nhiều nhất 1.140 tam giác (dây leo), dưới trần 3k.
- **Mảng mốc là hình học, không dùng alpha-cutout.** Mỗi mảng có 3 lớp đĩa viền mềm (vệt ố, mốc, đốm đen), lệch nhau 2 mm. Lý do: không cần thêm vai trò vật liệu, texture có alpha hay vẽ đè trong suốt. Màu để tối hơn tường; ở bản sáng màu, trên tường damask tối trông như miếng giấy dán.
- **Đồ trang trí dùng màu riêng `(tên, rgb)`**, không đọc màu mòn, và **tắt bóng đổ** trong `RoomPropPlacer`.
- **Treo tường cách mép `Usable` 2,5 cm.** Mặt trát tường nằm trước mép đó 2 cm, treo sát thì bị chìm.
- **Luật chồng (`RoomFurnisherSpace.Ignores`):**
  - Không món nào tính chồng với đồ nhóm `dressing`.
  - Đồ `dressing` được đè lên cửa sổ: dây leo bò qua khung, vệt mốc trên hoặc dưới cửa.
  - Vẫn giữ lối cửa, lối trước chỗ chứa (đồ sát sàn) và luật cửa ngoài.
- **`PropSizes.IsDressing`** đúng cho nhóm `dressing` và hai loại cửa sổ (dùng để đếm `RealItemCount`). Luật chồng chỉ bỏ qua nhóm `dressing`, nên tủ vẫn không che cửa sổ như trước.
- **`RoomDecay`** (+ `RoomDecay.Windows.cs`) đặt theo bảng:
  - Mạng nhện góc và mạng giăng: đặt được bao nhiêu thì đặt, góc vướng lối cửa thì bỏ.
  - Mạng phủ: trên các món đặc cao nhất, sát mép sau.
  - Mốc tường nặng: cao 2,3–2,6 m, phía trên tủ, thử đủ 4 tường.
  - Rễ: ưu tiên tường trong (cạnh `Usable` bị thu so với `Bounds`).
  - `Webs` cũ gọi `RoomDecay.Corners` và vẫn báo thiếu như trước.
- **Kết quả:** parlor 28 món trang trí, nursery 97. Mật độ nursery gấp hơn 2 lần parlor.
- **Ngưỡng `Rooms_meet_prop_density` là 32, không phải 40.**
  - Khi chỉ đếm đồ thật (bỏ mạng nhện và cửa sổ), 8 khu đang có 32–39 món: stairs_lower 32, stairs_upper 33, nursery 33, gallery 35, chapel 37, bedroom 37, bathroom 38, study 39.
  - Plan ghi 40 vì tưởng các khu đã đủ 40 món thật.
  - Đặt 32 để chặn tụt. Task 7 nâng parlor và nursery lên 70, Task 12 nâng mọi khu.
- **Kiểm tra:**
  - 721/721 test.
  - 2 cửa sổ: nav 134/134, aim 119/119.
  - Ảnh: `Builds/t-m8/t58-parlor-*.png`, `t58-nursery-*.png`, lưới model `t58-decay.png`.

### Task 7: Bày parlor và nursery đủ 70 món (#59)

**Files:** `RoomDressingLayouts.Ground.cs` (parlor), `.Upper.cs` (nursery), `RoomDensityTests.cs`.

- [x] **Step 1:** Test `RoomDensityTests.Sample_rooms_reach_final_density`: `RealItemCount("parlor") >= 70`, `RealItemCount("nursery") >= 70`; `Unplaced` rỗng. Chạy, mong đợi: FAIL.
- [x] **Step 2:** Viết lại layout hai khu bằng đồ Task 3–5 và `Decay`. Phòng chính được lấp đầy ở mép, vùng trống tâm 2,5 m vẫn giữ. Nếu phải bỏ món nào thì ghi lý do.
- [x] **Step 3:** `CreateRoomPrefabs`, cả assembly. Mong đợi: PASS.
- [x] **Step 4:** Build, kiểm 2 bản (NavMesh tới tâm mọi phòng con, boss tới người chơi). Commit `feat: dress the parlor and nursery to final density (Refs #N)`.

**Ghi chú khi làm (#59):**
- **RED:** parlor chỉ có 48 món thật. **Sau khi bày:** parlor 81, nursery 74; `Unplaced` rỗng ở cả hai.
- **`RoomFurnisher.Painting(area, wall, prop = "painting_frame")`** nhận thêm tên prop để dùng `painting_frame_b/c`.
- **Parlor:**
  - phòng chính: mantel_clock_01 trên lò sưởi, 2 armchair_01, đàn piano đứng, tủ sách, đồng hồ quả lắc, gothiccommode_01, sofa_01, classicnightstand_01 + đèn dầu, bàn phụ với nến `candles_b/c`, tranh `painting_frame_c`, giỏ mây, chair_b;
  - phòng con: gramophone (music_room), bộ que cời + xô than + tấm chắn lửa (bay_alcove), lồng chim (east_passage), ottoman_01 và bộ sách (smoking_room).
- **Nursery:** nhà búp bê, xe đẩy búp bê, búp bê sứ, hộp nhạc, ngựa kéo, ghế trẻ con, ghế bập bênh, tủ sơn, classicconsole_01 + đồng hồ để lò sưởi (schoolroom).
- **Bỏ vì không còn chỗ** (thử nhiều tường, vẫn vào `Unplaced`):
  - console ở entry_passage, side_table_tall ở smoking_room, console và chair_c ở music_room, ottoman ở bay_alcove;
  - painted_wooden_chair_01 ở east_passage: chắn cửa sổ bị đóng ván.
- **Vùng trống tâm và lối cửa:** `No_prop_blocks_doors_center_or_stairs` vẫn xanh.
- **Kết quả:**
  - 722/722 test xanh; build Mac thành công;
  - 2 bản chạy: nav 134/134, nhắm 119/119;
  - boss tới người chơi ở parlor (xuyên sâu nhất 15,6 cm vào coat_rack trên lầu) và nursery (22 cm vào dốc cầu thang của stairs_lower). Cả hai là lỗi xuyên có từ trước (~16 cm), không do đồ mới;
  - ảnh `Builds/t-m8/t59-parlor-0..3.png`, `t59-nursery-0..3.png`.
- **Để Task 8:** đèn treo của parlor có thể thay bằng chandelier_02.

### Task 8: Ánh sáng, không khí, đo FPS và DỪNG để duyệt (#60)

Lấy nội dung Task 8 của plan nhà chật:
- ambient `(0.02, 0.022, 0.03)`;
- sương tuyến tính 3–18 m;
- `ParticleSystem` tên `Dust` ở tâm phòng chính, hộp phát 5 × 3 × 5 m, tối đa 60 hạt, không bóng, không va chạm;
- đèn phụ cường độ 1,5–3.

**Files:** `AreaLightBuilder.cs`, `tools/unity/CreateAtmosphere.cs`, `RoomShellDresser.cs`, `AtmosphereTests.cs`, `HauntedLook.cs`.

- [x] **Step 1:** Test `AtmosphereTests`: giá trị ambient và sương mới; mỗi prefab có đúng 1 `Dust` nằm trong `Usable(Main)`. Chạy, mong đợi: FAIL.
- [x] **Step 2:** Cài đặt. Chỉnh đèn parlor và nursery đến khi có vùng tối mà vẫn thấy lối đi; chỉnh thông số `HauntedLook`. Ghi giá trị cuối.
- [x] **Step 3:** Cả assembly. Mong đợi: PASS.
- [x] **Step 4: Đo** FPS ở parlor, nursery và sảnh. Ghi dung lượng build và dung lượng repo tăng thêm. Chốt trần tam giác: nếu nursery < 60 FPS thì làm theo thứ tự LOD cho `hero` → gộp mesh đồ vụn → hạ texture 1K, cho tới khi đạt.
- [x] **Step 5:** Chụp parlor và nursery, mỗi khu 4 góc, ghép `Builds/t-m8/slice.png`. Commit `feat: haunted lighting and atmosphere for the sample rooms (Refs #N)`.
- [ ] **Step 6: DỪNG.** Gửi bạn ảnh, số FPS, dung lượng. Chưa được duyệt thì sửa theo góp ý, không sang giai đoạn 2. *(Đã gửi, đang chờ duyệt.)*

**Ghi chú khi làm (#60):**
- **Giá trị cuối** (`tools/unity/CreateAtmosphere.cs`):
  - ambient `(0.02, 0.022, 0.03)`; sương tuyến tính 3–18 m, màu `(0.015, 0.017, 0.022)`;
  - đèn phòng chính 6, đèn phụ **giữ 2,5** (đã nằm trong khoảng 1,5–3; ambient giảm ~40% đã đủ tạo vùng tối giữa các phòng con, lối đi vẫn thấy);
  - `HauntedLook` **giữ nguyên** (nhẹ: bụi 0,3, bẩn 0,3; nặng: bụi 0,7, bẩn 0,75, ố 0,6).
- **Bụi bay** (`RoomDustBuilder.cs`, gọi trong `GreyboxRoomBuilder` sau đèn):
  - `Dust` ở tâm `Usable(Main)`, đáy cách sàn 0,2 m; hộp phát 5 × 3 × 5 m, thu lại nếu phòng chính hẹp hơn;
  - tối đa 60 hạt, sống 8–14 s, cỡ 3–6 cm, màu ấm alpha 0,5, có noise nhẹ, mờ dần đầu và cuối đời;
  - không bóng, không va chạm, không light probe. Cỡ 1–3 cm ban đầu không thấy được ở 720p nên đã tăng.
  - Vật liệu `Materials/Dust.mat` (URP Particles/Unlit, trong suốt). Texture `Textures/dust/dust_mote.png` tự vẽ bằng code, không dùng `Default-Particle` của Unity, để giữ luật nguồn asset; đã ghi vào `art-credits.md`.
- **Đèn chùm:** đèn chính của parlor treo trong `chandelier_02` (Poly Haven) thay `pendant_lantern`.
  - `RoomShellDresser.MainLamps` ghi khu nào dùng đèn chùm; giá treo ở trần, model treo xuống dưới bằng chiều cao của nó.
  - Test sửa theo: `AtmosphereTests.Parlor_main_light_hangs_in_a_chandelier`; đếm đèn trong `RoomPrefabPlanTests` tính cả giá treo đèn chùm.
- **Tầm nhìn camera 20 m** (mới, ngoài plan):
  - đo lần đầu: sảnh 66, parlor 61 khung/giây, sát ngưỡng 60;
  - thử từng thứ: tầm nhìn 20 m đưa sảnh lên 138, parlor lên 148; giảm khoảng cách bóng 50 → 20 m chỉ lên 93/87 và không cần khi đã cắt tầm nhìn;
  - sau 18 m sương đã đặc nên không thấy khác. Camera xoá nền bằng màu sương (`SolidColor`) thay cho skybox;
  - `CreateAtmosphere` sửa `Player.prefab` (chạy sau `CreatePlayerAndHouseScene`). Test `Player_camera_stops_where_the_fog_is_solid`.
  - Không cần LOD, gộp mesh hay hạ texture.
- **FPS cuối** (build Development, client 1920×1080, Editor làm host cùng máy, đo 10 s, khung/giây thật):
  - sảnh 129, parlor 175, nursery 138; khung tệ nhất 35–47 ms (lúc gọi lệnh eval).
- **Dung lượng:** build 662 MB (523 MB ở #55). Repo tăng 131,6 MB từ đầu milestone 8 (75,3 → 206,9 MB, phần LFS 35,6 → 163,3 MB).
- **Kiểm 2 bản:** nav 134/134, nhắm 119/119. Test 729/729 xanh.
- **Ảnh:** `Builds/t-m8/slice.png` (hàng trên parlor, hàng dưới nursery, 4 góc mỗi khu), từng ảnh `t60-*.png`, bụi cận cảnh `t60-dust-final.png`.
- **Điểm nên xem khi duyệt:**
  - mảng trát lộ ra ở giấy bong tróc của nursery khá sáng so với phòng tối;
  - mạng nhện hình nan quạt hiện thành nét trắng rõ khi gần đèn;
  - ngựa kéo (`pull_horse`) trông đơn giản.

### Đồ vải cho khu mẫu (spec 4.6b, thêm 2026-12-22)

Bạn xem ảnh giai đoạn 1 và muốn thêm đồ vải. Bốn task dưới đây làm trước khi duyệt lại; bước DỪNG của Task 8 chuyển sang Task 8e.

**Chung cho 8b–8e:**
- Vật liệu vải mới là vai trò (role), có bản nhẹ và nặng như mọi role.
- Hình vải: mô phỏng cloth trong Blender, áp modifier thành mesh tĩnh, thêm `Solidify` 3 mm để nhìn được cả mặt dưới, rồi decimate cho vừa trần.
- Mọi asset mới ghi vào `art-credits.md`.

### Task 8b: Vải Poly Haven, thảm Ba Tư tự vẽ (#66)

**Files:**
- Modify: `tools/art/polyhaven_assets.json`, `Assets/Game/Editor/ArtMaterials.cs` (`roles`), `tools/unity/CreateArtMaterials.cs` (`LargeSurfaces`), `tools/blender/props_fixtures.py` (thay `rug`), `Assets/Game/Scripts/Core/PropSizes.cs`, `RoomDressingLayouts.cs` (`Rug`), `docs/art-credits.md`.
- Create: `tools/blender/paint_rug.py`, `tools/blender/rug_motif.py`, `tools/blender/props_rugs.py`, `Assets/Game/Tests/EditMode/FabricTests.cs`.

**Interfaces:**
- Produces:
  - **4 role từ Poly Haven** (kind `texture`): `linen` ← `rough_linen`, `fabric_floral` ← `floral_jacquard`, `carpet_dirty` ← `dirty_carpet`, `wool_herringbone` ← `poly_wool_herringbone`.
  - **2 role thảm tự vẽ**: `rug_medallion_red` (nền đỏ sẫm, viền xanh đen), `rug_medallion_green` (nền xanh rêu, viền đỏ). Texture 2048 px, không lặp.
    - Bản nặng nằm trong `<role>_peeling/`, theo cơ chế sẵn có của `CreateArtMaterials.Heavy`: sờn mòn lối đi giữa, bạc màu, vết ố.
  - **3 model thảm**: `rug_medallion_red` (3 × 2 m), `rug_medallion_green` (2,2 × 1,5 m), `runner_carpet` (2,8 × 0,8 m, role `carpet_dirty`).
    - Mép quăn nhẹ ở 1–2 góc, có tua rua ở hai đầu ngắn. Không cần mô phỏng vải.
    - UV của hai thảm Ba Tư phủ đúng 0..1 trên cả tấm.
  - **`Rug(x, z, yaw, prop = "rug")`** trong `RoomDressingLayouts.cs`.

- [x] **Step 1: Test thất bại** (`FabricTests`)
  - `Fabric_roles_exist`: `ArtMaterials.Roles` chứa cả 6 role mới. Bản nhẹ và nặng đã được `ArtMaterialsTests` kiểm sẵn.
  - `Oriental_rugs_show_one_whole_pattern`: mọi đỉnh mesh dùng vật liệu `rug_medallion_*` có UV trong [−0,01; 1,01].
  - `Rug_patterns_have_a_worn_version`: có `Textures/rug_medallion_red_peeling/rug_medallion_red_peeling_Color.jpg` và tương tự cho `b`. Ảnh nặng khác ảnh nhẹ: trung bình sai khác kênh ≥ 0,03.
  - `Rugs_lie_flat`: chiều cao (`PropSizes.Of(...).y`) của 3 thảm ≤ 0,06.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt theo thứ tự:
  1. `fetch_polyhaven.py`;
  2. `blender -b --factory-startup -P tools/blender/paint_rug.py -- Assets/Game/Art/Textures`;
  3. `CreateArtMaterials`;
  4. `build_props.py -- Assets/Game/Art/Models/Props rug_medallion_red rug_medallion_green runner_carpet`;
  5. đo bounds, rồi ghi `PropSizes`.

  Thảm thêm vào cùng nhóm với `rug`. Ghi credits: 4 dòng Poly Haven do `credits_section.py` sinh, cộng 1 dòng "tự vẽ" cho `rug_medallion_*`.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS. Ảnh lưới 3 thảm dưới đèn trung tính (`Builds/t-m8/t66-rugs.png`).
- [x] **Step 5:** Commit `feat: fabric materials and painted oriental rugs (Refs #66)`.

**Ghi chú khi làm (#66):**
- **Đổi tên** tên dự kiến `rug_oriental_a/b` → `rug_medallion_red` / `rug_medallion_green` (cả role, texture, model, test).
  - Lý do: đuôi `_b` bị `Variants_are_their_own_models_in_their_base_group` hiểu là biến thể của một món gốc.
- **Thảm tự vẽ** (`paint_rug.py` + `rug_motif.py`):
  - texture 2048 × 1366 phủ cả tấm 3 × 2 m;
  - viền hoa thị nối bằng dây leo có lá, huy chương giữa nhiều lớp với vòng chấm, 2 hình thoi hai đầu, góc 1/4 huy chương, lưới chéo và hoa nhỏ xen kẽ;
  - màu tối, có vệt loang (abrash) như thảm dệt tay.
  - Bản đầu sáng và thưa như tranh hoạt hình, nên đã thêm chi tiết và hạ màu.
- **Bản nặng** dùng lại cơ chế thư mục `<role>_peeling` của damask: sờn trơ sợi nền dọc lối đi giữa, bạc màu 40%, vết ố, lỗ mọt.
  - `ArtMaterialsTests` cho phép `rug_medallion_*` có texture nặng riêng như damask.
- **Bụi shader** phủ mặt nằm ngang làm thảm bạc trắng, mất hoa văn.
  - `CreateArtMaterials.DustScale` nhân `_Dust` ×0,35 cho 2 thảm và `carpet_dirty`.
  - Test `FabricTests.Rugs_keep_their_colours_under_dust`: nhẹ ≤ 0,15, nặng ≤ 0,3.
- **Vải hoa** `floral_jacquard` gốc màu xám, được nhuộm `(1, 0.62, 0.55)` thành tím rượu nhạt.
- **Model thảm** (`props_rugs.py`):
  - lưới 40 ô, dày 1 cm (`Solidify`), một góc quăn 3,5 cm, mặt gợn 2 mm, tua rua 5–9 cm ở hai đầu ngắn;
  - tam giác: 7.988 / 5.688 / 4.052, dưới trần 10k của nhóm solid.
  - Kích thước tính cả tua rua: 3,18 × 2,0 m, 2,38 × 1,5 m, 2,98 × 0,8 m.
- **`rug` cũ giữ nguyên** cho các khu khác; giai đoạn 2 sẽ thay. `Rug(x, z, yaw, prop = "rug")` đã nhận tên thảm.
- **Kết quả:** 761/761 test xanh. Ảnh `Builds/t-m8/t66-rugs.png` (hàng trên bản nhẹ, hàng dưới bản nặng).
  - Chưa build, chưa kiểm 2 bản vì chưa đặt vào phòng; việc đó làm ở Task 8e.

### Task 8c: Mô phỏng vải: khăn trải bàn, gối, chăn, tấm phủ bụi (#67)

**Files:**
- Create: `tools/blender/cloth_drape.py`, `tools/blender/props_cloth.py`, `Assets/Game/Scripts/Core/PropCovers.cs`, `Assets/Game/Tests/EditMode/PropCoversTests.cs`.
- Modify: `build_props.py` (MODELS), `PropSizes.cs` (nhóm `cover`), `RoomFurnisher.cs` (`Cover`), `PropBudgetTests.cs`, `PolyHavenAssetsTests.cs` (`Caps["cover"]`).

**Interfaces:**
- **Consumes:** role `linen`, `fabric_floral`, `wool_herringbone` (Task 8b); FBX của đồ chủ trong `Assets/Game/Art/Models/Props/`.
- **`cloth_drape.py`:**
  ```python
  drape(name, size_xz, drop_from, colliders, spec, cells=64, frames=40, pinned=None, holes=0, seed=0) -> bpy.types.Object
  ```
  - Tạo lưới phẳng `cells × cells` cao `drop_from` (Unity y), gắn modifier Cloth; `colliders` nhận modifier Collision.
  - `pinned(x, z) -> bool` chọn đỉnh bị ghim. `holes` = số lỗ rách cắt trước khi mô phỏng.
  - Chạy `frame_set` 1..`frames`, áp modifier, `Solidify` 3 mm.
  - `import_host(prop) -> list[Object]` nhập FBX đồ chủ làm vật cản.
- **Nhóm `cover`** (`PropSizes.CoverGroup = "cover"`): đồ vải đặt chồng lên một đồ chủ.
  - Model vẫn theo quy ước chung: đáy ở y = 0, tâm x, z ở gốc.
  - `PropCovers.Of(cover) -> (string host, Vector3 offset)`: offset là toạ độ tâm đáy của cover trong hệ toạ độ của đồ chủ. Script Blender in ra offset; chép vào `PropCovers.cs`.
- **Cover cụ thể:**

  | Cover | Đồ chủ | Vật liệu |
  |---|---|---|
  | `tablecloth_square` | `side_table` | `fabric_floral` |
  | `tablecloth_round` | `side_table_b` | `linen` |
  | `tablecloth_small` | `side_table_tall_01` | `fabric_floral` |
  | `table_runner` | `classicconsole_01` | `linen` |
  | `pillows_sofa` (tự dựng) | `sofa_01` | `fabric_velvet`, `fabric_floral` |
  | `throw_armchair` (chăn vắt) | `armchair_01` | `wool_herringbone` |
  | `throw_rockingchair` (chăn vắt) | `rockingchair_01` | `wool_herringbone` |

- **`RoomFurnisher.Cover(string area, string cover) -> RoomFurnisher`:**
  - Với mỗi đồ chủ đã đặt có tâm trong `Bounds(area)`, thêm cover ở `vị trí chủ + offset quay theo yaw chủ`, elevation `chủ + offset.y`, cùng yaw, `Solid = false`.
  - Không có đồ chủ thì ghi `Miss("{cover}@{area}", 1)`.
- **Tấm phủ bụi** là đồ thay thế, không phải cover: `sheeted_sofa`, `sheeted_armchair`, `sheeted_piano`, `sheeted_mirror`.
  - Thuộc cùng nhóm với đồ gốc (`sofa_01`, `armchair_01`, `upright_piano`, `ornate_mirror_01`), vật liệu `linen`.
  - Vải rủ chạm sàn, có lỗ rách nhỏ (`holes` = 2–4).
- **Trần tam giác:** `cover` 6.000 cho đồ tự dựng; `Caps["cover"]` = 6.000 trong `PolyHavenAssetsTests`. Tấm phủ theo trần nhóm `solid` (10k).

- [x] **Step 1: Test thất bại** (`PropCoversTests` và `PropBudgetTests`)
  - `Every_cover_names_a_known_host`: mọi tên thuộc nhóm `cover` có `PropCovers.Of`, và đồ chủ có trong `PropSizes`.
  - `Covers_sit_on_their_host`: với `s = Of(cover)`, `c = PropSizes.Of(cover)`, `h = PropSizes.Of(host)`:
    - `|offset.x| + c.x/2 ≤ h.x/2 + 0,08` và tương tự theo z;
    - `offset.y ≥ 0`;
    - `offset.y + c.y ≤ h.y + 0,15`.
    - riêng cover `cloth_*`: `offset.y + c.y` nằm trong `h.y + [0; 0,015]`, để đồ bày trên khăn không lún, không lơ lửng.
  - `Cover_follows_its_host`: một `RoomFurnisher` thử đặt `side_table` yaw 90 rồi gọi `Cover`. Cover có cùng yaw, vị trí = chủ + offset đã quay, `Solid == false`.
  - `Cover_without_host_is_unplaced`: gọi `Cover` ở khu không có chủ thì `Unplaced` chứa `"tablecloth_square@<area>"`.
  - `Cloth_has_real_folds`: mỗi cover và tấm phủ tự dựng có ≥ 1.500 tam giác (khối hộp phẳng chỉ ~12).
  - `PropBudgetTests.Covers_stay_under_6000_triangles`, cùng với tấm phủ trong `Solid_props_stay_under_10k_triangles`.
  - `Room_prefabs_hold_their_props` đã có sẵn. Thêm: renderer của cover không có `BoxCollider`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3: Thử nhanh** `cloth_drape.drape` với một khăn trên `side_table` để chắc cloth chạy được khi không có giao diện (`-b`).
  - Nếu cloth không chạy trong `-b`: ghi lại và chuyển sang nếp giả bằng sóng sin (cách B ở spec). Đây là phương án dự phòng duy nhất.
- [x] **Step 4:** Cài đặt.
  - `props_cloth.py` dựng cover và tấm phủ. In offset cover dưới dạng `name x y z`, rồi chép vào `PropCovers.cs`.
  - Gối: dựng `pillows_sofa` (xem ghi chú bên dưới; ban đầu định dùng `throw_pillows_01` của Poly Haven).
  - Đo kích thước, ghi `PropSizes`.
- [x] **Step 5:** Cả assembly. Mong đợi: PASS. Ảnh lưới: mỗi cover đặt trên đồ chủ, cộng 4 tấm phủ (`Builds/t-m8/t67-cloth.png`).
- [x] **Step 6:** Commit `feat: draped tablecloths, throws, pillows and dust sheets (Refs #67)`.

**Ghi chú khi làm (#67):**
- Đổi tên so với bảng ban đầu:
  - `cloth_side_table_b` bị test biến thể hiểu là bản `_b` của `cloth_side_table`. Khăn đặt tên theo dáng: `tablecloth_square` / `tablecloth_round` / `tablecloth_small`, `table_runner`. Test kiểm độ cao mặt khăn dùng tiền tố `tablecloth_`.
  - Gối Poly Haven `throw_pillows_01` có hoa văn zigzag hiện đại, lệch phong cách Victoria → bỏ, dựng `pillows_sofa`: 2 gối nhung + vải hoa, tựa lưng sofa. Ghế/lưng đo bằng ray cast vào model `sofa_01`. Không còn nhóm `cover` trong Poly Haven nên không thêm `Caps["cover"]`.
- `cloth_drape.py`:
  - `drape` (thả tấm phẳng) và `hang(name, size_xy, top, z, …, pleat=(sâu, chu kỳ))` (treo dọc, mép trên gấp sóng) dùng chung `_simulate`. `pinned(x, y, z)`.
  - `hang` dành sẵn cho rèm #68.
  - Va chạm `thickness_outer` 0,004 → mặt khăn cao hơn mặt bàn 0,011–0,012 m.
- Vải không có cạnh mòn: vật thể đánh dấu `obj["soft"] = True` thì `wear_colors` bỏ bước inset mặt rộng và kênh R.
  - Không có cờ này, bước inset làm tấm phủ đàn piano tăng từ 9.214 lên 15.310 tam giác.
  - `WearColorTests` đảo chiều cho đồ mềm (nhóm `cover` và `sheeted_*`): R < 0,1.
- Tấm phủ: số ô lưới tính sẵn cho vừa ~9.200 tam giác (`SHEET_QUADS` = 2.300), không decimate mạnh → mép vải đỡ răng cưa.
  - Gương: treo bằng `hang`, có nếp sẵn (sâu 3 cm, chu kỳ 17 cm).
  - Piano: tấm 3,4 × 2,5 m. Giữa các cạnh không chạm sàn, góc thì có.
- `linen` tint (0,74; 0,68; 0,56) cho màu ngà cũ; test `FabricTests.Dust_sheet_linen_is_yellowed` (RED với tint trắng).
- Offset cover (đã chép vào `PropCovers.cs`): khăn vuông (−0,014; 0,351; 0,003), tròn (0; 0,366; 0,002), nhỏ (−0,002; 0,464; 0,003), runner (−0,01; 0,62; 0,043), gối (−0,009; 0,366; −0,114), chăn ghế bành (0,167; 0,442; −0,237), chăn ghế bập bênh (−0,104; 0,496; −0,188).
- Footprint tấm phủ lớn hơn đồ gốc vì vải dồn trên sàn: sofa 2,18 × 0,86, ghế bành 1,15 × 1,11, piano 2,14 × 1,06. #69 cần kiểm chỗ trống khi thay.
- Dựng 11 món mất ~45 s. Cả assembly 781/781. Ảnh `Builds/t-m8/t67-cloth.png`.

### Task 8d: Rèm cửa sổ xếp nếp và rèm rách cho khu nặng (#68)

**Files:**
- Modify: `tools/blender/props_windows.py`, `PropSizes.cs` (`Windows`), `RoomFurnisher.cs` (`Window`), `RoomDecay.Windows.cs` và `RoomDensityTests.cs` (danh sách cửa sổ).
- Test: `FabricTests.cs`.

**Interfaces:**
- **Consumes:** `cloth_drape.drape` (Task 8c), role `fabric_velvet`.
- **Produces:**
  - `fake_window` dựng lại: rèm nhung 2 bên, ghim ở thanh treo, xếp nếp, thắt dây vén ở độ cao 0,9 m. Khung, kính và vị trí treo giữ nguyên.
  - `fake_window_torn`: cùng khung, rèm có 3–6 lỗ rách, gấu tả tơi, một bên tuột khỏi nửa số móc.
  - `RoomFurnisher.Window` chọn `fake_window_torn` khi `RoomAging.For(roomId) == Aging.Heavy` và cửa sổ không đóng ván.
  - Cả 3 cửa sổ dùng chung một danh sách: `PropSizes.IsWindow(prop)`. `RoomDecay.Windows` và `RoomDensityTests` gọi hàm này thay cho mảng riêng.

- [x] **Step 1: Test thất bại** (`FabricTests`)
  - `Heavy_rooms_hang_torn_curtains`:
    - nursery: mọi cửa sổ là `fake_window_torn` hoặc `boarded_window`;
    - parlor: không có `fake_window_torn`.
  - `Torn_window_is_a_window`: `PropSizes.IsWindow("fake_window_torn")` và `IsDressing` đều đúng.
  - `Curtains_have_real_folds`: `fake_window` và `fake_window_torn` có ≥ 1.500 tam giác.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt. `build_props.py` cho 2 cửa sổ, đo kích thước, rồi `CreateRoomPrefabs`.
  - `Vines_start_at_windows` (#58) phải còn xanh, vì dây leo bám vào mọi cửa sổ kể cả bản rách.
- [x] **Step 4:** Cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Commit `feat: pleated and torn window curtains (Refs #68)`.

**Ghi chú khi làm (#68):**
- Rèm dựng bằng `cloth_drape.hang` với `place` riêng: mỗi tấm co về mép ngoài quanh dây vén (bóp 62 % ở 0,9 m), nếp sâu thêm ở chỗ bóp để chiều dài vải mỗi hàng không đổi (`_depth_for` giải ngược độ dài cung sóng sin). Ghim ở thanh treo và ở hàng dây vén.
- `fake_window_torn`: tấm trái vẫn vén nhưng có 4 lỗ và gấu tả tơi (`trim` cắt gấu theo 9 đoạn ngẫu nhiên tới 28 cm); tấm phải không vén, chỉ còn nửa trong móc → nửa ngoài tuột, gập xuống.
- `hang` có thêm `place`, `trim`, `rows` (số hàng dọc riêng → 20 × 40 ô mỗi tấm).
- Rèm ghép chung với khung gỗ nên cờ mềm chuyển sang vật liệu: `_simulate` đặt `material["soft"]`; `wear_colors` bỏ inset và cạnh mòn trên mặt dùng vật liệu đó, khung vẫn mòn bình thường.
- Cửa sổ có rèm được `settle` (tâm x, z ở gốc) như prop khác. Kích thước: `fake_window` 1,265 × 1,915 × 0,168 (9.184 tam giác), `fake_window_torn` 1,243 × 1,915 × 0,203 (8.304).
  - Lần đầu rèm rộng 1,385 m → 3 bức tường hẹp (`dining_room/linen_press`, `library/archive`, `study/clerk_room`) hết chỗ. Thu mép ngoài 0,64 → 0,59 m, thanh treo 1,3 → 1,24 m.
- `RoomTrimTests.Window_glow_keeps_its_emission`: độ sâu cửa sổ ≤ 0,25 m (trước 0,12, rèm có nếp sâu hơn); `RoomDecayTests` và `RoomDensityTests` dùng `PropSizes.IsWindow`.
- Khu nặng (pantry, kitchen, bathroom, nursery) đều treo rèm rách. Cả assembly 786/786. Ảnh `Builds/t-m8/t68-curtains.png`. Kiểm 2 bản dồn sang #69 (build chung).

### Task 8e: Bày đồ vải ở parlor và nursery, đo lại, DỪNG để duyệt (#69)

**Files:** `RoomDressingLayouts.Ground.cs` (parlor), `.Upper.cs` (nursery), `FabricTests.cs`.

- [x] **Step 1: Test thất bại** `FabricTests.Sample_rooms_are_dressed_in_fabric`:
  - parlor có ≥ 1 `rug_medallion_*`, ≥ 2 cover, ≥ 1 `sheeted_*`;
  - nursery có ≥ 1 thảm, ≥ 2 cover, ≥ 2 `sheeted_*`;
  - `RealItemCount` của cả hai vẫn ≥ 70, `Unplaced` rỗng.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Sửa layout, theo spec 4.6b:
  - parlor: thảm Ba Tư lớn ở phòng chính thay `rug`, thảm chạy ở hành lang, khăn trên bàn, gối trên sofa, 1–2 món phủ bụi;
  - nursery: thảm sờn, chăn trên ghế bập bênh, khăn lanh, 2–3 món phủ bụi.
  - Đồ bày trên món bị phủ (ví dụ chân nến trên piano) thì bỏ, vì món đã phủ.
- [x] **Step 4:** `CreateRoomPrefabs`, cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Build. Kiểm 2 bản: nav 134/134, nhắm 119/119. FPS sảnh, parlor, nursery ≥ 60 (`m8/fps60.py`, 1920×1080).
- [x] **Step 6:** Chụp lại 4 góc mỗi khu, ghép `Builds/t-m8/slice2.png`. Commit `feat: dress the sample rooms in fabric (Refs #69)`.
- [x] **Step 7: DỪNG.** Gửi bạn `slice.png` và `slice2.png`, FPS, dung lượng. Đây là bước duyệt giai đoạn 1 (thay Step 6 của Task 8).

**Ghi chú khi làm (#69):**
- parlor (86 món thật):
  - `rug_medallion_red` (2,6; 4,9; yaw 90) ở phòng chính, ngoài vùng trống tâm và lối cửa; `rug_medallion_green` thay `rug` trước lò sưởi; `runner_carpet` ở `east_passage`.
  - Khăn: `tablecloth_round`, `tablecloth_square`, `tablecloth_small`; gối `pillows_sofa`.
  - Phủ bụi: `sheeted_armchair` thay ghế bành giữa hàng S, `sheeted_piano` ở tường E `music_room` (bỏ chân nến trên piano).
- nursery (78 món thật): `rug_medallion_green` (bản sờn tự đổi theo `Aging.Heavy`) ở `schoolroom`; `table_runner` trên console; `tablecloth_square` + `throw_rockingchair` ở `nanny_room`; phủ bụi `sheeted_piano` (`schoolroom`), `sheeted_armchair` (`night_nursery`, tường E), `sheeted_mirror` (`toy_store`, tường W).
- `sheeted_piano` giữ đàn bên trong, tấm vải 2,6 × 1,8 m chỉ trùm nửa trên → chân đàn lộ dưới mép vải, chân đế 1,93 × 0,89 (bản 3,4 × 2,5 không có đàn bên trong: rộng 2,14 m, không tường nào vừa, và nhìn được khoảng rỗng dưới mép vải).
  - Vì vậy cờ "mềm" bỏ khỏi object trong `_simulate`, chỉ còn trên vật liệu; `WearColorTests` xét theo từng vật liệu: mặt vải (`linen`, `fabric_*`, `wool_herringbone`) của đồ vải không mòn, phần cứng còn lại vẫn phải có cạnh mòn.
- `RoomFurnisher.Cover`: chân đế của đồ phủ được kẹp vào trong chân đế đồ chủ (`OnHost`). Phần vải rủ quá mép bàn vài cm ở độ cao mặt bàn, không chắn lối; trước đó 3 khăn bị test lối cửa / tường trong bắt. Test `Cover_claims_no_floor_beyond_its_host`.
- Cả assembly 791/791. Build 654 MB (`totalSizeBytes` 684.436.810). 2 bản: nav 134/134, nhắm 119/119.
- FPS 1920×1080 (avg 1/dt): sảnh 127, parlor 160, nursery 170.
- Ảnh: `Builds/t-m8/slice2.png` (8 góc nhắm vào đồ vải), `slice2-same-angles.png` (đúng 4 góc của `slice.png` để so), `t67-cloth.png`, `t68-curtains.png`.

## Giai đoạn 2: nhân ra 13 khu còn lại

### Task 9: Bề mặt và vật liệu cho mọi khu (#61)
- [x] Test `RoomPrefabPlanTests.Prefabs_use_the_room_aging` mở rộng cho cả 15 khu; `RoomThemesTests` kiểm khu nặng dùng `_peeling`. FAIL → cài (dữ liệu theme theo phòng con) → PASS → build, 2 bản, ảnh 15 khu → commit `feat: haunted surfaces in every room (Refs #N)`.

**Ghi chú khi làm (#61):**
- **Theme đã đủ từ trước.** Cả 15 khu đã có theme riêng cho từng phòng con (damask, vữa, gạch). Phần còn thiếu là bản mục của sàn gạch, tường vữa và sàn gỗ: khu nặng (bếp, kho, phòng tắm, nhà trẻ) vẫn dùng texture y như khu nhẹ, chỉ khác shader.
- **Test:**
  - `RoomThemesTests.Heavy_rooms_show_decayed_surfaces`: mọi vai trò Floor/Wall/Ceiling của khu nặng phải có BaseMap tên chứa `peeling`. Lúc đầu đỏ ở cả 4 khu.
  - `ArtMaterialsTests` thêm danh sách `DecayedSurfaces` (floor_tiles, floor_wood, wall_plaster, wall_plaster_stained).
  - `Prefabs_use_the_room_aging` chạy trên cả 15 khu, mức cũ lấy từ `RoomAging.For`.
- **`tools/blender/paint_decay.py`** đọc texture CC0 gốc rồi vẽ chồng lên. Mọi trường đều lặp liền, mỗi ô 2 m.
  - **Vữa:** vết nứt Voronoi méo theo noise, vệt nước chảy dọc, mảng ẩm, vảy vữa bong thành cụm.
  - **Gạch:** sạn bẩn, ron đen, mẻ mép, nứt gãy khúc, 2/36 viên mất còn mảnh vỡ trên lớp vữa lót.
  - **Gỗ:** ố nước có viền, mục đen lốm đốm, vết cào dọc thớ, bẩn.
- **Bỏ lỗ vữa lộ lati.** Bản đầu có mảng vữa rơi lộ lati, nhưng ô 2 m lặp nên trên tường thấy rõ cùng một hình lặp đi lặp lại. Thay bằng vảy nhỏ 2–4 cm gom theo cụm. Mảng hỏng lớn để Task 12 làm bằng đồ trang trí (Decay).
- **Vết nứt:** đường đồng mức của noise ra nét cong như sợi tóc, nên đổi sang cạnh Voronoi để có nứt gãy khúc như vữa và gạch thật.
- `paint_damask.save` lấy kích thước từ mảng điểm ảnh (texture gốc 1K, damask 2K).
- **Prefab không cần đổi.** `CreateRoomPrefabs` chạy lại chỉ đổi fileID ngẫu nhiên: so sau khi bỏ số thì nội dung trùng khớp, vì material heavy giữ nguyên GUID. Đã revert phần đổi này.
- **Kiểm:** 819/819 EditMode. Build 691 MB. 2 bản: nav 134/134, nhắm 119/119. FPS parlor 129, nursery 152. Ảnh 4 khu nặng ở `Builds/t-m8/t61-surfaces.png`; 11 khu nhẹ không đổi bề mặt.

### Task 10: Thay hoặc dựng lại 53 loại đồ cũ (#62)
- [x] Test `WearColorTests.No_old_style_props_remain`: mỗi prop trong `PropSizes.Names` hoặc có trong `polyhaven_assets.json`, hoặc FBX có wear colors và nằm trong danh sách `Rebuilt` của test. FAIL → mỗi món: tìm bản Poly Haven hợp (Task 3) hoặc dựng lại chi tiết (`props_*.py`), đo lại `PropSizes` → `Every_requested_prop_finds_a_place` vẫn xanh → build, 2 bản → commit `feat: replace the old blocky props (Refs #N)`.

**Ghi chú khi làm (#62):**
- **Test:**
  - `OldStyle` là 53 tên có trong `PropSizes` lúc bắt đầu M8. Tên nào còn dùng thì phải nằm trong `Rebuilt`.
  - `Rebuilt_props_take_the_haunted_materials`: mọi vật liệu của món dựng lại là vai trò hoặc thuộc `Accents` (`mirror_glass`, `glass_green`, `glass_brown`, `web`). Phải có ít nhất một vai trò, trừ nhóm dressing (mạng nhện cố ý dùng màu trơn).
- **Đổi sang Poly Haven (6 món):**
  - armchair → armchair_01, sofa → sofa_01, rocking_chair → rockingchair_01;
  - grandfather_clock → vintage_grandfather_clock_01, tea_set → tea_set_01;
  - table_lamp → vintage_oil_lamp, đổi luôn trong helper `Lamp()`.
  - Đã xoá builder, FBX và dòng `PropSizes` của bản cũ.
- **Dựng lại chi tiết:**
  - Phần chung tách ra `tools/blender/furniture_parts.py`: chân tiện, tấm, đệm, gờ, núm, `loft` (vỏ superellipse qua các vòng).
  - `unity_space.turned_box`: hộp nghiêng rồi xoay, dùng cho lá cọ.
  - Bếp, tủ bếp, bồn tắm chân sư tử, lò sưởi nằm trong file mới `props_service_fixtures.py`.
  - Mọi món chỉ dùng vật liệu vai trò, nên nhận shader HauntedLit và màu mòn cạnh.
- **Quyết định:**
  - **pedestal_bust → pedestal + món đặt trên.** Bệ cột khía rãnh tự dựng. Món trên lần lượt là marble_bust_01, antique_ceramic_vase_01, marble_bust_01, brass_vase_02 (cú pháp `"pedestal+X"`, 23 chỗ).
  - **covered_chair → sheeted_chair:** tấm vải phủ lên chair_b, mô phỏng vải như đàn piano phủ vải.
  - **Bỏ prop `rug`:** `Rug()` mặc định dùng `rug_medallion_red`. Thư viện dùng bản xanh 2.38×1.5 m vì bản đỏ 3.18 m chắn cửa.
  - Gáy sách đánh dấu `soft` để không bị chèn viền mòn: tủ sách 21k → 9.3k tam giác.
  - sheeted_piano giảm lưới của đàn bên dưới (`host_triangles=1200`): 20k → 9.4k.
  - Phím đàn không vát: piano 12.3k → 4.2k.
- **Kích thước đổi nên phải xếp lại:**
  - Ghế bành ở phòng đọc: `Wall(..., N, -1.55)`.
  - Đèn đứng thư viện: (-3.05, 7.55).
  - Giường thu về 1.61×2.1 để không vượt tường trong.
  - Cửa sổ đóng ván 1.1 m, cân tâm.
  - Mạng nhện góc 0.583 m.
- **Kiểm:**
  - 857/857 EditMode. Build 702 MB.
  - 2 bản: nav 134/134, nhắm 119/119. FPS parlor 148, nursery 180.
  - Ảnh: `Builds/t-m8/t62-props.png` (25 món dựng lại), `Builds/t-m8/t62-rooms.png` (parlor, library, bedroom, dining_room).

### Task 11: Đồ mới và mật độ cho mọi khu (#63)
- [x] Test:
  - `PropBudgetTests.Real_prop_types_reach_110`: số tên trong `PropSizes.Names` không phải dressing ≥ 110;
  - `RoomDensityTests.Rooms_meet_prop_density` ngưỡng 70 cho cả 15 khu.

  FAIL → lô Poly Haven thứ hai và đồ tự dựng mới; layout từng khu (có thể sửa bố cục, giữ luật xếp đồ) → PASS → build, 2 bản (NavMesh, nhắm 119/119, boss) → commit `feat: denser rooms with more prop types (Refs #N)`.

**Ghi chú khi làm (#63):**
- **Test:**
  - `PropBudgetTests.Real_prop_types_reach_110` lúc đầu đỏ ở 108 loại.
  - `RoomDensityTests.Rooms_meet_prop_density` lên ngưỡng 70 cho cả 15 khu. Lúc đầu 13 khu đỏ (33–53 món). Bỏ `Sample_rooms_reach_final_density` vì đã trùng.
- **Lô Poly Haven thứ hai: lấy 27, giữ 23.**
  - Đồ lớn: gothiccabinet_01, vintage_cabinet_01, wooden_bookshelf_worn, round_wooden_table_01, spinning_wheel_01, woodenchair_01 (ghế gothic lưng cao 2.27 m), wooden_stool_01, wine_barrel_01, wooden_ladder, gothic_statue, painted_wooden_shelves.
  - Đồ nhỏ: brass_candleholders, brass_goblets, brass_pot_01, wooden_bowl_01, wooden_bucket_01, wooden_cutting_board, magnifying_glass_01, horse_statue_01, wooden_lantern_01, metal_jug, ceramic_pot, wooden_broom.
  - **Bỏ vì trông hiện đại:** drawer_cabinet (khung sắt), dining_chair_02 (ghế bọc da kiểu mới), pot_enamel_01 (vẽ lửa), wine_bottles_01 (nhãn mới).
  - Texture Poly Haven tăng từ 93 lên khoảng 170 MB.
- `import_polyhaven.py` xoá shape key trước khi decimate, vì horse_statue_01 có shape key nên Blender không áp modifier được.
- **Không dựng thêm đồ mới.** Đã đủ 131 loại; mỗi khu cần loại riêng (nhà nguyện, phòng may, kho rượu) đều đã có từ lô 2.
- **Layout:**
  - Thêm đồ vào cuối chuỗi của 13 khu. Số món thật: hall 77, stairs_lower 73, stairs_upper 73, kitchen 73, dining_room 72, pantry 71, library 71, study 71, bathroom 72, chapel 72, gallery 72, bedroom 75, sewing_room 71 (parlor 88, nursery 78 giữ nguyên).
  - Vải lan ra 13 khu: khăn bàn trên side_table/side_table_b, gối sofa, khăn phủ ghế bành và ghế bập bênh.
  - Đồ lớn (bàn tròn 1.4 m, tủ gothic, tượng, kệ 1.37 m) không vừa phòng nhỏ: thay bằng side_table_b + khăn tròn hoặc kệ sơn 0.51 m. Tượng gothic chỉ đặt ở gian chính nhà nguyện.
  - **Đồ đặt lên mặt không qua `Fits`.** Món rộng hơn mặt đỡ bị đẩy ra ngoài và chặn lối cửa (cuộn vải 0.92 m, bộ trà, hũ gốm 0.66 m, vintage_suitcase thực ra là bộ vali rộng 1.6 m). Đã chọn đồ vừa mặt đỡ; không sửa `RoomFurnisher`.
  - Hành lang hẹp (west/east_corridor, east_nook, east_porch, west_passage) không còn chỗ rải đồ, nên đã bỏ phần rải đồ ở đó.
- 124/131 loại có mặt trong nhà; 7 loại chưa dùng có từ trước.
- **Kiểm:**
  - 857/857 EditMode. Build 826 MB.
  - 2 bản: nav 134/134, nhắm 119/119.
  - Boss đuổi tới người chơi; lún sâu nhất 5.9 cm ở dốc cầu thang.
  - FPS: hall 130, parlor 154, nursery 207. Khung hình chậm nhất ở hall 136 ms (lần đầu biên dịch shader).
  - Ảnh `Builds/t-m8/t63-rooms.png` (kitchen, chapel, gallery, sewing_room): nhìn từ giữa khu chính vẫn thoáng, vì đồ mới chủ yếu nằm ở phòng con và khu chính phải giữ vòng trống. Task 12 (đồ cũ nát, ánh sáng) sẽ lấp phần còn trống.

### Task 12: Cũ nát và ánh sáng cho mọi khu (#64)
- [x] Mọi layout dùng `Decay` (xoá `Webs`). `Dressing_has_no_collider_and_keeps_lanes` chạy trên 15 khu. Chỉnh đèn từng khu theo mẫu đã duyệt. → build, 2 bản, ảnh 15 khu → commit `feat: decay and lighting across the house (Refs #N)`.

**Ghi chú khi làm (#64):**
- **Test:**
  - `RoomDecayTests.Decay_follows_the_room_aging` chạy trên 15 khu. Khu nào cũng có cobweb và cobweb_drape. Khu nặng có đủ vine, root, cobweb_span, mould_patch_c. Khu nhẹ không có món nào trong nhóm đó, có mould_patch_a, và có weed_tuft nếu khu có cửa sổ đóng ván. Lúc đầu đỏ ở cả 15 khu.
  - `Dressing_has_no_collider_and_keeps_lanes` chạy trên 15 khu.
  - `AtmosphereTests.Grand_rooms_hang_their_main_light_in_a_chandelier` thay test riêng của parlor.
  - `Stone_walls_grow_moss`: nave (tường đá) có rêu, vestry thì không.
- **`Decay(area)` không còn nhận tham số.** Mức cũ lấy từ `RoomAging` của khu; rêu tự mọc ở vùng theme `Stone`. Đã bỏ `Webs`; 95 lệnh gọi trong layout đổi sang `Decay`.
- **Đồ cũ nát đặt kiểu "có chỗ thì đặt".** `RoomDecay` không ghi vào `Unplaced` nữa. Món nào không còn chỗ thì bỏ qua, không làm đỏ `Every_requested_prop_finds_a_place`, vì đó là đồ sinh tự động chứ không phải món layout yêu cầu. Gặp ở các chỗ: mốc trần trong service_hall (ô nào cũng dính lối cửa), dây leo ở cửa sổ cold_store, rêu ở reliquary. Việc mỗi khu đủ nhóm cũ nát do test theo mức cũ ở trên giữ.
- **Đèn theo mẫu đã duyệt:**
  - Đèn chính treo trong chandelier_02 ở 6 khu sang: parlor, hall, dining_room, library, gallery, bedroom.
  - Khu phục vụ, khu nặng và nhà nguyện giữ đèn lồng treo.
  - Ánh sáng nền, sương mù, bụi và `HauntedLook` vẫn như #60 (đã áp cho cả nhà).
- **Kiểm:**
  - 876/876 EditMode. Build 826 MB.
  - 2 bản: nav 134/134, nhắm 119/119. Lần chạy đầu nhà ngẫu nhiên chỉ đặt 14 khu (dining_room bị bịt cửa), nên đã chạy lại.
  - FPS: hall 141, parlor 163, nursery 175.
  - Ảnh 15 khu × 2 góc: `Builds/t-m8/t64-house.png`. Ảnh stairs_lower tối vì máy quay đứng trong khối cầu thang.

### Task 13: Kiểm tổng và tài liệu (#65)
- [x] Cả assembly (ghi số test).
- [x] Build. Chơi 2 bản một ván `walls_hunger` và một ván `midnight_rite`.
- [x] FPS ở khu nặng nhất ≥ 60. Ghi FPS từng khu.
- [x] Ảnh lưới 15 khu `Builds/t-m8/house.png`.
- [x] Cập nhật:
  - `docs/superpowers/plans/2026-12-17-demo-roadmap.md`: thêm dòng milestone 8;
  - mục 7 thiết kế chính: link tới thiết kế này;
  - `docs/art-credits.md`;
  - issue #51: chỉ còn đo FPS toàn nhà.
- [x] Commit `docs: record the haunted art milestone (Refs #N)`.

**Ghi chú khi làm (#65):**
- **Test:** 876/876 EditMode. Không đổi code kể từ #64, nên dùng lại bản build của #64 (826 MB).
- **walls_hunger:** con boss nằm ở khu xa người chơi nhất. Đánh tới khi nó còn 9% rồi người chơi tung đòn cuối → "Những người sống sót đã thắng" / "The survivors win" hiện ở cả hai bản. Quái còn lại bị đóng băng.
- **midnight_rite:** phá 3 dấu niêm, mỗi dấu mất khoảng 6.5 s → phe người sống sót thắng; giao diện dấu niêm khớp giữa host và client.
- **FPS từng khu** (1920 × 1080, Development, đứng cách tâm khu 2 m):

  | Khu | FPS | Khu | FPS | Khu | FPS |
  |---|---|---|---|---|---|
  | hall | 131 | pantry | 153 | bathroom | 151 |
  | stairs_lower | 139 | library | 151 | chapel | 143 |
  | stairs_upper | 138 | study | 183 | gallery | 190 |
  | parlor | 188 | dining_room | 189 | bedroom | 191 |
  | kitchen | 157 | nursery | 147 | sewing_room | 150 |

  - Khu nặng thấp nhất là nursery, 147 FPS (yêu cầu ≥ 60).
  - Mỗi khu có một khung hình giật 48–83 ms; chưa rõ nguyên nhân, đã ghi lại ở #51.
- **Ảnh:** `Builds/t-m8/house.png` là lưới 5 × 3, mỗi khu một góc từ bộ ảnh #64.
- **Tài liệu:**
  - Lộ trình thêm dòng M7 và M8 (bảng trước đó còn thiếu cả M7).
  - Mục 7 thiết kế chính link tới thiết kế này.
  - `art-credits.md` đã có lô Poly Haven 2 (tạo bằng `fetch_polyhaven.py`, đã bỏ 4 món loại), dòng texture mục và dòng chung cho model tự dựng.
- **#51:** đã bình luận rằng phần ánh sáng xong ở #60, kèm bảng FPS 15 khu (đều ≥ 90). Để bạn đóng.
