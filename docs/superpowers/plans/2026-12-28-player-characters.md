# Nhân vật người chơi: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Thay hình người khối hộp bằng 6 nhân vật có trang phục tháo rời và bộ động tác, chọn ở màn hình chính.

**Kiến trúc:**
- **Blender:** script dựng thân bằng MPFB rồi cắt may từng món đồ từ lưới phụ của MPFB. Mỗi món xuất một FBX cho mỗi dáng, chung tên xương.
- **Game.Core:** dữ liệu và luật thuần có EditMode test: ô trang phục, bảng 6 nhân vật, biến thể khi chồng đồ, lựa chọn đã lưu, hướng di chuyển.
- **Game.Player:** `CharacterBody` lắp các mảnh lên một bộ xương lúc chạy. `PlayerLife` và `HitFlash` ra lệnh cho cả nhóm mảnh thay vì một `Renderer`.

**Công nghệ:** Unity 6000.7.1f1, URP 17.7, NGO 3.3.0, UI Toolkit, Unity Localization, Blender 5.3.1, MPFB 2.0.18, Quaternius Universal Animation Library 1 và 2 (bản miễn phí).

**Thiết kế:** `docs/superpowers/specs/2026-12-28-player-characters-design.md`, đọc hết trước khi làm.

**Issue:** milestone 13 "Nhân vật người chơi — trang phục tháo rời, động tác", #94–#102 tương ứng Task 1–9.

## Ràng buộc chung

- **Con số từ thiết kế:**

| Mục | Con số |
|---|---|
| Nhân vật | 6 người, 3 nữ 3 nam; 2 dáng; chiều cao ±3% |
| Ngân sách | ≤ 25.000 tam giác mỗi người đủ đồ, có LOD xa; texture 1K mỗi món |
| FPS | ≥ 60 với 5 nhân vật trong khung ở khu nặng nhất, 1920×1080, build Development, Apple M4; nhà không có người ≥ 90 |
| Va chạm, mắt | Cao 1,8 m, bán kính 0,35 m, mắt 1,6 m: không đổi |
| Tốc độ | Đi 3 m/s, chạy 4 + 0,25 × Speed: không đổi |
| Ngã khi chết | Ngã khoảng 1 s, tan thành sương 1 s, không để lại xác |

- **Cấm:** nhân vật giống ảnh tham khảo hoặc Betrayal (danh sách ở mục 2 của thiết kế); thân trần; Mixamo; tài nguyên không phải CC0; bản trả phí của Quaternius; đưa mã MPFB hay ảnh tham khảo vào repo.
- **Động tác chỉ là hình ảnh:** không đổi luật, tầm, hồi chiêu, gốc luồng sáng đèn pin.
- **Quy ước:** tài liệu tiếng Việt; code, tên file, commit tiếng Anh; file code < 200 dòng; mọi chữ trên màn hình qua `tools/unity/localization/ui-strings.tsv` rồi `CreateLocalizationAssets`; mọi tài nguyên có dòng trong `docs/art-credits.md`.
- **MPFB:** cài vào thư mục riêng qua biến `BLENDER_USER_RESOURCES`, không đụng Blender của người dùng. Script nháp ở `~/Desktop/indie-game-nhan-vat-nhap/scripts` dùng để tham khảo cách gọi MPFB và cách cắt may.
- **Ảnh kiểm tra:** luôn dựng người đã mặc đồ.
- **Lệnh** (chạy trong `~/Projects/indie-game`; các script tiện ích cũ trong scratchpad đã mất, viết lại khi cần):
  - Biên dịch: `unity recompile .`, rồi `unity command console get | grep -oE 'error CS[^"]*'`. Luôn biên dịch trước khi chạy test hoặc generator.
  - Test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly > out.txt`, đếm `\sPassed\s` và `\sFailed\s`. Một lớp: `--filter Game.Tests.EditMode.<Lớp>`.
  - Generator: `unity command script run --wait --file tools/unity/<X>.cs --entry <X>.Run`, khi không ở play mode. Chạy `CreateAtmosphere` sau `CreateMenuAndNetworkAssets` và `CreatePlayerAndHouseScene`.
  - Build: `unity command build run --target StandaloneOSX --output-path Builds/mac/IndieGame.app --options '["Development"]' --confirm`.
  - Trước commit: `git checkout -- ProjectSettings/ProjectSettings.asset Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`; trả lại file chỉ đổi fileID; không add `ProjectSettings/Packages/com.unity.dedicated-server/` và `com.unity.services.core/`.
- **Mỗi task xong:** toàn bộ EditMode xanh, tick task kèm "Ghi chú khi làm", commit trên máy. Chỉ push khi người dùng yêu cầu.

## Điểm cần soi kỹ khi review

1. **Hồn ma hoặc kẻ phản bội bị lộ:** một mảnh quên đổi vật liệu hay quên ẩn. Người sống không được thấy bất kỳ mảnh nào của hồn ma, kể cả đồ cầm tay (Task 4, 5).
2. **Trạng thái đến trước thân:** người vào giữa ván nhận `IsGhost`, phe và id nhân vật trước khi mặc đồ xong. Mặc xong phải áp lại đúng hình (Task 4).
3. **Id nhân vật lạ** từ máy có bản game khác hoặc dữ liệu lưu hỏng: dùng nhân vật đầu tiên, không lỗi (Task 3, 4).
4. **Dời chỗ tức thì** (hồi sinh, bị dời) làm tốc độ đo được vọt lên: không được giật sang động tác chạy (Task 5).
5. **Người vào muộn thành hồn ma** không được diễn cảnh ngã (Task 6).

---

### Task 1: Thử rủi ro, đưa người và động tác vào Unity

**File:**
- Tạo: `tools/blender/characters/mpfb_setup.sh`, `mpfb_api.py`, `build_body.py`, `convert_clips.py`
- Tạo: `Assets/Game/Art/Models/Characters/body_f.fbx`, `Assets/Game/Art/Animation/survivor_clips.fbx`
- Tạo: `Assets/Game/Tests/EditMode/CharacterModelTests.cs`
- Sửa: `docs/art-credits.md`

**Interface tạo ra:**
- `mpfb_setup.sh <dir>`: tải MPFB 2.0.18 và gói `makehuman_system_assets_cc0.zip`, kiểm SHA-256, cài vào `<dir>`. SHA đã đo ngày 2026-12-28: MPFB `ada7c4ff11e79cf6ed9b441bccabc52c9359f2848b988f66e89c14c30b21fed7`, gói CC0 `b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107`.
- `mpfb_api.py`: `create_person(build, macro, skin, targets) -> Person` với `Person.rig`, `Person.basemesh`.
- Tên xương theo rig `game_engine` của MPFB (53 xương: `pelvis`, `spine_01`, `hand_l`…). Mọi FBX sau này dùng đúng tên này.

- [x] **Bước 1:** Lấy hai thư viện Quaternius bản miễn phí từ itch.io. Script không tải được thì nhờ người dùng tải hộ. Ghi danh sách clip thật vào "Ghi chú khi làm" và đánh dấu clip nào phủ được bảng ở mục 4.4 của thiết kế.
- [x] **Bước 2:** Viết test thất bại:

```csharp
[Test]
public void Female_body_uses_the_shared_skeleton()
{
    var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Art/Models/Characters/body_f.fbx");
    var bones = model.GetComponentInChildren<SkinnedMeshRenderer>().bones.Select(b => b.name);
    Assert.That(bones, Is.SupersetOf(new[] { "head", "neck_01", "hand_l", "hand_r" }));
    Assert.That(ModelBounds.Of("Assets/Game/Art/Models/Characters/body_f.fbx").min.y, Is.GreaterThan(0.6f), "no skin below the hands");
}

