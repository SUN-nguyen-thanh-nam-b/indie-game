# Hình riêng cho boss và kẻ phản bội, giai đoạn 0 và 1: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Có đường đưa hình mới vào game cho boss, Shade và kẻ phản bội, rồi dùng đường đó cho ba hình đầu tiên: người thừa kế, người hầu quay lưng, bức chân dung.

**Kiến trúc:**
- **Quái:** `Boss.prefab` và `Shade.prefab` giữ nguyên. Máy chủ gửi `MonsterSkin` ngay lúc quái ra đời, mỗi máy tra `MonsterBodyCatalog` rồi thay thân nhìn thấy.
- **Kẻ phản bội:** một hình là một `Outfit` như quần áo thường, nên thân, đồ cầm tay, LOD và cú loé dùng lại nguyên. Mỗi máy tự suy ra ai mặc gì từ kịch bản, người phản bội và số đếm của trận.
- **Luật thuần** nằm ở `Game.Core` và có EditMode test. Model sinh từ Blender, prefab và danh mục sinh từ `tools/unity`.

**Công nghệ:** Unity 6000.7.1f1, URP 17.7, NGO 3.3.0, UI Toolkit, Unity Localization, Blender 5.3.1, MPFB 2.0.18.

**Thiết kế:** `docs/superpowers/specs/2026-12-31-haunt-figures-design.md`, đọc hết trước khi làm. Số mục (§) dưới đây là mục của tài liệu đó.

## Ràng buộc chung

- **Luật không đổi:** máu, tốc độ, tầm đánh, vùng trúng đòn (boss 2,0 × 0,45 m, Shade 1,9 × 0,35, kẻ phản bội 1,8 × 0,35), gốc luồng sáng đèn pin.
- **Con số từ thiết kế:**

| Mục | Con số |
|---|---|
| Boss | Cao ≤ 2,15 m kể cả nhấp nhô, ngang ≤ 0,9 m |
| Ngân sách mỗi hình | ≤ 25.000 tam giác nhìn gần, ≤ 12.500 nhìn xa, texture 1K |
| FPS | ≥ 60 ở khu nặng nhất, 1920×1080, build Development, Apple M4: 5 người, một boss, số Shade nhiều nhất của trận |
| Ánh sáng ở dấu nhận | Khởi đầu 0,015; kẻ phản bội và người hầu bằng 0 |
| Gấu áo kẻ phản bội | Cách sàn ≥ 15 cm |
| Đồ trước mặt kẻ phản bội | Trong 15 cm quanh đường giữa mặt, nhô < 4 cm |
| Câu trên màn hình | ≤ 120 ký tự, không dùng chữ "đen" cho kẻ phản bội |

- **Kịch bản chưa có hình** giữ nguyên hình, câu chữ và cách biến mất hiện nay.
- **Cấm:** mắt phát sáng trên hình mới; máu me; chữ trên model; đồ sau khoảng năm 1900; thân trần trong model và trong ảnh kiểm tra; tài nguyên không phải CC0; mã MPFB trong repo; các nét ở §5.4.
- **Quy ước:** tài liệu tiếng Việt; code, tên file, commit tiếng Anh; file code < 200 dòng; chữ trên màn hình qua `tools/unity/localization/ui-strings.tsv` rồi `CreateLocalizationAssets`; mọi model và texture có dòng trong `docs/art-credits.md`.
- **Lệnh** (chạy trong `~/Projects/indie-game`):
  - Biên dịch: `unity recompile .`, rồi `unity command console get | grep -oE 'error CS[^"]*'`.
  - Một lớp test: `unity command test run --mode editor --filter Game.Tests.EditMode.<Lớp>`. Cả bộ: `--filter Game.Tests.EditMode --filter-type Assembly`. Đếm `\sPassed\s` và `\sFailed\s`; đếm ra 0 nghĩa là Editor đang ở play mode.
  - Generator: `unity command script run --wait --file tools/unity/<X>.cs --entry <X>.Run`.
  - Build: `unity command build run --target StandaloneOSX --output-path Builds/mac/IndieGame.app --options '["Development"]' --confirm`.
  - Trước commit: trả lại `ProjectSettings.asset`, `QualitySettings.asset`, `UniversalRenderPipelineGlobalSettings.asset` và những file chỉ đổi fileID; không add hai thư mục `ProjectSettings/Packages/com.unity.*`.
- **Mỗi task xong:** cả bộ EditMode xanh, tick task kèm "Ghi chú khi làm", commit trên máy. Chỉ push khi người dùng yêu cầu.
- **Hai chỗ dừng bắt buộc:** cuối Task 4 và cuối Task 9, chờ người dùng duyệt ảnh và video.

- **Để lại cho plan sau:** boss gục rồi dậy (giai đoạn 3, 6), ba hình dời mảnh áo cũ (giai đoạn 4, 5), dòng báo cho kẻ phản bội họ đã thành gì (giai đoạn 2), số đèn tắt và danh sách người chết gửi qua mạng (giai đoạn 3, 4).

## Điểm cần soi kỹ khi review

1. **Người vào muộn** khi trận đang ở nấc 2, hoặc khi kẻ phản bội đang chờ sống lại: thấy đúng hình hiện tại, không thấy đèn tối đi (Task 3).
2. **Kẻ phản bội mất kết nối đúng lúc đèn đang tối:** đèn phải sáng lại, không lỗi, không hình treo lơ lửng (Task 3).
3. **Trận kết thúc hoặc rời phòng ngay khi boss vừa chết:** không để lại thân boss, không hiện cảnh kết khi tắt game (Task 2).
4. **Boss bị dời chỗ hoặc khung hình giật** làm tốc độ đo được vọt lên: chân không được giật sang chạy (Task 2).
5. **Người xem đứng trùng chỗ hoặc ngay trên đầu người hầu:** hình giữ hướng cũ, không xoay loạn (Task 7).

## File chính

