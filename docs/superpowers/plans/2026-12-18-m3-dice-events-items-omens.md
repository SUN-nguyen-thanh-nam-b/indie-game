# M3 — Chỉ số, xúc xắc, Event/Item/Omen: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Mỗi người chơi có 4 chỉ số (có số âm). Bước vào phòng có Event thì host tung xúc xắc theo chỉ số và áp kết quả (có thể làm mất bộ đàm). Phòng có Item/Omen có vật trên sàn, bấm E để nhặt, trong đó có bộ đàm dự phòng.

**Kiến trúc:** Luật chơi là logic thuần trong `Game.Core`, test bằng EditMode: chỉ số và số âm, xúc xắc, thư viện thẻ, bộ bài, cách chọn kết quả. Assembly mới `Game.Exploration` gắn vào object `House`: host giữ bộ bài, phát hiện người bước vào phòng, tung xúc xắc, áp hiệu ứng, rồi gửi kết quả (mã thẻ, mặt xúc xắc, chỉ số kết quả) riêng cho người gặp. Vật trên sàn đồng bộ bằng `NetworkList` như phòng ở M2. Chỉ số nằm trong `PlayerTraits` trên prefab Player, chỉ host được ghi.

**Công nghệ:** như M2 (Unity 6000.7.1f1, Netcode for GameObjects 3.3.0, Input System, UI Toolkit, Localization, Unity Test Framework).

**Thiết kế:** `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md`, đọc mục 2, 4, 5.2, 5.3, 5.4, 5.7, 5.9, 5.11, 8. Code M2: `docs/superpowers/plans/2026-12-18-m2-random-house.md`.

## Ràng buộc chung

