# M5a — Hình ảnh: model Blender, texture, không khí: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Thay toàn bộ khối hộp bằng hình ảnh bán tả thực có texture: phòng có sàn, tường, trần, cửa, cầu thang và đồ đạc; mỗi đồ vật/điềm báo có model riêng; khối xám chỗ chứa thành tủ, chạn, rương thật; nhân vật có thân người biết đi; Shade và boss có hình dạng riêng; căn nhà có ánh sáng tối, sương mù và hậu kỳ. Luật chơi, mạng và NavMesh giữ nguyên.

**Kiến trúc:** Model dựng bằng script Python chạy Blender ở chế độ nền (`blender -b -P …`), xuất FBX vào `Assets/Game/Art/Models/`. Texture là bộ CC0 của ambientCG, tải bằng script, ghi nguồn. Generator Unity sẵn có (`tools/unity/*.cs`) đổi phần hình: va chạm của phòng vẫn là các khối hộp cũ (ẩn renderer), hình ảnh là model gắn lên trên, nên NavMesh, cửa và dốc cầu thang không đổi. Cách bày đồ trong từng phòng là dữ liệu thuần trong `Game.Core`, có test kiểm tra không chắn cửa, không chắn giữa phòng. Vị trí chỗ chứa và luật vùng trống (`RoomContainers`, `RoomClearance`) đã có từ plan chỗ chứa và túi đồ (`2026-12-21-containers-inventory.md`, làm trước M5a); M5a chỉ thay phần nhìn, không đổi vị trí.

**Công nghệ:** như M4 (Unity 6000.7.1f1, URP, NGO 3.3.0). Blender 5.3.1 (`/opt/homebrew/bin/blender`, đã kiểm có `bpy.ops.export_scene.fbx`). Texture: ambientCG API v2 (`https://ambientcg.com/api/v2/full_json?id=<id>&include=downloadData`, đã kiểm trả link `<id>_1K-JPG.zip`). Hậu kỳ dùng Volume có sẵn của URP, không thêm package.

**Thiết kế:** `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md`, đọc mục 2, 3, 5.1, 7, 8. Lộ trình: `docs/superpowers/plans/2026-12-17-demo-roadmap.md` (M5 tách thành M5a hình ảnh và M5b âm thanh).

## Ràng buộc chung