| File | Việc |
|---|---|
| `Scripts/Core/MonsterSkins.cs` | Danh sách hình quái, tỉ lệ, hình nào nhạt màu |
| `Scripts/Core/TraitorForms.cs` | Kịch bản nào có hình phản bội, mặc món gì ở nấc nào, khi nào mặc |
| `Scripts/Core/PortraitSitting.cs` | Ba trạng thái của bức chân dung, dáng nào lúc nào |
| `Scripts/Haunt/MonsterBodyCatalog.cs`, `MonsterBody.cs`, `MonsterFigure.cs` | Tra và thay thân nhìn thấy của quái |
| `Scripts/Haunt/FigureSteps.cs`, `SteadyTorso.cs`, `MonsterRemains.cs` | Chân bước, thân trên đứng yên, cảnh kết |
| `Scripts/Haunt/TraitorFormView.cs` | Mỗi máy tự mặc hình cho kẻ phản bội |
| `Scripts/Haunt/FacesAway.cs`, `PortraitFigure.cs` | Riêng cho người hầu, riêng cho chân dung |
| `Scripts/Player/MeltingParts.cs` | Phần tan của `FallenBody`, tách ra để boss dùng chung |
| `Editor/MonsterFigureAssets.cs`, `tools/unity/CreateMonsterFigures.cs` | Dựng prefab hình và danh mục |
| `tools/blender/figures/` | Script dựng hình, dáng, khối xám |

`Scripts`, `Editor`, `Art`, `Tests` là thư mục trong `Assets/Game/`. Test đều nằm ở `Tests/EditMode/`.

---

## Giai đoạn 0: đường vào game và năm chỗ rủi ro

### Task 1: Thay thân nhìn thấy của quái

**File:**
- Tạo: `MonsterBodyCatalog.cs`, `MonsterBody.cs`, `MonsterFigure.cs`, `MonsterFigureAssets.cs`, `CreateMonsterFigures.cs`; `tools/blender/figures/build_figure.py`, `greybox.py`
- Sửa: `MonsterSkins.cs`, `Monster.cs`, `MonsterSpawner.cs`, `MonsterSway.cs`, `HitFlash.cs`, `PortraitGazeScenario.cs`, `CreateMonsterPrefabs.cs`, `CharacterModels.cs`
- Test: `MonsterFigureTests.cs`, sửa `HitFlashTests.cs`

**Interface:**
- Dùng: `mpfb_api.Person(build)`, `character_export`, `BodyDistance` của nhân vật.
- Tạo ra:
  - `enum MonsterSkin : byte { None, Ada, Edwin, Portrait, BackwardServant }`; `MonsterSkins.IsPale(MonsterSkin) -> bool`
  - `MonsterSpawner.SpawnServer(kind, position, int heroCount, MonsterSkin skin = MonsterSkin.None)`, `Monster.Prepare(MonsterStats, MonsterSkin)`
  - `MonsterBodyCatalog.Figure(MonsterSkin) -> MonsterFigure` (null khi chưa có)
  - `MonsterBody.Wear(MonsterSkin)`, `MonsterBody.Figure -> MonsterFigure`
  - `MonsterFigure`: `IReadOnlyList<Renderer> Flashing`, `bool Glides`
  - `HitFlash.IsPale { get; set; }`
  - `build_figure.py -- <id> <out.fbx>`: FBX trên bộ xương người chơi, mesh `near` và `far`. Model để ở `Art/Models/Figures/`, prefab ở `Prefabs/Figures/<MonsterSkin>.prefab`.

- [x] **Bước 1:** Dựng `portrait` bằng khối xám có quần áo hình hộp gắn vào xương nam, cao 2,0 m. Xuất FBX.
- [x] **Bước 2:** Viết test thất bại:

```csharp
[Test] public void Boss_with_a_figure_hides_the_block_and_keeps_its_hit_volume()
{
    var before = (capsule.height, capsule.radius, boss.transform.localScale);
    body.Wear(MonsterSkin.Portrait);
    Assert.That(boss.transform.Find("Body").gameObject.activeSelf, Is.False);
    Assert.That(body.Figure, Is.Not.Null);
    Assert.That((capsule.height, capsule.radius, boss.transform.localScale), Is.EqualTo(before));
}
[Test] public void Skin_without_a_figure_keeps_the_block()      // None, Ada, Edwin: Body bật, Figure null
[Test] public void Wearing_twice_leaves_one_figure()            // Portrait hai lần, rồi None: khối trở lại
[Test] public void Flash_covers_the_figure_and_leaves_out_glass() // Flashing khác rỗng, không có vật liệu Transparent
[TestCase(true, 0.2f)] [TestCase(false, 3f)]
public void Pale_bodies_flash_dark(bool pale, float brightness) // kênh r của _BaseColor: nhạt < 0,2; sẫm = 3
```

- [x] **Bước 3:** Chạy `MonsterFigureTests`, `HitFlashTests`. Mong đợi: FAIL ở assertion, sau khi đã thêm khai báo rỗng cho đủ biên dịch.
- [x] **Bước 4:** Cài đặt. Máy chủ ghi `skin` trong `Monster.OnNetworkSpawn` từ giá trị của `Prepare`, để nó đi cùng gói sinh ra. `MonsterBody` bật tắt bằng `SetActive`, không đụng `Renderer.enabled` vì `CaughtInTheBeamScenario` dùng nó để giấu bóng. `MonsterSway` chỉ đung đưa hình có `Glides`. `MonsterSkinView` chỉ còn lo tỉ lệ và màu mắt của song sinh, Ada.
- [x] **Bước 5:** `PortraitGazeScenario` gọi `SpawnServer(..., MonsterSkin.Portrait)`. Chạy `CreateMonsterFigures`, rồi `CreateMonsterPrefabs`.
- [x] **Bước 6:** Cả bộ xanh. Mở trận `portrait_gaze` trên hai máy: máy khách thấy khối xám hình người ngay khung hình đầu, đánh trúng thì loé.
- [x] **Bước 7:** Commit `feat: let a haunt give its monsters a body of their own`.