[TestCase("Idle"), TestCase("WalkForward")]
public void Clip_exists_and_loops(string name)
```

- [x] **Bước 3:** Chạy `--filter Game.Tests.EditMode.CharacterModelTests`. Mong đợi: FAIL vì chưa có model.
- [x] **Bước 4:** `build_body.py` xuất `body_f.fbx`: chỉ đầu, cổ, bàn tay, kèm toàn bộ xương. `convert_clips.py` đưa `Idle` và `WalkForward` sang bộ xương này, tại chỗ (không root motion).
- [x] **Bước 5:** Chạy lại test. Mong đợi: PASS.
- [x] **Bước 6:** Trong một scene tạm, cho thân cùng một món đồ nháp đi 10 giây, đổi món lúc đang đi. Chụp 3 góc.
- [x] **Cửa quyết định:** thân hoặc đổi đồ không chạy được trong Unity thì **dừng, báo người dùng**. Chỉ động tác hỏng thì ghi lại và Task 5 tự làm động tác trong Blender.
- [x] **Bước 7:** Xoá scene tạm. Commit `feat: character body and clip pipeline`.

**Ghi chú khi làm (2026-12-28)**
- **Qua cửa quyết định:** trong Unity, Linh mặc đồ nháp đi bộ bình thường; đổi áo khoác sang áo len giữa chừng không mất xương nào (`missingBones=0`). Đồ nháp đã xoá.
- **Tên file đổi so với plan:** mỗi nhân vật một file thân `Models/Characters/Bodies/<id>.fbx`; động tác có hai file `Animation/clips_f.fbx`, `clips_m.fbx`, chuyển sẵn cho từng dáng. Hai dáng dùng chung tên xương nhưng dài ngắn khác nhau.
- **Dùng rig Generic, không dùng Humanoid**, vì tên xương hai bên đã trùng nhau.
- Một dáng (nữ/nam) cố định từ cổ trở xuống, chỉ khuôn mặt khác nhau. Nhờ vậy món đồ nào của dáng đó cũng vừa mọi người.
- **Động tác có sẵn trong bản miễn phí:** đứng thở, đi tới, chạy, ngã (`Death01`), trúng đòn (`Hit_Chest`), vung tay (`Punch_Cross`, `Melee_Hook`), tung đòn (`Spell_Simple_Shoot`), thao tác (`Interact`, `PickUp_Table`), soi đèn (`Idle_Torch_Loop`), bộ đàm (`Idle_TalkingPhone_Loop`). **Thiếu:** đi lùi và đi ngang trái/phải, Task 5 tự làm.
- `Idle_Loop` đứng dang tay hơi rộng, Task 5 khép lại hoặc chọn clip khác.
- Da của Linh đang 14.956 tam giác, quá nhiều so với mức 25.000 cho cả người. Task 2 giảm.

### Task 2: Kho đồ và Linh trong Blender

**File:**
- Tạo trong `tools/blender/characters/`: `tailor.py` (cắt, phồng, nếp, viền), `wardrobe_tops.py`, `wardrobe_bottoms.py`, `wardrobe_accessories.py`, `outfit_textures.py`, `build_wardrobe.py`, `render_combos.py`
- Tạo: `Assets/Game/Art/Models/Characters/Items/<itemId>_<f|m>[_<variant>].fbx`, `Assets/Game/Art/Textures/characters/`
- Test: `Assets/Game/Tests/EditMode/WardrobeModelTests.cs`

**Interface tạo ra:**
- Id món: `<slot>_<tên>`, ví dụ `top_parka_linh`, `bottom_jeans`, `shoes_low_boots`, `hat_pom_beanie`, `scarf_red`, `gloves_wool`, `hair_ponytail`.
- Biến thể: `hair_*` có `underhat`; `bottom_*` dạng quần có `tucked` (ống trong bốt cao).
- `build_wardrobe.py -- --build f|m --items all|<id,…>`; `render_combos.py -- --build f|m <thư mục ảnh>`.

- [x] **Bước 1:** Viết test thất bại trên từng FBX trong `Items/`: tên xương là tập con của thân cùng dáng; có vật liệu, UV; tổng tam giác bộ mặc định của Linh cùng thân ≤ 25.000; món áo phủ xuống dưới cạp quần ít nhất 3 cm; có LOD xa cho áo, quần, tóc.
- [x] **Bước 2:** Chạy test. Mong đợi: FAIL vì chưa có món nào.
- [x] **Bước 3:** Dựng bộ mặc định của Linh (dáng f): áo khoác hai màu vàng nghệ và xanh đen có khoá kéo, túi, đường may; khăn đỏ; mũ len có quả bông; jean; bốt nâu thấp; tóc đuôi ngựa kèm `underhat`.
- [x] **Bước 4:** Dựng bộ thứ hai để thử đổi đồ: áo len, váy kèm tất, bốt cao, găng tay.
- [x] **Bước 5:** Vẽ texture 1K từ vải CC0 (vân len, nhung kẻ, jean, vải khoác) gồm màu, normal, độ nhám. Đường phân màu đi theo đường cắt, không răng cưa.
- [x] **Bước 6:** Chạy test. Mong đợi: PASS.
- [x] **Bước 7:** `render_combos.py` chụp mọi cặp áo × dưới, dưới × giày, mũ × tóc ở tư thế đứng, bước dài, giơ tay. Xem từng ảnh, sửa tới khi không lún, không hở.
- [x] **Bước 8:** Ghi nguồn. Commit `feat: wardrobe pipeline and linh's outfits`.

**Ghi chú khi làm (2026-12-28)**
- Linh mặc đủ đồ: 24.8 nghìn tam giác, dưới mức 25.000. Toàn bộ EditMode 1461 test xanh.
- Vải dùng ảnh **xám lặp lại được, nhuộm màu bằng vật liệu**. Muốn thêm màu áo mới chỉ cần thêm một dòng trong `outfit_palette.json`, không cần ảnh mới. Unity và Blender đọc chung file này.
- Hai file ngoài plan: `face_textures.py` (da, mắt, tóc) và `tools/unity/CreateCharacterMaterials.cs` (tạo vật liệu, gắn vào model). Chạy lại file sau mỗi khi xuất model mới.
- Bàn tay là mảnh riêng (`Hands`) để găng tay thay được. Mỗi món có lưới `near`; áo, quần, tóc có thêm `far` cho khoảng cách xa.
- Ảnh da gốc là ảnh toàn thân nên không đưa vào repo; chỉ cắt phần mặt, gáy, bàn tay.
- Đầu phóng to 7% cho cân với áo khoác dày. Tóc đuôi ngựa thêm mái và lọn bên tai vì mẫu gốc để lộ trán quá cao.
- Đã xem đủ 28 ảnh tổ hợp áo × dưới, dưới × giày, mũ × tóc ở ba tư thế.

### Task 3: Luật nhân vật và trang phục (Core)

**File:**
- Tạo trong `Assets/Game/Scripts/Core/`: `OutfitSlot.cs`, `Outfit.cs`, `CharacterProfile.cs`, `CharacterRoster.cs`, `CharacterChoice.cs`, `StepDirection.cs`
- Test: `OutfitTests.cs`, `CharacterRosterTests.cs`, `CharacterChoiceTests.cs`, `StepDirectionTests.cs`