- **Không lấy hình ảnh của Betrayal** (phòng, nhân vật, lá bài). Model tự dựng bằng script; texture chỉ lấy bộ CC0.
- **Mọi texture tải về phải có nguồn và giấy phép** trong `docs/art-credits.md`. Chỉ dùng nguồn đã xác nhận CC0 trên trang giấy phép của nguồn đó (Task 1 kiểm và ghi link).
- **Kích thước và va chạm không đổi:** phòng 16 × 16 m, cao 3,8 m, cửa rộng 1,2 m cao 2,2 m ở giữa tường, dốc cầu thang như M4. Model chỉ là phần nhìn; collider vẫn là khối hộp của `GreyboxRoomBuilder` (tắt renderer). Đồ đạc có collider hộp đơn giản.
- **Giữa phòng để trống** bán kính 2,5 m (`RoomClearance.CenterClearRadius`): dấu niêm và boss xuất hiện ở đó. Đồ vật/điềm báo nằm trong chỗ chứa, không ở giữa phòng.
- Đơn vị: 1 đơn vị Blender = 1 m Unity. Xuất FBX với `apply_scale_options='FBX_SCALE_ALL'`, `axis_forward='-Z'`, `axis_up='Y'`, `bake_space_transform=True`.
- Texture 1K JPG (màu, normal, roughness). Model mỗi cái dưới 10.000 tam giác, nhân vật dưới 15.000.
- Tài liệu tiếng Việt; code, tên file, commit message tiếng Anh. File code dưới 200 dòng. Script Python đặt tên snake_case vì Blender cần `import` được module chung.
- Chạy test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly`. Thứ tự generator: bảng chuỗi → vật liệu (mới) → menu → phòng → quái → dấu niêm → Player và scene nhà. Trả `MainMenu.unity`, vật liệu `ShadeBody/BossBody.mat` và `ProjectSettings.asset` về HEAD nếu chỉ đổi rác.
- Mỗi task xong: build macOS Development, kiểm 2 bản chạy, chụp ảnh màn hình (`unity command capture game_view`) để bạn xem.

**Claude tự quyết** (bạn xem lại):
- **Phong cách:** nhà cổ bỏ hoang, gỗ tối, giấy dán tường cũ, ánh đèn vàng yếu. Bán tả thực nghĩa là vật liệu PBR có texture và model có vát cạnh, đúng tỉ lệ; không làm điêu khắc chi tiết.
- **Nhân vật:** một model người chung cho mọi người chơi (áo khoác, quần, giày), có xương và 2 hoạt ảnh đi/đứng. Chưa có nhiều nhân vật (chọn nhân vật vẫn ngoài phạm vi). Kẻ phản bội vẫn nhận ra bằng màu đen; hồn ma màu trắng trong suốt.
- **Thân mình:** người chơi không thấy thân mình (chỉ đổ bóng), để không che camera.
- **Quái:** Shade là bóng người cao gầy, đen, mắt phát sáng, lơ lửng; boss là khối thịt và gỗ to cao khoảng 2,4 m. Chuyển động bằng code (nhấp nhô, nghiêng theo hướng đi), không làm xương.
- **Đèn:** mỗi phòng 1 đèn chính có đổ bóng, đặt ở đèn trần/đèn bàn của phòng; sương mù tuyến tính màu xám xanh; hậu kỳ vignette, film grain, giảm bão hòa nhẹ.

**Ngoài phạm vi M5a:** âm thanh, tiếng rè bộ đàm, lời thoại và phụ đề (M5b); hoạt ảnh đánh và hoạt ảnh quái tấn công; cửa xoay khi mở (vẫn biến mất như M2); nhiều nhân vật để chọn; đèn pin.

## Bảng vật liệu (ambientCG, Task 1 tải và kiểm)

| Vai trò | Id khởi điểm | Dùng cho |
|---|---|---|
| `floor_wood` | `WoodFloor041` | sàn đa số phòng |
| `floor_tiles` | `Tiles141` | bếp, phòng tắm |
| `wall_paper` | `Wallpaper002B` | tường phòng ở, phòng ngủ |
| `wall_plaster` | `Plaster007` | trần, tường sảnh, kho |
| `wood_dark` | `Wood051` | cửa, khung cửa, chân tường, đồ gỗ |
| `fabric` | `Fabric087` | ghế bọc, giường, rèm |
| `leather` | `Leather037` | sách, ghế da |
| `metal_old` | `Metal064` | tay nắm, chân đèn, bộ đàm |
| `stone` | `Bricks113A` | nhà nguyện, lò sưởi |
| `paper` | `Paper006` | bản đồ, sách mở, nhật ký |

Id trên đã kiểm có trong API. Task 1 được đổi sang id khác cùng loại nếu ảnh xem trước không hợp, ghi id cuối cùng vào `docs/art-credits.md`.

## Điểm cần soi kỹ khi review

1. **Đồ đạc chắn cửa, chắn giữa phòng hoặc chắn cầu thang** → người và quái kẹt, dấu niêm bị che, chỗ chứa bị đồ đạc đè lên không mở được. Test: Task 4, `RoomDressingTests`. Kiểm tra tay: Task 4 (đường NavMesh từ sảnh tới từng phòng vẫn `PathComplete`).
2. **Kẻ phản bội và hồn ma không còn nhận ra sau khi đổi model** → kẻ phản bội vẫn đen với mọi người, hồn ma vẫn ẩn với người sống. Test: Task 5, `BodyViewTests`. Kiểm tra tay: Task 5.
3. **Thân mình che camera hoặc thấy tay chân lơ lửng** → người chơi chỉ thấy bóng của mình. Test: Task 5, `BodyViewTests.Owner_sees_only_shadow`.
4. **Chỗ chứa và đồ trong ngăn khó thấy trong phòng tối** → tay nắm có viền sáng nhẹ khi nhắm vào, Item trong ngăn đang mở có đèn vàng yếu. Kiểm tra tay: Task 3; mục cảm nhận ở Task 8.
5. **Tụt khung hình** vì texture, đèn đổ bóng và hậu kỳ → đo FPS bản build ở sảnh và tầng trên, ghi vào plan. Kiểm tra tay: Task 7.

---

### Task 1: Texture CC0, vật liệu và đường ống Blender → Unity

**Files:**
- Tạo: `tools/art/fetch_cc0_textures.py` (đọc bảng vai trò → id, gọi API ambientCG, tải `<id>_1K-JPG.zip`, giải nén vào `Assets/Game/Art/Textures/<role>/` chỉ giữ `*_Color.jpg`, `*_NormalGL.jpg`, `*_Roughness.jpg`, ghi `docs/art-credits.md`)
- Tạo: `tools/blender/blender_common.py` (xóa scene, tạo vật liệu có tên = vai trò, vát cạnh, UV, xuất FBX theo Ràng buộc chung), `tools/blender/build_test_crate.py` (một thùng gỗ để thử đường ống)
- Tạo: `tools/unity/CreateArtMaterials.cs` (mỗi vai trò một vật liệu URP Lit `Assets/Game/Art/Materials/<role>.mat`: `_BaseMap`, `_BumpMap`, smoothness = 1 − trung bình roughness; đặt import normal map đúng loại)
- Tạo: `Assets/Game/Art/` và `docs/art-credits.md`
- Sửa: asmdef của `Assets/Game/Tests/EditMode/` thêm tham chiếu `Game.Editor`

**Interfaces:**
- Produces: `ArtMaterials.Load(string role) : Material` (`Game.Editor`, đọc `Assets/Game/Art/Materials/<role>.mat`, ném lỗi nếu thiếu). FBX dùng tên vật liệu = vai trò; khi import, generator thay vật liệu theo tên (`ArtMaterials.Remap(GameObject model)`).
- Lệnh Blender chuẩn: `blender -b --factory-startup -P tools/blender/<script>.py -- <output.fbx>`.

- [x] **Bước 1: Viết test hỏng** `ArtMaterialsTests` (EditMode): `Every_role_has_a_material` (10 vai trò của bảng vật liệu đều có `.mat`, có `_BaseMap` khác null), `Remap_replaces_by_material_name` (object có vật liệu tên `wood_dark` → nhận đúng vật liệu dự án), `Missing_role_throws`. Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Mở trang giấy phép của ambientCG, xác nhận CC0, ghi link vào `docs/art-credits.md`. Chạy `python3 tools/art/fetch_cc0_textures.py`; xem ảnh `*_Color.jpg` từng vai trò, đổi id nếu không hợp.
- [x] **Bước 3:** Viết code, chạy `CreateArtMaterials`. Chạy test, PASS. Chạy `build_test_crate.py` → `Assets/Game/Art/Models/test_crate.fbx`; đặt vào scene thử, kiểm cao đúng 1 m, texture đúng hướng, không bị xoay 90°.
- [x] **Bước 4:** Xóa thùng thử khỏi repo (chỉ giữ script nếu còn dùng làm mẫu). Commit: `feat: add the CC0 texture library and the Blender pipeline`.

**Ghi chú khi làm:**
- Giấy phép: https://docs.ambientcg.com/license/ ghi "All ambientCG assets are provided under the Creative Commons CC0 1.0 Universal License"; không bắt buộc ghi nguồn, được dùng cho game thương mại. Đã ghi vào `docs/art-credits.md`.
- Đổi 2 id sau khi xem ảnh: `wall_paper` từ `Wallpaper001A` (trắng trơn) sang `Wallpaper002B` (giấy sần có vết mốc); `wood_dark` từ `Wood099` (nâu sáng) sang `Wood051` (nâu đậm). ambientCG chỉ có giấy dán tường sần, không có loại hoa văn; Task 2 có thể nhuộm màu ngả vàng cho cũ.
- Script tải chỉ ghi đè ảnh, không xoá thư mục, để giữ file `.meta` (GUID không đổi khi tải lại).
- `ArtMaterials` có thêm `Roles`, `IsRole`, `PathFor`; test thêm `Roles_match_the_material_table` và kiểm cả `_BumpMap`.
- Smoothness tính từ trung bình ảnh roughness, ra 0,34–0,60.
- `blender_common.py` tự chiếu UV theo mét (1 đơn vị UV = 1 m) bằng `bmesh`, không dùng `bpy.ops.uv`, để chạy ổn ở chế độ nền. Thêm `__pycache__/` vào `.gitignore`.
- Thùng thử: cao 1,000 m, đáy ở 0, gốc không xoay, tỉ lệ 1; vân gỗ chạy ngang ở mặt bên; thân nhận `wood_dark`, đai nhận `metal_old` sau `Remap`. Chụp bằng camera tạm, không lưu scene. Đã xoá FBX thử, giữ script làm mẫu.
- Test: đỏ 13 (đều ở assert) → xanh 354/354. Task này không đổi gì trong game nên không build.

---

### Task 2: Vỏ phòng có texture, cửa và cầu thang

**Files:**
- Tạo: `tools/blender/build_room_parts.py` → `door.fbx` (cánh cửa gỗ có pano, tay nắm), `door_frame.fbx` (khung cửa), `staircase.fbx` (cầu thang bậc gỗ khớp đúng dốc `RampRun` 6 m, cao 4 m, rộng 2 m, có lan can), `ceiling_lamp.fbx`, `skirting.fbx` (đoạn chân tường 1 m, lặp)
- Sửa: `Assets/Game/Editor/GreyboxRoomBuilder.cs` → tách phần nhìn ra `Assets/Game/Editor/RoomShellDresser.cs`
- Sửa: `tools/unity/CreateRoomPrefabs.cs` (bảng vật liệu sàn/tường theo phòng)
- Test: `RoomThemesTests.cs`

**Interfaces:**
- Consumes: `ArtMaterials` (Task 1).
- Produces:
  ```csharp
  public static class RoomThemes {   // Game.Core
      RoomTheme For(string roomId);   // ném lỗi nếu id lạ
  }
  public readonly struct RoomTheme { string Floor, Wall, Ceiling; }   // tên vai trò vật liệu
  ```
- `RoomShellDresser.Dress(Transform room, RoomTheme theme, DoorMask doors, bool stairwell, bool ramp)`: tắt renderer của khối hộp cũ, thay bằng mặt sàn/tường/trần có UV lặp theo mét (tile 2 m), gắn khung cửa ở mỗi cạnh có cửa, chân tường, đèn trần. `DoorView.panel` trỏ sang renderer của `door.fbx`; `blocker` vẫn là collider hộp cũ. Phòng `stairs_lower` gắn `staircase.fbx` đúng chỗ dốc, collider dốc giữ nguyên.

- [x] **Bước 1: Viết test hỏng** `RoomThemesTests`: mỗi id trong 15 phòng có theme; `kitchen` và `bathroom` dùng `floor_tiles`; `chapel` dùng `stone` cho tường; id lạ ném `ArgumentException`; mọi vai trò trong theme nằm trong bảng vật liệu. Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy Blender script, chạy generator phòng rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy: mở hết cửa; chụp sảnh, cầu thang, tầng trên. Cửa đóng có cánh gỗ, mở thì biến mất như cũ, cửa niêm vẫn đen. Lên xuống cầu thang bình thường. Đo lại `NavMesh.CalculatePath` sảnh → tầng trên ra `PathComplete` (lệnh `nav` của script thử M4).
- [x] **Bước 4:** Commit: `feat: dress the rooms with textured walls, doors and stairs`.

**Ghi chú khi làm:**
- Quy ước trục khi xuất FBX (đo bằng model thử): Blender X → Unity −X, Blender −Y → Unity +Z, Blender Z → Unity Y. Cầu thang dựng theo −Y để lên dần về phía +Z như dốc cũ. Đã ghi vào docstring của `blender_common.py`.
- `blender_common.join` gộp nhiều khối thành một mesh (cánh cửa cần một renderer cho `DoorView`), có dời gốc về (0, 0, 0); thiếu bước này cửa bị chìm nửa dưới sàn.
- Thêm `MetricBoxMesh` (Game.Editor) dựng hộp có UV theo mét, lặp 2 m, lưu thành asset trong `Assets/Game/Art/Meshes/`, mỗi lần chạy generator thì dựng lại và giữ GUID. Có test riêng `MetricBoxMeshTests` (mặt quay ra ngoài, pháp tuyến hướng ra, V chạy theo chiều cao, U chạy theo X). Bản đầu quay ngược mặt, nhìn thấy mặt sau của tường nên dầm cửa trông bị lõm; test đỏ 4 → sửa → xanh.
- `RoomShellDresser.Dress(room, theme, doors, ramp)`: bỏ tham số `stairwell` vì không dùng tới (lỗ cầu thang đã do các mảnh sàn của `GreyboxRoomBuilder` tạo).
- Chân tường dựng bằng `MetricBoxMesh` (cao 0,12 m, dày 3 cm) chạy dọc mỗi mảnh tường, không làm `skirting.fbx`; scale một đoạn 1 m sẽ kéo giãn vân gỗ.
- Phần hiển thị của dầm trên cửa nới 2 cm để không hở khe; cánh cửa vừa khít ô cửa (không lộ trời qua kẽ).
- Phòng có dốc (`stairs_lower`) không treo đèn trần vì không có trần.
- Giấy dán tường nhuộm màu ngả vàng (0,86; 0,8; 0,66) trong `CreateArtMaterials`.
- Test: `RoomThemesTests` đỏ 20 → xanh; `MetricBoxMeshTests` đỏ 4 → xanh; toàn bộ 378/378. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Cửa chưa mở có cánh gỗ, khung, tay nắm; mở 21 cửa thì cánh tắt trên cả hai máy; 9 cửa niêm vẫn đen (tay nắm giữ kim loại), hai máy giống nhau.
  - Leo cầu thang từ sàn lên tầng trên và đi xuống lại bình thường, độ cao bám theo dốc.
  - NavMesh sảnh → tầng trên `PathComplete`.
  - Đã chụp: cửa đóng ở sảnh, sảnh, chân cầu thang, tầng trên nhìn xuống lỗ cầu thang, cửa niêm trong phòng có giấy dán tường.

---

### Task 3: Model đồ vật và điềm báo

**Files:**
- Tạo: `tools/blender/build_pickups.py` → 8 model trong `Assets/Game/Art/Models/Pickups/`: `spare_walkie` (bộ đàm cũ có ăng-ten), `tonic` (chai thủy tinh nâu), `old_map` (cuộn giấy), `chamomile_tea` (tách trà trên đĩa), `cracked_doll` (búp bê sứ có vết nứt), `black_candle` (nến đen trên đế), `rusted_key` (chìa khóa lớn gỉ), `bone_whistle` (còi xương). Mỗi model vừa trong khối 0,3 × 0,3 × 0,2 m để nằm gọn trong ngăn kéo nhỏ nhất.
- Tạo: `Assets/Game/Scripts/Exploration/PickupModelCatalog.cs` (ScriptableObject: cardId → prefab chỉ có hình, không collider), `tools/unity/CreatePickupModels.cs` (tạo `Assets/Game/Prefabs/Pickups/<cardId>.prefab` và catalog)
- Sửa: `ContainerView.cs` (khi chỗ chứa mở và còn Item: hiện model của thẻ bên trong; lấy đi thì ẩn), `SwapPanelHud.cs` (không đổi chữ; chỉ kiểm vẫn chạy); asmdef test EditMode thêm tham chiếu `Game.Exploration`
- Test: `PickupModelCatalogTests.cs`

**Interfaces:**
- Consumes: `ContainerView`, `ContainerData` (plan chỗ chứa, Task 3).
- Produces: `PickupModelCatalog.PrefabFor(string cardId) : GameObject` (ném lỗi nếu thiếu). Omen có đèn tím nhỏ, chỉ thấy lúc thẻ hiện (Omen được lấy ra ngay khi mở); Item có đèn vàng yếu bán kính 0,8 m khi nằm trong chỗ chứa đang mở.

- [x] **Bước 1: Viết test hỏng** `PickupModelCatalogTests` (đọc asset catalog): mọi thẻ Item và Omen trong `CardLibrary` có prefab; prefab không có `Collider`; prefab của Omen có `Light`; kích thước `Renderer.bounds` của mỗi prefab ≤ 0,3 × 0,3 × 0,2 m; thẻ Event không có prefab; id lạ ném lỗi. Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy Blender script, chạy `CreatePickupModels` rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy: mở chỗ chứa có Item khi túi đầy → model nằm trong ngăn, hai máy thấy giống nhau; đổi đồ → model đổi thành món cũ; lấy đi → ngăn trống trên cả hai máy. Chụp ảnh từng model trong ngăn.
- [x] **Bước 4:** Commit: `feat: give every item and omen its own model`.

**Ghi chú khi làm:**
- Vật liệu: phần lớn dùng vai trò texture sẵn có (`paper`, `fabric`, `wood_dark`, `metal_old`) qua `ArtMaterials.Remap`. Phần nhỏ như nhựa đen, thủy tinh nâu, sứ, sáp đen, xương, ruy-băng đỏ, vết nứt thì dùng màu trơn: `blender_common.material` nhận thêm `(tên, (r, g, b))`, Unity nhập thành URP Lit đúng màu, không cần texture.
- Thêm `tools/blender/blender_shapes.py` (`frustum`, `cylinder`, `sphere`, `torus`) cho các khối tròn; `blender_common.py` giữ dưới 200 dòng.
- Đèn: Item vàng ấm (1; 0,78; 0,45), Omen tím (0,62; 0,3; 1), bán kính 0,8 m, treo cao 0,25 m, không đổ bóng, cường độ 0,2/0,35. Bản đầu treo 0,12 m với cường độ 0,5/0,8 thì cháy sáng. Test kiểm màu đèn và bán kính.
- Điềm báo bị lấy ra ngay khi mở chỗ chứa nên trong ngăn chỉ thấy Item. Prefab Omen vẫn có trong catalog.
- Thêm `ContainerContent.ShownCard(open, cardId)` (Game.Core) để chọn thẻ cần hiện, có test riêng `ContainerContentTests`.
- Thân chỗ chứa greybox trước đây là khối đặc nên che mất model. Giờ `Body` giữ collider (tương tác, NavMesh không đổi) nhưng tắt hình, thay bằng vỏ rỗng 5 tấm dày 2 cm không collider: tủ, tủ áo, ngăn kéo hở mặt trước; rương, thùng gỗ hở mặt trên.
- Điểm neo `Content`:
  - Ngăn kéo: gắn trên một khay theo cánh ngăn, trượt ra cùng cánh.
  - Rương, thùng: một khay lót đặt cách miệng 0,22 m. Lúc model nằm dưới đáy, thành trước che mất khi đứng cách 1 m.
  - Tủ, tủ áo: đáy tủ.
- Test: `PickupModelCatalogTests` đỏ 26 và `ContainerContentTests` đỏ 2 → xanh; `old_map` từng lún 1,5 mm dưới gốc (ruy-băng to hơn cuộn giấy) → nâng lên. Toàn bộ 408/408. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Tủ `study#4` (túi đầy): mở thì `old_map` nằm trong tủ trên cả hai máy. Đổi ô 2 thì model đổi thành `tonic` trên cả hai máy. Client lấy đi thì ngăn trống trên cả hai máy.
  - Ngăn kéo `bathroom#1`: model nằm trên khay trượt ra. Client lấy đi thì trống trên cả hai máy.
  - Rương `bedroom#4`: model ở độ cao 0,28 m, giống nhau trên hai máy (bộ đàm không đổi được vì người chơi đã có, đúng luật cũ).
  - Đã chụp cả 8 model trong rương, cùng tủ và ngăn kéo lúc mở.