**Ghi chú khi làm (2026-12-31):**
- Hình xám: 264 tam giác nhìn gần, 192 nhìn xa. FBX giữ cỡ bộ xương nam (đỉnh đầu 1,79 m), prefab phóng 1,117 lần cho đủ 2,0 m. Không phóng trong FBX vì clip có khoá cả vị trí và tỉ lệ của nút `Armature`, chạy clip là mất.
- Hình đứng ở dáng nghỉ của bộ xương nên hai tay dang rộng khoảng 1,33 m. Task 2 đặt dáng thì mới vào giới hạn 0,9 m.
- Chạy `CreateMonsterPrefabs` khi Editor đang mở một scene trống. Mở `MainMenu` hay `GreyboxHouse` thì NGO coi quái là vật đặt sẵn trong scene và đổi `SceneMigrationSynchronization` từ 1 thành 0.
- Hình chưa có trong danh mục thì khối vẫn loé trắng, kể cả khi `IsPale` là đúng.
- Hai máy, `portrait_gaze`: khung hình đầu tiên máy khách vẽ đã là hình xám, không khung nào còn khối; đánh trúng thì loé trắng. `wexley_twins` giữ nguyên khối, cỡ và màu mắt.
- Cả bộ: 3.925 test xanh.

### Task 2: Boss bước chân, giữ dáng, vung tay và tan khi chết

**File:**
- Tạo: `FigureSteps.cs`, `SteadyTorso.cs`, `MonsterRemains.cs`, `MeltingParts.cs`, `Editor/CharacterAnimator.Figures.cs`, `tools/blender/figures/figure_poses.py`, `Art/Animation/figures_m.fbx`
- Sửa: `Monster.cs`, `MonsterBody.cs`, `MonsterBrain.cs`, `FallenBody.cs`, `MonsterLook.cs`, `CharacterAnimator.cs`, `CharacterModels.cs`, `CreateMonsterPrefabs.cs`, `MonsterFigureAssets.cs`
- Test: `FigureMotionTests.cs`, `MonsterRemainsTests.cs`; `FallenBodyTests` phải xanh nguyên như cũ

**Interface:**
- Dùng: `MonsterFigure`, `MonsterBody` (Task 1); `StepDirection.Local`, `SurvivorPose.StepRate`, `PlayerGestures`, `CharacterAnimator.Steps`.
- Tạo ra:
  - `CharacterAnimator.BuildFigure(string name, BodyBuild build, params string[] poses) -> RuntimeAnimatorController`: lớp `Steps`; lớp đè `Pose` từ `spine_01` trở lên, mỗi dáng một state cùng tên và một state `Swing`; lớp cộng `Jolt` cho `Hit`.
  - `figure_poses.py`: năm clip một khung `Portrait1`…`Portrait4`, `PortraitHeld` (tay phải trên ngực). Dựng thẳng trên bộ xương, không cần hai gói Quaternius đang thiếu trong `.cache`; bước đi, vung tay, giật mình lấy từ `clips_m.fbx` có sẵn.
  - `FigureSteps.Move(Vector3 position, float yaw, float deltaTime)`; `SteadyTorso.Hold()`
  - `Monster.Died` (event trên mọi máy); `MonsterRemains.Take(MonsterFigure)`; `MonsterLook.Remains(float seconds) -> float`
  - `MeltingParts(Renderer[] parts, Material melting)`: `Melt(float remains)`, `Dispose()`

- [x] **Bước 1:** Viết test thất bại:

```csharp
[Test] public void Head_stays_level_while_the_legs_walk()
    // đi 3 m/s trong 2 giây: đầu lệch độ cao < 5 mm; bàn chân đổi chỗ > 0,3 m
[Test] public void Being_moved_far_at_once_does_not_make_it_run()
    // dời 10 m trong một khung rồi đứng yên: |MoveX|, |MoveY| không vượt WalkSpeed
[TestCase("Swing")] [TestCase("Hit")]
public void Only_blows_break_the_pose(string trigger)
    // tay phải lệch > 5 cm lúc diễn, về đúng dáng (< 1 cm) sau khi hết
[Test] public void Every_pose_fits_through_a_door()
    // mỗi dáng × 8 pha bước × đòn vung: cao <= 2,15 m, ngang x và z <= 0,9 m
[TestCase(0.5f, 1f)] [TestCase(1f, 0.5f)] [TestCase(1.5f, 0f)]
public void Remains_stand_and_then_melt(float seconds, float left)
[Test] public void Remains_clean_up_after_themselves()
    // quá 1,5 giây: vật thể và mọi bản sao vật liệu đã huỷ
[Test] public void A_boss_without_a_figure_leaves_no_remains()
```

- [x] **Bước 2:** Chạy hai lớp test. Mong đợi: FAIL ở assertion.
- [x] **Bước 3:** Cài đặt `FigureSteps`, `SteadyTorso` và controller. `SteadyTorso` giữ `spine_01` ở chỗ cố định so với gốc hình trong `LateUpdate`; khe hở ở hông nằm dưới áo. Tốc độ đo được bị chặn ở 5 m/s trước khi làm mượt (boss nhanh nhất là 4,5).
- [x] **Bước 4:** Tách phần tan của `FallenBody` thành `MeltingParts`, giữ nguyên cách tan của người chơi.
- [x] **Bước 5:** `Monster.TakeHitServer` gửi `DiedRpc` (`SendTo.Everyone`, `InvokePermission = Server`) **trước** `Despawn`, vì số máu bằng 0 không kịp tới máy khách. `MonsterBody` nghe `Died` rồi tạo `MonsterRemains`. Không gọi từ `OnNetworkDespawn`, nên rời trận hay tắt game không có cảnh kết.
- [x] **Bước 6:** Thêm `PlayerGestures` vào `Boss.prefab`. `MonsterBrain` gọi `PlayServer(Gesture.Swing)` ngay trước `CombatHits.Resolve`, chỉ khi con quái có component đó.
- [x] **Bước 7:** Hai lớp test, `FallenBodyTests`, `RpcPermissionTests`, rồi cả bộ. Mong đợi: PASS.
- [x] **Bước 8:** Hai máy: boss đi, vung, trúng đòn, chết. Máy khách thấy cảnh kết đúng một lần. Rời phòng khi boss còn sống: không có cảnh kết. Hạ boss rồi rời phòng ngay: nhật ký không có lỗi.
- [x] **Bước 9:** Commit `feat: walk, strike and melt for bosses with a body of their own`.