- **Trước Haunt không ai chết.** Chỉ số tụt đến mức thấp nhất thì dừng, phần bị trừ thêm ghi thành số âm. Khi được cộng thì trả hết số âm trước, rồi chỉ số mới tăng.
- Xúc xắc chỉ dùng cho sự kiện lúc khám phá. Số xúc xắc = giá trị chỉ số. **Người tung không bị khóa di chuyển**, những người khác chơi tiếp.
- **Host quyết định** kết quả xúc xắc, rút thẻ, nhặt vật. Client chỉ gửi yêu cầu. Dữ liệu qua mạng mang mã thẻ, không mang chữ.
- Nội dung thẻ tự viết hoàn toàn, không lấy tên hay chữ trên lá bài của Betrayal.
- Mọi chữ hiển thị đi qua bảng chuỗi `UI` (vi/en). Người chơi khác ngôn ngữ vẫn chơi chung.
- Tài liệu tiếng Việt; code, tên file, commit message tiếng Anh. File code dưới 200 dòng.
- Chạy test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly` (Editor đang mở).

**Claude tự quyết** (thiết kế để các mục này cho người làm; bạn xem lại):
- **Chỉ số:** mỗi chỉ số từ **1 đến 8**, ai cũng bắt đầu ở **4**. Chưa có chọn nhân vật nên chưa có chỉ số riêng theo nhân vật.
- **Xúc xắc:** 6 mặt **0, 0, 1, 1, 2, 3**, tự thiết kế, không giống board game. Trung bình khoảng 1,17 điểm mỗi viên.
- **Sự kiện kích hoạt khi một người bước vào phòng lần đầu**, không phải lúc mở cửa. Mỗi phòng chỉ kích hoạt một lần, cho người bước vào đầu tiên.
- **Item và Omen là vật nằm giữa phòng**, ai cũng nhặt được bằng E.
- **Item dùng ngay khi nhặt.** Túi đồ và vũ khí để M4.
- **Speed ảnh hưởng tốc độ chạy** ngay từ M3: `4 + 0,25 × Speed`, nên Speed 4 vẫn chạy 5 m/s như hiện tại. Might, Sanity, Knowledge ảnh hưởng lúc chơi thời gian thực ở M4.
- **Nhặt Omen chỉ ghi lại người giữ và cộng số Omen của nhóm.** Haunt roll để M4 theo roadmap.
- **Bảng kết quả xúc xắc hiện trên màn hình** (UI Toolkit), chỉ người tung thấy. Xúc xắc 3D để M5.
- **Tên chỉ số trên giao diện tiếng Việt:** Sức mạnh / Tốc độ / Tinh thần / Hiểu biết.

**Ngoài phạm vi M3, cần chỗ trong roadmap:** chọn nhân vật ở phòng chờ (thiết kế mục 4, bước 1) chưa có chặng nào nhận.

## Nội dung thẻ

Kết quả ghi theo tổng điểm xúc xắc. Chữ (tên, mô tả, câu kết quả) Claude viết ở Task 3, giọng ngắn, rùng rợn nhẹ.

**Event (6 thẻ)**

| Id | Tên vi / en | Tung | Kết quả |
|---|---|---|---|
| `static_burst` | Tiếng rè chói tai / Screeching static | Knowledge | 0–2: mất bộ đàm · 3+: không sao |
| `sagging_floor` | Sàn lún / Sagging floor | Speed | 0–2: Might −1 · 3–4: không sao · 5+: Speed +1 |
| `whispering_walls` | Tường thì thầm / Whispering walls | Sanity | 0–1: Sanity −2 · 2–3: Sanity −1 · 4+: Knowledge +1 |
| `jammed_cabinet` | Tủ kẹt / Jammed cabinet | Might | 0–2: Might −1 · 3+: Might +1 |
| `faded_diary` | Nhật ký phai mực / Faded diary | Knowledge | 0–2: Sanity −1 · 3–4: Knowledge +1 · 5+: Knowledge +2 |
| `still_air` | Không khí lặng im / Still air | không tung | Sanity +1 |

**Item (bộ bài 5 lá)**: `spare_walkie` ×2 (Bộ đàm dự phòng / Spare walkie: có lại bộ đàm, chỉ nhặt được khi đã mất), `tonic` (Lọ thuốc bổ / Bottle of tonic: Might +1), `old_map` (Bản đồ cũ / Old map: Knowledge +1), `chamomile_tea` (Trà hoa cúc / Chamomile tea: Sanity +1).

**Omen (4 lá)**: `cracked_doll` (Búp bê nứt / Cracked doll: Sanity −1), `black_candle` (Nến đen / Black candle: Knowledge +1), `rusted_key` (Chìa khóa gỉ / Rusted key: Might +1), `bone_whistle` (Còi xương / Bone whistle: Speed +1).

**Ký hiệu phòng** (12 phòng bốc): Event: `parlor`, `dining_room`, `pantry`, `sewing_room` · Item: `kitchen`, `study`, `bedroom`, `bathroom` · Omen: `chapel`, `nursery`, `library`, `gallery`. 3 phòng cố định không có ký hiệu.

## Điểm cần soi kỹ khi review

1. **Hai người bước vào phòng Event gần như cùng lúc** → chỉ một người gặp sự kiện, phòng không kích hoạt lại. Test: Task 2, `RoomVisitsTests.Cell_is_visited_only_once`. Kiểm tra tay: Task 5.
2. **Chỉ số đã ở mức thấp nhất mà bị trừ tiếp, rồi được cộng** → số âm tăng, lúc cộng thì trả số âm trước, không bao giờ vượt 8 hay dưới 1. Test: Task 1, `TraitValueTests`.
3. **Hai người bấm E nhặt cùng một vật gần như cùng lúc** → chỉ một người được, vật biến mất trên mọi máy. Kiểm tra tay: Task 6.
4. **Sự kiện làm mất bộ đàm khi người đó đã mất bộ đàm, hoặc đang giữ V** → không lỗi, rời kênh radio ngay. Test: Task 2, `CardResolverTests.Losing_a_walkie_twice_changes_nothing`; kiểm tra tay Task 5.
5. **Người vào sau** → thấy đúng vật còn trên sàn và đúng số Omen của nhóm; phòng Event đã kích hoạt không kích hoạt lại. Kiểm tra tay: Task 6.
6. **Chữ của thẻ thiếu bản dịch** → test báo lỗi trước khi build. Test: Task 3, `LocalizationCoverageTests`.

---

### Task 1: Chỉ số và số âm

**Files:**
- Tạo: `Assets/Game/Scripts/Core/Traits.cs` (`Trait`, `TraitValue`, `TraitSheet`)
- Sửa: `Assets/Game/Scripts/Core/PlayerMotion.cs` (thêm `SprintSpeedFor`), `Assets/Game/Scripts/Core/HouseGrid.cs` (thêm `ToCell`)
- Test: `Assets/Game/Tests/EditMode/TraitValueTests.cs`, `TraitSheetTests.cs`; thêm test vào `PlayerMotionTests.cs`, `HouseGridTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public enum Trait { Might, Speed, Sanity, Knowledge }
  public readonly struct TraitValue : IEquatable<TraitValue> {
      public const int Min = 1, Max = 8, Start = 4;
      public TraitValue(int level, int debt);
      public int Level { get; } public int Debt { get; }
      public TraitValue Apply(int delta);
  }
  public readonly struct TraitSheet : IEquatable<TraitSheet> {
      public static TraitSheet Default { get; }          // cả 4 chỉ số = (4, 0)
      public TraitValue Get(Trait trait);
      public TraitSheet Apply(Trait trait, int delta);
  }
  PlayerMotion.SprintSpeedFor(int speedLevel) -> float      // 4 + 0.25 * level
  HouseGrid.ToCell(Vector3 world) -> GridCell                // x, z = làm tròn world/16; floor = floor((y + 1) / 4), kẹp vào [0, FloorCount - 1]
  ```

- [x] **Bước 1: Viết test hỏng**:
  - `TraitValueTests`:
    - `Losing_within_range_lowers_level`: (4,0) −2 → (2,0).
    - `Losing_past_minimum_records_debt`: (2,0) −3 → (1,2).
    - `Gaining_pays_debt_first`: (1,2) +3 → (2,0).
    - `Gaining_stops_at_maximum`: (7,0) +3 → (8,0).
    - `Zero_changes_nothing`.
  - `TraitSheetTests`:
    - `Default_is_four_in_every_trait`.
    - `Apply_changes_only_that_trait`.
  - `PlayerMotionTests.Sprint_speed_follows_speed_trait`: 1 → 4,25 · 4 → 5 · 8 → 6.
  - `HouseGridTests.World_position_maps_to_its_cell`:
    - (7,9; 0,08; −8,1) → (0,−1,0).
    - (0; 4,08; 16) → (0,1,1).
    - (0; 2; 16) → (0,1,0) (giữa dốc).
- [x] **Bước 2:** Viết khung rỗng để biên dịch được, chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 3:** Viết code thật.
- [x] **Bước 4:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 5:** Commit: `feat: add traits with debt below the minimum`.

---

### Task 2: Xúc xắc, thẻ và luật rút thẻ

**Files:**
- Tạo trong `Assets/Game/Scripts/Core/`:
  - `Dice.cs`
  - `CardDefinition.cs` (`CardKind`, `EffectKind`, `CardEffect`, `CardOutcome`, `CardDefinition`)
  - `CardLibrary.cs` (nội dung ở mục "Nội dung thẻ")
  - `CardDeck.cs`
  - `CardResolver.cs`
  - `RoomVisits.cs`
- Test: `DiceTests.cs`, `CardLibraryTests.cs`, `CardDeckTests.cs`, `CardResolverTests.cs`, `RoomVisitsTests.cs`

**Interfaces:**
- Consumes: `Trait`, `TraitSheet` (Task 1).
- Produces:
  ```csharp
  public static class Dice { public static IReadOnlyList<int> Faces { get; }  // 0,0,1,1,2,3
      public static int[] Roll(int count, System.Random random); }
  public enum CardKind { Event, Item, Omen }
  public enum EffectKind { ChangeTrait, LoseWalkie, GainWalkie }
  public readonly struct CardEffect { EffectKind Kind; Trait Trait; int Amount;
      static CardEffect ChangeTrait(Trait, int); static CardEffect LoseWalkie { get; } static CardEffect GainWalkie { get; } }
  public sealed class CardDefinition { string Id; CardKind Kind; Trait? RollTrait; IReadOnlyList<CardOutcome> Outcomes;
      public int OutcomeIndexFor(int total); }          // ngưỡng lớn nhất <= total
  public readonly struct CardOutcome { int MinTotal; IReadOnlyList<CardEffect> Effects; }
  public static class CardLibrary { IReadOnlyList<CardDefinition> All; CardDefinition Find(string id);   // không thấy → null
      IReadOnlyList<string> DeckFor(CardKind kind); }   // có bản lặp: spare_walkie ×2
  public sealed class CardDeck { CardDeck(IEnumerable<string> cardIds, int seed); bool TryDraw(out string cardId); }
  public readonly struct CardResult { TraitSheet Traits; bool HasWalkie; int OutcomeIndex; }
  public static class CardResolver { CardResult Resolve(CardDefinition card, IReadOnlyList<int> faces, TraitSheet traits, bool hasWalkie); }
  public sealed class RoomVisits { bool TryFirstVisit(GridCell cell); }
  ```
- Tung bao nhiêu viên: `traits.Get(card.RollTrait).Level`. Thẻ không tung thì `faces` rỗng, tổng = 0, lấy kết quả 0.

- [x] **Bước 1: Viết test hỏng**:
  - `DiceTests`:
    - `Faces_are_zero_zero_one_one_two_three`.
    - `Roll_returns_count_faces_from_the_die`.
    - `Same_seed_rolls_the_same`.
  - `CardLibraryTests`:
    - `Card_ids_are_unique`.
    - `Every_card_has_an_outcome_starting_at_zero`.
    - `Outcome_thresholds_increase`.
    - `Decks_have_six_events_five_items_four_omens`.
    - `Only_events_roll_dice`.
    - `A_walkie_can_be_lost_and_regained`: có ít nhất 1 thẻ `LoseWalkie` và 1 thẻ `GainWalkie`.
  - `CardDeckTests`:
    - `Every_card_is_drawn_once_then_the_deck_is_empty`.
    - `Same_seed_draws_in_the_same_order`.
  - `CardResolverTests`:
    - `Low_roll_takes_the_first_outcome`: `static_burst`, mặt {0,1,0,1} → mất bộ đàm, kết quả 0.
    - `High_roll_takes_the_best_outcome`: `faded_diary`, tổng 5 → Knowledge +2.
    - `Trait_loss_past_minimum_becomes_debt`.
    - `Losing_a_walkie_twice_changes_nothing`.
    - `Card_without_dice_applies_its_only_outcome`: `still_air`.
  - `RoomVisitsTests.Cell_is_visited_only_once`.
- [x] **Bước 2:** Viết khung rỗng, chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 3:** Viết code thật.
- [x] **Bước 4:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 5:** Commit: `feat: add dice, cards and card resolution rules`.

---

### Task 3: Bảng chuỗi tách ra file dữ liệu, thêm chữ M3

Bảng chuỗi sắp dài thêm khoảng 60 dòng, nên tách dữ liệu khỏi code để generator dưới 200 dòng.

**Files:**
- Tạo: `tools/unity/localization/ui-strings.tsv` (mỗi dòng `key<TAB>vi<TAB>en`, UTF-8, chuyển nguyên 16 dòng cũ sang)
- Sửa: `tools/unity/CreateLocalizationAssets.cs` (đọc file TSV thay cho mảng `Entries`; dòng nào không đủ 3 cột thì báo lỗi kèm số dòng)
- Tạo: `Assets/Game/Scripts/Core/CardText.cs`
- Sửa: `Assets/Game/Tests/EditMode/Game.Tests.EditMode.asmdef` (thêm `Unity.Localization`, `Unity.Localization.Editor`)
- Test: `Assets/Game/Tests/EditMode/LocalizationCoverageTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class CardText {
      string TitleKey(string cardId);            // "card.<id>.title"
      string BodyKey(string cardId);             // "card.<id>.body"
      string ResultKey(string cardId, int i);    // "card.<id>.result<i>", chỉ thẻ Event
      string TraitKey(Trait trait);              // "trait.might" | "trait.speed" | "trait.sanity" | "trait.knowledge"
      const string LoseWalkieKey = "effect.lose_walkie", GainWalkieKey = "effect.gain_walkie";
      IEnumerable<string> AllKeys();             // mọi key ở trên cho mọi thẻ trong CardLibrary
  }
  ```
- Key HUD thêm:

  | Key | vi | en |
  |---|---|---|
  | `hud.pickup` | E: Nhặt lên | E: Pick up |
  | `hud.pickup_have_walkie` | Bạn đã có bộ đàm | You already have a walkie |
  | `hud.omen_count` | Điềm báo: {0} | Omens: {0} |
  | `effect.lose_walkie` | Mất bộ đàm | Walkie lost |
  | `effect.gain_walkie` | Có lại bộ đàm | Walkie back |

- [x] **Bước 1: Viết test hỏng** `LocalizationCoverageTests` (đọc collection `UI` bằng `LocalizationEditorSettings`):
  - `Every_card_and_trait_key_has_vietnamese_and_english`: mọi key của `CardText.AllKeys()` có chữ vi và en không rỗng.
  - `Hud_keys_exist`: 5 key trong bảng trên.
  - `Keys_are_not_duplicated`.
- [x] **Bước 2:** Chạy test. Kỳ vọng: FAIL ở assert (thiếu key).
- [x] **Bước 3:** Viết `CardText`. Tạo file TSV với 16 dòng cũ cộng chữ M3 (Claude viết). Sửa generator rồi chạy lại.
- [x] **Bước 4:** Chạy toàn bộ EditMode. Kỳ vọng: PASS. Bảng chuỗi giữ nguyên 16 key cũ với chữ không đổi (so `git diff` file `UI_vi.asset`, `UI_en.asset`: chỉ có dòng thêm).
- [x] **Bước 5:** Commit: `feat: move UI strings to a data file and add M3 text`.

---

### Task 4: Chỉ số qua mạng, HUD chỉ số, Speed đổi tốc độ chạy

**Files:**
- Tạo: `Assets/Game/Scripts/Player/PlayerTraits.cs` (kèm struct `TraitSheetData : INetworkSerializable, IEquatable<TraitSheetData>`)
- Sửa: `Assets/Game/Scripts/Player/FirstPersonController.cs` (chạy nhanh theo `PlayerMotion.SprintSpeedFor(Speed)`)
- Tạo: `Assets/Game/Scripts/UI/TraitsHud.cs`; sửa `Assets/Game/UI/Hud.uxml` (khối `traits` góc dưới bên phải, 4 nhãn `trait-might`, `trait-speed`, `trait-sanity`, `trait-knowledge`)
- Sửa: `tools/unity/CreatePlayerAndHouseScene.cs` (gắn `PlayerTraits`), `tools/unity/CreateMenuAndNetworkAssets.cs` (gắn `TraitsHud`)

**Interfaces:**
- Consumes: `TraitSheet`, `TraitValue`, `Trait`, `PlayerMotion.SprintSpeedFor`, `CardText.TraitKey`.
- Produces:
  ```csharp
  public sealed class PlayerTraits : NetworkBehaviour {
      public TraitSheet Sheet { get; }                 // mọi máy đọc được
      public event Action Changed;
      public void ApplyServer(Trait trait, int delta); // chỉ server; client gọi thì InvalidOperationException như PlayerWalkie
      public void SetServer(TraitSheet sheet);
  }
  ```
- HUD hiện tên chỉ số (đã dịch) và mức, ví dụ "Sức mạnh 4". Có số âm thì thêm ` (−2)` màu đỏ.

- [x] **Bước 1:** Viết code, chạy lại các generator theo thứ tự như Task 5 của M2: menu → scene nhà. Generator menu tạo lại scene từ đầu nên generator scene nhà phải chạy sau cùng. Trả `MainMenu.unity` về như HEAD nếu chỉ đổi fileID.
- [x] **Bước 2:** Chạy toàn bộ EditMode. Kỳ vọng: PASS. Build bản macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy (script như M2). Host gọi `ApplyServer` cho Player của client:
  - Might −5 → HUD client "Might 1 (−2)" ở tiếng Anh, HUD host không đổi.
  - Might +3 → client "Might 2".
  - Speed 8 → client giữ Shift chạy khoảng 6 m/s (đo vị trí sau 2 giây).
- [x] **Bước 4:** Commit: `feat: sync traits and show them on the HUD`.

**Ghi chú khi làm:**
- `TraitSheetData` để ở file riêng `Assets/Game/Scripts/Player/TraitSheetData.cs` thay vì chung với `PlayerTraits.cs`. Thêm `TraitSheetDataTests` (chuyển qua lại không lệch trường). Test EditMode tham chiếu thêm `Game.Player`.
- `PlayerMotion.PlanarVelocity` đổi sang nhận tốc độ (`float speed`) thay cho `bool sprint`; thêm `PlayerMotion.MoveSpeed(sprint, speedLevel)`. Bỏ hằng `SprintSpeed`.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh): Might −5 → client "Might 1 (−2)", host vẫn "Sức mạnh 4"; Might +3 → "Might 2". Speed 8: đi bộ 7,1 m, chạy nhanh 12,9 m trong cùng khoảng ~2,2 giây (khoảng 3 và 6 m/s). Lần đo đầu bị nhân vật host chắn đường, phải đổi làn.

---

### Task 5: Phòng có ký hiệu, sự kiện khi bước vào, bảng xúc xắc

**Files:**
- Tạo: `Assets/Game/Scripts/Core/RoomFeature.cs` (`enum RoomFeature { None, Event, Item, Omen }`); sửa `Assets/Game/Scripts/House/RoomDefinition.cs` (thêm `RoomFeature Feature`)
- Sửa: `tools/unity/CreateRoomPrefabs.cs` (thêm cột ký hiệu theo mục "Ký hiệu phòng")
- Sửa: `Assets/Game/Scripts/House/HouseNetwork.cs` (thêm `public event Action<PlacedRoom> RoomPlacedServer`, chỉ phát trên server khi `OpenDoor` trả `Placed`)
- Tạo: assembly `Assets/Game/Scripts/Exploration/Game.Exploration.asmdef` (tham chiếu `Game.Core`, `Game.House`, `Game.Player`, `Unity.Netcode.Runtime`, `Unity.Collections`)
- Tạo: `Assets/Game/Scripts/Exploration/ExplorationNetwork.cs`, `CardEffects.cs` (áp `CardResult` lên `PlayerTraits` và `PlayerWalkie` của một người)
- Tạo: `Assets/Game/Scripts/UI/CardPanelHud.cs`; sửa `Hud.uxml` (khối `card-panel` giữa màn hình phía trên: `card-title`, `card-body`, `card-dice`, `card-result`, `card-effects`); `Game.UI` tham chiếu `Game.Exploration`
- Sửa: `tools/unity/CreatePlayerAndHouseScene.cs` (gắn `ExplorationNetwork` vào object `House`), `tools/unity/CreateMenuAndNetworkAssets.cs` (gắn `CardPanelHud`)
- Test: thêm `RoomCatalogTests.Deck_has_four_rooms_of_each_feature`, `Starting_rooms_have_no_feature`

**Interfaces:**
- Consumes: `CardLibrary`, `CardDeck`, `CardResolver`, `Dice`, `RoomVisits`, `HouseGrid.ToCell` (Task 1, 2); `PlayerTraits` (Task 4); `PlayerWalkie.SetHasWalkieServer` (M1).
- Produces:
  ```csharp
  public sealed class ExplorationNetwork : NetworkBehaviour {
      public static ExplorationNetwork Instance { get; }
      public event Action<CardShown> CardShown;                    // chỉ phát trên máy của người gặp thẻ
      public void PlayCardServer(ulong clientId, string cardId, int[] faces);   // áp kết quả rồi gửi cho người đó; test tay gọi trực tiếp
  }
  public readonly struct CardShown { string CardId; IReadOnlyList<int> Faces; int OutcomeIndex; }
  ```
- Phía host:
  - Khi spawn: tạo 3 `CardDeck` với seed `Environment.TickCount`.
  - Khi nhận `RoomPlacedServer` cho phòng có `RoomFeature.Event`: rút 1 thẻ Event, ghi `ô → mã thẻ`. Bộ hết thẻ thì phòng không có sự kiện.
  - Mỗi 0,25 giây: lấy ô của từng `PlayerObject` (theo thứ tự `clientId`); nếu ô có thẻ đang chờ và `RoomVisits.TryFirstVisit(ô)` thì tung `Dice.Roll(Level, random)`, rồi `PlayCardServer`.
  - `PlayCardServer`: gọi `CardResolver.Resolve`, áp qua `CardEffects`, rồi gửi `ShowCardRpc(FixedString32Bytes cardId, byte[] faces, byte outcomeIndex, RpcParams)` với `SendTo.SpecifiedInParams` tới riêng người đó.
- `CardPanelHud` hiện:
  - tên và mô tả thẻ;
  - tên chỉ số kèm các mặt xúc xắc, đổi mặt ngẫu nhiên trong 1,2 giây rồi dừng ở mặt thật, ví dụ "Hiểu biết: 0 3 1 2 = 6";
  - câu kết quả;
  - hiệu ứng, ví dụ "Tinh thần −1, Mất bộ đàm".

  Bảng tự ẩn sau 7 giây và không khóa di chuyển.

- [x] **Bước 1: Viết test hỏng** cho 2 test của `RoomCatalogTests`, chạy, kỳ vọng FAIL ở assert. Sửa `RoomDefinition` và generator, chạy lại generator, test PASS.
- [x] **Bước 2:** Viết phần còn lại, chạy lại các generator (menu → phòng → scene nhà). Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) Host gọi `PlayCardServer(client, "static_burst", {0,1,0,1})` → client thấy bảng tiếng Anh với 4 mặt xúc xắc và "Walkie lost"; HUD bộ đàm của client báo mất. Gọi lại lần nữa → không lỗi.
  - (b) Mở cửa cho tới khi có một phòng Event; client bước vào → bảng hiện, chỉ số đổi đúng theo kết quả; host bước vào sau → không có gì.
  - (c) Đi lại trong lúc bảng đang hiện được.
- [x] **Bước 4:** Commit: `feat: trigger dice events when entering a room`.

**Ghi chú khi làm:**
- `CardEffects.Apply(card, faces, traits, walkie)` gọi luôn `CardResolver.Resolve` rồi áp kết quả, trả về `CardResult`. `CardShown` để ở file riêng.
- Tách phần ghép chữ của bảng thẻ sang `Assets/Game/Scripts/UI/CardPanelText.cs` (dòng xúc xắc, dòng hiệu ứng, danh sách key cần nạp) kèm `CardPanelTextTests`. Test viết sau code; đã chạy với bản cố tình làm sai (bỏ dấu, bỏ tổng, thêm dòng kết quả cho Item) thì 4 test fail ở assert. Test EditMode tham chiếu thêm `Game.UI`.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) `PlayCardServer(1, "static_burst", {0,1,0,1})`: lúc 0,6 giây client thấy mặt xúc xắc đang đổi, sau 2 giây là "Knowledge: 0 1 0 1 = 2", câu kết quả 0, "Walkie lost"; bộ đàm client báo mất; bảng của host không hiện. Gọi lần hai không lỗi, bộ đàm vẫn mất.
  - (b) Mở 1 cửa ra `pantry` (phòng Event). Client bước vào → "Whispering walls", 4 viên Sanity "3 1 3 3 = 10", Knowledge 4 → 5. Host bước vào sau → không có gì, chỉ số không đổi.
  - (c) Đi được 5,3 m trong lúc bảng đang hiện; bảng tự ẩn sau 7 giây.

---

### Task 6: Nhặt Item và Omen, gom tương tác vào một chỗ

Cửa và vật trên sàn cùng dùng nút E và cùng một dòng nhắc, nên gom cách nhìn và bấm vào một component chung.

**Files:**
- Tạo: `Assets/Game/Scripts/Core/Interactable.cs` (abstract `MonoBehaviour`), `Assets/Game/Scripts/Core/PickupPrompt.cs`
- Đổi: `Assets/Game/Scripts/House/DoorInteractor.cs` → `Assets/Game/Scripts/Player/PlayerInteractor.cs`; `DoorView` kế thừa `Interactable`
- Đổi: `Assets/Game/Scripts/UI/DoorPromptHud.cs` → `InteractPromptHud.cs`
- Tạo: `Assets/Game/Scripts/Exploration/PickupData.cs` (`PickupData`, `HeldOmenData`), `PickupView.cs`, `PickupsView.cs`; sửa `ExplorationNetwork.cs`
- Tạo: `Assets/Game/Scripts/UI/OmenCountHud.cs`; sửa `Hud.uxml` (nhãn `omen-count` góc trên bên trái, dưới `voice-status`)
- Sửa generator Player, HUD và scene như Task 5
- Test: `Assets/Game/Tests/EditMode/PickupPromptTests.cs`

**Interfaces:**
- Consumes: `ExplorationNetwork`, `CardEffects` (Task 5); `DoorPrompt`, `HouseNetwork` (M2).
- Produces:
  ```csharp
  public abstract class Interactable : MonoBehaviour {
      public abstract string PromptKey { get; }   // null → không nhắc, bấm E không làm gì
      public abstract void Interact();            // chạy trên máy người bấm
  }
  public sealed class PlayerInteractor : NetworkBehaviour {   // thay DoorInteractor, tầm 2,5 m như cũ
      public Interactable Target { get; } public string TargetPromptKey { get; } public event Action TargetChanged;
  }
  public struct PickupData : INetworkSerializable, IEquatable<PickupData> { ushort Id; FixedString32Bytes CardId; int X, Z, Floor; }
  public struct HeldOmenData : INetworkSerializable, IEquatable<HeldOmenData> { FixedString32Bytes CardId; ulong OwnerClientId; }
  public static class PickupPrompt { string KeyFor(string cardId, bool hasWalkie); }   // spare_walkie + đang có → "hud.pickup_have_walkie"; còn lại "hud.pickup"
  // ExplorationNetwork thêm:
  public int OmenCount { get; } public event Action OmensChanged;
  [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] void RequestPickupRpc(ushort pickupId, RpcParams rpcParams = default);
  ```
- Host khi nhận `RoomPlacedServer` cho phòng có `RoomFeature.Item`/`RoomFeature.Omen`: rút 1 thẻ đúng loại, thêm `PickupData` ở giữa phòng.
- Host khi nhận `RequestPickupRpc`: bỏ qua nếu không còn vật đó, người gửi cách vật quá 3 m, hoặc là `spare_walkie` mà người gửi đang có bộ đàm. Nếu hợp lệ: xóa vật khỏi danh sách trước, rồi `PlayCardServer` (không tung). Omen thì thêm `HeldOmenData`.
- Vật trên sàn là khối hộp: Item là khối vàng 0,3 m; Omen là khối cầu tím 0,35 m kèm point light tím. Có collider để nhìn trúng.
- `CardPanelHud` (Task 5) dùng luôn cho Item/Omen, không có dòng xúc xắc.

- [x] **Bước 1: Viết test hỏng** `PickupPromptTests`:
  - `Spare_walkie_cannot_be_taken_while_holding_one`.
  - `Spare_walkie_can_be_taken_after_losing_one`.
  - `Other_cards_always_ask_to_pick_up`.

  Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy lại các generator. Chạy toàn bộ EditMode, PASS. Build macOS Development.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - (a) Cửa vẫn mở bằng E như M2 (nhắc đúng, cửa khóa vẫn báo).
  - (b) Mở cửa cho tới khi có phòng Item và phòng Omen; nhìn vật → "E: Nhặt lên" / "E: Pick up"; nhặt → bảng thẻ hiện, chỉ số đổi, vật biến mất trên cả hai máy.
  - (c) Nhặt Omen → "Điềm báo: 1" / "Omens: 1" trên cả hai máy.
  - (d) Hai người cùng gửi yêu cầu nhặt một vật trong cùng khung hình → chỉ một người được.
  - (e) Người vào sau (profile khác) thấy đúng vật còn lại và đúng số Omen.
  - (f) Còn bộ đàm thì `spare_walkie` báo "Bạn đã có bộ đàm", bấm E không có gì; sau khi mất bộ đàm (gọi `PlayCardServer` với `static_burst`) thì nhặt được, HUD bộ đàm báo có lại, nói qua bộ đàm được (thử bằng phát file WAV như M1).
- [x] **Bước 4:** Commit: `feat: pick up items and omens`.

**Ghi chú khi làm:**
- `PickupPrompt` có thêm `CanPickUp(cardId, hasWalkie)`, dùng chung cho lời nhắc, cho `PickupView.Interact` và cho phần kiểm tra trên host.
- Prefab vật trên sàn do generator mới `tools/unity/CreatePickupPrefabs.cs` tạo (`Assets/Game/Prefabs/PickupItem.prefab`, `PickupOmen.prefab`). Ban đầu có bật phát sáng cho vật liệu, nhưng URP bỏ cờ này khi build nên đã gỡ khỏi generator; Omen sáng nhờ point light. Thứ tự generator: bảng chuỗi → menu → phòng → vật trên sàn → Player và scene nhà.
- `ExplorationNetwork` tách phần vật trên sàn sang `ExplorationNetwork.Pickups.cs` (partial) cho file dưới 200 dòng. Nhãn HUD `door-prompt` đổi thành `interact-prompt`. Vật trên sàn đặt ở gốc scene, không làm con của `House`, để con của `House` vẫn chỉ là các phòng.
- Kiểm tra 2 bản chạy (host tiếng Việt, client tiếng Anh):
  - (a) Client bấm E ở cửa đông của sảnh: "E: Open door", 3 → 4 phòng. Ở cửa khóa: "The door won't open", bấm E cửa vẫn khóa.
  - (b) Mở hết cửa → 15 phòng, 8 vật (4 Item, 4 Omen) giống nhau trên cả hai máy. Client nhặt `old_map`: "E: Pick up", bảng "Old map / Knowledge +1", Knowledge 4 → 5, còn 7 vật trên cả hai máy.
  - (c) Nhặt `black_candle` → "Điềm báo: 1" / "Omens: 1" trên cả hai máy.
  - (d) Client và host cùng gửi yêu cầu nhặt `chamomile_tea` → chỉ client nhận, vật mất một lần.
  - (e) Client thoát, profile p3 vào sau → thấy đúng 4 vật còn lại và "Omens: 1".
  - (f) Còn bộ đàm: "You already have a walkie", bấm E không có gì. Sau `static_burst` mất bộ đàm: "E: Pick up", nhặt → "Walkie back", HUD "Walkie: hold V to talk"; phát file WAV và giữ V → host nghe trên kênh radio (`radio:SPEAKING`).
- Lưu ý khi test: dịch chuyển tức thời client qua nhiều ô thì host thấy vị trí được nội suy qua các ô ở giữa, nên có thể kích hoạt phòng Event mà client chỉ lướt qua (lần này `dining_room` ra `still_air`, Sanity +1). Đi bộ thật thì không gặp.

---

### Task 7: Chơi thử M3

**Files:**
- Tạo: `docs/playtests/m3-playtest-checklist.md` (cùng khuôn với checklist M2)

- [x] **Bước 1:** Build bản Windows và macOS (Universal) Development, nén thành `IndieGame-m3-windows.zip`, `IndieGame-m3-macos.zip`.
- [x] **Bước 2:** Viết checklist M3:
  - gặp sự kiện khi bước vào phòng, tung xúc xắc, chỉ số đổi đúng;
  - số âm hiện đúng và được trả trước khi tăng;
  - mất bộ đàm vì sự kiện, nhặt bộ đàm dự phòng rồi nói lại được;
  - nhặt Item/Omen, số Omen của nhóm;
  - Speed thay đổi thì chạy nhanh/chậm thấy rõ;
  - chữ thẻ đúng ngôn ngữ từng người;
  - cảm nhận độ khó xúc xắc (ngưỡng quá dễ/khó?).
- [ ] **Bước 3 (bạn + bạn bè):** Chơi thử, điền checklist; Claude viết biên bản `docs/playtests/<ngày>-m3-playtest.md`.
- [ ] **Bước 4:** Commit: `docs: add M3 playtest notes`.