---

### Task 4: Đồ đạc, chỗ chứa thật và cách bày phòng

**Files:**
- Tạo: `tools/blender/build_props.py` → khoảng 20 model đồ đạc trong `Assets/Game/Art/Models/Props/`: `bed`, `armchair`, `dining_table`, `chair`, `side_table`, `floor_lamp`, `table_lamp`, `stove`, `bathtub`, `pew`, `altar`, `crib`, `rocking_chair`, `sewing_table`, `painting_frame`, `fireplace`, `rug` (rug không có collider), cùng phần thân không mở được: `kitchen_counter` (mặt bàn trên các ngăn kéo bếp), `bookshelf` (giá sách quanh các ngăn tủ phòng sách)
- Tạo: `tools/blender/build_containers.py` → 5 model chỗ chứa theo `ContainerKind`, mỗi model tách phần thân và phần mở được (`Lid`): `drawer` (ngăn kéo gỗ có tay nắm), `cupboard` (chạn treo 2 cánh), `wardrobe` (tủ quần áo 2 cánh), `chest` (rương nắp cong, đai sắt), `crate` (thùng gỗ nắp rời). Kích thước đúng khối xám của plan chỗ chứa.
- Tạo: `Assets/Game/Scripts/Core/RoomDressing.cs` (dữ liệu bày đồ), `Assets/Game/Editor/RoomPropPlacer.cs`
- Sửa: `tools/unity/CreateRoomPrefabs.cs` (khối xám chỗ chứa → model theo `ContainerKind`, giữ `ContainerView`, collider và tên con `Lid`)
- Test: `RoomDressingTests.cs`