**Interface tạo ra:**
```csharp
public enum OutfitSlot { Hair, Hat, Scarf, Top, Bottom, Shoes, Gloves }
public enum BodyBuild { Female, Male }
public sealed class Outfit
{
    public Outfit(IReadOnlyDictionary<OutfitSlot, string> items);   // throws ArgumentException when Top, Bottom or Shoes is missing
    public string Item(OutfitSlot slot);                             // null when empty
    public Outfit With(OutfitSlot slot, string itemId);              // null itemId empties an optional slot
    public string Variant(OutfitSlot slot);                          // "underhat", "tucked" or null
}
public sealed record CharacterProfile(string Id, string Name, BodyBuild Build, float Height, Color Signature, Outfit Outfit);
public static class CharacterRoster { public static IReadOnlyList<CharacterProfile> All; public static CharacterProfile For(string id); } // unknown or null id → All[0]
public static class CharacterChoice { public const string PlayerPrefsKey = "character"; public static string Resolve(string saved, int roll); public static string Step(string id, int by); }
public static class StepDirection { public static Vector2 Local(Vector3 from, Vector3 to, float yawDegrees, float seconds); } // m/s; x right, y forward; zero on a teleport
```

- [x] **Bước 1:** Viết test thất bại. Các khẳng định chính:

```csharp
Assert.That(() => new Outfit(new Dictionary<OutfitSlot, string> { [OutfitSlot.Top] = "top_a", [OutfitSlot.Bottom] = "bottom_a" }), Throws.ArgumentException);
Assert.That(dressed.With(OutfitSlot.Hat, "hat_a").Variant(OutfitSlot.Hair), Is.EqualTo("underhat"));
Assert.That(dressed.With(OutfitSlot.Hat, null).Variant(OutfitSlot.Hair), Is.Null);
Assert.That(dressed.With(OutfitSlot.Shoes, "shoes_high_boots").Variant(OutfitSlot.Bottom), Is.EqualTo("tucked"));
Assert.That(dressed.With(OutfitSlot.Hat, "hat_a").Item(OutfitSlot.Top), Is.EqualTo(dressed.Item(OutfitSlot.Top)));

Assert.That(CharacterRoster.All.Select(c => c.Id), Is.EqualTo(new[] { "linh", "marta", "amara", "tomas", "kofi", "henrik" }));
Assert.That(CharacterRoster.All.Count(c => c.Build == BodyBuild.Female), Is.EqualTo(3));
Assert.That(CharacterRoster.All.Select(c => c.Height), Is.All.InRange(0.97f, 1.03f));
Assert.That(CharacterRoster.All.Select(c => c.Outfit.Item(OutfitSlot.Top)), Is.Unique);
Assert.That(CharacterRoster.For("nobody").Id, Is.EqualTo("linh"));
Assert.That(CharacterRoster.For(null).Id, Is.EqualTo("linh"));

Assert.That(CharacterChoice.Resolve("kofi", 0), Is.EqualTo("kofi"));
Assert.That(CharacterChoice.Resolve("", 3), Is.EqualTo("tomas"));
Assert.That(CharacterChoice.Step("henrik", 1), Is.EqualTo("linh"));
Assert.That(CharacterChoice.Step("linh", -1), Is.EqualTo("henrik"));

Assert.That(StepDirection.Local(Vector3.zero, new Vector3(0.3f, 0f, 0f), 90f, 0.1f).y, Is.EqualTo(3f).Within(0.01f));   // facing +x, moving +x = forward
Assert.That(StepDirection.Local(Vector3.zero, new Vector3(20f, 0f, 0f), 0f, 0.1f), Is.EqualTo(Vector2.zero));              // teleport
Assert.That(StepDirection.Local(Vector3.zero, Vector3.one, 0f, 0f), Is.EqualTo(Vector2.zero));
```

  Mọi cặp màu chủ đạo trong `CharacterRoster` cách nhau ít nhất 0,25 theo khoảng cách RGB.
- [x] **Bước 2:** Thêm khai báo rỗng cho đủ biên dịch, chạy 4 lớp test. Mong đợi: FAIL ở khẳng định.
- [x] **Bước 3:** Cài đặt. Dời chỗ tức thì là nhanh hơn 12 m/s. Bốt cao nhận theo tiền tố `shoes_high_`; váy (`bottom_skirt_`) không có biến thể `tucked`. Dữ liệu 6 người theo bảng 4.1 của thiết kế.
- [x] **Bước 4:** Chạy lại, rồi cả bộ EditMode. Mong đợi: PASS.
- [x] **Bước 5:** Commit `feat: character roster and outfit rules`.

**Ghi chú khi làm (2026-12-28)**
- 30 test mới, đỏ trước rồi xanh. `CharacterProfile` là class thường thay vì `record`, vì Unity chưa hỗ trợ sẵn cú pháp đó.
- Lưu hỏng (id lạ) thì về Linh; **chưa từng lưu** thì chọn ngẫu nhiên.

### Task 4: Mặc đồ trong game

**File:**
- Tạo: `Assets/Game/Scripts/Player/CharacterCatalog.cs` (ScriptableObject), `CharacterBody.cs`, `PlayerCharacter.cs`
- Tạo: `Assets/Game/Editor/CharacterAssets.cs` (thay `SurvivorAssets.cs`), `tools/unity/CreateCharacterCatalog.cs`
- Sửa: `PlayerLife.cs`, `HitFlash.cs`, `tools/unity/CreatePlayerAndHouseScene.cs`, `tools/unity/CreateMonsterPrefabs.cs`
- Test: tạo `CharacterBodyTests.cs`, `CharacterCatalogTests.cs`; sửa `MonsterModelTests.cs`, `SurvivorModelTests.cs`
- Xoá khi hết nơi dùng: `survivor.fbx`, `survivor_atlas.png`, `build_character.py`, `survivor_atlas.py`

**Interface:**
- Dùng: `Outfit`, `CharacterRoster`, `BodyView.For(...)`.
- Tạo ra:
```csharp
public enum BodyLook { Normal, Traitor, Ghost }
public sealed class CharacterBody : MonoBehaviour
{
    public event Action Dressed;
    public Animator Animator { get; }
    public IReadOnlyList<Renderer> Parts { get; }
    public void Dress(CharacterProfile profile, Outfit outfit);   // the profile gives head, build and height
    public void AddHeld(Renderer part);
    public void Show(BodyMode mode, BodyLook look);   // remembered and applied again after every Dress / AddHeld
}
public sealed class PlayerCharacter : NetworkBehaviour { public readonly NetworkVariable<FixedString32Bytes> Id; } // owner writes
public void HitFlash.SetRenderers(IReadOnlyList<Renderer> parts);
```

- [x] **Bước 1:** Viết test thất bại trên prefab dựng trong EditMode:
  - mặc bộ Linh xong, mọi mảnh có xương khác null và thuộc cùng một bộ xương;
  - `Show(Hidden, Ghost)` rồi mới `Dress`: mọi mảnh vẫn tắt;
  - `Show(Visible, Traitor)`: mọi mảnh dùng vật liệu kẻ phản bội; về `Normal` thì mỗi mảnh nhận lại vật liệu gốc;
  - `Show(ShadowsOnly, Normal)`: mọi mảnh `ShadowCastingMode.ShadowsOnly`;
  - đổi mũ khi đang mặc: mảnh áo giữ nguyên, tóc sang `underhat`, không còn mảnh cũ sót lại;
  - danh mục có đủ mọi món và biến thể mà `CharacterRoster` cần; món thiếu dáng m được liệt kê tên (Task 7 bỏ ngoại lệ này);
  - loé trắng tác động lên mọi mảnh, và quái vẫn loé như cũ.
