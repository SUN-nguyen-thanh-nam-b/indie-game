# Nhà kiểu Victoria, phòng chia nhỏ, nhiều đồ: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Mỗi ô 16 m chia thành 3–7 phòng con và hành lang hẹp nối bằng ô cửa vòm. Tường, trần, cửa kiểu Victoria. Mỗi khu có 40–70 món đồ. Ánh sáng tối hơn. Luật chơi, lưới nhà và mạng giữ nguyên.

**Kiến trúc:**
- Mặt bằng mỗi khu là dữ liệu thuần trong `Game.Core`: danh sách phòng con hình chữ nhật cộng danh sách nối.
- Tường trong, mặt tường để trang trí và ô cửa đều *tính ra* từ dữ liệu đó, có test.
- Generator Unity dựng tường trong bằng khối hộp có collider, nên NavMesh vẫn xây từ collider lúc chạy như cũ.
- Phần nhìn (ốp gỗ, phào, khung vòm, đồ đạc) là model Blender không có collider, trừ đồ lớn có collider hộp như M5a.

**Công nghệ:** như M5a. Unity 6000.7.1f1, URP, NGO 3.3.0, Blender 5.3.1, texture ambientCG CC0.

**Thiết kế:** `docs/superpowers/specs/2026-12-21-cramped-victorian-house-design.md`, đọc hết. Thiết kế chính: `2026-12-17-haunted-house-coop-design.md` mục 5.1.

## Ràng buộc chung

- **Không đổi:** `HouseGrid` (ô 16 m, tầng 4 m, cửa 1,2 × 2,2 m, `RoomHeight` 3,8 m), `HouseLayout`, `HouseExplorer`, `RoomCatalog` (15 khu, cửa ngoài và tầng như `CreateRoomPrefabs.Rooms`), mạng, voice, code Haunt dùng `HouseGrid.ToWorld(cell)` làm tâm khu.
- **Luật mặt bằng** (thiết kế mục 4.2):
  - tường trong dày `0.15f`;
  - phần đi lại được của phòng con có cạnh ngắn nhất ≥ `1.6f`;
  - ô cửa vòm rộng `HouseGrid.DoorWidth` (1,2 m), cao `HouseGrid.DoorHeight` (2,2 m), cách góc ≥ `0.3f`;
  - vùng trống tâm khu bán kính `RoomClearance.CenterClearRadius` (2,5 m) nằm trong phòng chính;
  - lối cửa ngoài 2,4 × 3 m nằm trọn trong một phòng con;
  - khu cầu thang: `StairZone` nằm trọn trong một phòng con.