**Interfaces:**
- Consumes: `RoomClearance.Blocks`, `RoomContainers.For/Footprint` (plan chỗ chứa, Task 2). Không định nghĩa lại hằng số vùng trống.
- Produces:
  ```csharp
  public readonly struct PropPlacement { string Prop; Vector2 Position; float Yaw; Vector2 Footprint; bool Solid; }   // tọa độ cục bộ của phòng, mét, tâm phòng là (0,0)
  public static class RoomDressing {
      IReadOnlyList<PropPlacement> For(string roomId);
      bool Blocks(PropPlacement prop, DoorMask doors, bool stairwell, bool ramp);   // RoomClearance.Blocks, cộng thêm giếng cầu thang và dốc
      bool CoversContainer(PropPlacement prop, string roomId);                       // đè lên chỗ chứa nào của phòng
  }
  ```
- `RoomPropPlacer.Place(Transform room, string roomId)`: đặt model, thêm `BoxCollider` theo `Footprint` cao theo model nếu `Solid`. NavMesh của M4 tự né vì dựng từ collider.

- [x] **Bước 1: Viết test hỏng** `RoomDressingTests`: `Every_room_is_dressed` (15 phòng, mỗi phòng ít nhất 2 món ngoài chỗ chứa, trừ `stairs_lower`/`stairs_upper` ít nhất 2); `No_prop_blocks_doors_center_or_stairs` (với mỗi phòng và cửa của chính nó trong bảng phòng, không món nào `Blocks`); `Blocks_detects_stairwell` (món ở giếng cầu thang khi `stairwell` → true); `No_prop_covers_a_container` (với mỗi phòng, không món `Solid` nào `CoversContainer`; `kitchen_counter` và `bookshelf` được phép ôm quanh chỗ chứa nhưng không đè lên khối mở được). Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code và dữ liệu bày đồ cho 15 phòng; chạy 2 Blender script, generator phòng, rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy: mở hết cửa, chụp từng phòng. Mọi chỗ chứa vẫn nhắm và mở được, nắp/ngăn kéo/cánh tủ chạy đúng hoạt ảnh của plan chỗ chứa. Đo `NavMesh.CalculatePath` từ sảnh tới giữa mọi phòng đã đặt → `PathComplete`. Đi quanh mép đồ đạc không kẹt. Bật Haunt `walls_hunger`: boss xuất hiện giữa phòng không lẫn vào đồ, đuổi qua phòng có đồ không kẹt.
- [x] **Bước 4:** Commit: `feat: furnish every room and replace greybox containers`.