**Ghi chú khi làm (2026-12-31):**
- Đi 3 m/s: đầu lệch độ cao 0,00 mm (không có `SteadyTorso` thì 51 mm), bàn chân đi tới đi lui 0,86 m. Vung tay: tay phải rời dáng 79 cm; trúng đòn: 40 cm; hết đòn thì về đúng chỗ.
- Cao nhất 2,04 m. Ngang 0,71–0,78 m khi đi, tối đa 0,90 m khi trúng đòn.
- **Đòn vung vượt giới hạn 0,9 m một chút:** ngang 0,927 m, sâu 0,925 m trong một lúc. Đó là clip `Swing` của người chơi trên thân cao 2 m, không phải do dáng. Test cho riêng đòn vung 0,93 m; cửa rộng 1,2 m.
- **Chiều sâu chỉ tính phần từ hông trở lên.** Một bước chân của clip đi dài 1,28 m từ gót tới mũi, dọc theo hướng đi, nên không thể nằm trong 0,9 m.
- Cú giật khi trúng đòn cũng chỉ từ `spine_01` trở lên. Cho khuỵu gối như người chơi thì hông tụt khoảng 8 cm dưới thân trên đang đứng yên, sẽ hở.
- Vung xong thì về dáng đầu tiên trong danh sách. Hình đang giữ dáng khác thì phải tự gọi lại dáng đó (Task 8).
- `MonsterRemains` lấy luôn hình đang mặc chứ không chép ra bản mới, nên không có khung hình nào thấy hai thân. Có thêm `MonsterRemains.prefab` và dải sương của người chơi dựng đứng quanh thân, vì tan mà không có sương thì trông như giấy rách.
- **Sửa lỗi của Task 1:** `portrait.fbx` được nhập trước khi bộ nhập biết thư mục `Figures`, nên hình quay lưng về phía trước và méo khi chạy clip. Đã nhập lại, có test so dáng nghỉ với `tomas`. Thêm model vào thư mục mới thì biên dịch xong rồi mới chép FBX vào.
- `LODGroup.SetLODs` tự đo lại cỡ và ghi đè số đã đặt. `BodyDistance` nay đặt cỡ 1,8 m sau cùng. Cỡ cũ của người chơi do Unity đo là 3,2–3,45, nên ngưỡng đổi mesh hạ từ 0,5 xuống 0,26 để họ vẫn đổi sang mesh nhẹ ở khoảng 12 m như lúc được duyệt; có test cho cả sáu người.
- Hai máy: máy khách thấy đúng một cảnh kết, dài 1,50 giây. Gục rồi dậy, rời phòng khi boss còn sống: không có cảnh kết. Hạ boss rồi rời ngay: nhật ký không có lỗi.
- Cả bộ: 3.953 test xanh.

### Task 3: Kẻ phản bội đổi hình

Tạm dùng quần áo có sẵn làm hình của người thừa kế; Task 6 thay bằng đồ thật.

**File:**
- Tạo: `TraitorForms.cs`, `TraitorFormView.cs`, `Scripts/Haunt/IFormStage.cs`
- Sửa: `BodyView.cs`, `PlayerCharacter.cs`, `PlayerLife.cs`, `PlayerLife.Fall.cs`, `PlayerFlashlight.cs`, `FlashlightRules.cs`, `LivingFace.cs`, `UnwittingHeirScenario.cs`, `HauntSceneBuilder.cs`
- Test: `TraitorFormsTests.cs`, `TraitorWearTests.cs`; sửa `BodyViewTests.cs`, `FlashlightTests.cs`

**Interface:**
- Dùng: `CharacterCatalog.Missing`, `CharacterBody.Dress`, `HitFlash.IsPale` (Task 1).
- Tạo ra:
  - `TraitorForms.For(string scenarioId) -> TraitorForm` (null khi chưa có hình)
  - `TraitorForm`: `string Id`, `int Stages`, `bool IsPale`, `Outfit Outfit(CharacterProfile who, int stage)`; nấc ngoài khoảng thì lấy nấc gần nhất
  - `TraitorForms.IsWorn(HauntPhase phase, bool isTraitor, bool isHere, bool isFalling) -> bool`
  - `PlayerCharacter.Wear(TraitorForm form, int stage) -> bool` (null là quần áo của mình; false khi thiếu model), `PlayerCharacter.IsTransformed`
  - `BodyView.Look(bool isGhost, CombatSide side, bool isTransformed = false)`
  - `PlayerLife.IsFalling`, `PlayerLife.RefreshLook()`
  - `PlayerFlashlight.Dip()`, `FlashlightRules.Dip(float seconds) -> float`
  - `LivingFace.MouthShut { get; set; }`
  - `interface IFormStage { string Id { get; } int FormStage { get; } }`, `UnwittingHeirScenario.FormStage => Done.Value`

- [x] **Bước 1:** Viết test thất bại:

```csharp
[TestCase(HauntPhase.Exploring, true,  true,  false, false)]
[TestCase(HauntPhase.Haunt,     true,  true,  false, true)]
[TestCase(HauntPhase.Haunt,     false, true,  false, false)]
[TestCase(HauntPhase.Haunt,     true,  false, false, false)]  // hồn ma, hoặc đang chờ sống lại
[TestCase(HauntPhase.Haunt,     true,  true,  true,  false)]  // đang ngã
[TestCase(HauntPhase.Ended,     true,  true,  false, true)]
public void Form_is_worn_by_a_living_traitor(HauntPhase phase, bool traitor, bool here, bool falling, bool worn)

[TestCase(false, CombatSide.Traitor, true,  BodyLook.Normal)]
[TestCase(false, CombatSide.Traitor, false, BodyLook.Traitor)]
[TestCase(true,  CombatSide.Traitor, true,  BodyLook.Ghost)]
public void Look_knows_about_the_form(bool ghost, CombatSide side, bool transformed, BodyLook look)

[TestCase(0f, 1f)] [TestCase(0.25f, 0f)] [TestCase(0.5f, 1f)] [TestCase(9f, 1f)]
public void Torches_dip_for_half_a_second(float seconds, float light)

[Test] public void Dipped_torch_still_counts_as_shining()          // Lights(...) không đổi giữa lúc tối
[Test] public void Form_replaces_every_piece_and_bares_the_hands() // Kofi mất găng, Henrik mất mũ, ai cũng mất tóc; Hands bật
[Test] public void Own_clothes_come_back()                         // Wear(form) rồi Wear(null): đúng Outfit cũ
[Test] public void Missing_model_falls_back_to_the_dark_look()     // Wear trả false, IsTransformed false
[Test] public void Held_things_stay_in_the_hand()                  // đèn pin, bộ đàm còn trong Parts sau khi đổi
[Test] public void Head_nods_but_the_mouth_is_still()              // Open, Wide, Round = 0; HeadTurn khác 0
[Test] public void Scenarios_without_a_form_keep_the_dark_look()   // For(...) null với 7 kịch bản phản bội còn lại
```