- [x] **Bước 2:** Chạy. Mong đợi: FAIL.
- [x] **Bước 3:** Cài đặt `CharacterBody` và danh mục. Hồn ma dùng một vật liệu trắng mờ có ghi độ sâu để không nhìn xuyên các lớp đồ bên trong.
- [x] **Bước 4:** Chuyển `PlayerLife.ApplyLook` sang `CharacterBody.Show`, `HitFlash` sang danh sách `Renderer`. Người chủ ghi id vào `PlayerCharacter.Id` từ `CharacterChoice` khi spawn; mọi máy mặc đồ theo `CharacterRoster.For`. Nhân vật chưa dựng xong thì tạm dùng hình của Linh cho tới Task 7.
- [x] **Bước 5:** Đèn pin của mình bỏ qua thân mình: đặt mảnh của chủ nhân vật ở một rendering layer riêng, bật `customShadowLayers` trên `UniversalAdditionalLightData` của `beam` và loại layer đó. Test: `beam` của chủ không gồm layer thân mình; đèn của người khác giữ như cũ.
- [x] **Bước 6:** Chạy lại generator Player, quái, scene, `CreateAtmosphere`; cả bộ EditMode. Mong đợi: PASS.
- [x] **Bước 7:** Hai máy: thấy nhau đúng hình; kẻ phản bội đen toàn thân; người sống không thấy mảnh nào của hồn ma; hồn ma thấy hồn ma; hồi sinh hiện lại; người vào giữa ván thấy đúng tất cả.
- [x] **Bước 8:** Commit `feat: players wear modular characters`.

**Ghi chú khi làm (2026-12-28)**
- `Dress` nhận cả `CharacterProfile`, vì mỗi người một khuôn mặt. Đổi đồ thì chỉ món thay đổi được tháo lắp; đổi người thì dựng lại cả bộ xương.
- Hồn ma: ghi độ sâu trong cùng một vật liệu chưa đủ (URP/Lit tự tắt ghi độ sâu khi trong suốt, và mặt vẫn lộ tóc phía sau). Dùng shader `Game/Ghost` cùng một renderer feature `GhostDepth` vẽ độ sâu của mọi hồn ma trước, thêm bằng `tools/unity/AddGhostDepthFeature.cs`.
- Khoảng 6 m trở ra thì dùng lưới nhẹ (`far`), món không có lưới nhẹ giữ lưới thường.
- Animator bật lại khi hồi sinh. Trước đây hồi sinh xong người vẫn đứng cứng.
- Hai máy: đủ các trạng thái ở Bước 7 và loé trắng, đều đúng trên cả hai máy.

### Task 5: Động tác và đồ cầm tay

**File:**
- Sửa: `convert_clips.py`, `PlayerAnimation.cs`, `PlayerCombat.cs`, `PsychicCaster.cs`, `PlayerInteractor.cs`, generator Player
- Tạo: `Assets/Game/Scripts/Player/PlayerGestures.cs`, `HeldItems.cs`; `Assets/Game/Scripts/Core/SurvivorPose.cs`; `Assets/Game/Editor/CharacterAnimator.cs`; `tools/blender/characters/build_held_items.py`; `Models/Characters/Held/flashlight.fbx`, `walkie.fbx`
- Xoá: `SurvivorGait.cs` và test của nó, khi `StepDirection` đã thay hết
- Test: `SurvivorPoseTests.cs`, `CharacterAnimatorTests.cs`

**Interface:**
- Dùng: `StepDirection.Local`, `CharacterBody.Animator`, `CharacterBody.AddHeld`, `PlayerWalkie.IsTransmitting`, `PlayerWalkie.HasWalkie`, `PlayerFlashlight.IsOn`, `PlayerLookSync.Pitch`.
- Tạo ra:
```csharp
public enum Gesture { Swing, Cast, Reach, Hit }
public sealed class PlayerGestures : NetworkBehaviour
{
    public event Action<Gesture> Played;
    public void PlayServer(Gesture gesture);   // host → everyone
    public void PlayOwner(Gesture gesture);    // owner → everyone; Reach only
}
public static class SurvivorPose { public static bool TorchUp(bool isOn, bool isGhost); public static bool RadioUp(bool hasWalkie, bool transmitting, bool isGhost); }
```
- Tham số Animator: `MoveX`, `MoveY` (m/s), `StepRate`, `TorchUp`, `LookPitch`, `RadioUp`, trigger `Swing`, `Cast`, `Reach`, `Hit`.
- Clip: `Idle`, `WalkForward`, `WalkBack`, `WalkLeft`, `WalkRight`, `Run`, `Fall`, `Hit`, `Swing`, `Cast`, `Reach`, `TorchUp`, `TorchLevel`, `TorchDown`, `Radio`.

- [x] **Bước 1:** Viết test thất bại: đủ 15 clip; 6 clip di chuyển lặp, còn lại không lặp trừ tư thế giữ; controller có đủ tham số; lớp tay trái chỉ tác động tay trái, lớp tay phải chỉ tác động nửa trên bên phải; `TorchUp(true, true)` sai; `RadioUp(false, true, false)` sai.
- [x] **Bước 2:** Chạy. Mong đợi: FAIL.
- [x] **Bước 3:** Làm clip: chuyển từ Quaternius, thiếu thì đặt khung hình trong Blender. Blend tree 2D theo `MoveX`, `MoveY` với mốc 3 m/s cho đi và 5 m/s cho chạy; `StepRate` = tốc độ thật / mốc.
- [x] **Bước 4:** `PlayerGestures`: `Swing` phát sau khi `AttackRpc` qua kiểm tra hồi chiêu, kể cả đánh hụt; `Cast` phát cùng `BoltRpc`; `Reach` phát từ `PlayerInteractor` khi bấm E hợp lệ; `Hit` theo `HitFlash.Flashed`.
- [x] **Bước 5:** Model đèn pin ở tay trái, bộ đàm ở hông phải và lên tay phải khi nói. Không có bộ đàm thì ẩn. `beam` giữ nguyên vị trí.
- [x] **Bước 6:** Test trượt chân: ở 3 m/s và 5 m/s, bàn chân trụ trôi không quá 5 cm mỗi bước, đo bằng cách lấy mẫu clip trong EditMode.
- [x] **Bước 7:** Cả bộ EditMode xanh. Hai máy: xem từng động tác ở bảng 4.4 (trừ ngã) từ máy kia, và lúc bị dời chỗ không giật sang chạy.
- [x] **Bước 8:** Commit `feat: character animations and held items`.