**Ghi chú khi làm:**
- `PropPlacement` thêm `Elevation` (độ cao chân đồ) và `Height` (chiều cao model) để `CoversContainer` và `Overlap` xét cả chiều đứng. Nhờ vậy lò sưởi đặt được dưới tủ treo, đèn bàn đặt được trên ngăn kéo đầu giường.
- `RoomDressing` có thêm `Size(prop)` (bảng kích thước, ném lỗi nếu id lạ), `At`, `OnWall` (giống `RoomContainers.OnWall`), `Covers(prop, spot)`, `Overlap`. Dữ liệu 15 phòng nằm ở `RoomDressingLayouts.cs`.
- Vùng cầu thang (`stairwell` hoặc `ramp`): x ±1,5 m, z ±4,5 m, tức dốc 6 m cộng chiếu nghỉ 1,5 m mỗi đầu.
- `kitchen_counter` và `bookshelf` là khung bọc quanh ngăn kéo, không có collider riêng; collider của ngăn kéo chặn người chơi. Các ngăn kéo treo khác (ở độ cao > 0,05 m và không có khung bọc) có 4 chân gỗ, trông như bàn đầu giường hoặc bàn console.
- Dựng model trong Blender bằng tọa độ Unity qua `tools/blender/unity_space.py`, không phải tự đổi trục. Đồ đạc chia 2 module: `props_furniture.py` (ghế, bàn, đèn) và `props_fixtures.py` (giường, lò, bồn tắm, nhà nguyện, nôi, lò sưởi, thảm, tranh, quầy bếp); giá sách dựng theo thủ tục trong `build_props.py`.
- Chỗ chứa: mỗi loại có 2 FBX, `<kind>_body` (gốc ở giữa đáy) và `<kind>_lid` (gốc ở bản lề). `GreyboxContainerBuilder` đổi tên thành `ContainerBuilder` (giữ GUID). Khối `Body` và `Panel` vẫn giữ collider nhưng ẩn hình. Lid không đánh dấu static vì chuyển động.
- Tủ và tủ áo dùng 1 cánh thay vì 2, vì `ContainerView` chỉ có một `Lid`.
- Bàn may cao 1,06 m (có máy may trên mặt bàn), thay vì 0,78 m.
- Sửa `GreyboxRoomBuilder` (gọi `RoomPropPlacer.Place`), không cần sửa `CreateRoomPrefabs.cs`. Thứ tự chạy: `build_containers.py`, `build_props.py`, rồi generator phòng.
- Thêm test ngoài plan:
  - `ContainerModelTests`: kích thước thân khớp `RoomContainers.Size`, nắp mọc ra từ bản lề.
  - `Prop_models_match_their_size`: kích thước FBX khớp bảng, đặt trên gốc.
  - `Room_prefabs_hold_their_props`.
  - `RoomSqueezeGapTests`: giữa 2 vật chắn (đồ cứng, chỗ chứa, tường) không có khe 0,6 m đến dưới 1 m, bỏ qua khe đã có vật khác chắn ở giữa.
