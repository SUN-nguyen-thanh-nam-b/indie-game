# Nhà tối, đèn pin, boss xuyên đồ, nhà bừa bộn (milestone 9): Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Nhà gần như tối hẳn, chỉ 5 khu còn điểm sáng chập chờn. Mỗi người chơi có đèn pin (F). Boss lọt cửa và đi xuyên đồ. Thêm 16 loại đồ (đất, cát, bao tải, đổ nát, đồ đổ ngã) và lớp bừa bộn ở mọi khu.

**Kiến trúc:**
- **Đèn:** `AreaLightBuilder` không tạo `Light` nữa, chỉ tạo điểm treo đèn (`LampMount_<area>`), và `RoomShellDresser` treo đèn ở đó như cũ.
  - Điểm sáng là dữ liệu thuần trong `Game.Core` (`LandmarkLights`).
  - `LandmarkLightBuilder` (Editor) đặt một `Light` lên đèn dầu hoặc nến của khu.
- **Đèn pin:** `PlayerFlashlight` (NetworkBehaviour, người sở hữu ghi `IsOn`) và `PlayerLookSync` (đồng bộ pitch của `Eyes`). Luật thuần nằm trong `FlashlightRules` (Core).
- **NavMesh:** va chạm của đồ và chỗ chứa nằm trên layer `Props` (layer 8). `HouseNavMesh` bỏ layer này khi gom nguồn dựng.
- **Bừa bộn:** bước DSL mới `RoomFurnisher.Mess(area)` gọi `RoomMess.Dress`, giống `Decay`. Đồ mới dựng trong Blender (`props_mess.py`).

**Công nghệ:** Unity 6000.7.1f1, URP 17.7, NGO, Input System, Blender 5.3.1.

**Thiết kế:** `docs/superpowers/specs/2026-12-22-dark-house-flashlight-design.md`, đọc hết.

## Ràng buộc chung

- **Không đổi:**
  - `RoomPlans` (mặt bằng);
  - `RoomContainerLayouts` (119 chỗ chứa);
  - luật lối cửa, vùng trống tâm khu 2,5 m;
  - luật chơi, Haunt, voice;
  - hậu kỳ (vignette 0,35, grain 0,25, saturation −20);
  - sương mù 3–18 m.
- **Đồ mới:**
  - Cao < 0,3 m thì thuộc nhóm `clutter`: không va chạm, tính là đồ thật.
  - Cao hơn thì là `solid`.
  - Không máu, không đồ sau khoảng năm 1900, không nội dung Betrayal hay Invokyr.
  - Tự dựng thì ghi một dòng "self-made" trong `docs/art-credits.md`.
- **Ngưỡng cuối:**
  - ≥ 80 món thật mỗi phòng;
  - ≥ 140 loại đồ thật;
  - `Mess` ≥ 20 món mỗi phòng, phòng nặng (`pantry`, `kitchen`, `bathroom`, `nursery`) ≥ 30;
  - `RoomDressing.Unplaced` rỗng;
  - ≥ 90 FPS ở mọi khu (build Development 1920×1080, Apple M4, không khoá FPS, mở hết cửa, trung bình 10 s).
- **Quy ước:**
  - tài liệu tiếng Việt; code, tên file, commit tiếng Anh;
  - file code < 200 dòng;
  - chữ UI đi qua bảng Localization "UI".
- **Lệnh** (chạy trong `~/Projects/indie-game`):
  - Biên dịch: `unity recompile .`, rồi `unity command console get | grep -o 'error CS[^"]*'`.
  - Test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly > out.txt`.
  - Generator: `unity command script run --wait --file tools/unity/<X>.cs --entry <X>.Run`. Thứ tự: `CreateArtMaterials` → `CreatePolyHavenMaterials` → `CreateRoomPrefabs` → `CreatePlayerAndHouseScene` / `CreateMonsterPrefabs` / `CreateAtmosphere` tuỳ task.
  - Trước commit: `git checkout -- ProjectSettings/ProjectSettings.asset Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, trả về HEAD `ShadeBody`/`BossBody.mat` nếu chỉ đổi rác. Không add `ProjectSettings/Packages/com.unity.dedicated-server/` và `com.unity.services.core/`.
- **Mỗi task xong:**
  - toàn bộ test xanh;
  - kiểm 2 bản chạy bằng các script trong scratchpad (`test-house-hd.sh`, `test-furnish.py nav|aim|open`: `complete=134`, `aimed 119`);
  - tick task kèm "Ghi chú khi làm";
  - commit "Refs #N".
  - Build và đo FPS: bắt buộc ở Task 6; ở task khác chỉ khi task ghi rõ.

## Điểm cần soi kỹ khi review