**Ghi chú khi làm:**
- Clip làm bằng `motion.py`, `gait.py`, `arm_poses.py`, `clip_table.py`: trộn đi và chạy của Quaternius, ghim bàn chân trụ xuống sàn, đổi hướng cho đi ngang và đi lùi. Có thêm hai clip `WalkBackLeft`, `WalkBackRight` nên tổng cộng là 17.
- `StepRate` chỉ lớn hơn 1 khi nhanh hơn clip nhanh nhất (5 m/s về phía trước, 3 m/s các hướng khác). Dưới mức đó blend tree đã tự rút ngắn bước chân.
- Đo trong EditMode: chân trụ trôi dưới 5 cm ở cả năm hướng.
- Bộ đàm dùng lại hình của món `spare_walkie`; đèn pin dựng mới.
- `PlayerRelocator` chuyển sang `NetworkTransform.Teleport`. Trước đó máy khác thấy người bị dời chỗ trượt qua tường và giật vài bước chạy (tới 4 m/s); giờ là 0.
- Hai máy: soi đèn (ngang, ngẩng, cúi, tắt), nói bộ đàm, mất bộ đàm, đánh hụt, tung đòn tâm linh, bấm E, trúng đòn, đi bốn hướng và chạy đều thấy đúng từ máy kia.

### Task 6: Ngã xuống, và duyệt Linh

**File:**
- Tạo: `Assets/Game/Scripts/Player/FallenBody.cs`, `Assets/Game/Scripts/Core/FallRules.cs`
- Sửa: `PlayerLife.cs`, `HauntNetwork.Deaths.cs`, `CharacterBody.cs`
- Test: `FallRulesTests.cs`

**Interface tạo ra:** `PlayerLife.BecomeGhostServer(bool showFall = true)`; `FallRules.Alpha(float age)`: 1 tới 1,0 s, giảm đều về 0 ở 2,0 s.

- [x] **Bước 1:** Test thất bại: `Alpha(0.9f) == 1`, `Alpha(1.5f) == 0.5` (±0,01), `Alpha(2f) == 0`, `Alpha(5f) == 0`.
- [x] **Bước 2:** Chạy, thấy FAIL. Cài đặt: host báo mọi máy; mỗi máy tạo một bản sao thân tại chỗ (không va chạm, không đồng bộ), diễn `Fall`, tan thành sương rồi tự xoá. Máy của người chết không tạo. `GhostLateJoinersServer` gọi với `showFall: false`.
- [x] **Bước 3:** Hai máy: chết thường, chết khi là kẻ phản bội, chết rồi hồi sinh trong lúc bản sao còn đó, vào giữa Haunt (không có cảnh ngã).
- [x] **Bước 4:** Đổi bộ thứ hai cho Linh lúc đang chơi bằng eval. Mọi động tác vẫn đúng.
- [x] **Bước 5:** Đo FPS với 5 Linh ở khu nặng nhất và khi không có người. Dưới mức thì giảm lưới, hạ texture, rồi mới gộp mảnh. Ghi số đo.
- [x] **Bước 6:** Commit `feat: fallen players dissolve into mist`.
- [x] **Bước 7: DỪNG.** Gửi người dùng ảnh trong game (dưới đèn pin, cận mặt, hai bộ đồ, kẻ phản bội, hồn ma), đoạn quay các động tác và số FPS. Chờ duyệt.

**Ghi chú khi làm:**
- Bản sao thân là prefab `FallenBody`. Nó tan bằng shader riêng `Game/Melting` (hạt mịn dần biến mất, viền lạnh) kèm làn sương `GhostMist` có sẵn, vì vật liệu quần áo không trong suốt được.
- Người đã là hồn ma thì gọi lại không ngã thêm lần nữa.
- Hai máy: chết thường, chết khi là kẻ phản bội (ngã với thân đen), host chết nhìn từ client, hồi sinh khi bản sao còn đó, và `showFall: false` đều đúng. Máy của người chết không có bản sao. Trong một ván Haunt thật (`walls_hunger`): người bị Boss giết có cảnh ngã, người vào muộn thành hồn ma mà không có cảnh ngã.
- Bộ đồ thứ hai (áo len, váy, bốt cao, găng) đổi lúc đang chơi: đứng, đánh, với tay, trúng đòn, nói bộ đàm, kẻ phản bội và hồn ma đều đúng.
- FPS (bản build Development tự làm host, 1920×1080, Apple M4, không khoá FPS, 5 Linh đủ đồ có đèn pin, trung bình 10 s mỗi hướng nhìn):

| Khu | Không có người | 5 Linh |
|---|---|---|
| hall | 261–287 | 228–248 |
| stairs_lower | 228–256 | 204–231 |

**Sửa theo góp ý khi duyệt (2026-12-29):** tay cầm đồ trông sợ, mặt cứng; sau đó người dùng gửi video Invokyr để tham khảo cách cử động và đồng ý 4 điểm dưới đây. Chỉ học nguyên tắc, động tác tự làm.
- **Tay:** ngón khép theo hình món đồ (`hand_poses.py`), cổ tay thẳng, tay không cầm gì thì buông lỏng.
- **Đèn pin:** giơ cạnh mắt khi bật, đầu đèn phía ngón út, cẳng tay dựng đứng; tắt đèn thì hạ tay. Máy người khác vẽ ánh sáng từ đầu đèn trên tay; trúng sáng vẫn tính từ điểm cũ cạnh mắt (`PlayerFlashlight.Origin`).
- **Đầu và lưng:** cúi, ngẩng theo hướng nhìn (`LookBend`, `LivingSpine`). Động tác tay cầm đèn chừa phần góc mà lưng đã cúi: sửa một bên thì phải sửa bên kia (`AIM_UP`, `AIM_DOWN` trong `clip_table.py`).
- **Xoay người:** đầu và vai quay trước; lệch quá 45°, hoặc quá 12° trong 0,9 s, thì chân bước theo (`FeetTurn`, clip `TurnLeft` / `TurnRight`).
- **Mặt:** chớp mắt, liếc, ba hình miệng Open / Wide / Round đổi qua lại khi nói, có răng trên. Chết thì nhắm mắt.
- **Khung bao:** mỗi mảnh dùng khung rộng quanh hông (`CharacterBody.Enclose`), vì khung của model chỉ vừa tư thế gốc và tay giơ lên sẽ không được vẽ khi đứng sát.

**Sửa theo một lượt review độc lập (2026-12-29):** agent khác xem phim và ảnh, nêu 12 điểm; sửa 11 điểm.
- **Dáng đi:** thân thẳng, bước dài, bàn chân đứng yên khi chạm đất (`gait.py`). Đi 3 m/s vẫn là nửa đi nửa chạy vì tốc độ thật nhanh hơn đi bộ thường.
- **Động tác tự làm** (`acts.py`): trúng đòn giật cả người; ngã đổ ra sau từ thế đứng, không ngồi xổm trước. Vung tay, tung đòn, với tay có thêm clip đuôi `Body` để lưng và vai xoay theo, cộng dồn ở lớp Jolt nên chân vẫn bước.
- **Quần áo:** áo khoác gọn hơn, đường nối hai màu thẳng (nay ở `top_block.py`), có lớp lót trong gấu áo, khăn nằm sát ngực. Bộ đàm treo thẳng đứng.
- **Mặt và tóc:** bỏ mi dưới, khoé miệng bớt cong, tóc mái nhiều lớp và bớt bóng. Khi nói thì gật, nghiêng đầu và nhướng mày. Màn che sau miệng khép vào trong má.
- **Không sửa:** đèn pin che một phần mặt, vì người dùng đã chọn giơ đèn cạnh mắt.
- FPS, 1920×1080: hall không người 246–283, 5 Linh 224–259; stairs_lower không người 228–265, 5 Linh 209–235.
- Lỗi nhỏ còn lại (vệt sáng ở khoé miệng đã sửa ở lượt dưới): nhìn gần như ngang mặt (trên 45°) lúc há to có thể lọt một khe rất nhỏ ở khoé.