- **Không sao chép hình ảnh cụ thể của Invokyr hay Betrayal.** Model tự dựng bằng script. Texture chỉ CC0, ghi nguồn vào `docs/art-credits.md`.
- **Hiệu năng:** mỗi khu đúng 1 đèn đổ bóng. Build Development 1920×1080 trên Apple M4 ≥ 90 FPS ở sảnh và tầng trên. Model đồ lớn < 10.000 tam giác, đồ vụn < 1.500.
- **Quy ước:** tài liệu tiếng Việt; code, tên file, commit tiếng Anh; file code < 200 lines (tách dữ liệu bằng `partial`).
- **Lệnh:**
  - Sau khi sửa code: `unity recompile .`
  - Test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly`. Một class: `--filter Game.Tests.EditMode.<Class>`, không kèm `--filter-type`.
  - Thứ tự generator: bảng chuỗi → `CreateArtMaterials` → menu → `CreatePickupModels` → `CreateRoomPrefabs` → `CreateMonsterPrefabs` → `CreateSealPrefab` → `CreateAtmosphere` → `CreatePlayerAndHouseScene`.
  - Trả về HEAD các file chỉ đổi rác: `ProjectSettings.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ShadeBody`/`BossBody.mat`, và scene/prefab chỉ đổi fileID.
- **Mỗi task xong:** toàn bộ test xanh, build macOS Development, kiểm 2 bản chạy (`test-house.sh`), chụp ảnh cho bạn xem, tick task kèm "Ghi chú khi làm", commit với "Refs #N".

## Điểm cần soi kỹ khi review

1. **Quái hoặc người kẹt ở ô cửa vòm hoặc hành lang hẹp.** Test: Task 1 (`RoomPlanRulesTests`) và Task 2 (`RoomPlansTests.Areas_are_wide_enough`). Kiểm tay ở Task 4: NavMesh `PathComplete` từ tâm khu tới tâm từng phòng con; boss đi qua ô cửa vòm, `clip-probe` ≤ 6 cm.
2. **Chỗ chứa không mở được:** quay mặt vào tường trong, bị đồ đè, hoặc nằm trong phòng con kín. Test: Task 3 (`RoomContainersTests.Containers_face_open_floor`), Task 7.
3. **Đồ xuyên tường trong khi khu bị xoay 90/180/270°.** Dữ liệu ở toạ độ khu, prefab xoay cả khối. Test: Task 3 (`No_prop_crosses_an_interior_wall`). Kiểm tay ở Task 4: mở cửa tới khi có khu xoay khác 0, chụp ảnh.
4. **Dấu niêm hoặc boss ở tâm khu bị tường trong che.** Test: Task 2 (`Main_area_holds_the_center_clearing`). Kiểm tay ở Task 4: kịch bản `midnight_rite` thấy dấu niêm.
5. **Quá tối hoặc tụt FPS** vì nhiều đèn và nhiều đồ. Test: Task 4 (`Only_the_main_light_casts_shadows`). Đo FPS ở Task 8.

---

### Task 1: Kiểu dữ liệu mặt bằng, tường tự sinh, luật mặt bằng (#44)

**Files:**
- Create: `Assets/Game/Scripts/Core/RoomArea.cs`, `AreaLink.cs`, `RoomPlan.cs`, `RoomPlanWalls.cs`, `RoomPlanRules.cs`
- Modify: `RoomClearance.cs` (đổi `Lane` thành `public static Rect DoorLane(DoorSide)`), `RoomDressing.cs` (đổi `StairZone` thành `public static readonly`)
- Test: `Assets/Game/Tests/EditMode/RoomPlanWallsTests.cs`, `RoomPlanRulesTests.cs`

**Interfaces:**
- Produces:
  - `public readonly struct RoomArea(string id, Rect bounds, RoomTheme theme)` với `Id`, `Bounds`, `Theme`.
    - `Bounds` tính theo **đường tâm tường**: các phòng con xếp sát nhau, phủ kín `[-InnerHalf, InnerHalf]²`.
  - `public readonly struct AreaLink(string a, string b, float along, bool open = false)`.
    - `Along` là toạ độ trên cạnh chung: x nếu cạnh nằm ngang, z nếu cạnh đứng.
    - `open = true` nghĩa là bỏ hẳn tường ở cạnh chung.
  - `public sealed class RoomPlan(IEnumerable<RoomArea> areas, IEnumerable<AreaLink> links)`:
    - `Areas`, `Links`;
    - `RoomArea Area(string id)` ném `ArgumentException` nếu id lạ;
    - `RoomArea Main`: phòng con có `Bounds` chứa `Vector2.zero`.
  - `public static class RoomPlanWalls`:
    - `const float Thickness = 0.15f`;
    - `IReadOnlyList<WallRun> Interior(RoomPlan)`: đường tâm tường, đã cắt chỗ ô cửa;
    - `IReadOnlyList<Doorway> Doorways(RoomPlan)` với `Doorway(Vector2 center, bool alongX)`;
    - `IReadOnlyList<WallFace> Faces(RoomPlan, DoorMask outerDoors)` với `WallFace(string areaId, Vector2 from, Vector2 to, Vector2 normal)`. Gồm mặt tường ngoài và tường trong nhìn từ từng phòng con, đã cắt chỗ cửa ngoài và ô cửa. `normal` chỉ vào phòng con;
    - `Rect Usable(RoomPlan, string areaId)`: `Bounds` thu vào `Thickness/2` ở cạnh có tường trong.
  - `public static class RoomPlanRules`:
    - `MinWidth = 1.6f`, `CornerMargin = 0.3f`;
    - `bool Reachable(RoomPlan)`;
    - `bool LinkFits(RoomPlan, AreaLink)`;
    - `bool HoldsCenterClearing(RoomPlan)`;
    - `bool HoldsDoorLanes(RoomPlan, DoorMask)`;
    - `bool HoldsStairZone(RoomPlan)`.

- [x] **Step 1: Viết test thất bại.** Dùng mặt bằng nhỏ dựng trong test: hai phòng `a = (-7.8,-7.8)–(0,7.8)`, `b = (0,-7.8)–(7.8,7.8)`.
  ```csharp
  Two_areas_sharing_an_edge_get_one_wall      // Interior(plan).Count == 1; from (0,-7.8) to (0,7.8)
  Link_cuts_a_doorway_in_the_wall            // link along 0 → 2 runs, gap đúng 1.2; Doorways.Count == 1, center (0,0), alongX == false
  Open_link_leaves_no_wall                   // AreaLink("a","b",0,open:true) → Interior.Count == 0, Doorways.Count == 0
  Outer_edges_get_no_interior_wall           // một phòng phủ kín → Interior.Count == 0
  Faces_cover_both_sides_with_inward_normals // Faces có 2 mặt ở x=0: areaId "a" normal (-1,0), "b" normal (1,0); mỗi mặt cách tâm tường 0.075
  Faces_skip_outer_door_gaps                 // cửa Bắc → các mặt ở z=7.8 chừa đúng khoảng x∈[-0.6,0.6]
  Usable_shrinks_only_walled_edges           // Usable("a").xMax == -0.075; xMin == -7.8
  Unreachable_area_is_detected               // 2 phòng có tường, không link → Reachable == false
  Link_near_a_corner_does_not_fit            // along 7.2 → LinkFits == false; along 0 → true
  Wall_through_the_center_breaks_the_clearing // HoldsCenterClearing == false; mặt bằng có phòng chính (-3,-3)–(3,3) → true
  Door_lane_split_by_a_wall_is_rejected      // cửa Bắc, tường đứng ở x=0 → HoldsDoorLanes(plan, North) == false
  ```
- [x] **Step 2:** `unity recompile .`, rồi chạy 2 class. Mong đợi: FAIL vì assertion. Để được thế, tạo kiểu rỗng trả `default` trước, vì lỗi thiếu kiểu không tính là RED.
- [x] **Step 3: Cài đặt.** Cạnh chung của hai `Rect` có khi `a.xMax ≈ b.xMin` (sai số 1e-3) và đoạn z chồng nhau dài > 1e-3; tương tự theo trục còn lại. `Reachable` dùng BFS từ `Main`: hai phòng thông nhau khi có link. `HoldsCenterClearing`: `Usable(Main)` chứa hình vuông cạnh 5 m quanh tâm.
- [x] **Step 4:** Chạy lại cả assembly. Mong đợi: tất cả PASS (468 test cũ + test mới).
- [x] **Step 5:** Commit `feat: describe sub-room floor plans and derive their walls (Refs #N)`.


**Ghi chú khi làm (#44):**
- RED: 10/14 test đỏ vì assertion trên stub (kiểu có sẵn, thân trả rỗng/false). 4 test xanh từ đầu: 3 ca phủ định (stub trả đúng giá trị rỗng/false) và `Main_is_the_area_holding_the_center` (`RoomPlan` viết trước test).
- GREEN: 14/14; toàn bộ EditMode 482/482.
- Tách thêm `RoomPlanWallParts.cs` (`WallRun`, `Doorway`, `WallFace`) và `RoomPlanEdges.cs` (internal: cạnh chung, cắt ô cửa, chứa hình chữ nhật) để mỗi file dưới 200 dòng. `RoomPlan` có thêm `TryGetArea`.
- `Usable` thu cả cạnh nếu cạnh đó có tường với ít nhất một phòng bên cạnh, kể cả khi phần còn lại của cạnh thông với phòng khác.
- Không kiểm 2 bản chạy: task này chỉ thêm dữ liệu và hàm thuần, chưa đổi prefab hay scene.

### Task 2: Vẽ mặt bằng 15 khu, bạn duyệt ảnh (#45)

**Files:**
- Create: `Assets/Game/Scripts/Core/RoomPlans.cs` (tra cứu), `RoomPlans.Ground.cs`, `RoomPlans.Upper.cs`, `RoomPlans.Both.cs` (partial, mỗi file < 200 lines), `tools/unity/RenderRoomPlans.cs`
- Modify: `RoomThemes.cs`: bỏ `For(roomId)`, thay bằng các theme đặt tên (`Parlour`, `Service`, `Stone`, `Tiled`). Dùng vai trò vật liệu đang có; Task 5 đổi sang vai trò mới.
- Test: `RoomPlansTests.cs`; sửa `RoomThemesTests.cs`

**Interfaces:**
- Consumes: Task 1.
- Produces: `RoomPlans.For(string roomId) → RoomPlan` (ném `ArgumentException` nếu lạ), `RoomPlans.Has(string)`.

- [x] **Step 1: Viết test thất bại** cho mọi id trong `RoomCatalog.asset`:
  - `Every_catalog_room_has_a_plan`, `Areas_stay_inside_the_room`, `Areas_do_not_overlap`;
  - `Areas_cover_the_floor`: tổng diện tích = 15,6² ± 0,01;
  - `Every_area_is_reachable`, `Areas_are_wide_enough` (cạnh ngắn của `Usable` ≥ 1,6), `Links_fit_their_wall`;
  - `Main_area_holds_the_center_clearing`: mọi khu trừ `stairs_lower` và `stairs_upper`;
  - `Door_lanes_stay_in_one_area`: dùng `Doors` của từng `RoomDefinition`;
  - `Stair_zone_stays_in_one_area`: 2 khu cầu thang;
  - `Each_room_has_three_to_seven_areas`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL vì `RoomPlans.Has` trả false.
- [x] **Step 3: Viết mặt bằng 15 khu** theo bảng phòng con ở thiết kế mục 4.3. Cách viết, ví dụ khu Bếp (cửa ngoài N, E):
  ```csharp
  ["kitchen"] = Plan(
      Area("kitchen", -3f, -3f, 3.4f, 7.8f, Tiled), Area("scullery", 3.4f, 2f, 7.8f, 7.8f, Service),
      Area("service_hall", 3.4f, -3f, 7.8f, 2f, Service), Area("servants_room", -7.8f, -3f, -3f, 7.8f, Service),
      Area("larder", -7.8f, -7.8f, 7.8f, -3f, Service))
      .Link("kitchen", "scullery", 5f).Link("kitchen", "service_hall", 0f, open: true)
      .Link("kitchen", "servants_room", 2f).Link("kitchen", "larder", 0f),
  ```
- [x] **Step 4:** Chạy. Mong đợi: tất cả PASS.
- [x] **Step 5: Ảnh mặt bằng.** `RenderRoomPlans.Run` ghi `Builds/room-plans/<id>.png` (512 px, `Builds/` đã bị gitignore). Ảnh vẽ:
  - phòng con tô màu theo theme;
  - tường trong màu đen, có khe ở ô cửa;
  - cửa ngoài màu đỏ;
  - vòng tròn vùng trống tâm khu.

  Chạy `unity command script run --file tools/unity/RenderRoomPlans.cs --entry RenderRoomPlans.Run`.
- [x] **Step 6: Dừng, gửi bạn 15 ảnh kèm tên phòng con.** Chỉ sang Task 3 khi bạn đồng ý. Sửa mặt bằng theo góp ý rồi chạy lại Step 4–5.
- [x] **Step 7:** Commit `feat: lay out sub-rooms for all fifteen house cells (Refs #N)`.


**Ghi chú khi làm (#45):**
- RED: `Every_catalog_room_has_a_plan` đỏ vì assertion (cả 15 khu chưa có mặt bằng); các test khác đỏ vì `RoomPlans.For` ném `ArgumentException` cho khu chưa có mặt bằng.
- GREEN ngay lần đầu: `RoomPlansTests` 14/14, `RoomThemesTests` 20/20; toàn bộ EditMode 496/496.
- `RoomPlans` gộp 3 nhóm bằng hàm (`GroundPlans`, `UpperPlans`, `BothFloorPlans`) và khởi tạo lười, vì thứ tự khởi tạo field static giữa các file partial không xác định. Bộ dựng có `Link(a, b, along)` và `Open(a, b)`, tự đổi sang `RoomPlan`.
- `RoomThemes.For(roomId)` bị bỏ; `GreyboxRoomBuilder` tạm lấy `RoomPlans.For(id).Main.Theme`. Theme phòng chính trùng theme cũ, nên chạy lại `CreateRoomPrefabs` chỉ đổi fileID (đã so nội dung bỏ fileID: giống hệt) và đã trả prefab về HEAD.
- Số phòng con: 4 (cầu thang dưới), 6 hoặc 7 (các khu còn lại). Ảnh `Builds/room-plans/all.png` kèm `legend.txt`; bạn đã duyệt 15 mặt bằng ngày 2026-12-21.

### Task 3: Dời chỗ chứa và đồ đạc hiện có vào phòng con (#46)

Task này vẫn dùng bộ đồ hiện có. Số chỗ chứa giữ như `RoomContainersTests.Counts_match_design`.

**Files:**
- Modify: `RoomDressing.cs` (thêm overload theo phòng con; chuyển bảng `Sizes` sang `PropSizes.cs` nếu file vượt 200 lines), `RoomDressingLayouts.cs`, `RoomContainers.cs`, `RoomContainerLayouts.cs`
- Test: sửa `RoomDressingTests.cs`, `RoomContainersTests.cs`, `RoomSqueezeGapTests.cs`

**Interfaces:**
- Produces:
  - `RoomDressing.OnWall(string prop, Rect usable, DoorSide wall, float along, float elevation = 0f, bool solid = true)`;
  - `RoomContainers.OnWall(ContainerKind kind, Rect usable, DoorSide wall, float along, float height)`.
  - `along` tính từ tâm cạnh tường của phòng con. Layout gọi qua helper `In(roomId, areaId)` trả `RoomPlanWalls.Usable(...)`.

- [x] **Step 1: Viết test thất bại:**
  - `No_prop_crosses_an_interior_wall`: footprint không giao hộp tường (`WallRun` nở `Thickness/2`); áp cho cả đồ solid và không solid.
  - `No_prop_blocks_a_doorway`: lối 1,2 × 1,0 m hai bên mỗi ô cửa trống đồ solid.
  - `No_container_crosses_an_interior_wall`.
  - `Containers_face_open_floor`: điểm cách mặt trước chỗ chứa 0,6 m nằm trong `Usable` của cùng phòng con và không nằm dưới đồ solid.
  - `Solid_props_leave_no_squeeze_gaps`: tính cả hộp tường trong là vật cản.
- [x] **Step 2:** Chạy. Mong đợi: FAIL, vì đồ hiện ở toạ độ cũ xuyên tường mới.
- [x] **Step 3:** Viết lại hai bảng layout bằng `In(...)`. Mỗi chỗ chứa và mỗi món đồ được gán vào một phòng con hợp lý (ví dụ chạn bếp vào `scullery`).
- [x] **Step 4:** Chạy cả assembly. Mong đợi: PASS.
- [x] **Step 5:** Commit `refactor: place containers and props inside sub-rooms (Refs #N)`.


**Ghi chú khi làm (#46):**
- Test mới nằm ở file riêng `RoomDressingPlanTests.cs` (`RoomDressingTests.cs` đã gần 200 dòng), hình học dùng chung ở `RoomPlanTestGeometry.cs`. Test chỗ chứa đổi tên thành `No_container_crosses_an_interior_wall_or_doorway`, vì nó kiểm cả lối qua ô cửa. `Containers_face_open_floor` còn chặn trường hợp điểm trước mặt nằm trên chỗ chứa thấp (cao < 1,2 m).
- RED: `RoomDressingPlanTests` 0/4 xanh, `Solid_props_leave_no_squeeze_gaps` đỏ, đều vì assertion (thảm, ghế bành phòng khách, quầy bếp và giá sách xuyên tường; ghế nhà nguyện và ghế phòng ăn chắn ô cửa; ngăn kéo thư viện và phòng làm việc quay mặt vào tường).
- Overload cũ `OnWall(prop/kind, wall, along, ...)` bị thay hẳn bằng overload theo `Rect usable`. Layout gọi helper `Wall/Wrap/Lamp/Painting(room, area, side, along)` và `Row(...)` qua `RoomPlans.Usable(roomId, areaId)`, thay cho tên `In(...)` trong plan.
- Quầy bếp và chạn vẫn đặt ở tường W của phòng bếp chính, không dời vào `scullery` như ví dụ trong plan: mình chọn để phòng chính (nơi người chơi vào qua cửa N) có đồ bếp. Tường N của `scullery` dài 4,3 m, đủ chỗ cho quầy 3,68 m nếu Task 7 muốn dời. Số chỗ chứa giữ nguyên (68 cái, 2 khu cầu thang 0 cái).
- GREEN: `RoomDressingPlanTests` 4/4; toàn bộ EditMode 500/500. Đã chạy lại `CreateRoomPrefabs`, 15 prefab đổi thật vì đồ dời chỗ.
- Kiểm 2 bản chạy (Editor host + bản build mac): mở hết cửa, đủ 15 khu, bản đồ khớp; tìm đường tới 83 điểm đều thông; ngắm trúng 68/68 chỗ chứa; mở mỗi loại một cái (rương, ngăn kéo, chạn, tủ áo, thùng gỗ), host và client thấy cùng trạng thái.
- Ảnh nhìn từ trên xuống có vẽ tạm tường trong: `Builds/room-plans/t46-props-topdown.png`. Đồ còn thưa; Task 7 sẽ bày cho chật.

### Task 4: Dựng tường trong, sàn, trần và đèn theo phòng con (#47)

**Files:**
- Create: `Assets/Game/Editor/InteriorWallBuilder.cs`, `AreaLightBuilder.cs`, `AreaSurfaceDresser.cs`
- Modify: `GreyboxRoomBuilder.cs` (gọi builder mới, bỏ đèn đơn), `RoomShellDresser.cs` (sàn, trần, tường dựng theo `Faces`; len chân tường theo từng mặt; đèn trần đặt theo vị trí đèn)
- Test: `Assets/Game/Tests/EditMode/RoomPrefabPlanTests.cs`; sửa `RoomDressingTests.Room_lights_cast_shadows_so_players_see_their_own`

**Interfaces:**
- Consumes: `RoomPlanWalls.Interior/Doorways/Faces/Usable`, `RoomPlans.For`.
- Produces:
  - `InteriorWallBuilder.Build(Transform root, RoomPlan plan, float height, Material wall)` tạo con tên `InteriorWall{i}`, có `BoxCollider`, static;
  - `AreaLightBuilder.Build(Transform root, RoomPlan plan, bool ramp)`:
    - mỗi phòng con có `Usable` ≥ 4 m² nhận một đèn tên `Light_{areaId}`;
    - đèn phòng chính: `Soft`, cường độ 6, tầm 10;
    - đèn phòng khác: `None`, cường độ 2,5, tầm bằng cạnh dài của phòng con + 1;
    - nhiệt màu 2700 K;
    - độ cao `RoomHeight − 0.75` (khu dốc: `− 0.4`).
  - Tường trong ở khu `stairs_lower` cao `RoomHeight + SlabThickness` như tường ngoài.

- [x] **Step 1: Viết test thất bại** trên prefab đã sinh:
  - `Prefabs_have_one_collider_per_interior_wall_run`;
  - `Interior_walls_leave_doorways_open`: không hộp tường nào giao ô cửa 1,2 × 2,2;
  - `Prefabs_light_every_lit_area`;
  - `Only_the_main_light_casts_shadows`;
  - `Every_face_gets_a_wall_surface`: số `*Visual` của tường bằng `Faces.Count`.
- [x] **Step 2:** `unity recompile .`, chạy. Mong đợi: FAIL (0 tường trong).
- [x] **Step 3:** Cài đặt, chạy generator `CreateArtMaterials` → `CreateRoomPrefabs` → `CreatePlayerAndHouseScene`, chạy cả assembly. Mong đợi: PASS.
- [x] **Step 4: Kiểm 2 bản chạy:**
  - Đi qua mọi ô cửa vòm ở 5 khu, có ít nhất 1 khu xoay khác 0. Chụp ảnh.
  - Script eval: NavMesh `PathComplete` từ tâm khu tới tâm `Usable` của từng phòng con và tới điểm trước từng chỗ chứa, cho mọi khu đã đặt.
  - Boss: `test-monster-models.py boss` đuổi qua ô cửa vòm; `clip-probe` ≤ 6 cm.
  - `midnight_rite`: dấu niêm hiện đủ, không bị tường che.
  - Đo FPS ở sảnh, ghi lại.
- [x] **Step 5:** Commit `feat: build interior walls, surfaces and lights per sub-room (Refs #N)`.


**Ghi chú khi làm (#47):**
- RED: 4/5 test `RoomPrefabPlanTests` đỏ vì assertion (0 tường trong, 0 mặt tường, chưa có `Light_*`); `RoomDressingTests.Room_lights_cast_shadows_so_players_see_their_own` đỏ vì chưa có `Light_{phòng chính}`. `Interior_walls_leave_doorways_open` xanh từ đầu vì chưa có tường nào.
- Lần chạy đầu sau khi cài đặt, `Prefabs_have_one_collider_per_interior_wall_run` đỏ do lỗi ở chính test: nó đếm cả `InteriorWall{i}Visual`. Đã sửa bộ lọc của test, không sửa code.
- Thêm `RoomMeshBundle.cs`: mesh của sàn, trần, mặt tường, len chân tường và tường trong được gom vào một file `Art/Meshes/Rooms/<khu>_surfaces.asset` mỗi khu (15 file, tổng 9,6 MB). Nếu dùng `MetricBoxMesh.Get` thì mỗi hộp là một file, khoảng 1.500 file. Sinh lại thì mesh con giữ tên và fileID, nên file `.asset` không đổi giữa hai lần chạy.
- Trên mỗi ô cửa vòm có lanh tô `InteriorLintel{i}` (có collider) từ 2,2 m lên tới trần.
- Sàn từng phòng con kéo ra tới mép ô (8 m) ở cạnh giáp tường ngoài, để ngưỡng cửa ngoài không bị hở. `stairs_upper` có lỗ cầu thang nên giữ sàn khối cũ theo theme phòng chính; `stairs_lower` (dốc) không có trần.
- Len chân tường cũ theo 4 cạnh ngoài được thay bằng len theo từng mặt tường (`FaceSkirting{i}`). Mặt cắt hai đầu tường trong và lanh tô dùng giấy tường của phòng chính.
- Tổng 95 đèn ở 15 khu (4–7 mỗi khu), mỗi khu 1 đèn đổ bóng. Đèn phòng chính được tạo trước, nên đèn trần đầu tiên (mà `AtmosphereTests` kiểm) là của phòng chính.
- GREEN: toàn bộ EditMode 505/505. Chạy `CreateRoomPrefabs` lần hai: prefab chỉ đổi fileID (đã so nội dung bỏ fileID), đã trả về. `CreatePlayerAndHouseScene` chỉ đổi fileID ở `GreyboxHouse.unity`, `Player.prefab`, `Survivor.controller`, đã trả về HEAD.
- Kiểm 2 bản chạy (Editor host + build mac):
  - mở hết cửa, 9 khu bị xoay khác 0;
  - NavMesh `PathComplete` tới 162 điểm (tâm từng phòng con và trước từng chỗ chứa). Chỉ tâm `landing` không có mesh, vì đó là lỗ cầu thang; điểm (0, 4, 21) trên `landing` vẫn `PathComplete`;
  - đi xuyên ô cửa vòm ở 6 khu (sảnh, bếp xoay 180°, phòng khách xoay 180°, phòng sách, nhà nguyện, phòng ăn xoay 90°), lần nào cũng đi trọn 4,5 m;
  - boss đuổi từ phòng may, xuống dốc, qua hành lang tây và ô cửa vòm vào phòng chờ của sảnh. Lún vào tường trong tối đa 4 cm (≤ 6 cm). Số lớn nhất là 8,5 cm trên mặt dốc cầu thang, phần này task không đổi;
  - `midnight_rite`: dấu niêm hiện đủ vòng tròn, không bị tường che;
  - FPS bản Development 1920×1080: sảnh 201, tầng trên (phòng may) 201.
- Ảnh: `Builds/t47/t47-arch-*.png` và `Builds/t47/atmos-seal*.png`.

### Task 5: Vỏ phòng kiểu Victoria (#48)

**Files:**
- Create: `tools/blender/build_room_trim.py`, `Assets/Game/Editor/WallTrimDresser.cs`
- Modify: `RoomThemes.cs` (thêm `Panelled`, `Coffered` vào `RoomTheme`, đổi theme sang vai trò mới), `ArtMaterials.cs`, `tools/unity/CreateArtMaterials.cs`, `tools/art/fetch_cc0_textures.py`, `docs/art-credits.md`, `RoomShellDresser.cs`
- Test: `Assets/Game/Tests/EditMode/RoomTrimTests.cs`

**Interfaces:**
- Produces:
  - Vai trò vật liệu mới: `wall_paper_red`, `wall_paper_green`, `wall_paper_navy`, `wall_plaster_stained`.
    - Tìm id ambientCG có hoa văn giấy dán tường tối bằng API v2, từ khoá `Wallpaper`.
    - Không có thì nhuộm màu `Wallpaper002B` và `Plaster007`, ghi rõ trong `art-credits.md`.
  - Model trong `Assets/Game/Art/Models/RoomParts/`:
    - `wainscot_panel` (mô-đun 1 m, cao 1,1 m, dày 0,03 m);
    - `picture_rail`, `crown_molding` (dải 1 m, giãn theo trục X);
    - `arch_frame` (ô 1,2 × 2,2 trong tường 0,15);
    - `ceiling_rosette`, `pendant_lantern`, `coffer_grid` (mô-đun 2 m);
    - `fake_window`, `boarded_window` (1,0 × 1,8 m, dày ≤ 0,12 m, kính vật liệu phát sáng `window_glow`).
  - `WallTrimDresser.Dress(Transform room, RoomPlan plan, DoorMask doors)`:
    - ốp gỗ, nẹp tranh và phào lên mọi `WallFace` của phòng con `Panelled`;
    - phào trần lên mọi mặt;
    - khung vòm ở mọi `Doorway`;
    - trần ô cờ cho phòng con `Coffered`.
  - Trang trí không có collider.

- [x] **Step 1: Viết test thất bại:**
  - `Panelled_faces_are_fully_wainscoted`: tổng bề rộng ốp gỗ trên mỗi mặt = độ dài mặt ± 0,01;
  - `Every_doorway_gets_an_arch_frame`;
  - `Trim_has_no_colliders`;
  - `Arch_frame_leaves_the_opening_clear`: mesh không lấn vào 1,2 × 2,2;
  - `Window_glow_keeps_its_emission`: `RealtimeDirectEmission`, có từ khoá `_EMISSION`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Script Blender (xuất như M5a: `unity_space.py`, `bake_space_transform=True`), tải texture, rồi dresser.
- [x] **Step 4:** Chạy generator theo thứ tự, chạy cả assembly. Mong đợi: PASS. Chụp ảnh lưới model (`*-grid.cs.txt`) và ảnh trong nhà để bạn xem.
- [x] **Step 5:** Commit `feat: dress rooms with victorian panelling, mouldings and arches (Refs #N)`.


**Ghi chú khi làm (#48):**
- ambientCG (API v2, từ khoá `Wallpaper`) chỉ có 6 bộ giấy dán tường sần `Wallpaper001A–C`, `Wallpaper002A–C`, không có hoa văn. Vì vậy `wall_paper_red/green/navy` dùng texture `Wallpaper002B` nhuộm màu, `wall_plaster_stained` dùng `Plaster007` nhuộm vàng ố. Nguồn đã ghi trong `docs/art-credits.md` và `fetch_cc0_textures.py`; không tải lại texture. `window_glow` không có texture: màu tối, phát sáng xanh lạnh, có `RealtimeDirectEmission`.
- Theme: bỏ `Parlour`, thêm `Crimson`, `Moss`, `Midnight` (ốp gỗ, giấy đỏ sẫm / xanh rêu / xanh đen) và `Grand` (giấy đỏ sẫm, trần `wood_dark` ô cờ). `Grand` dùng cho phòng chính của phòng sách, phòng khách, phòng ăn. `Service` đổi sang `wall_plaster_stained`. Sảnh chính, `stair_hall` và `landing` đổi từ `Service` sang `Moss`, cho lối vào có ốp gỗ. Bảng gán màu từng phòng con nằm trong `RoomPlans.*.cs`.
- `WallTrimDresser.Dress` nhận thêm `bool ramp`: khu dốc không có trần nên không đặt phào trần và hoa trần. Nẹp tranh ở độ cao 3 m. Dải trang trí lát bằng mô-đun 1 m, kéo giãn theo trục X cho vừa mặt tường; trần ô cờ là mô-đun 2 m kéo giãn cho vừa `Usable`.
- Đèn trần `ceiling_lamp` đổi thành đèn lồng treo `pendant_lantern`, có hoa trần `ceiling_rosette` ở mọi phòng con không có trần ô cờ. Đã xoá `ceiling_lamp` khỏi `build_room_parts.py` và xoá file FBX. Cửa sổ giả chỉ dựng model ở task này; Task 7 mới đặt vào phòng.
- Test thêm ngoài plan: `Coffered_ceilings_cover_their_area` và 4 test theme. Test theme kiểm rằng phòng giấy dán tường thì có ốp gỗ, phòng gia nhân dùng tường trát ố, chỉ 3 phòng chính có trần ô cờ, và dùng đủ 3 màu.
- RED:
  - `RoomTrimTests` 0/6: 5 đỏ vì assertion (chưa có `Trim`); `Window_glow_keeps_its_emission` đỏ vì `ArgumentException`, do vật liệu chưa có.
  - `RoomThemesTests` 4 đỏ vì assertion; `Wallpapered_themes_are_panelled_and_others_are_not` xanh từ đầu vì chưa có theme giấy dán tường nào.
  - `RoomPrefabPlanTests.Prefabs_light_every_lit_area` đỏ vì chưa có `pendant_lantern`.
  - `AtmosphereTests` lúc đầu xanh mà không kiểm gì, vì bỏ qua khu không tìm thấy đèn. Đã siết lại: chỉ `stairs_lower` được không có đèn treo. Sau khi siết thì đỏ đúng chỗ.
- GREEN: toàn bộ EditMode 519/519. Vật liệu cũ không đổi; mesh gộp của 15 khu cũng không đổi.
- Model (`tools/blender/build_room_trim.py`): nhiều nhất 1.308 tam giác (`boarded_window`); cửa sổ dày 0,115–0,12 m.
- Kiểm 2 bản chạy (build mac 1920×1080): mở hết cửa, bản đồ khớp, chụp 6 khu. FPS sảnh 124 (từ 201 ở #47), tầng trên (phòng may) 173. Vẫn trên mục tiêu 90, nhưng giảm nhiều vì 15 khu có tổng 4.508 mảnh trang trí (1.010 ốp gỗ, 1.010 nẹp tranh, 2.249 phào trần, 79 khung vòm, 72 ô trần, 88 hoa trần); Task 8 đo lại và gộp mesh nếu cần.
- Ảnh: `Builds/t48/t48-trim.png` (lưới model), `Builds/t48/t48-in-*.png` (trong nhà).

### Task 6: Bộ đồ đạc và đồ vụn mới

**Files:**
- Create: `tools/blender/props_victorian.py`, `tools/blender/props_clutter.py`, `Assets/Game/Scripts/Core/PropSizes.cs` (nếu chưa tách ở Task 3)
- Modify: `tools/blender/build_props.py` (gộp module mới), `RoomDressing.cs`
- Test: sửa `RoomDressingTests.Prop_models_match_their_size`; thêm `PropBudgetTests.cs`

**Interfaces:**
- Produces, tên prop dùng trong layout:
  - **Đồ lớn có va chạm:** `sofa`, `wingback_chair`, `grandfather_clock`, `upright_piano`, `bookcase`, `standing_mirror`, `coat_rack`, `washstand`, `vanity`, `toilet`, `rocking_horse`, `dress_form`, `ironing_board`, `shelf_unit`, `crate_stack`, `pedestal_bust`, `potted_palm`, `covered_chair`. `bookcase` rộng 1,2 m, khác `bookshelf` 5,48 m đang có.
  - **Đồ vụn không va chạm:** `book_stack`, `books_row`, `scattered_papers`, `candles`, `candelabra`, `bottles`, `tea_set`, `plate_stack`, `fabric_rolls`, `toy_blocks`, `cobweb`, `broken_frame`, `letters`, `jars`.
  - Kích thước từng món ghi vào `PropSizes` lúc dựng.

- [x] **Step 1: Viết test thất bại:**
  - `New_props_have_models_and_sizes`: mỗi tên trên có FBX và có trong `PropSizes`;
  - `Solid_props_stay_under_10k_triangles`;
  - `Clutter_stays_under_1500_triangles`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL (thiếu FBX).
- [x] **Step 3:** Dựng model, chạy Blender, nhập Unity.
- [x] **Step 4:** Chạy cả assembly. Mong đợi: PASS. Chụp ảnh lưới model gửi bạn.
- [x] **Step 5:** Commit `feat: add victorian furniture and clutter models (Refs #N)`.

**Ghi chú khi làm (#49):**
- `PropSizes.cs` tách mới ở task này: bảng kích thước 19 món cũ chuyển từ `RoomDressing` sang, `RoomDressing.Size` gọi `PropSizes.Of`. Thêm tập `Clutter` và `IsClutter` cho Task 7 bỏ va chạm đồ vụn. `Prop_models_match_their_size` giờ duyệt mọi tên trong `PropSizes`, nên cả 32 món mới cũng bị kiểm kích thước, đáy và tâm.
- Model chia 3 file cho dưới 200 dòng: `props_victorian.py` (10 món phòng khách, sách, hành lang), `props_household.py` (8 món phòng tắm, ngủ, kho; tách thêm ngoài plan), `props_clutter.py` (14 đồ vụn). `build_props.py` gộp `MODELS` của cả ba. Mạng nhện dựng bằng bmesh, mặt trước và sau dùng đỉnh riêng (dùng chung đỉnh thì Blender báo mặt đã tồn tại).
- Kích thước ghi vào `PropSizes` lấy theo bounds đo trong Unity, nên vài món lệch so với dự tính: `standing_mirror` rộng 0,71, `ironing_board` cao 0,86, `crate_stack` sâu 0,71, `books_row` rộng 0,58, `letters` sâu 0,37.
- RED: `PropBudgetTests` 1 xanh, 2 đỏ vì assertion ("sofa has no size"; tập đồ vụn không khớp). `Solid_props_stay_under_10k_triangles` xanh ngay từ đầu, vì nó kiểm cả 19 món cũ và `bookshelf` 5,48 m vẫn dưới 10k.
- GREEN: `PropBudgetTests` 3/3, `RoomDressingTests` 12/12, toàn bộ EditMode 522/522.
- Số tam giác: đồ lớn nhiều nhất 2.312 (`potted_palm`), `bookcase` 2.292; đồ vụn nhiều nhất 1.036 (`tea_set`). FBX của prop cũ không bị xuất lại.
- Không kiểm 2 bản chạy: task này chưa đặt món mới vào prefab hay scene nào (Task 7 mới đặt), giống #44.
- Ảnh: `Builds/t49/t49-props.png` (lưới 32 model).

### Task 7: Bày lại 15 khu cho chật và nhiều đồ

**Files:**
- Modify: `RoomDressingLayouts.cs`, tách thành `RoomDressingLayouts.Ground.cs`, `.Upper.cs`, `.Both.cs`; `RoomContainerLayouts.cs`
- Test: sửa `RoomContainersTests.Counts_match_design`; thêm `Every_area_is_furnished`, `Rooms_meet_prop_density` trong `RoomDressingTests`

**Interfaces:**
- Consumes: prop Task 6, `In(...)` Task 3. Cửa sổ là prop `fake_window`/`boarded_window` gắn tường, cao 0,9 m, không solid.

- [x] **Step 1: Sửa test cho thất bại:**
  - `Counts_match_design` với số mới:

    | khu | số chỗ chứa |
    |---|---|
    | `kitchen`, `library`, `pantry` | 12 |
    | `study`, `sewing_room`, `bedroom` | 10 |
    | `dining_room`, `nursery`, `parlor` | 8 |
    | `bathroom`, `hall`, `gallery` | 6 |
    | `chapel` | 5 |
    | `stairs_lower`, `stairs_upper` | 3 |

  - `Rooms_meet_prop_density`: mỗi khu ≥ 40 món.
  - `Every_area_is_furnished`: phòng con ≥ 6 m² có ≥ 3 món; nhỏ hơn có ≥ 1.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Viết layout cho cả 15 khu. Mọi luật cũ phải tiếp tục xanh: lối cửa, tâm khu, cầu thang, xuyên tường, khe kẹt, che chỗ chứa, mặt trước chỗ chứa.
- [x] **Step 4:** Chạy generator, chạy cả assembly. Mong đợi: PASS.
- [x] **Step 5: Kiểm 2 bản chạy:**
  - Lặp lại kiểm NavMesh và boss của Task 4.
  - Mở thử 1 chỗ chứa ở mỗi khu Item/Omen.
  - Chụp ảnh 15 khu gửi bạn.
- [x] **Step 6:** Commit `feat: furnish every sub-room densely (Refs #N)`.

**Ghi chú khi làm (#50):**
- Không viết tay toạ độ cho khoảng 800 món: thêm bộ xếp `RoomFurnisher` (API) và `RoomFurnisherSpace` (luật chỗ trống). Layout mỗi khu khai báo theo phòng con:
  - `Row` rải đều đồ dọc một bức tường; `RowFromEnd` xếp liền nhau từ cuối tường. Viết `"base+top+top"` để đặt đồ vụn lên mặt đồ lớn.
  - `Painting`, `Window` treo lên tường. `Scatter` rải đồ vụn trên sàn, ưu tiên sát tường. `Webs` đặt mạng nhện ở góc trần.
  - Đồ cũ giữ nguyên toạ độ, thêm bằng `Add` trước, nên bộ xếp tránh được chúng.
- Luật của bộ xếp, chặt hơn test:
  - Luôn chừa cả 4 lối cửa ngoài, vì Core không biết khu nào có cửa nào; mặt cửa chỉ có trong asset catalog.
  - Chừa lối vòm sâu 1 m. Chỗ hai phòng con thông nhau không có tường thì chỉ chừa sàn, đồ treo cao vẫn được đặt.
  - Chừa 0,8 m trước mặt mỗi chỗ chứa. Khe kẹt 0,6–1 m thì loại luôn, không xét có tường đứng giữa hay không.
- Món nào không tìm được chỗ thì vào `RoomDressing.Unplaced`. Test `Every_requested_prop_finds_a_place` bắt lỗi này, nên layout không lặng lẽ mất đồ.
- Cửa sổ chuyển thành prop: dời `fake_window`/`boarded_window` từ `build_room_trim.py` sang `props_windows.py`, dựng lại với tâm nằm giữa chiều sâu, xuất vào `Props`, thêm vào `PropSizes`. Cửa sổ treo ở độ cao 0,9 m, cách mặt tường 0,05 m để kính nằm trước tấm ốp gỗ.
- Đồ đặt trên mặt mà sâu hơn đế (cuộn vải, giấy trên kệ 0,4 m) thì đẩy ra phía trước, để mép sau thẳng với mép sau của đế.
- Số liệu: 803 món (khu ít nhất 42), gồm 303 món có va chạm, 378 đồ vụn, 66 cửa sổ, 135 mạng nhện. Chỗ chứa từ 68 lên 119, thêm vào cuối danh sách của từng khu nên chỉ số chỗ chứa cũ không đổi. Tủ treo mới ở `water_closet` dời sang `along 1.4` để khỏi đè tranh cũ.
- Test thêm ngoài plan: `Every_requested_prop_finds_a_place`, `Clutter_has_no_collider`, `Windows_hang_on_outer_walls`. `RoomTrimTests.Window_glow_keeps_its_emission` giờ đọc cửa sổ từ thư mục `Props`.
- RED:
  - `RoomDensityTests` 3 đỏ vì assertion (mật độ, phòng con trống, 0 cửa sổ). `Every_requested_prop_finds_a_place` và `Clutter_has_no_collider` xanh từ đầu vì chưa có gì để kiểm.
  - `RoomContainersTests` 16 đỏ vì số chỗ chứa.
  - `RoomTrimTests.Window_glow_keeps_its_emission` đỏ vì chưa có model trong `Props`.
- Lỗi gặp khi làm: đồ trên mặt nhô qua tường (`No_prop_crosses_an_interior_wall`, `No_prop_blocks_doors_center_or_stairs`). Đã sửa bằng cách đẩy món ra phía trước như trên.
- GREEN: toàn bộ EditMode 527/527.
- Kiểm 2 bản chạy (2 lần dựng nhà với bố cục khác nhau):
  - NavMesh có đường đi tới 213/214 đích (tâm phòng con và trước mặt chỗ chứa); đích còn lại là tâm `landing`, chính là lỗ cầu thang, giống #47.
  - Nhắm trúng 119/119 chỗ chứa. Mở thử 5 loại chỗ chứa và 1 chỗ chứa ở mỗi khu Item/Omen (8 khu); host và client khớp nhau.
  - Boss đuổi kịp người chơi cả 2 lần. Độ lấn lớn nhất vào đồ đạc 2 cm (giường), vào tường trong 5 cm. Riêng lần đầu lên 16 cm ở khung lối vòm (-5,4; -1,6) của hall: boss rộng (bán kính 0,7) hơn lối vòm 1,2 m, còn NavMesh dựng cho bán kính 0,35. Việc này không do đồ mới gây ra; để Task 8/playtest xem lại.
- Chưa đạt về cảm giác: phòng chính vẫn còn sàn trống lớn, vì giữ vòng tròn trống 2,5 m ở tâm khu và chừa 4 lối cửa. Kính `window_glow` trông khá sáng trong cảnh tối; Task 8 chỉnh.
- Ảnh: `Builds/t50/t50-rooms.png` (lưới 15 khu), `Builds/t50/t50-<khu>.png`.

### Task 8: Ánh sáng, không khí và đo FPS

**Files:**
- Modify: `AreaLightBuilder.cs`, `tools/unity/CreateAtmosphere.cs`, `RoomShellDresser.cs` (hạt bụi)
- Test: sửa `AtmosphereTests.cs`; thêm `Dust_floats_only_in_the_main_area`

**Interfaces:** Hạt bụi là `ParticleSystem` tên `Dust`:
- đặt ở tâm phòng chính, hộp phát 5 × 3 × 5 m;
- tối đa 60 hạt, không đổ bóng, không va chạm.

- [x] **Step 1: Sửa test cho thất bại:**
  - ambient mới `(0.02, 0.022, 0.03)`;
  - sương mù tuyến tính 3–18 m (nhà chật, nhìn không xa);
  - mỗi prefab có đúng 1 `Dust` nằm trong `Usable(Main)`.
- [x] **Step 2:** Chạy. Mong đợi: FAIL.
- [x] **Step 3:** Cài đặt. Chỉnh cường độ đèn phụ trong khoảng 1,5–3 cho đến khi ảnh chụp có vùng tối giữa các phòng con mà vẫn thấy lối đi. Ghi giá trị cuối vào "Ghi chú khi làm".
- [x] **Step 4:** Chạy cả assembly. Mong đợi: PASS.
- [x] **Step 5: Đo FPS** bản build Development 1920×1080, không khoá FPS (`test-atmos.py fps`), ở sảnh và phòng tầng trên. Cần ≥ 90; khung tệ nhất ghi lại.

  Nếu dưới 90, thử lần lượt:
  1. gộp mesh đồ vụn theo khu (`StaticBatchingUtility.Combine`);
  2. giảm tầm đèn phụ;
  3. tắt bóng của đèn phòng chính ở khu không có người (để sau nếu cần).
- [x] **Step 6:** Commit `feat: darken the house and add dust to main rooms (Refs #N)`.

**Ghi chú khi làm (#51):**
- Làm trong milestone 8, xem [Nhà ma chi tiết](2026-12-21-haunted-art-fidelity.md): ánh sáng và không khí ở #60, đo FPS toàn nhà ở #65.
- **Giá trị cuối:** ambient (0.02, 0.022, 0.03), sương mù tuyến tính 3–18 m, mỗi khu một `Dust` (tối đa 60 hạt) trong `Usable(Main)`, đèn phụ 2.5.
- **FPS** (Development, 1920 × 1080): cả 15 khu đạt 131–191; sảnh 131, tầng trên 138–191. Không cần bước giảm tải nào.
- Mỗi khu có một khung hình giật 48–83 ms; chưa rõ nguyên nhân.

### Task 9: Kiểm tổng và cập nhật tài liệu

**Files:**
- Modify: `docs/superpowers/plans/2026-12-17-demo-roadmap.md` (thêm dòng "Nhà chật" giữa M5a và M5b), `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md` mục 5.1 (thêm một dòng: khu chia phòng con, link tới thiết kế này), `docs/art-credits.md`

- [x] **Step 1:** Chạy cả assembly. Mong đợi: PASS, ghi số test.
- [x] **Step 2:** Build, chơi 2 bản một ván trọn từ khám phá đến hết Haunt bằng `walls_hunger` (boss), rồi một ván `midnight_rite` (dấu niêm). Không kẹt, không xuyên tường; chỗ chứa mở được.
- [x] **Step 3:** Cập nhật tài liệu, tick mọi task, commit `docs: record the cramped victorian house milestone (Refs #N)`.

**Ghi chú khi làm (#52):**
- **Test:** 876/876 EditMode.
- **Build:** dùng bản build của commit 85040cb (826 MB); từ đó tới giờ không đổi code.
- **Haunt:** ván `walls_hunger` và ván `midnight_rite` đã chơi trọn trong #65; cả hai kết thúc với phe người sống sót thắng, kết quả hiện ở cả host lẫn client.
- **Không kẹt:** nav 134/134 điểm đi tới được.
- **Không xuyên tường:** boss lún sâu nhất 5.9 cm, ở dốc cầu thang (#63).
- **Chỗ chứa mở được:** trên 2 bản, mở mỗi loại một cái (rương, ngăn kéo, thùng gỗ, tủ áo, tủ chạn). Host và client cùng thấy `open=True` và cùng góc nắp. Nhắm trúng 119/119 chỗ chứa.
- **Tài liệu:** roadmap đánh dấu M7 xong; mục 5.1 thiết kế chính thêm dòng khu chia phòng con; `art-credits.md` đã đủ từ milestone 8.

Playtest #43 nên chạy sau Task 9, để nhóm bạn chơi trên căn nhà mới.