- Khe hẹp bị bắt khi thử 2 bản chạy: hai ghế bếp cách 0,75 m, người chơi lách vào rồi không ra được. Viết `RoomSqueezeGapTests` đỏ (ghế bếp, ghế phòng ăn, lò bếp, đèn tầng trên, sau đó cả hàng ghế nhà nguyện cách 0,9 m và đèn phòng sách) → dời đồ → xanh.
- Bồn tắm: vòi thò cao hơn thành 7 cm, test kích thước bắt được → hạ vòi.
- Test: `RoomDressingTests` đỏ 5 và `ContainerModelTests` đỏ 10 → xanh; toàn bộ 431/431. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Mở hết cửa; chụp 15 phòng ở tầm mắt và chụp từng model.
  - Nhắm được 68/68 chỗ chứa. Mở mỗi loại một cái: rương và thùng nâng nắp 75°, ngăn kéo trượt 0,35 m, tủ và tủ áo xoay cánh 100°; hai máy khớp nhau.
  - `NavMesh.CalculatePath` từ sảnh tới giữa 15 phòng và tới trước 68 chỗ chứa: 83/83 `PathComplete`.
  - Đi sát rồi trượt dọc mép 46 món đồ cứng: món nào cũng còn ít nhất 2/8 hướng đi ra được, không kẹt. 2 món không còn mặt trống để tiếp cận (đèn cây sát ghế bành, bàn may có ghế phía trước).
  - Haunt `walls_hunger`: boss xuất hiện ở `stairs_upper` không chạm đồ, đuổi qua sảnh, phòng ăn, nhà nguyện tới sát người chơi (1,5 m) trong 18 giây, đường đi luôn `PathComplete`.
- Phòng 16 m còn trống nhiều sau khi bày đồ; để playtest #43 quyết định có thêm đồ hay không.

---

### Task 5: Nhân vật người chơi

**Files:**
- Tạo: `tools/blender/build_character.py` → `Assets/Game/Art/Models/Characters/survivor.fbx` (người cao 1,8 m, áo khoác, quần, giày; một vật liệu dùng atlas từ `fabric`, `leather`; xương đơn giản: hông, cột sống, đầu, tay, chân; 2 hoạt ảnh `Idle`, `Walk` 1 giây lặp)
- Tạo: `Assets/Game/Scripts/Core/BodyView.cs`, `Assets/Game/Scripts/Player/PlayerAnimation.cs`, `Assets/Game/Art/Animation/Survivor.controller` (generator tạo)
- Sửa: `PlayerLife.cs` (dùng `BodyView`), `HitFlash.cs` (renderer mới), `tools/unity/CreatePlayerAndHouseScene.cs` (thay capsule bằng model; vật liệu `TraitorBody` đen, `GhostBody` trắng trong suốt dùng chung UV)
- Test: `BodyViewTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public enum BodyMode { Visible, ShadowsOnly, Hidden }
  public static class BodyView {
      BodyMode For(bool isOwner, bool viewerIsGhost, bool targetIsGhost);   // chủ: ShadowsOnly khi sống, Hidden khi là hồn ma; người khác: theo GhostVisibility
  }
  ```
- `PlayerAnimation` (mọi máy): đọc vận tốc ngang từ vị trí giữa hai khung hình, đặt tham số `Speed` (m/s) của Animator; `Walk` khi `Speed > 0,2`, tốc độ phát tỉ lệ `Speed / 1,6`. Hồn ma không chạy hoạt ảnh.

- [x] **Bước 1: Viết test hỏng** `BodyViewTests`: `Owner_sees_only_shadow` (chủ, sống → `ShadowsOnly`), `Owner_ghost_is_hidden_to_self`, `Living_viewer_cannot_see_ghost` (→ `Hidden`), `Ghost_viewer_sees_ghost` (→ `Visible`), `Anyone_sees_living_other` (→ `Visible`). Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy Blender script, chạy generator Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy: mỗi máy thấy người kia đi có hoạt ảnh, đứng yên thì `Idle`; nhìn xuống không thấy thân mình nhưng thấy bóng. Haunt `midnight_rite` → kẻ phản bội đen trên cả hai máy; bị đánh vẫn chớp trắng; chết → hồn ma trắng, người sống không thấy, hồn ma khác thấy.
- [x] **Bước 4:** Commit: `feat: replace the capsule with an animated survivor`.

**Ghi chú khi làm:**
- File thêm ngoài plan:
  - `Core/SurvivorGait.cs`: ngưỡng đi 0,2 m/s, tốc độ phát `Speed / 1,6`, vận tốc ngang giữa hai vị trí.
  - `Editor/SurvivorAssets.cs`: cài import FBX (Generic, cắt clip `Idle`/`Walk` lặp), tạo `Survivor.controller`, gán atlas cho 3 vật liệu. Tách ra để `CreatePlayerAndHouseScene` dưới 200 dòng.
  - `tools/blender/survivor_atlas.py`: atlas 1024 × 1024 chia 4 ô (áo, quần, da giày/tóc, màu da), ghi nguồn ở mục "Texture dẫn xuất" của `docs/art-credits.md`.