- [x] **Bước 2:** Chạy bốn lớp test. Mong đợi: FAIL ở assertion.
- [x] **Bước 3:** Cài đặt. `TraitorFormView.LateUpdate` so hình cần mặc với hình đang mặc rồi mới gọi `Wear`, nên người vào muộn, sống lại và đổi nấc đi chung một đường.
- [x] **Bước 4:** Đèn chỉ tối khi máy này **đã thấy pha Exploring** và đây là lần đổi đầu tiên của trận. Hình đổi ở giây 0,25. Kẻ phản bội biến mất trong lúc chờ thì bỏ việc đổi, đèn vẫn sáng lại vì mỗi đèn tự đếm giờ.
- [x] **Bước 5:** `FallRpc` đặt `IsFalling`, mặc lại quần áo cũ, rồi mới `Take(body)`. `IsFalling` hết khi `IsGhost` đổi.
- [x] **Bước 6:** Chạy bốn lớp test, rồi cả bộ. Mong đợi: PASS.
- [x] **Bước 7:** Hai máy, trận `the_unwitting_heir`: đổi hình lúc đèn tối; ngã bằng quần áo cũ; sống lại mặc hình; ngã lần cuối thành hồn ma như cũ; hết trận. Thêm ba ca: vào muộn khi `Done = 2`; vào muộn khi người thừa kế đang chờ sống lại; người thừa kế ngắt kết nối ở giây 0,1 của lúc đèn tối.
- [x] **Bước 8:** Commit `feat: change the traitor into the form of the haunt`.

**Ghi chú khi làm (2026-12-31):**
- Hình tạm của người thừa kế: `top_coat_long`, `bottom_trousers_grey`, `shoes_low_black`; ba nấc khác nhau ở khăn `scarf_red`, `scarf_cream`, `scarf_navy`. Áo khoác lấy màu của người mặc, vì vải chính trong kho đồ vốn vậy.
- **Trước giây 0,25 kẻ phản bội vẫn mặc đồ thường, không phủ đen.** Nếu không giữ thì người đó đen ngay từ khung hình đầu, lúc đèn còn sáng, rồi mới đổi hình (`PlayerCharacter.StartTurning`).
- Trong lúc `IsFalling`, thân đang đứng cũng bị ẩn, để không ai thấy hai thân nếu tin ngã tới trước tin chết.
- `Wear` tự bỏ qua khi được gọi lại với cùng hình và nấc, nên `TraitorFormView` không nhớ riêng mình đã mặc gì. Nhờ vậy chết rồi sống lại trong cùng một khung hình dài vẫn được mặc lại hình.
- `Wear` tắt loé trước khi thay đồ; nếu không, tay trần của Kofi còn trắng khi găng che lên rồi trắng tiếp ở lần đổi sau.
- Chưa có kẻ phản bội thì tìm 0,25 giây một lần, không tìm mỗi khung hình.
- Scene `GreyboxHouse` chỉ thêm `TraitorFormView`; ngoài ra chỉ đổi fileID và mã băm của `House` (tính từ fileID).
- Hai và ba máy: đèn tối nhất ở giây 0,245–0,248, hình đổi ở 0,25–0,26; luật vẫn đếm mọi đèn đang sáng. Ngã bằng đồ cũ, sống lại có hình ngay, vào muộn không thấy đèn tối, người thừa kế rớt mạng ở giây 0,1 thì đèn sáng lại đủ.
- Tắt ngang tiến trình của người thừa kế ở giây 0,1 (không báo ngắt kết nối): 4 giây sau thân họ vẫn còn trên hai máy kia và đã mặc hình, vì mạng chưa biết họ rớt. Chưa đợi xem bao lâu thì thân biến mất.
- Cả bộ: 4.033 test xanh.

### Task 4: Thử năm chỗ rủi ro trong nhà thật, rồi DỪNG

**File:** Sửa `tools/blender/figures/greybox.py`. Khối xám của task này và scene thử **không commit** (khối `portrait` của Task 1 đã commit, Task 8 thay nó); kết quả ghi vào "Ghi chú khi làm". Mức đạt dưới đây do Claude đề xuất.

- [ ] **Bước 1:** Dựng khối xám và chụp trong phòng thật bằng camera và đèn pin của game:

| Chỗ rủi ro | Khối xám | Đo | Đạt khi | Hỏng thì (§10) |
|---|---|---|---|---|
| Lồng kính | Kính thành đứng, đế gỗ, đầu người đội mũ bên trong | Ảnh ở 1, 3, 6 m, đèn thẳng và chéo 30° | Vùng mặt cháy trắng ≤ 15% | Bỏ phản sáng, vẽ hai vệt; rồi tới bỏ mặt kính |
| Thân dẹt xoay | Hình thấu kính cao 2,1 m, dày 28 cm | Quay từ nghiêng sang ngang trong khoảng 5 → 3,5 m; hai người xem ở hai góc | Từ 3,5 m trở vào thấy trọn bề ngang; đòn trúng không trông như trượt | Xoay sớm hơn, dày hơn |
| Dây bện | Dây 3–5 cm ở vai, tay, đầu | 60 khung liên tiếp ở 6 và 10 m, camera đang đi | ≤ 5% điểm ảnh của hình chớp giữa hai khung | Bện kín hơn; hình xa đơn giản hơn |
| Hai tay trước mặt | Tay sứ cỡ thật và tay ngà gấp 1,6, gắn vào đầu, cho cả hai dáng | Khoảng cách tới đèn pin, bộ đàm, tay thật qua `TorchUp`, `TorchLevel`, `TorchDown`, `Radio`, `Swing`, `Cast` | Hở ≥ 5 mm ở mọi khung | Thu tay sát mặt |
| Ánh sáng rất mờ | Khối `portrait`, dấu nhận phát 0,008 / 0,015 / 0,03 / 0,06 | Ảnh ở 5 m, phòng tối nhất, tắt đèn, có và không có hồn ma cạnh đó | Thấy có thứ ở đó, chưa rõ là gì; người dùng chọn mức | Chọn mức khác |

