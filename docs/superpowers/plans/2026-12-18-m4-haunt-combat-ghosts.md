# M4 — Haunt, đánh nhau, quái, hồn ma: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Một ván trọn vẹn: khám phá, nhặt Omen thì tung haunt roll, Haunt bắt đầu với một trong 2 kịch bản (có kẻ phản bội lộ mặt, hoặc cả nhóm đánh boss), đánh nhau thời gian thực với quái có AI, người chết thành hồn ma có kênh voice riêng, rồi một phe thắng và mọi người về menu.

**Kiến trúc:** Luật Haunt là logic thuần trong `Game.Core` (haunt roll, chết khi Haunt, phe, sát thương, chọn kịch bản, chọn phòng, kết quả ván), test bằng EditMode. Assembly mới `Game.Haunt` gắn vào object `House`: `HauntNetwork` giữ trạng thái ván (giai đoạn, kịch bản, kẻ phản bội, phe thắng) và theo dõi người chết; `HouseNavMesh` dựng NavMesh lúc chạy trên host; quái là `NetworkObject` chỉ chạy AI trên host. Trên prefab Player thêm `PlayerLife` (phe, hồn ma) và `PlayerCombat` (đánh). Host quyết định mọi đòn trúng.

**Công nghệ:** như M3 (Unity 6000.7.1f1, Netcode for GameObjects 3.3.0, Vivox 16.13.0, Input System, UI Toolkit, Localization). NavMesh dựng lúc chạy bằng `UnityEngine.AI.NavMeshBuilder` của module `com.unity.modules.ai` có sẵn, không thêm package.

**Thiết kế:** `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md`, đọc mục 2, 4, 5.2, 5.5, 5.6, 5.7, 5.9, 5.10, 5.11, 8. Code M3: `docs/superpowers/plans/2026-12-18-m3-dice-events-items-omens.md`.

## Ràng buộc chung