1. **Khe đi lại ở cửa bị voxel lấp** (1,2 − 2 × 0,45 = 0,3 m), boss đứng kẹt ngoài cửa. Test: Task 1 `Nav_mesh_crosses_every_open_door`.
2. **Đồ hoặc chỗ chứa còn nằm ngoài layer `Props`** nên vẫn cắt NavMesh, boss đi vòng như cũ. Test: Task 1 `Props_and_containers_sit_on_the_props_layer`.
3. **Ma vẫn bật được đèn pin, hoặc đèn vẫn sáng sau khi chết.** Test: Task 3 `Ghosts_cannot_use_the_flashlight`, cộng kiểm 2 máy ở Task 6.
4. **Đèn của người khác đổ bóng** (tụt FPS khi đủ 5 người), hoặc đèn của mình không đổ bóng. Test: Task 3 `Only_the_owner_flashlight_casts_shadows`.
5. **Vụn `Mess` lấn lối cửa hoặc có collider.** Test: Task 5 `Mess_keeps_lanes_and_has_no_collider`.

---

### Task 1: Boss lọt cửa, NavMesh bỏ qua đồ (#70)

**Files:**
- Modify: `tools/unity/CreateMonsterPrefabs.cs:35` (bán kính 0,7 → 0,45; thu `BossBody` theo tỉ lệ 0,45 / 0,7 trên trục X và Z)
- Modify: `Assets/Game/Scripts/Haunt/HouseNavMesh.cs`
- Modify: `Assets/Game/Editor/RoomPropPlacer.cs`, `Assets/Game/Editor/ContainerBuilder.cs` (đặt layer `Props`)
- Modify: `ProjectSettings/TagManager.asset` (layer 8 = `Props`)
- Create: `Assets/Game/Tests/EditMode/BossPassageTests.cs`

**Interfaces:**
- Produces:
  - `HouseNavMesh.AgentRadius = 0.45f`;
  - `HouseNavMesh.VoxelSize = 0.05f`;
  - `public static NavMeshBuildSettings HouseNavMesh.BuildSettings()`;
  - `public static int HouseNavMesh.SourceMask` (mọi layer trừ `Props`);
  - `public const string PropLayers.Props = "Props"` trong `Game.Core`.

- [x] **Bước 1: Viết test đỏ** trong `BossPassageTests`:
  - `Boss_hitbox_fits_a_door`: capsule của `Boss.prefab` có `radius * 2 <= HouseGrid.DoorWidth - 0.3f` và `height <= HouseGrid.DoorHeight - 0.2f`. Bounds của renderer `BossBody` theo X/Z ≤ `2 * radius + 0.1f`.
  - `Nav_mesh_fits_the_boss`: `HouseNavMesh.AgentRadius >= radius của boss`; `BuildSettings().overrideVoxelSize` là true, `voxelSize == 0.05f`.
  - `Props_and_containers_sit_on_the_props_layer`: với mọi room prefab trong `RoomCatalog`, mọi `Collider` nằm dưới holder `Props` hoặc dưới một chỗ chứa có `gameObject.layer == LayerMask.NameToLayer("Props")`. Collider của vỏ khu (tường, sàn, khung cửa, cầu thang) không ở layer đó.
  - `Nav_mesh_crosses_every_open_door` (TestCaseSource theo 15 room id):
    - Instantiate prefab ở gốc toạ độ.
    - `NavMeshBuilder.CollectSources(root, HouseNavMesh.SourceMask, PhysicsColliders, …)`, dựng bằng `BuildSettings()`.
    - Với mỗi cạnh có cửa, `NavMesh.CalculatePath` từ tâm khu chính tới điểm cách tâm cửa 0,5 m vào trong phải ra `PathComplete`.
    - Riêng `stairs_*`: lấy điểm đầu và cuối dốc thay cho tâm.
- [x] **Bước 2: Chạy test, phải đỏ** trên assertion (bán kính 0,7; collider đang ở layer Default).
- [x] **Bước 3: Làm:**
  - Thêm layer 8 `Props`. `RoomPropPlacer` và `ContainerBuilder` gán layer cho mọi object có collider của đồ và chỗ chứa.
  - `HouseNavMesh`: dùng `SourceMask`, `AgentRadius` 0,45 và voxel 0,05.
  - `CreateMonsterPrefabs`: boss 0,45.
  - `DoorView.blocker` giữ layer cũ (cửa đóng vẫn chặn NavMesh).
  - Chạy lại `CreateRoomPrefabs` và `CreateMonsterPrefabs`.
- [x] **Bước 4: Chạy toàn bộ test, phải xanh.** Rồi kiểm 2 máy:
  - `test-furnish.py nav` ra `complete=134`.
  - `boss46.py`: boss qua ít nhất 3 cửa, lẹm khung cửa ≤ 0,05 m, và đi thẳng qua ít nhất 1 món đồ có collider (log vị trí trùng hộp va chạm).