- Khung xương 11 xương: `Hips`, `Spine`, `Head`, `UpperArm`/`Forearm`/`UpperLeg`/`LowerLeg` hai bên. Mỗi khối gắn cứng 100% vào một xương.
- Trục: xuất armature với `bake_space_transform=False`, Unity giữ trục của FBX nên −Y của Blender thành −Z (ngược với model tĩnh). Đo mũi giày thấy nhân vật quay lưng → dựng nhân vật nhìn về +Y của Blender. Đổi `axis_forward` khi xuất không có tác dụng.
- `HitFlash` đặt `_BaseColor` = (3, 3, 3): màu trắng nhân với texture không đổi gì.
- `GhostBody` trong suốt (alpha 0,35), không đổ bóng. `TraitorBody` đen, dùng chung atlas.
- Hồn ma: `PlayerAnimation` đưa về tư thế gốc rồi tắt Animator.
- Đèn trần phòng trước đây không đổ bóng, còn đèn hướng thì bị trần chặn, nên nhìn xuống không thấy bóng mình. Thêm test `Room_lights_cast_shadows_so_players_see_their_own` (đỏ) → bật bóng mềm cho đèn phòng. Task 7 đo FPS và giữ phương án tắt bóng phòng xa.
- Test: đỏ `BodyViewTests` 6, `SurvivorGaitTests` 8, `SurvivorModelTests` 4, bóng đèn phòng 1 → xanh; toàn bộ 450/450. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Client đi: host thấy `Walk` (Speed 1,6 m/s), dừng thì `Idle`; host đi: client thấy `Walk`. Chụp được dáng bước.
  - Chủ thân: renderer `ShadowsOnly`; nhìn xuống không thấy thân, thấy bóng sau khi bật bóng đèn phòng.
  - `midnight_rite`: kẻ phản bội dùng `TraitorBody` trên cả 2 máy.
  - Đánh: cả 2 máy nhận chớp (3, 3, 3), sau 0,15 giây hết.
  - Chết: người sống không thấy hồn ma (renderer tắt); khi cả hai là hồn ma thì thấy nhau, vật liệu `GhostBody`. Hồn ma đi 3,5 m mà Animator vẫn tắt.
  - FPS: client 522, host (Editor) 171.

---

### Task 6: Shade và boss

**Files:**
- Tạo: `tools/blender/build_monsters.py` → `shade.fbx` (cao 2,1 m, gầy, tay dài, vật liệu đen hơi trong, mắt là vật liệu phát sáng riêng `monster_eyes`), `boss.fbx` (cao 2,4 m, rộng 1,4 m, thân gỗ mục lẫn thịt, dùng `wood_dark` + vật liệu đỏ sẫm `flesh` tự tạo)
- Tạo: `Assets/Game/Scripts/Haunt/MonsterLook.cs`
- Sửa: `tools/unity/CreateMonsterPrefabs.cs` (thay capsule bằng model; collider và NavMeshAgent giữ số đo M4; `HitFlash.body` trỏ renderer mới)
- Test: `MonsterLookTests.cs` (hàm thuần `MonsterLook.Bob(time, kind)` và `MonsterLook.Lean(velocity)`)

**Interfaces:**
- Produces: `MonsterLook.Bob(float time, MonsterKind kind) : float` (Shade nhấp nhô ±0,08 m chu kỳ 2 giây; boss ±0,03 m chu kỳ 1 giây), `MonsterLook.Lean(Vector3 velocity) : float` (độ nghiêng về trước, 0 khi đứng, tối đa 12° ở 3,5 m/s). Chạy trên mọi máy, chỉ xoay/dời model con, không đụng transform mạng.

- [x] **Bước 1: Viết test hỏng** `MonsterLookTests`: `Bob` của Shade ở t = 0,5 giây = 0,08; của boss ở t = 0,25 = 0,03; `Lean(0)` = 0; `Lean(3,5 m/s)` = 12; `Lean(10 m/s)` = 12. Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy Blender script, chạy generator quái rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy: Haunt mỗi kịch bản một lần, chụp Shade và boss. Quái đi qua cửa và lên cầu thang không bị model xuyên tường thấy rõ; bị đánh chớp trắng; chết biến mất trên cả hai máy.
- [x] **Bước 4:** Commit: `feat: give the shade and the boss their own models`.

**Ghi chú khi làm:**
- Kích thước khác plan: cửa chỉ cao 2,2 m và rộng 1,2 m, boss 2,4 × 1,4 m chắc chắn xuyên khung cửa. Boss dựng khom: cao 2,10 m, rộng 1,04 m, dày 0,94 m. Shade cao 2,08 m, rộng 0,70 m. Test `Model_fits_through_a_door_even_at_the_top_of_its_bob` khóa: đỉnh model cộng biên độ nhấp nhô vẫn thấp hơn cửa, bề ngang hẹp hơn cửa 15 cm.
- `MonsterLook` đặt ở `Core` (test EditMode không tham chiếu `Game.Haunt`); component áp dụng là `Haunt/MonsterSway.cs`, chỉ dời/xoay con `Body`, tốc độ đo từ vị trí giữa hai khung hình nên chạy được trên mọi máy. Test assembly thêm tham chiếu `Game.Haunt` cho `MonsterModelTests`.
- Vật liệu: `shade` → `ShadeBody` (đen, alpha 0,85, trong suốt), `flesh` → `BossBody`, `monster_eyes` → `MonsterEyes` mới (phát sáng). Hàm làm trong suốt tách thành `Editor/TransparentMaterial.cs`, dùng chung với `GhostBody`.
- Collider và NavMeshAgent giữ số đo M4 (Shade 1,9 m / 0,35 m; boss 2 m / 0,7 m).
- Test: đỏ `MonsterLookTests` 5, `MonsterModelTests` 7 → xanh; toàn bộ 462/462. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - `walls_hunger`: boss đuổi từ tầng trên qua cửa, xuống cầu thang tới sảnh trong 15 giây. Đo lún của hộp bao model vào collider tĩnh mỗi 0,4 giây: lớn nhất 4 cm (tường bên cửa), ảnh chụp boss lọt khung cửa không thấy xuyên.
  - Shade đuổi lên cầu thang: lún lớn nhất 6 cm vào mặt dốc (đáy áo choàng trên dốc), không xuyên lan can.
  - `midnight_rite`: Shade xuất hiện, chụp được thân trong suốt và mắt sáng.
  - Đánh boss: cả 2 máy nhận chớp. Shade chết, rồi boss chết (gọi riêng): biến mất trên cả 2 máy, quái kia vẫn còn.

---

### Task 7: Ánh sáng, sương mù, hậu kỳ, dấu niêm