- [ ] **Bước 2:** Chỗ nào không đạt thì thử cách dự phòng ở cột cuối ngay trong bước này, chụp lại.
- [ ] **Bước 3:** Đo FPS với khối `portrait`, 5 người và 3 Shade ở khu nặng nhất, làm mốc so cho Task 9.
- [ ] **Bước 4:** Nhờ `art-director` và `technical-artist` (`.claude/agents/`) xem ảnh. Ghép bảng ảnh và phim ngắn ra `~/Desktop/indie-game-nhan-vat-nhap/giai-doan-0/`.
- [ ] **Bước 5:** Ghi kết quả từng chỗ rủi ro vào plan này. Commit `docs: record the grey block tests of the haunt figures`.
- [ ] **Bước 6: DỪNG.** Trình người dùng: năm kết quả, mức sáng cần chọn, đường đổi hình đang chạy với đồ tạm. Chưa duyệt thì chưa làm Task 5.

---

## Giai đoạn 1: ba hình đầu tiên

### Task 5: Mảnh áo cũ cho sáu người

Một món đeo cổ cắt từ chính áo của từng người, dùng lại cho mọi hình phản bội sau này.

**File:**
- Tạo: `tools/blender/characters/wardrobe_yokes.py`, `Art/Models/Characters/Forms/yoke_<áo>_<f|m>.fbx`
- Sửa: `build_wardrobe.py`, `build_all.sh`, `outfit_palette.json`, `CharacterModels.cs`, `CharacterAssets.cs`, `TraitorForms.cs`
- Test: `FormModelTests.cs`

**Interface:**
- Dùng: các hàm áo trong `wardrobe_tops.py`, `yoke_seams`.
- Tạo ra: `CharacterModels.FormFolder`; danh mục lấy cả `Items` lẫn `Forms`; `TraitorForms.Yoke(Outfit own) -> string`, ví dụ `top_parka` → `yoke_parka`, đặt vào ô `Scarf`; hằng `YOKE_LINE` trong `wardrobe_yokes.py` là mép dưới của mảnh, để áo hình phản bội bắt đầu từ đó.

- [ ] **Bước 1:** Viết test thất bại:

```csharp
[TestCaseSource(nameof(People))] public void Everybody_has_a_yoke_from_their_own_top(string id)
    // có model cho dáng của họ; vật liệu vải trùng vật liệu áo gốc sau khi đổi màu theo người mặc
[TestCaseSource(nameof(People))] public void Yoke_shows_in_front_and_behind(string id)
    // có tam giác hướng ra trước và ra sau, mỗi phía rộng >= 15 cm
[TestCaseSource(nameof(People))] public void Yoke_ends_in_a_charcoal_seam(string id)
    // vòng viền 1,5 cm +- 2 mm, vật liệu chr_rib_charcoal
```

- [ ] **Bước 2:** Chạy `FormModelTests`. Mong đợi: FAIL vì chưa có model `yoke_*`.
- [ ] **Bước 3:** Cài đặt: dựng áo bằng hàm sẵn có, giữ phần trên `YOKE_LINE` cùng cổ áo, viền mép. Thư mục `Forms` tách khỏi `Items` vì `WardrobeModelTests` ghép mọi áo với mọi quần. Chạy `build_all.sh --only items`, `CreateCharacterCatalog`.
- [ ] **Bước 4:** `FormModelTests`, `WardrobeModelTests`, `CharacterCatalogTests` xanh. Ảnh sáu mảnh, trước và sau, trên người đã mặc đồ.
- [ ] **Bước 5:** Commit `feat: cut a yoke from everybody's own top`.

### Task 6: `the_unwitting_heir`: Bộ Lễ Phục May Dở

**File:**
- Tạo: `tools/blender/characters/form_heir.py`, `form_textures.py`; trong `Forms/`: `top_form_heir`, `bottom_form_heir`, `shoes_form_heir`, `hat_form_heir` (mặt nạ trùm đầu), mỗi món hai dáng; texture ở `Art/Textures/characters/`
- Sửa: `build_wardrobe.py`, `outfit_palette.json`, `TraitorForms.cs`, `CharacterAssets.cs` (đo hông cho `top_form_*`), `HauntText.cs`, `HauntHud.cs`, `ui-strings.tsv`, `docs/art-credits.md`, `design/narrative/haunts/the_unwitting_heir.md`, `docs/superpowers/specs/2026-12-28-player-characters-design.md:118`
- Test: `HeirFormTests.cs`, mở rộng `FormModelTests.cs`, `HauntTextTests.cs`

**Interface:**
- Dùng: `TraitorForm`, `IFormStage` (Task 3), `Yoke` (Task 5).
- Tạo ra:
  - Nấc là đổi màu trong `outfit_palette.json`: `top_form_heir`, `top_form_heir_1`, `top_form_heir_2`. Áo có bốn ô vật liệu: nửa đầu, phần tư kế, vạt trước phải, lưng thêu.
  - `HauntText.RevealedKey(string scenarioId)`: `haunt.<id>.revealed` khi kịch bản có hình, còn lại là `haunt.traitor_revealed`.
  - Tên món theo mẫu `<ô>_form_<id>`, dùng cho mọi hình sau.

- [ ] **Bước 1:** Viết test thất bại:

```csharp
[Test] public void Velvet_grows_with_every_order()
    // diện tích nhung trên áo: nấc 0 = 0%; nấc 1 = 50% +- 5; nấc 2 = 75% +- 5
[Test] public void Right_front_panel_is_never_finished()          // vải mộc ở cả ba nấc
[Test] public void House_on_the_back_grows()                      // ba texture lưng khác nhau, số điểm chỉ bạc tăng dần
[TestCaseSource(nameof(People))] public void Mask_hides_the_whole_face_but_the_eyes(string id)
    // không đỉnh nào của mặt, tai lọt ra ngoài mặt nạ; tròng mắt nhìn thấy từ phía trước
[TestCaseSource(nameof(People))] public void Nothing_before_the_face_is_in_the_way(string id)
    // trong 15 cm quanh đường giữa, nhô < 4 cm; không chạm đèn pin, bộ đàm khi giơ tay
[TestCaseSource(nameof(People))] public void Legs_and_shoes_show(string id)      // gấu >= 15 cm khi đứng, đi, chạy
[TestCaseSource(nameof(People))] public void Form_stays_in_the_triangle_budget(string id)
[Test] public void No_traitor_form_glows()                        // mọi vật liệu của mọi hình: emission = 0
[Test] public void Heir_is_named_by_the_coat()
    // RevealedKey("the_unwitting_heir") == "haunt.the_unwitting_heir.revealed"
    // RevealedKey("midnight_rite") == HauntText.TraitorRevealedKey; khoá mới có trong AllKeys()
```

- [ ] **Bước 2:** Chạy ba lớp test. Mong đợi: FAIL ở assertion.
- [ ] **Bước 3:** Dựng đồ theo §5.2: vải mộc `#D3C4A1` có chỉ lược, nhung `#2F4372` thêu bạc, mặt nạ may khít có ly và vạch phấn, không bao thô, không miệng khâu. Áo bắt đầu từ `YOKE_LINE`. Mặt nạ ôm hợp của ba khuôn mặt mỗi dáng, cộng 4 mm.
- [ ] **Bước 4:** Thay đồ tạm trong `TraitorForms`; `IsPale = true`. Nhập chữ:

| Khoá | Tiếng Việt | English |
|---|---|---|
| `haunt.the_unwitting_heir.revealed` | Kẻ phản bội đã lộ diện: người mặc bộ lễ phục may dở | The traitor is revealed: the one in the half-sewn coat |

Không thêm dòng nào cho người thừa kế về việc họ đã thành gì: thiết kế cố ý như vậy.
- [ ] **Bước 5:** Chạy ba lớp test, `LocalizationCoverageTests`, rồi cả bộ. Mong đợi: PASS.
- [ ] **Bước 6:** Ảnh sáu người × ba nấc, trước và sau; ảnh 1, 3, 6, 10 m cạnh Shade, người chơi và hồn ma; hai ảnh mô phỏng mù màu cho Kofi và Henrik. Phim: đi, chạy, giơ đèn, nói bộ đàm, đánh, ngã.
- [ ] **Bước 7:** Cập nhật ba tài liệu ở trên. Commit `feat: dress the unwitting heir in a half-sewn coat`.

### Task 7: `caught_in_the_beam`: Người Hầu Quay Lưng

**File:**
- Tạo: `FacesAway.cs`, `tools/blender/figures/figure_servant.py`, `Art/Models/Figures/servant.fbx`, `Prefabs/Figures/BackwardServant.prefab`
- Sửa: `BeamHuntRules.cs`, `CaughtInTheBeamScenario.cs`, `MonsterFigureAssets.cs`, `docs/art-credits.md`, `design/narrative/haunts/caught_in_the_beam.md`
- Test: `BackwardServantTests.cs`, mở rộng `BeamHuntRulesTests.cs`

**Interface:**
- Dùng: `SpawnServer(..., MonsterSkin)`, `MonsterFigure` với `Glides = true` (Task 1).
- Tạo ra: `BeamHuntRules.SkinOf(int stillToCome) -> MonsterSkin`; `FacesAway.Turn(Vector3 viewer)`.

- [ ] **Bước 1:** Viết test thất bại:

```csharp
[TestCase(3)] [TestCase(4)] [TestCase(5)]
public void Only_the_last_to_appear_is_the_servant(int players)
    // gọi SkinOf cho Total(players) lần sinh: đúng một BackwardServant, ở lần cuối
[TestCase(0f)] [TestCase(90f)] [TestCase(180f)] [TestCase(270f)]
public void Every_viewer_sees_the_back(float around)     // góc giữa lưng và hướng tới người xem < 1 độ
[Test] public void Viewer_above_or_inside_does_not_spin_it() // khoảng cách ngang < 5 cm: giữ góc cũ, không NaN
[Test] public void Servant_never_glows()
[Test] public void Servant_fits_the_shade()              // cao <= 1,9 m + 8 cm nhấp nhô; ngang <= 0,8 m; gấu cách sàn 30 cm +- 3
[Test] public void Shroud_hides_every_part_of_it()       // tắt mọi Renderer con: không còn gì vẽ ra, kể cả hình xa
```

- [ ] **Bước 2:** Chạy hai lớp test. Mong đợi: FAIL ở assertion.
- [ ] **Bước 3:** Dựng hình theo §5.1: áo xám tro `#85837E`, tạp dề trắng, nơ to giữa lưng (chỗ sáng nhất), mũ nhỏ, tóc gọn trong mũ, cổ chân đi tất. `AddShade` lấy `SkinOf(unspawned)` sau khi trừ. `FacesAway` xoay theo camera đang vẽ trong `LateUpdate`, bỏ độ ngả của `MonsterSway`, giữ nhấp nhô.
- [ ] **Bước 4:** Chạy hai lớp test, rồi cả bộ. Mong đợi: PASS.
- [ ] **Bước 5:** Hai máy: hai người đứng hai phía đều thấy lưng; không ai soi thì không ai thấy; hồn ma thấy; hạ được như bóng thường. Ảnh 1, 3, 6, 10 m cạnh Shade.
- [ ] **Bước 6:** Cập nhật tài liệu kịch bản. Commit `feat: make the last shade of the beam hunt a servant who never turns round`.

### Task 8: `portrait_gaze`: Người Bị Khung Cắt