- [x] **Bước 5: Commit** `feat: boss fits doorways and walks through props` (Refs #70).

**Ghi chú khi làm (#70):**
- Boss: capsule 0,45 m, agent 0,45 m. Khối hình rộng 1,04 m nên generator thu theo X/Z cho vừa 0,9 m (Shade 0,704 m → thu 0,7 %).
- Test `Nav_mesh_runs_under_props` chỉ xét đồ có tâm cách tường khu ≥ 0,6 m: đồ sát tường có tâm trong bán kính agent nên không bao giờ nằm trên NavMesh. Với mask cũ, test đỏ (ghế, bàn, thùng của parlor, kitchen…).
- `Nav_mesh_crosses_every_open_door` xanh ngay từ đầu với 0,35 m; giữ làm chốt chặn sau khi tăng lên 0,45 m và voxel 0,05.
- Dựng lại NavMesh cả nhà lúc chạy: 15 ms lần đầu, 1 ms các lần sau.
- 2 máy: `complete=134`, `aimed 119`. Boss đi qua 4 ô (3 cửa, có cầu thang), lẹm khung cửa 0 cm. Lẹm lớn nhất 12 cm ở dốc cầu thang: hộp đo phẳng nằm trên mặt dốc, không phải cửa. Đường NavMesh đi thẳng qua bàn ăn, giường, tủ, thùng, tượng (6/12 món thử; 6 món còn lại có điểm đầu/cuối rơi sang phòng con bên kia tường).
- Test: 909/909.

### Task 2: Nhà tối, 5 điểm sáng chập chờn (#71)

**Files:**
- Modify: `Assets/Game/Editor/AreaLightBuilder.cs` → đổi tên thành `LampMountBuilder.cs` (chỉ tạo `LampMount_<area>`, giữ `MinLitArea`, độ cao treo như cũ)
- Modify: `Assets/Game/Editor/RoomShellDresser.cs:70-79` (treo đèn ở mọi `LampMount_*`; khu chính của phòng có trong `MainLamps` thì treo đèn chùm)
- Create: `Assets/Game/Scripts/Core/LandmarkLights.cs`, `Assets/Game/Editor/LandmarkLightBuilder.cs`, `Assets/Game/Scripts/House/LightFlicker.cs`
- Modify: `tools/unity/CreateAtmosphere.cs:23` (ánh sáng nền `(0.006f, 0.007f, 0.01f)`)
- Modify: `Assets/Game/Tests/EditMode/AtmosphereTests.cs`
- Modify (nếu khu chưa có đèn dầu/nến ở khu chính): `RoomDressingLayouts.*.cs`

**Interfaces:**
- Produces:
  - `LandmarkLights.Rooms`: `IReadOnlyList<string>` = `hall, kitchen, chapel, library, bedroom`;
  - `LandmarkLights.Sources`: `{ "wooden_lantern_01", "candles", "candles_b", "candles_c" }`;
  - hằng `Kelvin = 2000f`, `Intensity = 1.5f`, `Range = 5f`, `MinFlicker = 0.6f`;
  - `static float LandmarkLights.Flicker(float noise01)`, trả `Mathf.Lerp(MinFlicker, 1f, Mathf.Clamp01(noise01))`;
  - `static PropPlacement? LandmarkLights.Anchor(string roomId)`: món nguồn đầu tiên trong `RoomDressing.For(roomId)` nằm trong usable rect của `plan.Main`; null nếu không có.

- [x] **Bước 1: Viết test đỏ** (thay `Each_room_has_one_warm_shadowed_light_hanging_in_its_lamp` và `Grand_rooms_hang_their_main_light_in_a_chandelier`):
  - `Only_landmark_rooms_have_a_light` (TestCaseSource 15 phòng):
    - Phòng trong `LandmarkLights.Rooms` có đúng 1 `Light`: Point, 2000 K, intensity 1,5, range 5, `shadows == None`, có `LightFlicker`.
    - Phòng khác có 0 `Light`.
  - `Landmark_light_sits_on_its_lantern`:
    - `Anchor(roomId)` khác null.
    - Light cách tâm món nguồn theo XZ < 0,05 m, và cao hơn đáy món trong khoảng `[0; size.y + 0.1]`.
  - `Every_area_still_hangs_a_dark_lamp`:
    - Số `pendant_lantern*` + `chandelier_02` của mỗi phòng bằng số khu có usable ≥ `MinLitArea` (`stairs_lower` = 0).
    - Phòng trong `MainLamps` có đúng 1 `chandelier_02` treo ở `HouseGrid.RoomHeight`.
  - `Flicker_stays_between_sixty_and_full`: `Flicker(-1)=0.6`, `Flicker(0)=0.6`, `Flicker(0.5)=0.8`, `Flicker(2)=1`.
  - `House_scene_is_darker_with_close_fog`: ánh sáng nền là `{r: 0.006, g: 0.007, b: 0.01, a: 1}`.
- [x] **Bước 2: Chạy test, phải đỏ.**
- [x] **Bước 3: Làm:**
  - `LightFlicker` (MonoBehaviour, chỉ chạy trên máy mình): `intensity = baseIntensity * Flicker(Mathf.PerlinNoise(Time.time * 3f, seed))`. Seed theo vị trí.
  - Chạy `CreateAtmosphere` và `CreateRoomPrefabs`.
- [x] **Bước 4: Test xanh. Chụp ảnh:** `shots64.py` (tạm bật một đèn spot ở camera chụp, cho tới khi Task 3 xong) và một ảnh không đèn ở hall để thấy điểm sáng.
- [x] **Bước 5: Commit** `feat: dark house with five flickering landmark lights` (Refs #71).

**Ghi chú khi làm (#71):**
- Nguồn sáng thêm `stove` (bếp) và `floor_lamp` (thư viện), vì khu chính của hai khu này không có đèn dầu hay nến. Hai món này khớp đúng lý do trong thiết kế ("bếp lò còn hơi lửa", "đèn dầu bàn đọc"). Nhà nguyện dùng nến dưới sàn của khu `nave`, vì bàn thờ nằm ở `side_chapel` chứ không ở khu chính.
- Bỏ 6 test cũ dựa trên đèn từng khu: `Prefabs_light_every_lit_area`, `Only_the_main_light_casts_shadows`, `Side_lights_stay_dim`, `Room_lights_cast_shadows_so_players_see_their_own`, `Each_room_has_one_warm_shadowed_light_hanging_in_its_lamp`, `Grand_rooms_hang_their_main_light_in_a_chandelier`. Thay bằng `DarkHouseLightingTests`. Bóng của chính mình sẽ do đèn pin đổ (Task 3).
- `WallTrimDresser` đặt hoa trần theo `LampMount_*` thay cho `Light_*`.
- Cửa sổ giả vẫn phát ánh xanh như ánh trăng. Em giữ lại vì giúp định hướng.
- Test: 934/934. 2 máy: `complete=134`, `aimed 119`.
- Ảnh: `Builds/t-m9/t71-landmarks.png` (5 khu, mỗi khu 4 hướng, không đèn pin) và `Builds/t-m9/t71-torch.png` (15 khu, đèn pin tạm cường độ 6).

### Task 3: Đèn pin (#72)

**Files:**
- Modify: `Assets/Game/Input/GameControls.inputactions` (action `Flashlight`, Button, `<Keyboard>/f`)
- Create: `Assets/Game/Scripts/Core/FlashlightRules.cs`, `Assets/Game/Scripts/Player/PlayerFlashlight.cs`, `Assets/Game/Scripts/Player/PlayerLookSync.cs`
- Modify: `Assets/Game/Scripts/Player/FirstPersonController.cs` (ghi pitch cho `PlayerLookSync`)
- Modify: `tools/unity/CreatePlayerAndHouseScene.cs` (dưới `Eyes`: `Flashlight` (Spot) và `Aura` (Point); thêm 2 component)
- Modify: HUD: label `flashlight-hint` trong UXML của `WalkieHud`, hiện khi còn sống, ẩn khi là ma
- Modify: bảng Localization "UI": key `hud.flashlight` = "F: đèn pin" / "F: flashlight"
- Create: `Assets/Game/Tests/EditMode/FlashlightTests.cs`

**Interfaces:**
- Produces:
  - `FlashlightRules`:
    - `const float Range = 15f, OuterAngle = 55f, InnerAngle = 30f, Kelvin = 4000f, AuraRange = 3f, AuraIntensity = 0.3f, PitchStep = 2f`;
    - `static bool CanShine(bool wantsOn, bool isGhost) => wantsOn && !isGhost`;
    - `static LightShadows Shadows(bool isOwner)` (owner → Soft, còn lại → None);
    - `static bool ShouldSendPitch(float sent, float now)`, true khi `|now − sent| > PitchStep`.
  - `PlayerFlashlight`:
    - `NetworkVariable<bool> IsOn` (mặc định true, chủ sở hữu ghi);
    - bấm F thì đảo `IsOn`;
    - `light.enabled = CanShine(IsOn.Value, life.IsGhost.Value)` trên mọi máy;
    - Aura chỉ bật trên máy chủ sở hữu.
  - `PlayerLookSync`:
    - `NetworkVariable<float> Pitch` (chủ sở hữu ghi khi `ShouldSendPitch`);
    - máy khác đặt `Eyes.localRotation = Euler(Pitch, 0, 0)`.

- [x] **Bước 1: Viết test đỏ:**
  - `Flashlight_is_bound_to_F`: action `Player/Flashlight` tồn tại, binding `<Keyboard>/f`.
  - `Player_prefab_carries_a_flashlight`:
    - `Flashlight` là con của `Eyes`, Spot, range 15, spotAngle 55, innerSpotAngle 30, 4000 K.
    - `Aura` là Point, range 3, intensity 0,3, `shadows == None`.
    - Có `PlayerFlashlight`, `PlayerLookSync`.
  - `Ghosts_cannot_use_the_flashlight`: `CanShine(true,false)` true; `CanShine(true,true)` false; `CanShine(false,false)` false.
  - `Only_the_owner_flashlight_casts_shadows`: `Shadows(true) == Soft`, `Shadows(false) == None`.
  - `Pitch_is_sent_past_two_degrees`: `(0, 1.9)` false; `(0, 2.1)` true; `(10, 7.5)` true.
  - `LocalizationCoverageTests` tự bắt `hud.flashlight` nếu thiếu tiếng nào. Thêm key vào danh sách mà test đó đọc, nếu test có danh sách.
- [x] **Bước 2: Chạy test, phải đỏ.**
- [x] **Bước 3: Làm.** Bỏ đèn spot tạm ở script chụp của Task 2. Chỉnh `intensity` của Flashlight bằng ảnh: tường cách 5 m nhìn rõ, không cháy trắng. Ghi số chốt vào hằng `FlashlightRules.Intensity` và vào test.
- [x] **Bước 4: Test xanh. Kiểm 2 máy:**
  - Host bấm F, client thấy đèn của host tắt rồi bật lại.
  - Host nhìn lên trần, client thấy luồng sáng chĩa lên.
  - Thành ma thì đèn tắt và F không bật lại được.
  - `test-furnish.py aim` ra `aimed 119`.
- [x] **Bước 5: Commit** `feat: player flashlight synced across clients` (Refs #72).

**Ghi chú khi làm (#72):**
- `FlashlightRules.Intensity = 5`, chốt theo ảnh `Builds/t-m9/t72-flashlight.png`: tường cách khoảng 5 m nhìn rõ, tường sát mặt không cháy trắng.
- `PlayerLookSync` đọc pitch từ `Eyes` trên máy chủ nhân vật, không sửa `FirstPersonController` (khác plan). Kết quả như nhau, ít đụng code hơn.
- Phần dựng đèn tách ra `Game.Editor.PlayerFlashlightBuilder`, để `CreatePlayerAndHouseScene` giữ dưới 200 dòng. `Game.Editor` thêm tham chiếu `Game.Player`, test assembly thêm `Unity.InputSystem`.
- Gợi ý `hud.flashlight` ("F: đèn pin" / "F: flashlight") nằm ở góc dưới trái, cách lề 320 px (cạnh dòng bộ đàm), do `FlashlightHud` hiện khi còn sống, ẩn khi là ma.
- 2 máy (`m9/torch72.py`, bấm phím F thật qua Input System):
  - Host bấm F thì client thấy đèn của host tắt, bấm lại thì sáng.
  - Host ngẩng −60° thì client thấy `Eyes` của host ở −60°.
  - Host thành ma thì đèn tắt, F không bật lại được.
  - Đèn của mình đổ bóng `Soft`, đèn người khác `None`. Aura chỉ bật trên máy mình.
- `complete=134`, `aimed 119`. Test: 940/940.

### Task 4: 16 loại đồ mới: đất, cát, bao tải, đổ nát, đồ đổ ngã (#73)

**Files:**
- Create: `tools/blender/props_mess.py` (theo mẫu `props_overgrowth.py`: vertex color mòn, vật liệu role, xuất FBX vào thư mục Props)
- Modify: `Assets/Game/Scripts/Core/PropSizes.cs` (kích thước, nhóm), `docs/art-credits.md`
- Modify: `Assets/Game/Tests/EditMode/PropBudgetTests.cs` (`Real_prop_types_reach_140`)
- Create: `Assets/Game/Tests/EditMode/MessPropsTests.cs`

**Interfaces:**
- Produces: tên đồ và nhóm.
  - **`clutter`** (cao < 0,3 m):
    - `dirt_pile`, `sand_pile`, `dirt_patch`, `coal_spill`;
    - `sack_torn` (bao rách nằm bẹp, hạt vãi ra; cao < 0,3 m nên theo luật chung là clutter);
    - `plaster_chunks`, `broken_planks`, `broken_crockery`, `dead_leaves`, `frame_fallen`.
  - **`solid`**:
    - `sack_full`, `sack_slumped`, `sack_stack`;
    - `rubble_pile` (cao > 0,3 m);
    - `fallen_beam`;
    - `chair_toppled`: mô hình ghế có sẵn xoay nằm nghiêng và xuất thành model riêng. Builder chọn ghế gốc và ghi tên ghế vào ghi chú.
  - Hai món đổ ngã (`chair_toppled`, `frame_fallen`) thay cho "xoay món có sẵn" trong thiết kế, vì `PropPlacement` chỉ có yaw.

- [x] **Bước 1: Viết test đỏ** (`MessPropsTests`):
  - `Mess_props_are_known` (TestCase cho 16 tên): `PropSizes.Has`, FBX tồn tại ở `RoomPropPlacer.Folder`.
  - `Low_mess_is_clutter_and_tall_mess_is_solid`: `size.y < 0.3f` ⇔ `IsClutter`; còn lại không clutter, không dressing.
  - `Mess_props_are_credited`: mỗi tên có một dòng trong `docs/art-credits.md`.
  - `Real_prop_types_reach_140`.
  - Các test sẵn có về trần tam giác, vertex color và quy ước model (đáy y=0, lưng −Z) phải chạy được trên đồ mới. Nếu chúng chỉ duyệt danh sách cố định thì thêm tên mới vào danh sách đó.
- [x] **Bước 2: Chạy test, phải đỏ.**
- [x] **Bước 3: Dựng 16 model** bằng `blender -b --factory-startup -P tools/blender/props_mess.py`, log ra file.
  - Trần tam giác: clutter 4000, solid 15000.
  - Bao tải dùng vải bố thô màu nâu xám. Đất, cát, than có hạt vụn trên bề mặt.
- [x] **Bước 4: Test xanh.** Chụp lưới 16 món (`slice64.cs.txt` hoặc ảnh lưới như Task 8c cũ).
- [x] **Bước 5: Commit** `feat: dirt, sand, sacks and debris props` (Refs #73).

**Ghi chú khi làm (#73):**
- `frame_fallen` đổi thành `stool_toppled` (ghế đẩu ba chân đổ nghiêng). Lý do: đã có `broken_frame` (khung tranh rơi) từ M8, làm thêm một khung rơi nữa là trùng.
- `chair_toppled` là ghế `props_furniture.chair()` có sẵn, xoay 90° quanh trục Z rồi đặt lại xuống sàn.
- Trần tam giác theo test sẵn có (clutter < 1500, solid < 10000), chặt hơn mức 4000/15000 ghi trong plan. Cả 16 món đều qua.
- Thêm 4 vật liệu Poly Haven (CC0): `hessian_230` → `burlap`, `dirt` → `soil`, `dense_sand` → `sand`, `rubble` → `rubble`. Đã ghi nguồn vào `docs/art-credits.md`; role thêm vào `ArtMaterials`, `blender_common.ROLES` và `ArtMaterialsTests`.
- Đống đất, cát, gạch vụn dùng mặt cong hình chuông (`mound`), chân thoải dần. Bản đầu dựng từ hình cầu ép dẹt nên trông như bánh phô mai, thành đứng.
- 9 món thấp (< 0,3 m) là clutter, 7 món còn lại là solid. `sack_torn` là clutter.
- Ảnh: `Builds/t-m9/t73-mess-props.png`. Test: 1001/1001.

### Task 5: Bày bừa bộn mọi khu, mật độ 80 (#74)

**Files:**
- Create: `Assets/Game/Scripts/Core/RoomMess.cs` (dưới 200 dòng, tách `RoomMess.Pools.cs` nếu cần)
- Modify: `Assets/Game/Scripts/Core/RoomFurnisher.cs` (`Mess(string area)`), `RoomDressingLayouts.{Ground,Upper,Both}.cs` (gọi `.Mess(area)` cho mọi khu, cạnh `.Decay(area)`; thêm đồ thật tới ≥ 80)
- Modify: `Assets/Game/Tests/EditMode/RoomDensityTests.cs` (`FinalPropsPerRoom = 80`)
- Create: `Assets/Game/Tests/EditMode/RoomMessTests.cs`

**Interfaces:**
- Consumes: 16 tên đồ của Task 4.
- Produces:
  - `RoomFurnisher Mess(string area)`;
  - `RoomMess.Pieces`: `IReadOnlySet<string>`, 16 tên của Task 4;
  - `RoomMess.StorageAreas`: `IReadOnlySet<string>`. Builder liệt kê id khu thật trong `RoomPlans`: mọi khu của `kitchen` và `pantry`, khu hầm rượu, khu hành lang gia nhân;
  - `RoomMess.SackAndDirt`: `{ sack_*, dirt_pile, sand_pile, coal_spill }`, chỉ đặt trong `StorageAreas`.

- [x] **Bước 1: Viết test đỏ** (`RoomMessTests`, TestCaseSource 15 phòng):
  - `Mess_follows_room_aging`: số món trong `RoomMess.Pieces` của phòng ≥ 20, phòng `RoomAging.Heavy` ≥ 30.
  - `Sacks_and_dirt_stay_in_storage`: mọi món `SackAndDirt` nằm trong usable rect của một khu thuộc `StorageAreas`.
  - `Every_room_has_a_toppled_piece`: 1–2 món thuộc `{chair_toppled, frame_fallen}`.
  - `Mess_keeps_lanes_and_has_no_collider`: món clutter của `Mess` không giao lối cửa, cũng không giao lối trước chỗ chứa 0,8 m (dùng helper của `Dressing_has_no_collider_and_keeps_lanes`). Món clutter không có collider trong prefab.
  - `RoomDensityTests.Rooms_meet_prop_density` với 80. `Unplaced` rỗng (test sẵn có).
- [x] **Bước 2: Chạy test, phải đỏ.**
- [x] **Bước 3: Làm `RoomMess.Dress(RoomFurnisher f, string area, Aging aging)`:**
  - Số vụn = `max(1, floor(usable m² / 4))`, nhân 1,5 nếu Heavy. Khu có cạnh ngắn < 1,6 m thì tối đa 1.
  - Đặt sát tường và góc (cách tường 0,05–0,3 m), xoay ngẫu nhiên theo seed của khu như `RoomDecay.Seed`, bỏ qua chỗ không vừa (best-effort giống `Decay`).
  - Đồ đổ ngã: 1–2 món mỗi phòng, ở khu lớn nhất trừ khu chính.
  - Rồi thêm đồ thật vào layout tới ≥ 80 món mỗi phòng.
- [x] **Bước 4: Test xanh.** Chạy `CreateRoomPrefabs`. Kiểm 2 máy `nav`, `aim`, `open`. Chụp ảnh lưới cả nhà (`house65.cs.txt`), bật đèn pin.
- [x] **Bước 5: Commit** `feat: abandoned-house mess in every room` (Refs #74).

**Ghi chú khi làm (#74):**
- `Mess` không gọi xen giữa chuỗi layout cạnh `Decay`. `RoomDressingLayouts` gọi `Mess(area)` cho mọi khu sau khi layout của phòng bày xong, để vụn không chiếm chỗ của đồ `Row`/`Scatter` có nhãn. Nhờ vậy `Unplaced` vẫn rỗng, và không khu nào bị sót.
- Vụn đặt sát tường, cách tường 0,05–0,3 m, ưu tiên góc trước rồi vào giữa. Yaw và khoảng cách lấy theo seed của khu. Món nào không vừa thì bỏ qua.
- Đồ đổ ngã (`chair_toppled`, `stool_toppled`; `frame_fallen` đã đổi ở #73): 1–2 món, đặt giữa sàn ở khu phụ lớn nhất. Nếu không vừa thì lùi sang khu phụ lớn kế tiếp. Ví dụ ở chapel, khu lớn nhất là hành lang nến rộng 1,9 m, ghế không lọt nên lùi sang khu khác.
- `StorageAreas`: mọi khu của bếp và kho thực phẩm (trong đó có hầm rượu `wine_store` và hành lang gia nhân `service_hall`), thêm `under_stair_store` và `box_room`. Các khu khác chỉ có vụn. `fallen_beam` chỉ có ở phòng lão hoá nặng.
- Kiểu tập hợp là `IReadOnlyCollection<string>`, vì Unity không công khai `IReadOnlySet`. Bên dưới vẫn là `HashSet`.
- Không cần thêm đồ thật vào layout. Đồ của `Mess` đã tính là đồ thật, nên mỗi phòng có 98–122 món thật, 27–46 món `Mess`.
- 2 máy (bản build mới): `complete=134`, `aimed 119`, mở rương đồng bộ.
- Ảnh: `Builds/t-m9/t74-house.png` (15 phòng, bật đèn pin), `t74f-hall-0.png` và `t74f-pantry-1.png` (soi xuống sàn). Test: 1085/1085.

### Task 6: Đo, kiểm 2 máy, tài liệu, DỪNG để duyệt (#75)

**Files:**
- Modify: `docs/project-roadmap.md` (nếu có) hoặc mục roadmap trong thiết kế chính (thêm M9), plan này ("Ghi chú khi làm")

- [x] **Bước 1: Build** macOS Development. Ghi dung lượng.
- [x] **Bước 2: FPS cả 15 khu** bằng `m8/fps65.py`. Mỗi khu ≥ 90 FPS. Ghi bảng vào ghi chú và comment lên issue.
- [x] **Bước 3: Kiểm 2 máy đủ bộ:**
  - `nav` = 134, `aim` = 119, `open`;
  - boss qua cửa (`boss46.py`);
  - đèn pin: bật/tắt, pitch, ma;
  - hai lượt Haunt `walls_hunger` (`test-boss.py`) và `midnight_rite` (`test-rite.py`), mỗi lượt một phiên mới.
  - Xong thì `bash test-house.sh stop`.
- [x] **Bước 4: Ảnh** `Builds/t-m9/house.png` (bật đèn pin) và `Builds/t-m9/landmarks.png` (5 điểm sáng).
- [x] **Bước 5: Tài liệu.** Roadmap thêm M9; thiết kế chính mục 7 trỏ tới thiết kế này. Commit `docs: milestone 9 results` (Refs #75).
- [x] **Bước 6: DỪNG**, gửi ảnh và bảng FPS để bạn duyệt độ tối và độ sáng của đèn pin.

**Ghi chú khi làm (#75):**
- Build macOS Development: 798 MB. Dùng lại bản build sau #74, vì từ đó tới giờ chỉ sửa tài liệu.
- FPS ở 1920×1080, trên máy client, đứng cách tâm khu 2 m. Mọi khu đều ≥ 90:

  | Khu | FPS | Khung chậm nhất |
  |---|---|---|
  | bathroom | 493 | 5,6 ms |
  | bedroom | 478 | 6,3 ms |
  | chapel | 477 | 8,1 ms |
  | dining_room | 521 | 6,2 ms |
  | gallery | 484 | 18,4 ms |
  | hall | 185 | 24,4 ms |
  | kitchen | 508 | 7,4 ms |
  | library | 522 | 88,2 ms (khựng 1 lần) |
  | nursery | 211 | 15,2 ms |
  | pantry | 212 | 15,8 ms |
  | parlor | 183 | 17,1 ms |
  | sewing_room | 194 | 9,8 ms |
  | stairs_lower | 172 | 26,2 ms |
  | stairs_upper | 180 | 16,4 ms |
  | study | 214 | 28,8 ms |

  Thấp nhất là 172 (stairs_lower). Ở M8, hall đạt 131.
- Kiểm 2 máy:
  - `complete=134`, `aimed 119`, mở rương đồng bộ.
  - Boss: dùng `boss70.py` (bản M9 của `boss46.py`). Boss đuổi tới host, đi xuyên `bed` và `rubble_pile`, không lẹm khung cửa. Ram cầu thang lún 13 cm, cùng lỗi đo đã chấp nhận ở #70.
  - Đèn pin (`torch72.py`): F tắt/bật đồng bộ, pitch −60° đồng bộ, ma không có đèn, bóng `Soft`/`None` đúng.
- Lượt Haunt `walls_hunger`: người sống sót thắng, máy host hiện tiếng Việt, client hiện tiếng Anh.
- Lượt Haunt `midnight_rite`, lần 1 (setup, a, b, c):
  - Ở bước (a), Shade tới chỗ host đứng yên nhanh hơn M8 khoảng 1,5 s vì giờ đi thẳng qua đồ (đúng mục 4.3 của thiết kế). Host chết, Kẻ phản bội thắng.
  - Kẻ phản bội đứng sát Shade mà Might vẫn là 4.
- Lượt `midnight_rite`, lần 2 (phiên mới, setup, b, c):
  - Phá 3 dấu niêm thì người sống sót thắng. Thanh tiến độ trên máy host chạy 54% → 95%.
  - Lần này lệnh đọc màn kết quả của client trả về rỗng. Ở lần 1, client vẫn hiện "The traitor wins".
- Ảnh:
  - `Builds/t-m9/house.png`: 15 khu, bật đèn pin.
  - `Builds/t-m9/landmarks.png`: 5 điểm sáng, tắt đèn pin, mỗi khu 4 hướng.
- Tài liệu: lộ trình thêm dòng M9; mục 7 của thiết kế chính trỏ tới thiết kế nhà tối.

## Review cuối (sau #75)

Reviewer độc lập không thấy lỗi nghiêm trọng; 5 điểm trong "Điểm cần soi kỹ khi review" đều đạt. Đã sửa 3 lỗi quan trọng, mỗi lỗi có test đỏ trước rồi xanh. Test: 1101/1101.

- **Ma vẫn có aura 3 m trên máy mình.** Spec chỉ bỏ đèn pin của ma; thiết kế chính cho ma đi lại và quan sát tự do. Thêm `FlashlightRules.ShowsAura` và test `Ghosts_keep_the_aura_on_their_own_screen`.
- **Test qua cửa giờ đi ra ngoài cửa thật.** Test mở mọi cửa, đặt sàn tạm bên ngoài và đòi có đường từ trong khu ra ngoài. Thử nâng bán kính agent lên 0,62 m thì 15/15 khu đỏ.
- **Đồ có va chạm của `Mess` xoay theo tường.** Bao tải, đống gạch nằm dọc tường; `fallen_beam` tựa đầu cao vào tường, cách 0,05 m. Test `Solid_mess_lines_up_with_a_wall`.
- **Client mất cập nhật (I-4).** Không phải lỗi của M9. Script kiểm `explore` mở khoảng 20 cửa trong một khung hình, sau đó client vẫn kết nối nhưng không nhận thêm cập nhật nào. Mở từng cửa cách nhau 0,6 s thì client đủ 15 phòng và mở rương đồng bộ. Với bản build mới:
  - `nav` 134, `aim` 119, mở rương đồng bộ;
  - `midnight_rite`: người sống sót thắng, client hiện "The survivors win";
  - ma có aura.
- Lỗi nhỏ để lại, bạn quyết định:
  - luồng đèn người khác nhảy từng nấc 2°;
  - đồ đổ ngã chỉ đặt khi bày khu cuối;
  - `toggle.Enable()` thừa, và F vẫn bật/tắt khi đang mở chuột;
  - mất layer `Props` thì không báo lỗi;
  - còn code chết trong `RoomPrefabPlanTests` và `AtmosphereTests`;
  - thư viện dùng `floor_lamp` thay vì `vintage_oil_lamp`.