**Sửa theo góp ý của `art-director`, `unity-shader-specialist`, `technical-artist` và Sonnet (2026-12-29):** người dùng đồng ý toàn bộ đề xuất.
- **Áo:** `top_block.py` dựng mọi áo từ một bảng số đo `Cut`. Đường phân màu ở ngang nách, thân áo thẳng, nẹp và nắp túi gọn. Gấu áo gắn vào 4 xương mới, chạy bằng `HangingHem`.
- **Màu:** tách khỏi hình (`outfit_palette.json`: `recolours` và màu `wearer`). Id món đồ không còn tên người: `top_parka`, `top_sweater_cable`.
- **Tóc:** cắt thành sợi (`hair_cards.py`, `hair_scalp.py`), texture tự vẽ (`hair_textures.py`).
- **Hồn ma, kẻ phản bội:** `BodyLooks` giữ tóc, mi, mắt; hồn ma nhìn xuyên được, có viền lạnh.
- **Động tác:** trúng đòn gập người và khuỵu gối; ngã thì tay chạm đất sau và không lún sàn (`falling.py`); đánh là bổ từ trên xuống, tung đòn là xoè bàn tay ngang mắt.
- **Bộ đàm** dời ra sau hông phải, tự áp lại khi đổi áo. Đèn pin và bộ đàm có lưới `far`.
- **Miệng:** mép trong của môi tô màu miệng, vì bóng đổ không đủ mịn để che đèn pin.
- **Test theo kho đồ:** `Wardrobe.cs` liệt kê mọi người và món đã dựng, nên người mới ở Task 7 tự được kiểm. Ngân sách tính cả đồ cầm tay: gần tối đa 25.000, xa tối đa 12.500 tam giác.
- **Dựng lại:** `tools/blender/characters/build_all.sh`, hướng dẫn ở `README.md` cùng thư mục.
- **Soát lại lần nữa** (`art-director`, Sonnet) rồi sửa tiếp: tay phải chui vào áo khi đánh, vai lòi ra khi tung đòn (xương bả vai nay đi theo tay), eo áo vặn thành một dải hẹp (`TWIST`), tóc hồn ma đen đặc, vai áo xuôi, đứng yên không thấy thở, bộ đàm biến khỏi tay trước khi tay hạ xong. Có test cho từng lỗi, trừ tóc hồn ma và dáng vai (xem bằng ảnh).
- **"Gai vải" ở tay áo trái** là một nếp gấp nhỏ ở cẳng tay, không phải gai; chỉ thấy khi nhìn sát, để lại.
- **Để lại, chưa làm:** quần, áo khoác và bốt thấp thiếu đường may; ngã còn thẳng như tấm ván ở nhịp đầu; ăng-ten bộ đàm che một phần mặt khi nói; đi 3 m/s vẫn nhấc gối cao; tóc đuôi ngựa không thấy từ phía trước.
- 1694 test EditMode xanh, build không lỗi, hai máy đúng (động tác, ngã, kẻ phản bội, hồi sinh, vào muộn).
- FPS với MSAA 4x, 1920×1080, 5 Linh: hall 204–235, stairs_lower 190–204 (không người 209–230). Có lúc giật một khung 40–80 ms, chưa rõ nguyên nhân.

**Lượt soát thứ tư (2026-12-29):** `art-director` và Sonnet cùng chỉ ra nách áo; người dùng đồng ý sửa 5 lỗi.
- **Nách áo:** phần vải đi theo hông giảm dần theo độ bám của cánh tay và hết ở ngang nách (`_still_at_the_hips`), không cắt cứng ở mốc tay áo. Nếp gấp sâu ở nách được là phẳng (`gm.iron`), điểm quá sát nhau ở đường phân màu được gộp, áo xuất ra bằng tam giác để Unity không tự gấp mặt.
- **Ngã:** `LeftPose` giữ tư thế lúc chết rồi nhả dần trong 0,3 s, nên tay cầm đèn không nhảy xuống hông.
- **Bộ đàm:** tay phải ra hông lấy, vòng quanh áo, đưa lên miệng, rồi trả về hông (`RadioHip`, `RadioAside`, `Radio`). `WalkieArm` đọc trạng thái animator để biết bộ đàm đang ở tay hay ở hông. Từ lúc bấm nói đến lúc tay tới miệng khoảng 0,55 s; tiếng vẫn truyền ngay.
- **Ăng-ten** ngả ra ngoài má, không chạm mặt từ ngẩng 60° đến cúi 60°.
- **Tung đòn:** tay đưa thẳng ra trước thay vì vắt chéo ngực.
- Mỗi lỗi có test riêng. 1707 test EditMode xanh, build không lỗi, hai máy đúng (bộ đàm, động tác, ngã, hồi sinh, vào muộn).
- **Chấm lại sau khi sửa:** `art-director` và Sonnet đều đồng ý dùng khung xương, cách áo bám xương và động tác của Linh cho năm người còn lại.
- Các điểm hai bên nêu thêm (váy, đường phân màu, nách, khuỷu tay, ăng-ten, gấu áo, tay chạm mũ, cằm trong khăn) đã làm ở lượt thứ năm.

**Lượt thứ năm (2026-12-29):** người dùng yêu cầu sửa nốt mọi điểm còn lại.
- **Váy:** xoè hơn, có lớp trong; `HangingHem` theo cả hai chân, bắp chân và lúc chân bắt chéo.
- **Vải trên đùi nhấc cao** gập ở nếp bẹn rồi phủ lên đùi (`Groin`, `Folds`, `Folded`), không xoay quanh khớp hông. Người càng ngả thì vải càng áp xuống. Thân trước áo chuyển từ hông sang đùi trong một đoạn dài hơn (`GENTLE`), nên nẹp và túi không bị xé.
- **Đường phân màu** ở tay và ngực gặp nhau tại nách; nách giãn mềm (`share_hold`).
- **Tay phải** khi đi bộ đưa ra cạnh túi (`arm_aside`), không xuyên qua gấu áo đang nhấc.
- **Bộ đàm** nghiêng theo lưng áo (`hipLean` trong danh mục), vòng ra ngoài 6,5 cm khi đổi tay, không xuyên áo.
- **Thi phép:** tay gom trước vai rồi đẩy ra ngang mắt. **Trúng đòn:** đầu ngửa theo ngực, miệng không chìm vào khăn.
- **Nắp túi áo khoác** là miếng cứng (`stiffen`), không bị ép dẹp trong nếp gập khi đùi nhấc lên. Miếng vá lấy trọng số nội suy theo vị trí trên mặt vải.
- Test mới: `LayersInMotionTests`, `LapTests`, `GestureClearanceTests`, `GarmentShapeTests`, `PatchTests`. 1815 test EditMode xanh, build không lỗi, hai máy đúng. FPS với năm Linh: 173–208; nhà trống: 190–240.
- **Giới hạn được nới:** gấu áo cách chân tối đa 12 cm (trước là 11), vì vải giờ nằm trên đùi.