- **Sau khi Haunt bắt đầu, chỉ số chạm mức thấp nhất thì nhân vật chết và thành hồn ma.** Trước Haunt vẫn không ai chết.
- **Hồn ma:** đi lại tự do, quan sát được, nghe người sống theo khoảng cách; người sống không nghe hồn ma; các hồn ma nói với nhau qua một kênh chung, không phụ thuộc khoảng cách hay bộ đàm.
- **Kẻ phản bội lộ mặt ngay với mọi người**, vẫn là nhân vật góc nhìn thứ nhất, quái đứng về phe kẻ phản bội. Kẻ phản bội giữ bộ đàm và nghe được kênh radio.
- **Không dùng xúc xắc khi đánh nhau.** Haunt roll là tung xúc xắc lúc nhặt Omen, không phải lúc đánh.
- **Host quyết định** haunt roll, kịch bản, kẻ phản bội, đòn đánh trúng, người chết, phe thắng. Client chỉ gửi yêu cầu. Dữ liệu qua mạng mang mã, không mang chữ.
- Nội dung kịch bản tự viết hoàn toàn, không lấy tên hay nội dung kịch bản Haunt của Betrayal.
- Mọi chữ hiển thị đi qua bảng chuỗi `UI` (vi/en), thêm vào `tools/unity/localization/ui-strings.tsv`.
- Tài liệu tiếng Việt; code, tên file, commit message tiếng Anh. File code dưới 200 dòng.
- Chạy test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly` (Editor đang mở). Thứ tự generator: bảng chuỗi → menu → phòng → vật trên sàn → quái → Player và scene nhà; trả `MainMenu.unity` và prefab phòng về HEAD nếu chỉ đổi fileID.

**Claude tự quyết** (thiết kế để các mục này cho người làm; bạn xem lại):
- **Haunt roll:** mỗi lần có người nhặt Omen (trước Haunt), host tung **4 viên**. Haunt bắt đầu nếu **tổng < 2 × số Omen của nhóm** (tính cả Omen vừa nhặt). Với xúc xắc 0,0,1,1,2,3: Omen thứ 1 ≈ 6%, thứ 2 ≈ 31%, thứ 3 ≈ 66%, thứ 4 ≈ 90%; nhặt đủ **4 Omen thì Haunt chắc chắn bắt đầu**. Kết quả tung hiện cho mọi người.
- **Chết khi Haunt:** một lần mất chỉ số làm chỉ số đó ở mức 1 (vừa tụt xuống 1, hoặc đã ở 1 mà còn bị trừ) thì chết. Người đang ở mức 1 lúc Haunt bắt đầu chưa chết ngay.
- **Kịch bản và kẻ phản bội:** host chọn ngẫu nhiên kịch bản trong các kịch bản hợp lệ (kịch bản có kẻ phản bội cần ít nhất 2 người sống), rồi chọn ngẫu nhiên kẻ phản bội trong những người đang ở trong ván.
- **Lộ mặt:** thân kẻ phản bội đổi sang màu đen với mọi người; ai cũng thấy bảng "Haunt bắt đầu" kèm mục tiêu của phe mình. Chưa có tên người chơi nên nhận ra kẻ phản bội bằng màu.
- **Đánh nhau:** chuột trái đánh cận chiến, tầm 2 m, hồi 0,7 giây. Trúng người thì trừ **Might** của người đó (Might là máu): đòn người chơi trừ 1, Might người đánh từ 6 trở lên thì trừ 2. Không đánh được đồng đội. Trước Haunt và khi là hồn ma thì không đánh được. Né = chạy (Speed), chưa có thể lực, chưa dùng vật phẩm khi đánh.
- **Quái:** "Bóng" (shade): máu 3, trừ 1 Might mỗi đòn, chạy 3,5 m/s. Boss: máu **6 × số người sống lúc Haunt bắt đầu**, trừ 2 Might mỗi đòn, chạy 3 m/s. Quái đánh tầm 1,8 m, hồi 1,2 giây, đuổi người phe Hero còn sống gần nhất, bỏ qua hồn ma và kẻ phản bội. Mọi quái đi theo NavMesh dựng lúc chạy, đi qua cửa đã mở và lên dốc.
- **Hồn ma bay xuyên tường** theo hướng nhìn, 4 m/s, không bị trọng lực; người sống không thấy hồn ma, hồn ma thấy nhau (thân màu trắng). Hồn ma không mở cửa, không nhặt đồ, không đánh, không có bộ đàm.
- **Người vào ván khi Haunt đã bắt đầu** thì thành hồn ma ngay. **Người mất kết nối** khi Haunt được tính như đã chết.
- **Hết ván:** bảng kết quả hiện cho mọi người, mở chuột, có nút "Về menu" để rời phòng. Quái đứng yên.
- **Phím thử (chỉ bản Development, chỉ host):** F10 bắt đầu Haunt ngay với kịch bản ngẫu nhiên.

**Ngoài phạm vi M4:** ảo giác khi Sanity thấp (để M5 cùng âm thanh), dùng vật phẩm khi đánh, thể lực, mở khóa giữa các ván, chọn nhân vật và tên người chơi (thiết kế mục 4, bước 1; vẫn chưa có chặng nào nhận).

## Nội dung kịch bản

| Id | Tên vi / en | Kẻ phản bội | Phe Hero thắng khi | Phe kia thắng khi |
|---|---|---|---|---|
| `walls_hunger` | Cơn đói trong tường / Hunger in the walls | không | Boss chết | Mọi Hero đã chết (quái thắng) |
| `midnight_rite` | Nghi lễ nửa đêm / Midnight rite | có | Kẻ phản bội chết, **hoặc** phá đủ 3 dấu niêm | Mọi Hero đã chết (kẻ phản bội thắng) |

- `walls_hunger`: boss xuất hiện giữa phòng **xa nhất** (tính theo ô lưới) so với vị trí trung bình của các Hero, cùng tầng hay khác tầng đều được.
- `midnight_rite`: mỗi Hero có 1 bóng (shade) xuất hiện cạnh kẻ phản bội. 3 dấu niêm đặt giữa 3 phòng ngẫu nhiên (ưu tiên phòng không phải 3 phòng đầu). Một Hero sống **đứng trong vòng 2 m** quanh dấu niêm thì dấu niêm bị phá dần; thời gian phá = **8 − 0,5 × Knowledge** giây (Knowledge 4 → 6 giây; nhiều người đứng thì lấy Knowledge cao nhất). Rời vòng thì giữ phần đã phá. Chỉ Hero phá được.
- Boss chết và Hero cuối cùng chết trong cùng lúc kiểm tra → Hero thắng. Kẻ phản bội chết và Hero cuối cùng chết cùng lúc → Hero thắng.

## Điểm cần soi kỹ khi review

1. **Kẻ phản bội mất kết nối giữa Haunt** → Hero thắng ngay, không treo ván. Test: Task 1, `HauntOutcomeTests.Traitor_gone_means_heroes_win`. Kiểm tra tay: Task 8.
2. **Phe thắng khi hai điều kiện xảy ra cùng lúc** (boss chết và Hero cuối chết) → Hero thắng. Test: Task 1, `HauntOutcomeTests.Simultaneous_end_favours_heroes`.
3. **Nhặt Omen sau khi Haunt đã bắt đầu** → không tung haunt roll nữa, không đổi kịch bản. Test: Task 1, `HauntRollTests.No_roll_after_haunt_started`. Kiểm tra tay: Task 3.
4. **Sự kiện hoặc Omen trừ chỉ số trong lúc Haunt** (không phải đòn đánh) → vẫn chết đúng luật. Test: Task 1, `HauntDeathTests`. Kiểm tra tay: Task 4.
5. **Quái bị kẹt ở cửa đóng hoặc không lên được tầng trên** → quái chỉ đi qua cửa đã mở, lên dốc được. Kiểm tra tay: Task 6 (đo `NavMesh.CalculatePath` từ sảnh lên tầng trên ra `PathComplete`).
6. **Người vào ván giữa Haunt** → thành hồn ma, không bị quái đuổi, không làm lệch điều kiện thắng. Kiểm tra tay: Task 4.

---

### Task 1: Luật Haunt thuần

**Files:**
- Tạo trong `Assets/Game/Scripts/Core/`: `HauntRoll.cs`, `HauntDeath.cs`, `CombatRules.cs` (`CombatSide`, `CombatRules`, `IDamageable`), `HauntScenarios.cs` (`HauntScenario`, `HauntScenarios`), `HauntOutcome.cs` (`HauntPhase`, `HauntWinner`, `HauntOutcome`)
- Test: `HauntRollTests.cs`, `HauntDeathTests.cs`, `CombatRulesTests.cs`, `HauntScenariosTests.cs`, `HauntOutcomeTests.cs`

**Interfaces:**
- Consumes: `Dice`, `TraitSheet`, `TraitValue`, `Trait` (M3).
- Produces:
  ```csharp
  public enum HauntPhase { Exploring, Haunt, Ended }
  public enum HauntWinner { None, Heroes, Traitor, Monsters }
  public enum CombatSide { Hero, Traitor, Monster }
  public static class HauntRoll {
      public const int DiceCount = 4;
      public const int GuaranteedOmenCount = 4;
      bool ShouldRoll(HauntPhase phase);                        // chỉ Exploring
      int Threshold(int omenCount);                             // 2 * omenCount
      bool Starts(IReadOnlyList<int> faces, int omenCount);     // omenCount >= 4 || sum < Threshold
  }
  public static class HauntDeath { bool Kills(TraitSheet before, TraitSheet after); }
  public static class CombatRules {
      public const float PlayerReach = 2f, PlayerCooldown = 0.7f;
      bool AreHostile(CombatSide attacker, CombatSide target);
      int PlayerDamage(int attackerMight);                      // >= 6 → 2, còn lại 1
  }
  public interface IDamageable { CombatSide Side { get; } bool IsAlive { get; } void TakeHitServer(int damage); }
  public readonly struct HauntScenario { string Id; bool HasTraitor; }
  public static class HauntScenarios {
      public const string WallsHunger = "walls_hunger", MidnightRite = "midnight_rite";
      IReadOnlyList<HauntScenario> All; HauntScenario? Find(string id);
      HauntScenario Pick(int playerCount, System.Random random);   // HasTraitor cần playerCount >= 2
  }
  public static class HauntOutcome {
      HauntWinner Evaluate(string scenarioId, int livingHeroes, bool traitorAlive, bool bossAlive, int sealsBroken);
  }
  ```

- [x] **Bước 1: Viết test hỏng:**
  - `HauntRollTests`:
    - `Threshold_is_twice_the_omen_count`: 1 → 2, 3 → 6.
    - `Low_roll_starts_the_haunt`: {0,0,1,0} với 1 Omen → true (tổng 1 < 2).
    - `Roll_at_threshold_does_not_start`: {1,1,0,0} với 1 Omen → false.
    - `Fourth_omen_always_starts`: {3,3,3,3} với 4 Omen → true.
    - `No_roll_after_haunt_started`: `ShouldRoll(Haunt)` và `ShouldRoll(Ended)` false, `ShouldRoll(Exploring)` true.
  - `HauntDeathTests` (sheet mặc định 4/4/4/4):
    - `Dropping_to_minimum_kills`: Might 2 → 1 → true.
    - `Losing_while_at_minimum_kills`: Might (1,0) → (1,1) → true.
    - `Staying_above_minimum_is_safe`: Might 4 → 3 → false.
    - `Gaining_at_minimum_is_safe`: Sanity (1,0) → (2,0) → false.
    - `Unchanged_sheet_at_minimum_is_safe`: before == after, có chỉ số ở 1 → false.
  - `CombatRulesTests`:
    - `Heroes_and_their_enemies_are_hostile`: Hero↔Traitor, Hero↔Monster đều true.
    - `Same_side_and_allies_are_not_hostile`: Hero→Hero, Traitor↔Monster, Monster→Monster false.
    - `Strong_attackers_hit_harder`: Might 5 → 1, 6 → 2, 8 → 2, 1 → 1.
  - `HauntScenariosTests`:
    - `Two_scenarios_one_with_a_traitor`.
    - `Solo_player_always_gets_the_boss`: 1 người, 50 lần `Pick` với seed 1..50 → luôn `walls_hunger`.
    - `Both_scenarios_come_up_with_a_group`: 3 người, seed 1..50 → có cả hai.
  - `HauntOutcomeTests`:
    - `Boss_dead_means_heroes_win`, `All_heroes_dead_means_monsters_win` (`walls_hunger`).
    - `Traitor_dead_means_heroes_win`, `Three_seals_mean_heroes_win`, `All_heroes_dead_means_traitor_wins` (`midnight_rite`).
    - `Traitor_gone_means_heroes_win`: `traitorAlive=false`, livingHeroes 2 → Heroes.
    - `Simultaneous_end_favours_heroes`: livingHeroes 0 và bossAlive false → Heroes; livingHeroes 0 và traitorAlive false → Heroes.
    - `Game_goes_on_otherwise`: Hero còn, boss còn → None; 2 dấu niêm → None.
- [x] **Bước 2:** Viết khung rỗng để biên dịch được, chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 3:** Viết code thật.
- [x] **Bước 4:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 5:** Commit: `feat: add haunt rules`.

**Ghi chú khi làm:**
- Thêm hằng `HauntOutcome.SealsToWin = 3`; Task 8 dùng hằng này cho số dấu niêm thay vì khai báo lại trong `SealProgress`.
- Thêm vài test ngoài danh sách: `High_roll_with_three_omens_does_not_start`, `Loss_on_another_trait_while_one_sits_at_minimum_is_safe` (đang ở mức 1 ở một chỉ số mà mất chỉ số khác thì không chết), và hai test bảo đảm điều kiện của kịch bản này không ảnh hưởng kịch bản kia.
- Khung rỗng chạy RED: 25 test fail ở assert, không có exception. Code thật: 236/236 pass.

---

### Task 2: Chữ M4

**Files:**
- Sửa: `tools/unity/localization/ui-strings.tsv`
- Tạo: `Assets/Game/Scripts/Core/HauntText.cs`
- Sửa: `Assets/Game/Tests/EditMode/LocalizationCoverageTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class HauntText {
      string TitleKey(string scenarioId);        // "haunt.<id>.title"
      string HeroGoalKey(string scenarioId);     // "haunt.<id>.hero_goal"
      string TraitorGoalKey(string scenarioId);  // "haunt.<id>.traitor_goal", chỉ kịch bản có kẻ phản bội
      string WinnerKey(HauntWinner winner);      // "result.heroes" | "result.traitor" | "result.monsters"
      IEnumerable<string> AllKeys();             // mọi key trên + các key HUD bên dưới
  }
  ```
- Key HUD thêm (Claude viết chữ vi/en, giọng như M3):

  | Key | vi | en |
  |---|---|---|
  | `haunt.started` | Haunt bắt đầu | The haunt begins |
  | `haunt.you_are_traitor` | Bạn là kẻ phản bội | You are the traitor |
  | `haunt.traitor_revealed` | Kẻ phản bội đã lộ mặt: người có thân màu đen | The traitor is revealed: the one in black |
  | `haunt.roll` | Haunt: {0} = {1} (dưới {2} thì bắt đầu) | Haunt roll: {0} = {1} (below {2} starts it) |
  | `hud.ghost` | Bạn đã chết. Giờ bạn là hồn ma. | You died. You are a ghost now. |
  | `hud.seals` | Dấu niêm đã phá: {0}/{1} | Seals broken: {0}/{1} |
  | `hud.seal_progress` | Đang phá dấu niêm: {0}% | Breaking the seal: {0}% |
  | `hud.boss_health` | Cơn đói: {0}% | The hunger: {0}% |
  | `result.leave` | Về menu | Back to menu |

- [x] **Bước 1: Viết test hỏng:** thêm vào `LocalizationCoverageTests` test `Every_haunt_key_has_vietnamese_and_english` (mọi key của `HauntText.AllKeys()`), và `Haunt_keys_follow_the_naming_scheme` (`TitleKey("walls_hunger") == "haunt.walls_hunger.title"`, `WinnerKey(Traitor) == "result.traitor"`, `AllKeys()` có `haunt.midnight_rite.traitor_goal` nhưng không có `haunt.walls_hunger.traitor_goal`). Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết `HauntText`, thêm dòng vào TSV, chạy lại generator bảng chuỗi.
- [x] **Bước 3:** Chạy toàn bộ EditMode. Kỳ vọng: PASS; `git diff` các file bảng chuỗi chỉ có dòng thêm.
- [x] **Bước 4:** Commit: `feat: add haunt text`.

**Ghi chú khi làm:**
- Key HUD có hằng trong `HauntText` (`StartedKey`, `RollKey`, `GhostKey`, `SealsKey`, `SealProgressKey`, `BossHealthKey`, `LeaveKey`…); Task 3–8 dùng các hằng này thay vì viết chuỗi key.
- Chữ Claude viết: tên kịch bản theo plan; mục tiêu `walls_hunger` "Tìm thứ đang đói trong căn nhà và giết nó…", `midnight_rite` Hero "Phá 3 dấu niêm hoặc hạ kẻ phản bội.", kẻ phản bội "Giữ các dấu niêm và giết hết những người còn lại."; kết quả "Những người sống sót đã thắng" / "Kẻ phản bội đã thắng" / "Căn nhà đã nuốt chửng tất cả".
- Test kiểm tra không trùng key cũng chạy cho `HauntText.AllKeys()`.
- Khung rỗng chạy RED: 2 test fail ở assert. Code thật: 238/238 pass; 3 file bảng chuỗi chỉ có dòng thêm (+68 mỗi file).

---

### Task 3: Haunt bắt đầu, kẻ phản bội lộ mặt

**Files:**
- Tạo: assembly `Assets/Game/Scripts/Haunt/Game.Haunt.asmdef` (tham chiếu `Game.Core`, `Game.House`, `Game.Player`, `Game.Exploration`, `Unity.Netcode.Runtime`, `Unity.Collections`, `Unity.InputSystem`)
- Tạo: `Assets/Game/Scripts/Haunt/HauntNetwork.cs`; `Assets/Game/Scripts/Player/PlayerLife.cs`
- Sửa: `Assets/Game/Scripts/Exploration/ExplorationNetwork.Pickups.cs` (thêm `public event Action<ulong> OmenPickedServer`, phát sau khi thêm `HeldOmenData`); `Assets/Game/Scripts/Player/PlayerTraits.cs` (thêm `public event Action<TraitSheet, TraitSheet> SheetChangedServer`, phát trong `SetServer` với sheet trước và sau)
- Tạo: `Assets/Game/Scripts/UI/HauntHud.cs`; sửa `Hud.uxml` (khối `haunt-banner` giữa màn hình: `haunt-title`, `haunt-role`, `haunt-goal`; nhãn `haunt-goal-line` trên cùng giữa màn hình; nhãn `haunt-roll` dưới `omen-count`); `Game.UI` tham chiếu `Game.Haunt`
- Sửa generator: `CreatePlayerAndHouseScene.cs` (gắn `PlayerLife` vào Player, `HauntNetwork` vào `House`, vật liệu `TraitorBody` màu đen), `CreateMenuAndNetworkAssets.cs` (gắn `HauntHud`)

**Interfaces:**
- Consumes: Task 1, Task 2; `ExplorationNetwork.OmenCount`.
- Produces:
  ```csharp
  public sealed class PlayerLife : NetworkBehaviour, IDamageable {
      public readonly NetworkVariable<CombatSide> SideVar;      // mặc định Hero
      public readonly NetworkVariable<bool> IsGhost;
      public readonly NetworkVariable<bool> CanFight;           // host bật khi Haunt bắt đầu
      public CombatSide Side { get; } public bool IsAlive { get; }   // !IsGhost
      public event Action Changed;                              // khi một trong 3 biến đổi
      public void SetSideServer(CombatSide side); public void BecomeGhostServer(); public void SetCanFightServer(bool value);
      public void TakeHitServer(int damage);                    // trừ Might qua PlayerTraits.ApplyServer
  }
  public sealed class HauntNetwork : NetworkBehaviour {
      public static HauntNetwork Instance { get; }
      public HauntPhase Phase { get; } public string ScenarioId { get; } public ulong TraitorClientId { get; } public HauntWinner Winner { get; }
      public event Action StateChanged;
      public event Action<int[], int> HauntRolled;              // mặt xúc xắc, số Omen; phát trên mọi máy
      public void StartHauntServer(string scenarioId, ulong traitorClientId);   // test tay gọi trực tiếp
      public void EndServer(HauntWinner winner);
      public event Action HauntStartedServer;                   // chỉ phát trên host, Task 7, 8 nối vào
  }
  ```
- Trạng thái ván đồng bộ bằng `NetworkVariable` (giai đoạn, mã kịch bản `FixedString32Bytes`, kẻ phản bội, phe thắng). `HauntRolled` gửi bằng RPC tới mọi người.
- Khi nhận `OmenPickedServer`: nếu `HauntRoll.ShouldRoll(Phase)` thì tung `Dice.Roll(HauntRoll.DiceCount, random)`, gửi `HauntRolled`, nếu `HauntRoll.Starts` thì chọn kịch bản (`HauntScenarios.Pick` theo số người đang trong ván) và kẻ phản bội (ngẫu nhiên nếu kịch bản có), rồi `StartHauntServer`.
- `StartHauntServer`: đặt `SideVar` của kẻ phản bội thành `Traitor`, `CanFight` của mọi người thành true, giai đoạn `Haunt`. Phần sinh quái và dấu niêm để Task 7, 8 nối vào qua `HauntStartedServer`.
- `PlayerLife` đổi vật liệu thân sang `TraitorBody` khi `Side == Traitor` (trên mọi máy).
- `HauntHud`: khi Haunt bắt đầu hiện banner 8 giây (tên kịch bản; "Bạn là kẻ phản bội" hoặc "Kẻ phản bội đã lộ mặt…" nếu có; mục tiêu phe mình), sau đó chỉ giữ dòng mục tiêu trên cùng. Haunt roll hiện ở nhãn `haunt-roll` 6 giây, ví dụ "Haunt: 0 1 2 0 = 3 (dưới 4 thì bắt đầu)".
- F10 (bản Development, host): `StartHauntServer` với kịch bản ngẫu nhiên.

- [x] **Bước 1:** Viết code, chạy lại generator (menu → Player và scene nhà). Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 2: Kiểm tra** 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) Mở hết cửa, client nhặt Omen → cả hai máy thấy dòng haunt roll với cùng mặt xúc xắc; nhặt tiếp cho tới khi Haunt bắt đầu (chậm nhất ở Omen thứ 4).
  - (b) Host gọi `StartHauntServer("midnight_rite", 1)` → thân client màu đen trên cả hai máy; client thấy "You are the traitor" và mục tiêu kẻ phản bội, host thấy "Kẻ phản bội đã lộ mặt…" và mục tiêu Hero.
  - (c) Sau khi Haunt bắt đầu, nhặt thêm Omen → không có dòng haunt roll, kịch bản không đổi.
- [x] **Bước 3:** Commit: `feat: start the haunt and reveal the traitor`.

**Ghi chú khi làm:**
- Trạng thái ván nằm trong một `NetworkVariable<HauntStateData>` (giai đoạn, mã kịch bản, kẻ phản bội, phe thắng) để client nhận cả bốn giá trị cùng lúc, HUD không đọc phải kịch bản cũ. Không có kẻ phản bội thì `TraitorClientId = HauntStateData.NoTraitor` (`ulong.MaxValue`); thêm `HauntNetwork.HasTraitor`.
- `StartHauntServer` báo lỗi nếu mã kịch bản lạ, Haunt đã bắt đầu, hoặc kẻ phản bội không phải người chơi trong ván. `EndServer` tắt `CanFight` của mọi người.
- Banner thêm nhãn `haunt-started` ("Haunt bắt đầu") ở trên tên kịch bản; kịch bản không có kẻ phản bội thì ẩn dòng vai.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) Mở hết cửa (15 phòng, 4 Omen). Client nhặt Omen 1: "Haunt: 1 0 3 1 = 5 (dưới 2 thì bắt đầu)" / "Haunt roll: 1 0 3 1 = 5 (below 2 starts it)"; Omen 2: 0 3 2 2 = 7; Omen 3: 1 0 3 0 = 4 < 6 → Haunt bắt đầu, kịch bản ngẫu nhiên `midnight_rite`, kẻ phản bội ngẫu nhiên là host. Hai máy luôn cùng mặt xúc xắc.
  - (b) Ván mới, `StartHauntServer("midnight_rite", 1)`: thân client `TraitorBody` trên cả hai máy, `CanFight` của cả hai bật. Client thấy "The haunt begins | Midnight rite | You are the traitor | Guard the seals and kill everyone else."; host thấy "Haunt bắt đầu | Nghi lễ nửa đêm | Kẻ phản bội đã lộ mặt: người có thân màu đen | Phá 3 dấu niêm hoặc hạ kẻ phản bội.". Sau 8 giây banner tắt, chỉ còn dòng mục tiêu trên cùng.
  - (c) Sau đó client nhặt thêm 2 Omen: số Omen lên 2, không có dòng haunt roll, kịch bản và kẻ phản bội giữ nguyên. Ở (a), Omen thứ 4 nhặt sau khi Haunt bắt đầu cũng không tung.
  - F10: client bấm thì không có gì; host bấm thì Haunt bắt đầu (lần này ra `walls_hunger`, không có dòng vai, cả hai là Hero). Ảnh chụp banner trên host đúng bố cục.
- Khi thử trên Editor, phím gửi giả lập chỉ tới Game view nếu đặt `InputSystem.settings.editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView`; đây là chuyện của cách thử, không phải lỗi game.
- Còn để ý: khi đã có 4 Omen, Haunt luôn bắt đầu nhưng dòng haunt roll vẫn ghi "(dưới 8 thì bắt đầu)", nên nếu tổng ≥ 8 thì chữ trông như sai. Xác suất khoảng 10%; để lại cho playtest.
- 238/238 test EditMode pass; build macOS Development 0 lỗi.

---

### Task 4: Chết và hồn ma

**Files:**
- Sửa: `HauntNetwork.cs` (theo dõi chết, người vào giữa Haunt, người mất kết nối), `PlayerLife.cs`, `FirstPersonController.cs` (chế độ bay), `PlayerInteractor.cs`, `PlayerWalkie.cs`
- Sửa: `Assets/Game/Scripts/Core/VoiceRouting.cs` (thêm hồn ma), `VoiceChannelNames.cs` (thêm `Ghost`), `Assets/Game/Scripts/Voice/VoiceService.Radio.cs` → tách phần hồn ma sang `VoiceService.Ghost.cs`
- Tạo: `Assets/Game/Scripts/Core/GhostVisibility.cs`; nhãn `ghost-status` trong `Hud.uxml`, hiện bởi `HauntHud`
- Test: thêm vào `VoiceRoutingTests.cs`, `VoiceChannelNamesTests.cs`; tạo `GhostVisibilityTests.cs`

**Interfaces:**
- Consumes: `HauntDeath.Kills`, `PlayerTraits.SheetChangedServer`, `PlayerLife` (Task 1, 3).
- Produces:
  ```csharp
  public enum VoiceTarget { Proximity, ProximityAndRadio, Ghost }
  public readonly struct VoiceRoute { bool InRadio; bool InGhost; VoiceTarget Transmit; }   // ctor (inRadio, inGhost, transmit)
  public static class VoiceRouting { VoiceRoute Resolve(bool hasWalkie, bool pushToTalkHeld, bool isGhost); }
  public static class VoiceChannelNames { string Ghost(string sessionId); }   // "ghost_" + id
  public static class GhostVisibility { bool IsVisible(bool viewerIsGhost, bool targetIsGhost); }
  // VoiceService thêm: Task SetGhostJoinedAsync(bool joined); SetTransmitAsync(VoiceTarget.Ghost) chỉ phát vào kênh hồn ma
  ```
- Hồn ma vẫn ở kênh gần (để nghe người sống) nhưng không phát vào đó; rời kênh radio; vào kênh hồn ma và phát liên tục ở đó (không cần giữ V).
- Host trong `SheetChangedServer`: Haunt đang diễn ra và `HauntDeath.Kills` → `BecomeGhostServer()`, bỏ bộ đàm. Người vào sau khi Haunt bắt đầu → `BecomeGhostServer()` ngay khi Player spawn.
- Hồn ma: tắt `CharacterController`, bay theo hướng nhìn 4 m/s; `PlayerInteractor` không nhắc và không làm gì; thân ẩn với người sống, hiện màu trắng với hồn ma (`GhostVisibility`).

- [x] **Bước 1: Viết test hỏng:**
  - `VoiceRoutingTests`: `Ghost_talks_only_to_ghosts` (`Resolve(true, true, true)` → InRadio false, InGhost true, Transmit Ghost), `Ghost_ignores_walkie_button` (`Resolve(false, false, true)` giống trên), sửa các test cũ sang chữ ký 3 tham số với `isGhost: false` và InGhost false.
  - `VoiceChannelNamesTests`: `Ghost_prefixes_session_id`, `Ghost_never_shares_a_channel_with_proximity_or_radio`.
  - `GhostVisibilityTests`: sống nhìn sống true, sống nhìn hồn ma false, hồn ma nhìn hồn ma true, hồn ma nhìn sống true.
  Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy lại generator. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - (a) Bắt đầu Haunt, host `ApplyServer(Might, -3)` cho client (4 → 1) → client thành hồn ma: "You died…", bay được xuyên tường, không mở cửa/nhặt đồ được, host không thấy thân client.
  - (b) Sự kiện trong lúc Haunt: client sống, Sanity 1, host `PlayCardServer(client, "cracked_doll", {})` → client chết.
  - (c) Voice (phát file WAV như M1): client hồn ma phát → host sống không nghe (`prox` không SPEAKING, không có kênh `ghost`). Host phát → client hồn ma nghe ở kênh gần khi đứng gần. Cho host chết nốt → host nghe client ở kênh `ghost` dù cách xa.
  - (d) Client thoát, profile p3 vào giữa Haunt → thành hồn ma ngay.
- [x] **Bước 4:** Commit: `feat: turn the dead into ghosts with their own voice channel`.

**Ghi chú khi làm:**
- Thêm ngoài plan:
  - `PlayerMotion.GhostSpeed = 4` và `GhostVelocity(input, viewForward, viewRight)` (test `Ghost_flies_along_the_view_direction`, `Ghost_diagonal_is_not_faster_and_no_input_hovers`).
  - `Living.Is(Component)` trong `Game.Core`: đọc `IDamageable.IsAlive`, không có thì tính là sống (test `LivingTests`). Host dùng hàm này để bỏ qua yêu cầu mở cửa, nhặt đồ của hồn ma và không cho hồn ma kích hoạt sự kiện phòng.
  - Test `Living_never_join_the_ghost_channel`.
- Phần theo dõi người chết nằm ở `HauntNetwork.Deaths.cs` để `HauntNetwork.cs` dưới 200 dòng. Host chỉ theo dõi chỉ số của người có mặt lúc Haunt bắt đầu; người vào sau (clientId mới, kể cả người thoát rồi vào lại) thành hồn ma trong vòng 0,25 giây. Người mất kết nối biến khỏi danh sách người chơi, Task 7 đếm người sống từ danh sách này.
- Hồn ma: `CharacterController` tắt trên mọi máy; thân dùng vật liệu `GhostBody` (trắng), chỉ hiện với hồn ma (`GhostVisibility`). Khi người chơi trên máy mình thành hồn ma, mọi thân khác được tính lại.
- Voice hồn ma: không có kênh hồn ma thì tắt phát (`TransmissionMode.None`) chứ không phát vào kênh gần.
- **Lỗi tìm thấy khi kiểm tra:** chết vì lá bài vẫn giữ bộ đàm. `CardEffects.Apply` đổi chỉ số trước, cái chết làm mất bộ đàm, rồi nó trả lại bộ đàm theo kết quả tính sẵn. Sửa: đặt bộ đàm trước, đổi chỉ số sau. Chạy lại (b) thì đúng.
- RED: 9 test fail ở assert (`LivingTests`: 1). Code thật: 252/252 pass; build macOS Development 0 lỗi.
- Kiểm tra 2 bản chạy (`walls_hunger`, host đã ở Sanity 1 trước Haunt và không chết khi Haunt bắt đầu):
  - (a) Host `ApplyServer(Might, -3)` cho client (M4 → M1) → client hồn ma, "You died. You are a ghost now.", mất bộ đàm, rời radio, vào kênh `ghost`. Host không thấy thân client. Hồn ma đứng trước cửa đông sảnh: không có gợi ý; gửi thẳng yêu cầu mở cửa → số phòng vẫn 3. Bay về phía đông 1,5 giây: x 6,5 → 13,05 (xuyên tường ở x = 8), host thấy cùng vị trí. Gửi thẳng yêu cầu nhặt `bone_whistle` → Omen vẫn trên sàn, số Omen 0.
  - (b) Host Sanity 1 gặp `cracked_doll` (Sanity −1) → host chết, mất bộ đàm (sau khi sửa lỗi trên).
  - (c) Client hồn ma phát WAV → host sống nghe `prox:silent`, không có kênh `ghost`. Host phát → client hồn ma nghe `prox:SPEAKING`. Host chết rồi, client cách 80 m phát → host nghe `ghost:SPEAKING`. Hai hồn ma thấy thân trắng của nhau.
  - (d) Client thoát, p3 vào giữa Haunt → client 2 thành hồn ma ngay, vào kênh `ghost`, thấy host hồn ma.

---

### Task 5: Đánh nhau giữa người chơi

**Files:**
- Sửa: `Assets/Game/Input/GameControls.inputactions` (thêm action `Attack`, Button, `<Mouse>/leftButton`)
- Tạo: `Assets/Game/Scripts/Player/PlayerCombat.cs`, `Assets/Game/Scripts/Player/HitFlash.cs`
- Sửa generator Player (gắn `PlayerCombat`, `HitFlash`)

**Interfaces:**
- Consumes: `CombatRules`, `IDamageable`, `PlayerLife` (Task 1, 3).
- Produces:
  ```csharp
  public sealed class PlayerCombat : NetworkBehaviour {
      [Rpc(SendTo.Server)] void AttackRpc(RpcParams rpcParams = default);   // chỉ owner gửi
  }
  public sealed class HitFlash : NetworkBehaviour { public void FlashServer(); }   // RPC tới mọi máy: thân chớp trắng 0,15 giây; nếu là người bị đánh thì viền màn hình đỏ 0,3 giây
  ```
- Host khi nhận `AttackRpc`: bỏ qua nếu người đánh không `CanFight`, đã là hồn ma, hoặc chưa hết hồi 0,7 giây. Tìm mục tiêu bằng `Physics.OverlapSphere(vị trí + up × 1,6 + forward × 1,2, 0,9)`, lấy `GetComponentInParent<IDamageable>()` gần nhất, còn sống, khác chính mình, `CombatRules.AreHostile`. Trúng thì `TakeHitServer(CombatRules.PlayerDamage(Might người đánh))` và `FlashServer()`.
- `forward` lấy theo hướng xoay ngang của người đánh trên host (NetworkTransform không đồng bộ góc cúi).

- [x] **Bước 1:** Viết code, chạy lại generator. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 2: Kiểm tra** 2 bản chạy, kịch bản `midnight_rite` với client là kẻ phản bội (không sinh quái ở task này):
  - (a) Trước Haunt bấm chuột trái vào nhau → không ai mất Might.
  - (b) Host (Hero) đánh client (kẻ phản bội) đứng cách 1,5 m → Might client 4 → 3, thân client chớp trắng trên cả hai máy, client thấy viền đỏ. Bấm liền 5 lần trong 1 giây → chỉ trúng 2 lần.
  - (c) Đứng cách 3 m → không trúng. Hero đánh Hero (cho host chọn kịch bản boss, không có quái) → không trúng.
  - (d) Đánh tới khi client chết → client thành hồn ma.
- [x] **Bước 3:** Commit: `feat: add melee combat between players`.

**Ghi chú khi làm:**
- Thêm ngoài plan: `MeleeTargeting.Pick(attacker, candidates)` trong `Game.Core` chọn mục tiêu thù địch gần nhất, còn sống, không phải chính mình. Test `MeleeTargetingTests` (4 test; khung rỗng RED 3 test fail ở assert). Task 6 có thể dùng lại cho quái.
- Viền đỏ là phần tử `hit-vignette` trong `Hud.uxml`, do `HitVignetteHud` (Game.UI) hiện khi `HitFlash.Flashed` phát trên máy của chính người bị đánh. `HitFlash` chớp trắng bằng `MaterialPropertyBlock` nên không đụng vật liệu kẻ phản bội/hồn ma của `PlayerLife`.
- Client chỉ gửi đòn khi `CanFight` và chuột đang khóa trong game; host vẫn kiểm tra lại `CanFight`, còn sống và thời gian hồi.
- 256/256 test EditMode pass; build macOS Development 0 lỗi.
- Kiểm tra 2 bản chạy (bấm chuột trái thật qua Input System; host đứng ở (0, 2) nhìn về +x):
  - (a) Trước Haunt host bấm vào client cách 1,5 m → không ai mất Might, không chớp.
  - (b) `midnight_rite`, client là kẻ phản bội. Host đánh → client M4 → M3; thân client chớp trắng trên cả hai máy; viền đỏ chỉ hiện ở client. Client đánh lại host → host M4 → M3, viền đỏ ở host. Host bấm 5 lần trong 1 giây → client chỉ mất 2 (M3 → M1).
  - (c) Client đứng cách 3 m → không trúng. Ván `walls_hunger` (cả hai là Hero): đánh qua đánh lại → không trúng, không chớp.
  - (d) Lần trúng thứ hai của loạt bấm đưa client xuống M1 → client thành hồn ma, `CanFight` tắt.

---

### Task 6: Quái và AI

**Files:**
- Tạo: `Assets/Game/Scripts/Haunt/HouseNavMesh.cs`, `Monster.cs`, `MonsterBrain.cs`, `MonsterSpawner.cs`
- Tạo: `Assets/Game/Scripts/Core/MonsterKinds.cs` (`MonsterKind`, `MonsterStats`), `MonsterTargeting.cs`
- Tạo: `Assets/Game/Editor/NetworkPrefabRegistry.cs` (chuyển `RegisterNetworkPrefab` từ `CreatePlayerAndHouseScene.cs` sang đây để dùng chung); `tools/unity/CreateMonsterPrefabs.cs` (`Shade.prefab`: capsule xám đen cao 1,9 m; `Boss.prefab`: capsule đỏ sẫm cao 2 m, rộng gấp đôi; cả hai có `NetworkObject`, `NetworkTransform` do server điều khiển, `NavMeshAgent`, `CapsuleCollider`, `Monster`, `MonsterBrain`, `HitFlash`)
- Test: `MonsterTargetingTests.cs`, `MonsterKindsTests.cs`

**Interfaces:**
- Consumes: `CombatSide`, `IDamageable` (Task 1); `HitFlash` (Task 5); `HouseNetwork.LayoutChanged` (M2).
- Produces:
  ```csharp
  public enum MonsterKind { Shade, Boss }
  public readonly struct MonsterStats { int Health; int Damage; float Speed; float Reach; float Cooldown; }
  public static class MonsterKinds { MonsterStats StatsFor(MonsterKind kind, int heroCount); }   // Shade (3,1,3.5f,1.8f,1.2f); Boss (6*max(1, heroCount),2,3f,1.8f,1.2f)
  public static class MonsterTargeting { int ChooseNearest(Vector3 from, IReadOnlyList<(Vector3 position, bool hostile, bool alive)> candidates); }   // -1 nếu không có
  public sealed class Monster : NetworkBehaviour, IDamageable { public MonsterKind Kind { get; } public float HealthFraction { get; } public event Action<Monster> DiedServer; }
  public sealed class MonsterSpawner : NetworkBehaviour { public Monster SpawnServer(MonsterKind kind, Vector3 position, int heroCount); public void FreezeAllServer(); }
  public sealed class HouseNavMesh : MonoBehaviour { public void RebuildServer(); }
  ```
- `HouseNavMesh` (host): gom collider của các con của `House` bằng `NavMeshBuilder.CollectSources(house.transform, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources)`, dựng bằng `NavMesh.CreateSettings()` với agentRadius 0,35, agentHeight 1,9, agentClimb 0,4, agentSlope 45, vùng bao trùm lưới −3..3 ô và 2 tầng. Dựng lại khi Haunt bắt đầu và mỗi lần `LayoutChanged` trong Haunt. `NavMeshAgent.agentTypeID` dùng id của settings này.
- `MonsterBrain` chỉ chạy trên host, mỗi 0,25 giây chọn mục tiêu bằng `MonsterTargeting` (Hero còn sống), `SetDestination`, trong tầm và hết hồi thì `TakeHitServer(Damage)` + `FlashServer()`. Máu về 0 → `DiedServer`, despawn. Trên client `NavMeshAgent` tắt.
- Thêm `MonsterSpawner` và `HouseNavMesh` vào object `House` qua generator; đăng ký 2 prefab quái vào danh sách network prefab.

- [x] **Bước 1: Viết test hỏng:**
  - `MonsterTargetingTests`: chọn người gần nhất; bỏ qua người không hostile; bỏ qua người đã chết; danh sách rỗng hoặc toàn hồn ma → −1.
  - `MonsterKindsTests`: Shade máu 3, trừ 1; Boss với 3 Hero máu 18, trừ 2; Boss với 0 Hero vẫn có máu ≥ 6.
  Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy generator (quái → Player và scene nhà). Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy, mở hết cửa rồi `StartHauntServer("walls_hunger", 0)` (chưa sinh boss tự động ở task này):
  - (a) Trên host: `NavMesh.CalculatePath` từ sảnh tới giữa phòng `stairs_upper` → `PathComplete`; tới phía sau một cửa khóa → không `PathComplete`.
  - (b) Host gọi `SpawnServer(Shade, …)` ở một phòng xa → quái đi qua cửa tới chỗ client trên cả hai máy (vị trí giống nhau), đánh client mất Might mỗi 1,2 giây, client chết thì quái quay sang host.
  - (c) Client là hồn ma đứng cạnh quái → quái không để ý.
  - (d) Host đánh quái 3 lần → quái biến mất trên cả hai máy.
- [x] **Bước 4:** Commit: `feat: add monsters that chase and hit heroes`.

**Ghi chú khi làm:**
- Khác plan:
  - NavMesh dựng bằng cài đặt của loại agent mặc định (id 0) nhưng đổi bán kính 0,35, cao 1,9, leo 0,4, dốc 45, thay vì `NavMesh.CreateSettings()`. `NavMeshAgent` trong prefab dùng sẵn loại 0, khỏi phải gán `agentTypeID`.
  - Vùng dựng NavMesh: y từ −1 tới 7,5 m (dưới trần tầng trên), để không sinh lưới trên nóc nhà.
  - NavMesh dựng lại ở `LateUpdate` sau `LayoutChanged`, để `HouseView` kịp tạo phòng và bật/tắt collider cửa trước.
  - `Monster.Prepare(heroCount)` được gọi trước khi spawn (thay cho khởi tạo sau khi spawn), để `MonsterBrain` có tốc độ ngay trong `OnNetworkSpawn`. Máu ghi vào biến mạng trong `OnNetworkSpawn` của host. `NavMeshAgent` tắt sẵn trong prefab, chỉ host bật lên và `Warp`.
- **Lỗi hình học tìm thấy khi kiểm tra (a):** NavMesh không nối từ dốc lên tầng trên. Lỗ cầu thang trên sàn tầng trên dài 6,4 m nhưng dốc chỉ chạy 6 m, nên giữa đỉnh dốc (z ≈ 19,1) và mép sàn (z = 19,2) có khe 0,1 m thông xuống tầng dưới. NavMesh coi đó là mép vực, gọt 0,35 m mỗi bên nên đứt. Người chơi vẫn bước qua được nên M2 không thấy. Sửa: `StairwellZ = RampRun` trong `GreyboxRoomBuilder`, chạy lại generator phòng; chỉ `stairs_upper.prefab` đổi (`FloorNorth`/`FloorSouth` dài 5 m thay vì 4,8 m). Người chơi vẫn đi lên dốc được: (0; 0,1; 11,5) → (0; 4,08; 23,4) sau 5 giây giữ W.
- RED: 8 test fail ở assert. Code thật: 264/264 pass; build macOS Development 0 lỗi.
- Kiểm tra 2 bản chạy (`walls_hunger`, Shade sinh bằng `SpawnServer(..., heroCount: 2)`):
  - (a) Từ sảnh tới sàn tầng trên (5; 4; 20): `PathComplete`. Phía sau cửa đông của sảnh khi còn đóng (12; 0; 0): không có NavMesh. Mở cửa đó → `dining_room` hiện ra, NavMesh dựng lại, đường tới (12; 0; 0) `PathComplete`. Không còn đỉnh NavMesh nào trên 6 m.
  - (b) Mở hết nhà (15 phòng). Shade sinh ở phòng xa nhất (0; 0; −32), client ở sảnh, host trên tầng. Shade đi qua cửa tới client trong 8 giây, vị trí hai máy lệch ≤ 0,5 m. Nó đánh client 4 → 2 → 1 rồi client thành hồn ma, quay sang host, lên dốc, đánh host xuống 1. Hết Hero thì đứng yên.
  - (c) Client hồn ma đứng cách Shade 1,5 m lúc nó sinh ra và bay sát nó 1 m sau đó: Shade bỏ qua, chỉ đuổi host.
  - (d) Shade đứng yên (`FreezeAllServer`) trước mặt host 1,5 m. Host đánh 3 lần: máu 1,00 → 0,67 → 0,33 → biến mất trên cả hai máy. Lần thử đầu, host đã chết ở bước (c) nên không đánh được; đó là hành vi đúng, không phải lỗi.

---

### Task 7: Kịch bản "Cơn đói trong tường" và kết thúc ván

**Files:**
- Tạo: `Assets/Game/Scripts/Core/HauntRooms.cs`; `Assets/Game/Scripts/Haunt/WallsHungerScenario.cs`
- Sửa: `HauntNetwork.cs` (mỗi 0,25 giây gọi `HauntOutcome.Evaluate`, khác `None` thì `EndServer`; `EndServer` gọi `FreezeAllServer` và tắt `CanFight` của mọi người). `livingHeroes` = số Player đang trong ván có phe Hero và chưa là hồn ma; `traitorAlive` = Player của kẻ phản bội còn trong ván và chưa là hồn ma
- Tạo: `Assets/Game/Scripts/UI/HauntResultHud.cs`; `Hud.uxml` (khối `result-panel`: `result-title`, nút `result-leave`; nhãn `boss-health`)
- Test: `HauntRoomsTests.cs`

**Interfaces:**
- Consumes: Task 1, 3, 6; `SessionService.LeaveAsync` (M1).
- Produces:
  ```csharp
  public static class HauntRooms {
      GridCell Farthest(IEnumerable<GridCell> rooms, IReadOnlyList<Vector3> heroPositions);   // xa nhất theo |dx|+|dz|+|dFloor| tới ô trung bình của Hero; hòa thì ô đứng trước trong danh sách
      IReadOnlyList<GridCell> PickSeals(IEnumerable<GridCell> rooms, IEnumerable<GridCell> startingRooms, int count, System.Random random);
  }
  ```
- `WallsHungerScenario` (host, trên `House`): nghe `HauntStartedServer`; nếu kịch bản là `walls_hunger` thì dựng NavMesh, sinh boss ở giữa `HauntRooms.Farthest`, ghi `bossAlive`. `HauntNetwork` hỏi trạng thái boss qua `public bool BossAlive { get; }`.
- `HauntHud` hiện `boss-health` trong kịch bản này (theo `Monster.HealthFraction` đồng bộ bằng `NetworkVariable`).
- `HauntResultHud`: khi `Phase == Ended` hiện tên phe thắng (`HauntText.WinnerKey`) và nút "Về menu" (mở chuột); bấm thì `SessionService.Instance.LeaveAsync()`.

- [x] **Bước 1: Viết test hỏng** `HauntRoomsTests`: `Farthest_room_from_the_heroes` (Hero ở giữa ô (0,0,0); phòng (0,0,0), (2,0,0), (−1,1,1) → (−1,1,1), khoảng cách 3), `Tie_takes_the_first_room` (phòng (2,0,0), (−2,0,0) → (2,0,0)), `Seals_prefer_rooms_outside_the_start` (3 phòng đầu + 4 phòng khác, count 3 → không có phòng đầu), `Seals_fall_back_to_start_rooms` (3 phòng đầu + 1 phòng khác, count 3 → đủ 3, có phòng khác đó), `Seals_are_distinct`. Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy generator. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - (a) Mở hết cửa, `StartHauntServer("walls_hunger", 0)` → boss xuất hiện ở phòng xa nhất, thanh "Cơn đói: 100%" trên cả hai máy; boss có 12 máu (2 Hero).
  - (b) Hai người đánh boss tới chết → bảng "Người sống thắng" / "The living win" trên cả hai máy, quái đứng yên, không đánh được nữa; client bấm "Back to menu" → về menu chính, host vẫn ở trong ván.
  - (c) Ván mới: để boss giết cả hai → bảng "Quái thắng" trên cả hai máy.
- [x] **Bước 4:** Commit: `feat: add the boss haunt and the end of the game`.

**Ghi chú khi làm:**
- `HauntRoomsTests` có 7 test: 5 test của plan, thêm `No_heroes_measures_from_the_hall` (không có Hero thì đo từ ô (0,0,0)) và `Seals_vary_with_the_seed`. Khung rỗng RED 7 test fail ở assert.
- Khác plan: thanh máu boss nằm ở `BossHealthHud` (Game.UI) riêng vì `HauntHud` đã gần 200 dòng. Thanh chỉ hiện khi đang Haunt `walls_hunger` và có boss; số phần trăm làm tròn lên.
- Khác plan: việc chấm thắng thua nằm ở `HauntNetwork.Outcome.cs` (host, 4 lần mỗi giây, gọi `HauntOutcome.Evaluate`; số dấu niêm tạm là 0, Task 8 thay). `EndServer` giờ cũng đóng băng mọi quái (`MonsterSpawner.FreezeAllServer`).
- `HauntResultHud` tắt `FirstPersonController` của người chơi trên máy mình rồi mở chuột, để cú bấm chuột trái không khóa chuột lại.
- Chữ trên bảng theo bảng dịch đã có từ Task 2: "Những người sống sót đã thắng" / "The survivors win", "Căn nhà đã nuốt chửng tất cả" / "The house swallowed everyone".
- 271/271 test EditMode pass; build macOS Development 0 lỗi.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) Mở hết cửa (15 phòng), Hero ở hall. `HauntRooms.Farthest` chọn ô (2,1,1); boss sinh ở (32, 4, 16) rồi đi về phía Hero. Máu tối đa 12, sát thương 2. "Cơn đói: 100%" / "The hunger: 100%" trên hai máy; trừ 3 máu → 75% trên cả hai.
  - (b) Đóng băng boss, kéo tới trước host; thả một Shade ở phòng xa nhất để xem nó có dừng không. Host và client mỗi người chém thật một nhát (67% → 59%), host chém nhát cuối → `Ended`, thắng `Heroes`. Shade đang đuổi bị đóng băng, đứng yên sau 2 giây. Cả hai máy hiện bảng thắng, chuột mở, không đi được; thanh máu ẩn. Client chém host → host không mất Might. Client bấm "Back to menu" → client về `MainMenu`, ngắt kết nối; host vẫn ở `GreyboxHouse`, còn 1 kết nối.
  - (c) Ván mới, đặt hai Hero cạnh boss: sau khoảng 4 giây cả hai thành hồn ma → `Ended`, thắng `Monsters`; hai máy hiện "Căn nhà đã nuốt chửng tất cả" / "The house swallowed everyone"; boss bị đóng băng.
  - Lần chạy đầu bị hỏng do script: boss chạy tới giết hai người trước khi kịp làm (b). Kết quả của lần đó giống (c).

---

### Task 8: Kịch bản "Nghi lễ nửa đêm"

**Files:**
- Tạo: `Assets/Game/Scripts/Core/SealProgress.cs`; `Assets/Game/Scripts/Haunt/MidnightRiteScenario.cs`, `SealView.cs`
- Tạo: `tools/unity/CreateSealPrefab.cs` (`Seal.prefab`: đĩa dẹt đỏ sẫm đường kính 4 m trên sàn, không collider, có point light đỏ)
- Sửa: `HauntNetwork.cs` (đọc `SealsBroken` từ kịch bản), `HauntHud.cs` (nhãn `seals`, `seal-progress`)
- Test: `SealProgressTests.cs`

**Interfaces:**
- Consumes: `HauntRooms.PickSeals` (Task 7), `MonsterSpawner` (Task 6), Task 1, 3.
- Produces:
  ```csharp
  public static class SealProgress {
      public const float Radius = 2f; public const int SealCount = 3;
      float SecondsToBreak(int knowledge);                       // 8 - 0.5 * knowledge, không dưới 2
      float Advance(float progress, float deltaSeconds, int bestKnowledgeInside);   // progress 0..1; bestKnowledgeInside <= 0 nghĩa là không ai đứng trong vòng → giữ nguyên
  }
  public readonly struct SealData : INetworkSerializable, IEquatable<SealData> { int X, Z, Floor; float Progress; }   // NetworkList trên MidnightRiteScenario
  ```
- `MidnightRiteScenario` (host, trên `House`): nghe `HauntStartedServer`; nếu là `midnight_rite`: dựng NavMesh, sinh mỗi Hero một Shade cạnh kẻ phản bội (lệch 2 m), đặt 3 dấu niêm bằng `PickSeals`. Mỗi 0,25 giây: với mỗi dấu niêm chưa phá, lấy Knowledge cao nhất của Hero còn sống trong vòng `Radius` (cùng tầng), `Advance`. `SealsBroken` = số dấu niêm đạt 1.
- `SealView` hiện đĩa ở giữa phòng, dấu niêm đã phá thì tắt. HUD: "Dấu niêm đã phá: n/3" cho mọi người; Hero đứng trong vòng thấy "Đang phá dấu niêm: x%".

- [x] **Bước 1: Viết test hỏng** `SealProgressTests`: Knowledge 4 → 6 giây, 8 → 4 giây, 1 → 7,5 giây; `Advance(0, 3, 4)` = 0,5; `Advance(0,5, 1, 0)` = 0,5 (không ai trong vòng); `Advance(0,9, 10, 4)` = 1 (không vượt 1). Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy generator (dấu niêm → Player và scene nhà). Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy, mở hết cửa rồi `StartHauntServer("midnight_rite", 1)`:
  - (a) 1 Shade xuất hiện cạnh client (kẻ phản bội), đuổi host, không đánh client. 3 dấu niêm hiện ở 3 phòng trên cả hai máy.
  - (b) Host đứng trong một dấu niêm khoảng 6 giây (Knowledge 4) → "Dấu niêm đã phá: 1/3" trên cả hai máy; client (kẻ phản bội) đứng trong vòng → không phá được.
  - (c) Host phá đủ 3 → "Người sống thắng".
  - (d) Ván mới: host giết client → "Người sống thắng". Ván mới: client (kẻ phản bội) và Shade giết host → "Kẻ phản bội thắng" / "The traitor wins".
  - (e) Ván mới: client (kẻ phản bội) thoát game giữa Haunt → host thấy "Người sống thắng" trong khoảng 30 giây.
- [x] **Bước 4:** Commit: `feat: add the traitor haunt with seals`.

**Ghi chú khi làm:**
- `SealProgressTests` có 7 test (thêm `SecondsToBreak(20)` = 2 giây cho mức sàn). Khung trả về 0 thì RED 7 test fail ở assert.
- Khác plan: `SealData` là `struct` thường, không `readonly`, vì `NetworkSerialize` cần ghi vào field. `MidnightRiteScenario` là `NetworkBehaviour` để giữ `NetworkList`; NavMesh do `MonsterSpawner` dựng như Task 6.
- Khác plan: chữ dấu niêm nằm ở `SealHud` (Game.UI) riêng, không nhét vào `HauntHud` (đã gần 200 dòng). Nhãn `seals` ở cùng chỗ với `boss-health` (hai kịch bản không chạy cùng lúc), `seal-progress` ở giữa màn hình phía dưới. Phần trăm làm tròn xuống.
- Đứng "trong vòng" = cách tâm phòng ≤ 2 m theo mặt sàn và lệch độ cao dưới nửa tầng. `SealView` chỉ thêm hoặc bỏ đĩa khi một dấu niêm xuất hiện hoặc bị phá, không dựng lại mỗi lần tiến độ đổi.
- Kẻ phản bội thoát game: người đó không còn trong danh sách người chơi nên được tính là đã chết, Hero thắng.
- 278/278 test EditMode pass; build macOS Development 0 lỗi.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh, client là kẻ phản bội, Knowledge của host là 4). Host lên tầng 2 trước khi bắt đầu, vì nếu host đứng cạnh kẻ phản bội thì Shade đánh chết host ngay:
  - (a) 1 Shade sinh cạnh client, đuổi host lên tầng 2 và đánh (M4 → M3). Client đứng sát Shade 4,5 giây không mất máu. 3 đĩa đỏ ở 3 phòng ngoài phòng xuất phát, giống nhau trên hai máy; "Dấu niêm đã phá: 0/3" / "Seals broken: 0/3".
  - (b) Đóng băng quái. Client đứng trong một dấu niêm 3 giây → tiến độ vẫn 0. Host đứng trong dấu niêm khác: sau 3 giây thấy "Đang phá dấu niêm: 49%", phá xong sau khoảng 6 giây; hai máy cùng thấy "1/3", đĩa biến mất trên cả hai.
  - (c) Host phá tiếp 2 dấu niêm (mỗi cái khoảng 6 giây) → `Ended`, thắng `Heroes`, hai máy hiện "Những người sống sót đã thắng" / "The survivors win".
  - (d) Ván mới: host chém client 3 nhát (M4 → M1) → client thành hồn ma, Hero thắng. Ván mới: đặt host cạnh Shade và client → host chết → "Kẻ phản bội đã thắng" / "The traitor wins" trên hai máy. Lần này hầu hết sát thương là của Shade: client đứng cách 2,3 m nên chưa thấy rõ nhát chém của client (việc người chơi chém nhau đã kiểm ở Task 5).
  - (e) Ván mới: tắt hẳn bản chạy của client giữa Haunt → sau 31 giây host thấy "Những người sống sót đã thắng".
  - Hai lần chạy đầu hỏng do script (host bị Shade đánh chết trước khi kịp kiểm). Kết quả của hai lần đó giống nửa sau của (d).

---

### Task 9: Chơi thử M4

**Files:**
- Tạo: `docs/playtests/m4-playtest-checklist.md` (cùng khuôn với checklist M3)

- [ ] **Bước 1:** Build bản Windows và macOS (Universal) Development, nén thành `IndieGame-m4-windows.zip`, `IndieGame-m4-macos.zip`.
- [ ] **Bước 2:** Viết checklist M4:
  - Haunt bắt đầu đúng lúc (sau bao nhiêu Omen, ván dài bao lâu tới Haunt);
  - kẻ phản bội lộ mặt rõ ràng, mỗi phe hiểu mục tiêu của mình;
  - đánh nhau: trúng/trượt có công bằng không, có thấy mình bị đánh không;
  - quái: có bị kẹt không, có quá mạnh/yếu không, boss bao lâu thì chết;
  - hồn ma: bay, nghe người sống, nói với hồn ma khác, người sống không nghe;
  - dấu niêm: thời gian phá có hợp lý không;
  - kết thúc ván và về menu;
  - chữ đúng ngôn ngữ từng người.
- [ ] **Bước 3 (bạn + bạn bè):** Chơi thử, điền checklist; Claude viết biên bản `docs/playtests/<ngày>-m4-playtest.md`.
- [ ] **Bước 4:** Commit: `docs: add M4 playtest notes`.