**File:**
- Tạo: `PortraitSitting.cs`, `PortraitFigure.cs`, `tools/blender/figures/figure_portrait.py`, `figure_faces.py`, `figure_textures.py`, `Art/Models/Figures/portrait.fbx`
- Sửa: `PortraitGazeScenario.cs`, `PortraitBossRules.cs`, `figure_poses.py`, `outfit_palette.json` (thêm trường `emission`), `CharacterPalette.cs`, `CreateCharacterMaterials.cs`, `ui-strings.tsv`, `docs/art-credits.md`, `design/narrative/haunts/portrait_gaze.md`
- Test: `PortraitSittingTests.cs`, `PortraitFigureTests.cs`, mở rộng `PortraitBossRulesTests.cs`

**Interface:**
- Dùng: controller và dáng của Task 2, mức sáng người dùng chọn ở Task 4.
- Tạo ra:
  - `enum GazePhase : byte { Free, Held, Escaped }`; `PortraitBossRules.Phase(GazeState state, double now) -> GazePhase`
  - `PortraitGazeScenario` thành `NetworkBehaviour`, có `NetworkVariable<GazePhase> Phase` (mọi máy đọc, máy chủ ghi)
  - `PortraitSitting.PoseAt(double serverTime) -> int` (0–3), `PortraitSitting.BlendSeconds(GazePhase) -> float`
  - `figure_faces.py`: mặt `augustin`, có tham số tuổi để giai đoạn 2 dùng lại. Không đặt trong `character_builds.FACES`, vì bảng đó sinh ra nhân vật chơi được.

- [ ] **Bước 1:** Viết test thất bại:

```csharp
[Test] public void Phase_tells_held_escaped_and_free()
    // Start → Free; bị soi → Held; soi đủ 5 giây → Escaped; 5,9 giây sau vẫn Escaped; 6,1 giây sau, không ai soi → Free
[Test] public void Pose_changes_about_once_a_second_and_never_to_itself()
    // quét 60 giây: mỗi dáng giữ 0,8–1,2 giây; hai dáng liền nhau khác nhau; đủ bốn dáng
[Test] public void Every_machine_picks_the_same_pose()  // cùng serverTime → cùng dáng
[Test] public void Free_snaps_and_escaped_flows()       // Free <= 0,08 giây; Escaped >= 0,5 giây
[Test] public void Held_stands_dead_still()
    // 2 giây ở Held: xương từ spine_01 trở lên lệch < 2 mm, bàn chân < 5 mm; tay phải cách ngực < 6 cm
[Test] public void Portrait_glows_only_at_the_canvas_edge()
    // đúng một vật liệu có emission, bằng mức đã chọn; không vật liệu MonsterEyes
[Test] public void Portrait_stays_in_the_triangle_budget()
```

- [ ] **Bước 2:** Chạy ba lớp test. Mong đợi: FAIL ở assertion.
- [ ] **Bước 3:** Dựng hình theo §5.1: râu sẫm, áo gấm nâu đỏ `#7A3426` sơn rạn; đỉnh đầu và hai vai xén phẳng lộ toan `#B8A27C`; dưới hông là nét phác; hai đôi mắt vẽ trước; sau lưng toan thô và thanh gỗ. Chỉnh năm dáng thành dáng ngồi mẫu thật. `Every_pose_fits_through_a_door` (Task 2) phải còn xanh với model này.
- [ ] **Bước 4:** Cài đặt. Máy chủ đặt `Phase` trong `BeginServer` và mỗi nhịp 0,1 giây; `PortraitFigure` trên từng máy đọc nó rồi chuyển dáng.
- [ ] **Bước 5:** Sửa chữ:

| Khoá | Tiếng Việt | English |
|---|---|---|
| `haunt.portrait_gaze.win_heroes` | Khung tranh từ nay để trống. Không còn ai đòi được ngắm nữa. | The frame stays empty now. No one in it asks to be looked at. |

- [ ] **Bước 6:** Chạy ba lớp test, `RpcPermissionTests`, `LocalizationCoverageTests`, rồi cả bộ. Mong đợi: PASS.
- [ ] **Bước 7:** Hai máy: soi thì đứng im trên cả hai; quá 5 giây thì cử động liền mạch dù đèn vẫn soi; người vào muộn thấy đúng trạng thái; hạ boss thì tan. Ảnh 1, 3, 6, 10 m, bật và tắt đèn; phim đủ ba trạng thái.
- [ ] **Bước 8:** Cập nhật tài liệu kịch bản. Commit `feat: let the portrait step out of its frame`.

### Task 9: Kiểm tổng, rồi DỪNG

- [ ] **Bước 1:** Cả bộ EditMode xanh. Build Development không lỗi.
- [ ] **Bước 2:** Chơi hết ba trận trên hai máy qua Relay. Dò lại hai kịch bản chưa có hình, một có boss (`walls_hunger`) và một có kẻ phản bội (`midnight_rite`): hình, câu chữ và cách biến mất như trước. Thêm `wexley_twins` và `the_sleepwalker`: tỉ lệ và màu mắt như trước.
- [ ] **Bước 3:** FPS 1920×1080 ở khu nặng nhất với 5 người, mỗi trận một lần đo với số Shade nhiều nhất: `portrait_gaze` 3, `caught_in_the_beam` 5, `the_unwitting_heir` 2. Đạt ≥ 60, so với mốc ở Task 4.
- [ ] **Bước 4:** Nhờ `art-director`, `technical-artist` và `narrative-director` soát ảnh, phim theo §4, §5.4 và §9. Sửa lỗi bắt buộc sửa, chụp lại.
- [ ] **Bước 5:** Kiểm repo: không có mã MPFB, model khối xám, ảnh tham khảo; mọi model và texture mới có dòng trong `docs/art-credits.md`.
- [ ] **Bước 6:** Ghi kết quả vào plan này, cập nhật lộ trình. Commit `docs: finish the first three haunt figures`.
- [ ] **Bước 7: DỪNG.** Trình ảnh và video để người dùng duyệt. Kèm bảng ảnh 6 m hiện 2 giây để người dùng đưa cho người chưa đọc tài liệu thử (§9); hình nào hỏng hai lần thì dùng cách dự phòng ở §10. Duyệt xong mới viết plan giai đoạn 2.