**Lượt thứ sáu (2026-12-29):** người dùng yêu cầu sửa các điểm còn ghi "chưa xong".
- **Váy là vải thật:** thân dưới váy treo bằng 12 dải, mỗi dải 4 xương riêng của món đồ (`skirt_CC_R`, dựng ở `wardrobe_skirt.py`). `StrandCloth` tính trọng lượng, độ dài, độ cứng, va chạm với đùi, bắp chân và sàn; `HangingSkirt` nối với cơ thể. Khi ngã, váy phủ lên chân; đi ngang không còn cứng như chuông. Váy của Marta dùng luôn cách này.
- **Bộ đàm** treo thấp hơn 9 cm (`HipHeight`), tay lấy và trả ở tầm thấp, khuỷu tay thấp hơn vai ít nhất 13 cm (trước là 7).
- **Thi phép:** ngực chỉ xoay thêm 2° khi giơ tay (trước là 9°), nên nẹp áo không bị cong như bụng ưỡn.
- **Để nguyên:** mảng xanh sẫm ở nách khi giơ tay là cầu vai trong bóng tay áo; dải tối ở hông khi ngã là gấu sau nằm trên sàn.
- Test mới: `SkirtTests`, `StrandClothTests`, `WalkieWayTests`.

**Lượt thứ bảy (2026-12-29):** ba agent (art-director, Sonnet, unity-specialist) xem lại Linh theo yêu cầu của người dùng.
- **Váy tuột lên hông khi bước dài:** hai gối dạng rộng hơn vòng gấu nên vải trèo lên. Gấu nay nở thêm tối đa 10%, và vải bị chân hất thì dừng ngay. Mọi hướng đi còn ít nhất 60% độ dài lúc đứng.
- **Váy giật ở máy nhanh:** ở 144 và 200 FPS có lúc vải nhảy hơn 10 cm trong một khung. `StrandCloth` nay luôn tính theo bước 1/60 giây rồi nội suy; `SkirtSmoothnessTests` chạy ở 60, 144 và 200 FPS.
- **Đùi chọc qua váy khi chạy:** đùi dưới váy thon lại 1 cm, dải vải trên cùng né đùi tối đa 4 cm.
- **Áo khoác cắt qua bộ đàm khi bước (tới 5 cm):** bộ đàm đung đưa cùng thân sau áo (`HangingHem.BehindRight`).
- **Nhìn xuyên áo thấy sàn khi ngã:** lớp lót thiếu hai bên hông và hở ở eo; nay lót kín vòng và có nắp trên cạp quần. Áp dụng cho mọi áo sau này.
- **Tóc thái dương đứt thành sọc da:** thêm lớp tóc kín phía sau các lọn thưa.
- **Vết đen ở nách áo khi chạy:** hướng mặt vải được tính lúc tay dang nên sai khi tay hạ xuống. Giờ tính theo tư thế tay hạ và ngả dần trong nếp gấp (`worn_normals.py`, test `ArmpitLightTests`). Lần soát đầu ghi "dựng lại là hết" là nhầm.

**Còn lại sau lượt bảy:**
- Đầu gối ló qua váy khoảng 1/30 giây giữa cú ngã, ống bốt xước qua gấu váy 1–2 khung khi chạy: xử lý cùng bước làm nhẹ váy cho Marta.
- Khi ngã, gối co lên làm váy dồn tới giữa đùi rồi nằm lại đó (quần tất che kín). Đã thử kéo vải dọc theo chân: chỉ xuống thêm vài phần trăm mà gấu váy hở khỏi chân và đùi xuyên vải, nên bỏ. Xem lại cùng lưới váy mới của Marta.
- Áo khoác và quần bò trông trơn so với đồ len: thêm vân vải và đường may vào vật liệu chung trước khi dựng năm người.
- Ý kiến về gu, chưa sửa: tư thế làm phép nhìn từ trước giống ra hiệu "dừng lại"; sương tan còn tròn như bông; bộ đàm ở ngang cằm khi nhìn thẳng; bốt thấp giống giày lười.

### Task 7: Năm người còn lại

**File:** thêm món trong các file `wardrobe_*.py`, model dáng m, `body_m.fbx`, dữ liệu `CharacterRoster`, `docs/art-credits.md`; sửa `CharacterCatalogTests.cs`.

**Soát trước khi dựng (2026-12-29):** ba báo cáo `next-five-review-*.md` trong sổ theo dõi. Người dùng đồng ý bảng 4.1 mới. Thứ tự dưới đây thay cho thứ tự cũ, phần rủi ro nhất làm trước.

- [x] **Bước 1: Váy nhẹ lại.** Test ngân sách cho Marta (25 000 tam giác) đỏ trước; lưới gần của váy còn tối đa 5 000.
- [x] **Bước 2: Đường cho nam, vẫn chạy trên Linh.** `clips_m.fbx` và bộ điều khiển nam; test chạy cho mọi dáng, không bám vào Linh, mũ hay khăn; tư thế tay tính từ đầu, hông và độ dài tay thay vì số mét từ vai; đường may và dáng lưng theo từng dáng. Động tác của Linh lệch không quá 1 mm, trừ lúc đứng.
- [x] **Bước 3: Tomás làm mẫu cho nam.** Thân, động tác, áo khoác, quần, bốt trong cùng một commit; đi, chạy, đèn, bộ đàm, thi phép, ngã. Sau đó hoàn thiện áo ngắn, tóc rẽ ngôi.
- [x] **Bước 4: Hai bản thử không màu:** áo phao của Kofi (tay không chìm vào áo khi đi) và áo dài của Amara (rủ đúng khi ngã).
- [x] **Bước 5: Kofi, rồi Henrik, rồi Marta, rồi Amara.** Sau mỗi người: ảnh cả nhóm tô đen đặt cạnh nhau (trước, bên, sau), dừng lại sửa nếu hai người dễ nhầm.
- [x] **Bước 6:** Bỏ ngoại lệ "tạm dùng hình Linh". Test danh mục PASS, ngân sách tam giác kiểm cho cả 6 người.
- [x] **Bước 7:** `render_combos.py` cho cả 2 dáng, đối chiếu danh sách cấm ở mục 2 của thiết kế, đo FPS với 5 người khác nhau.
- [x] **Bước 8:** Commit `feat: five more characters`. **DỪNG**, gửi ảnh cả nhóm cho người dùng duyệt.

**Claude chọn:** không làm váy cỡ nam và tóc chỉ có cỡ của chủ nhân (49 thay vì 62 file); màn hình thay đồ sau này chỉ hiện món có cỡ của người đó. Mức 25 000 áp cho bộ mặc định.

**Ghi chú khi làm (2026-12-29, 2026-12-30):** người dùng duyệt Linh và giao làm hết năm người trong đêm, nên bước "DỪNG" ở Bước 8 được thay bằng báo cáo tổng hợp buổi sáng.
- **Kho đồ:** 6 thân, 51 file món đồ, 2 dáng. Tóc chỉ có cỡ của chủ nhân, váy chỉ có cỡ nữ.
- **Soát hai lượt** bằng `art-director`, Sonnet và `unity-specialist`. Lỗi đã sửa, mỗi lỗi có test đỏ trước:
  - cổ áo, cổ tay nhìn xuyên thấy tường: da kéo sâu vào trong áo, vải bịt kín, cổ len có hai lớp (`ClosedOpeningsTests`, `LookingIntoClothesTests`);
  - cổ bẻ của áo khoác và áo dài lơ lửng trên vai (`LaidCollarTests`);
  - gối Amara xuyên áo dài khi chạy; khoá kéo và cổ áo Tomás; áo len và quần Henrik; gân len rách ở vai;
  - váy bị bỏ lại phía sau khi xoay người nhanh (`SkirtTurnTests`); vết sọc ở lòng bàn tay Linh (`HandSkinTests`).