**Files:**
- Tạo: `tools/unity/CreateAtmosphere.cs` (đặt `RenderSettings` của scene nhà: ánh sáng môi trường xám xanh rất tối, sương mù tuyến tính 6–28 m; tạo `Assets/Game/Art/HouseVolume.asset` với Vignette 0,35, Film Grain 0,25, Color Adjustments saturation −20; thêm Global Volume vào scene)
- Tạo: `Assets/Game/Editor/SealTexturePainter.cs` (vẽ vòng nghi lễ tự thiết kế bằng `Texture2D`: hai vòng tròn, ngôi sao 7 cánh, các vạch ký hiệu hình học, nền trong suốt, 1024 px, lưu `Assets/Game/Art/Textures/seal/seal_circle.png`; máy chưa có Pillow nên không vẽ bằng Python)
- Sửa: `CreateSealPrefab.cs` (đĩa dùng texture vòng nghi lễ, phát sáng đỏ), `RoomShellDresser.cs` (đèn chính ở `ceiling_lamp`, màu ấm 2700K, 1 đèn đổ bóng mỗi phòng)
- Test: không có logic mới; kiểm bằng ảnh chụp và số FPS.

- [x] **Bước 1:** Viết code, chạy generator dấu niêm (vẽ texture trước), `CreateAtmosphere`, rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS (không giảm số test). Build macOS Development.
- [x] **Bước 2: Kiểm tra** 2 bản chạy: chụp sảnh, một phòng tầng trên, dấu niêm trong `midnight_rite`. Đo FPS bản build (đặt `Application.targetFrameRate = -1`, lấy trung bình `1 / Time.unscaledDeltaTime` trong 10 giây) ở sảnh và ở tầng trên sau khi mở hết cửa; ghi cấu hình máy. Nếu dưới 60 FPS ở 1920 × 1080: tắt đổ bóng đèn phòng xa (chỉ phòng đang đứng và phòng kề có bóng) rồi đo lại.
- [x] **Bước 3:** Commit: `feat: add lighting, fog and post-processing to the house`.

**Ghi chú khi làm:**
- Plan ghi "không có logic mới", nhưng vẫn viết `AtmosphereTests` (6 test, đỏ trước) cho phần kiểm được bằng asset: profile hậu kỳ, camera bật hậu kỳ, texture dấu niêm (1024 px, nền và tâm trong suốt), đĩa dấu niêm, mắt quái phát sáng, mỗi phòng đúng 1 đèn đổ bóng 2700K treo dưới chao. Test assembly thêm tham chiếu URP Runtime và Core Runtime.
- Đèn phòng: dưới đáy chao 0,75 m, `colorTemperature` 2700K (dự án bật `lightsUseColorTemperature`; `Mathf.CorrelatedColorTemperatureToRGB` trả màu tuyến tính, không gán thẳng vào `Light.color` được). Chao đèn không đổ bóng. Phòng cầu thang (không có chao) giữ đèn cũ.
- `CreateAtmosphere`: ánh sáng môi trường phẳng (0,035; 0,04; 0,055), phản chiếu 0,15, sương mù tuyến tính 6–28 m màu (0,015; 0,017; 0,022), Global Volume "Atmosphere" dùng `HouseVolume.asset`. Tắt "Directional Light" (nhà kín trần, chỉ tốn một lượt đổ bóng). Camera người chơi bật `renderPostProcessing`.
- Dấu niêm: đĩa đổi từ trụ sang quad nằm ngang dùng texture (cắt alpha 0,4), phát sáng đỏ bằng emission map. Lần đầu bán kính tính theo nửa ảnh nên vòng chỉ phủ nửa đĩa → sửa theo cả ảnh; nét dày gấp đôi (14 px vòng ngoài ≈ 5,5 cm trên đĩa 4 m).
- Lỗi tìm ra: URP bản này chỉ giữ `_EMISSION` khi `globalIlluminationFlags` có `RealtimeDirectEmission`, mỗi lần kiểm lại material là keyword bị tắt. Mắt quái ở Task 6 vì vậy chưa từng phát sáng. Đặt cờ này cho `MonsterEyes` và `SealMark`; test `Monster_eyes_keep_glowing` đỏ trước.
- Lỗi tìm ra: `TransparentMaterial` đặt `_SrcBlend` = SrcAlpha trong khi URP bật pha trộn premultiplied (`_SrcBlend` = One), alpha bị nhân hai lần và file `ShadeBody.mat` đổi qua lại mỗi lần sinh. Sửa theo URP; `GhostBody` đổi theo.
- Test: toàn bộ 468/468 (thêm 6). Build macOS Development OK.
- Kiểm tra 2 bản chạy (host Editor + client build 1920 × 1080):
  - Cả hai máy: sương mù 6–28 m, ánh sáng môi trường đúng, 1 Volume, 15 đèn đổ bóng, camera bật hậu kỳ.
  - Chụp sảnh, nhà nguyện tầng trên, dấu niêm trong `midnight_rite`, mắt Shade.
  - FPS bản build (máy Apple M4, GPU 10 nhân, RAM 16 GB, `targetFrameRate = -1`, `vSyncCount = 0`, mở hết cửa, host Editor chạy cùng máy): sảnh trung bình 169 (khung chậm nhất 10,2 ms), nhà nguyện tầng trên 161 (11,3 ms). Trên 60 nên giữ bóng cho cả 15 đèn phòng.

---

### Task 8: Chơi thử M5a

**Files:**
- Tạo: `docs/playtests/m5a-playtest-checklist.md` (cùng khuôn với checklist M4)

- [ ] **Bước 1:** Build bản Windows và macOS (Universal) Development, nén thành `IndieGame-m5a-windows.zip`, `IndieGame-m5a-macos.zip`.
- [ ] **Bước 2:** Viết checklist M5a:
  - phòng có nhận ra là phòng gì không (bếp, thư viện…), có phòng nào trống trải hay rối;
  - có kẹt vào đồ đạc, cầu thang, khung cửa không;
  - đồ vật và điềm báo có dễ thấy trong phòng tối;
  - người khác đi có tự nhiên không, kẻ phản bội và hồn ma có nhận ra;
  - Shade và boss có đáng sợ;
  - tối quá hay sáng quá, sương mù có khó chịu;
  - FPS trên từng máy (ghi máy, cấu hình).
- [ ] **Bước 3 (bạn + bạn bè):** Chơi thử, điền checklist; Claude viết biên bản `docs/playtests/<ngày>-m5a-playtest.md`.
- [ ] **Bước 4:** Commit: `docs: add M5a playtest notes`.