- **Linh khác bản đã duyệt ở vài chi tiết:** bàn tay, cổ, cổ tay áo, cổ parka cao hơn 1–2 cm, vân vải và đường may. Dáng và màu giữ nguyên.
- **Phân biệt sáu người:** bóng dáng trùng nhau nhiều nhất 0,89 (Tomás–Henrik); màu, mũ, cổ áo, bốt vẫn khác rõ ở 6 m.
- **Không ghép:** áo dài và áo len dày không mặc với váy (len xuyên ra khi chạy). Màn hình thay đồ sau này phải chặn cặp này.
- **Ảnh phối đồ:** 53 tổ hợp cho hai dáng, không thấy chỗ hở.
- **FPS** 1920×1080, năm người khác nhau: hall 219–238 (nhà trống 242–280), stairs_lower 195–214 (nhà trống 213–235), khung chậm nhất 11 ms.
- **Để lại:** vệt tóc bạc của Marta còn phẳng và mặt trông trẻ; tóc Tomás hơi đặc; viền tóc Kofi cứng; ăng-ten bộ đàm sát mũi hai người nam; túi áo Tomás phồng khi cúi; gối ló qua áo dài khoảng 1/4 giây lúc ngã; mũ len có quả bông hở khe sau đầu Amara; bím tóc cắt vào khăn khi ngẩng 40°.

### Task 8: Chọn nhân vật ở màn hình chính

**File:**
- Tạo: `Assets/Game/Scripts/UI/CharacterPicker.cs`, `tools/unity/CreateCharacterPortraits.cs`, `Assets/Game/Art/Textures/characters/portraits/<id>.png`
- Sửa: `MainMenu.uxml`, `MainMenu.uss`, `MainMenuController.cs`, `CreateMenuAndNetworkAssets.cs`, `ui-strings.tsv`
- Test: `CharacterPickerTests.cs`

**Interface:** dùng `CharacterChoice`, `CharacterRoster`. `CharacterPicker(VisualElement root, Func<string> load, Action<string> save)`.

- [x] **Bước 1:** Test thất bại: đủ 6 ảnh chân dung 512 px; bấm phải ở Henrik thì hiện Linh và lưu `linh`; mở lần đầu thì lưu ngay một id hợp lệ; id lạ hiện Linh.
- [x] **Bước 2:** Cài đặt: hàng chọn nằm trên nút "Tạo phòng"; chữ mới `menu.character` = "Nhân vật" / "Character"; nút trái, phải dùng được bằng bàn phím. Khoá hàng chọn khi đang kết nối (`SetBusy`).
- [x] **Bước 3:** Cả bộ EditMode xanh. Chụp màn hình chính ở tiếng Việt và tiếng Anh.
- [x] **Bước 4:** Hai máy: chọn khác nhau, chọn trùng nhau, một người vào giữa ván, thoát ra đổi người rồi vào lại.
- [x] **Bước 5:** Commit `feat: pick a character on the main menu`.

**Ghi chú khi làm (2026-12-30):**
- Ảnh chân dung chụp từ model trong game (`CreateCharacterPortraits.cs`); đổi quần áo thì chạy lại.
- `CharacterPickerTests` 20 test. Lỗi chỉ thấy ở bản build: ảnh không hiện vì file kiểu được nạp trước ảnh. Đường dẫn ảnh giờ có guid, có test riêng.
- Bản build: bấm hết vòng sáu người, bàn phím, lưu lựa chọn, tiếng Việt và tiếng Anh đều đúng.
- Hai máy qua Relay thật: khác nhau, trùng nhau, thoát ra đổi người rồi vào lại, vào giữa ván đều đúng.

### Task 9: Kiểm tổng

- [x] **Bước 1:** Cả bộ EditMode xanh, build Development không lỗi.
- [x] **Bước 2:** Hai máy qua Relay thật: một trận đầy đủ có Haunt. Chạy lại các kịch bản dùng luồng sáng hoặc hình người: `portrait_gaze`, `caught_in_the_beam`, `shepherd_of_shades`, `the_sleepwalker`, `count_in_the_dark`, `nannys_lullaby`.
- [x] **Bước 3:** Đo FPS: 5 nhân vật khác nhau ở khu nặng nhất ≥ 60; nhà không có người ≥ 90.
- [x] **Bước 4:** Kiểm repo: không có mã MPFB, ảnh tham khảo hay file Mixamo; mọi model và texture mới có dòng trong `docs/art-credits.md`.
- [x] **Bước 5:** Cập nhật lộ trình, ghi "Chọn khi làm" vào cuối tài liệu thiết kế. Commit `docs: finish player characters`.

**Ghi chú khi làm (2026-12-30):**
- **Trận đầy đủ qua Relay:** máy khách mở cửa, lục đồ, nhặt điềm; Haunt tự nổ ra (`portrait_gaze`), hai người gục, quái thắng. Hai máy khớp nhau từ đầu đến cuối.
- **Sáu kịch bản qua Relay**, mỗi kịch bản một cặp nhân vật khác nhau:
  - `portrait_gaze`: soi đèn thì Boss đứng yên, sau 5 giây thì thoát ra;
  - `caught_in_the_beam`: bóng ma chỉ hiện khi bị soi, người soi không đánh được, người kia đánh được;
  - `shepherd_of_shades`: kẻ phản bội soi vào ai thì bầy bóng ma đuổi người đó;
  - `the_sleepwalker`: dắt được Ada, soi vào thì Ada đứng lại, tắt đèn thì đi tiếp, tới nơi là thắng;
  - `count_in_the_dark`: kẻ phản bội chết thì biến mất, chuông điểm thì sống lại đủ quần áo;
  - `nannys_lullaby`: ru đủ ba nôi thì thắng, trúng đòn thì mất tiến độ.
- **Đầu ngón tay đen trong phim chạy** là do đèn quay phim chiếu một phía. Soi từ mắt người xem như trong game thì sáng bình thường.
- **Repo:** không có mã MPFB, ảnh tham khảo hay file Mixamo; mọi model và texture mới có dòng trong `docs/art-credits.md`.

**Soát lại cả sáu người và sửa (2026-12-30):** bốn agent soát trên bản 1390343, người dùng đồng ý sửa hết. Báo cáo và các lựa chọn nằm trong sổ theo dõi. Lượt soát thứ hai không còn lỗi bắt buộc sửa; các lỗi nên sửa (tay ra phép, đèn pin lúc hồi sinh, váy lúc hiện ra, lỗ đen khi xác tan) và ba lỗi nhỏ đã sửa xong trong ngày.
- **Động tác:** chạy, bước ngang, đấm, thi phép.
- **Mạng:** quyền gửi tin nhắn, hồi sinh không hiện ở chỗ chết, người khác nhìn lên xuống mượt, chân không giật khi xoay tại chỗ. Đã xem trên hai máy.
- **Quần áo:** miếng vá khâu liền tay áo, cổ áo Tomás kín, mũ vừa đầu Amara, quần không lòi qua áo len nam khi chạy.
- **Mặt và tóc:** khóe miệng có bóng, da bớt bóng, da Amara và Kofi hết xám, tóc Marta bạc đều.
- **Cái chết và hồn ma:** xác tan thành sương thấp, tóc hồn ma không còn chấm đen.
- **Số đo:** 3862 test xanh; năm Marta cùng khung hình 214–234 FPS ở 1920x1080 (M4), không có ai 235–270.
- **Còn lại:** dựng lại clip một lần từ thư viện gốc khi tải được; khóa kéo của Tomás và Kofi vẫn gãy khúc nhẹ.
