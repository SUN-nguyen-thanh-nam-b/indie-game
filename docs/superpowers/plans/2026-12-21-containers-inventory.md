# Chỗ chứa đồ và túi đồ: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Item và Omen nằm trong ngăn kéo, chạn, tủ, rương, thùng của từng phòng thay vì nằm giữa sàn. Người chơi có túi 3 ô; Item chỉ cộng chỉ số khi đang ở trong túi; Omen áp chỉ số ngay khi mở chỗ chứa. Làm trước M5a.

**Kiến trúc:** Luật thuần nằm trong `Game.Core` (túi, cộng chỉ số, kết quả mở chỗ chứa, bảng vị trí chỗ chứa theo phòng, luật vùng trống của phòng). Generator phòng đặt khối xám có `ContainerView` vào prefab phòng theo bảng vị trí, nên chỗ chứa tự xoay theo phòng. Trạng thái chỗ chứa (mở/đóng, thẻ bên trong) là một `NetworkList` trên `ExplorationNetwork`; túi là `NetworkList` trên `PlayerBag` của người chơi. Máy chủ quyết định mọi thứ, client chỉ gửi yêu cầu.

**Công nghệ:** như M4 (Unity 6000.7.1f1, NGO 3.3.0, UI Toolkit, Localization).

**Thiết kế:** `docs/superpowers/specs/2026-12-21-containers-inventory-design.md` (đọc hết), bản thiết kế chính mục 5.2 và 5.4.

## Ràng buộc chung

- Tài liệu tiếng Việt; code, tên file, commit message tiếng Anh. File code dưới 200 dòng.
- Mọi chữ hiện ra đi qua bảng Localization "UI" (`tools/unity/localization/ui-strings.tsv`), có đủ tiếng Việt và tiếng Anh; dữ liệu qua mạng chỉ mang mã thẻ và số.
- TDD: test phải FAIL ở assert trước khi viết code. Chạy test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly`.
- Thứ tự generator: bảng chuỗi → menu → phòng → quái → dấu niêm → Player và scene nhà. Trả `MainMenu.unity`, `ShadeBody/BossBody.mat`, `ProjectSettings.asset` về HEAD nếu chỉ đổi rác.
- Mỗi task xong: build macOS Development, kiểm bằng 2 bản chạy (Editor làm host, bản build làm client), commit có "Refs #N".
- Kích thước phòng 16 × 16 m, tâm phòng là (0, 0) trong toạ độ của phòng; cửa rộng 1,2 m ở giữa tường.

## Điểm cần soi kỹ khi review

1. **Item vẫn cộng vĩnh viễn hoặc cộng hai lần** (đường cũ `CardEffects`) → bỏ Item ra thì chỉ số về đúng mức gốc. Test: Task 1, `ItemBonusTests`; kiểm tra tay Task 1.
2. **Hai người cùng bấm mở một chỗ chứa có Item** → chỉ một người nhận, người kia thấy chỗ chứa đã trống. Test: Task 3, `ContainerOpeningTests.Open_container_never_repeats_omen`; kiểm tra tay Task 3 (hai máy gọi yêu cầu cùng khung hình).
3. **Bảng đổi đồ mở lâu, người khác đã lấy món trong chỗ chứa** → yêu cầu đổi bị từ chối, túi không mất đồ. Test: Task 4, `ItemBagTests.Swap_rejects_stale_card`; kiểm tra tay Task 4.
4. **Mở lại chỗ chứa đã mở áp Omen lần nữa hoặc tung haunt roll lần nữa** → chỉ lần mở đầu tiên. Test: Task 3, `ContainerOpeningTests`.
5. **Chỗ chứa chắn cửa, chắn giữa phòng hoặc làm hỏng NavMesh** → người và quái đi lại như M4. Test: Task 2, `RoomContainersTests`; kiểm tra tay Task 2 (đường NavMesh tới mọi phòng `PathComplete`).

---

### Task 1: Túi đồ và chỉ số từ Item

**Files:**
- Tạo: `Assets/Game/Scripts/Core/ItemBag.cs`, `Assets/Game/Scripts/Core/ItemBonus.cs`, `Assets/Game/Scripts/Player/PlayerBag.cs`, `Assets/Game/Scripts/UI/BagHud.cs`
- Sửa: `PlayerTraits.cs` (thêm `Level`), các chỗ đọc `Sheet.Get(..).Level` (`FirstPersonController`, `PlayerCombat`, `ExplorationNetwork.TriggerEventAt`, `MidnightRiteScenario`), `TraitsHud.cs`, `ExplorationNetwork.Pickups.cs` (Item nhặt từ sàn vào túi, tạm cho tới Task 3), `PickupPrompt.cs`, `Hud.uxml`, `ui-strings.tsv`, `CreateMenuAndNetworkAssets.cs` (thêm `BagHud`), `CreatePlayerAndHouseScene.cs` (thêm `PlayerBag` vào Player)
- Test: `ItemBagTests.cs`, `ItemBonusTests.cs`, `LocalizationCoverageTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class ItemBag {                 // Game.Core, luật thuần trên danh sách mã thẻ
      public const int Capacity = 3;
      bool IsFull(IReadOnlyList<string> items);
      bool CanSwap(IReadOnlyList<string> items, int slot, string expectedInContainer, string actualInContainer);
  }
  public static class ItemBonus {
      int For(Trait trait, IEnumerable<string> items);     // tổng ChangeTrait của các thẻ Item trong túi
      int Level(TraitValue baseValue, int bonus);          // min(TraitValue.Max, baseValue.Level + bonus)
  }
  public sealed class PlayerBag : NetworkBehaviour {     // Game.Player
      IReadOnlyList<string> Items; event Action Changed;
      bool TryAddServer(string cardId); string SwapServer(int slot, string cardId); void ClearServer();
  }
  // PlayerTraits: int Level(Trait trait) = ItemBonus.Level(Sheet.Get(trait), ItemBonus.For(trait, bag.Items))
  ```
- `Sheet` vẫn là mức gốc; sát thương, Event và `HauntDeath` dùng mức gốc. Mọi chỗ cần con số để chơi (xúc xắc, tốc độ, sát thương gây ra, phá dấu niêm, HUD) đọc `Level`.
- `PlayerBag` tự `ClearServer()` khi `PlayerLife.IsGhost` chuyển thành true.

- [x] **Bước 1: Viết test hỏng.**
  - `ItemBagTests`: túi rỗng/2 món không đầy, 3 món đầy; `Swap_rejects_stale_card` (`expected` khác `actual` → false); `Swap_rejects_bad_slot` (slot −1 và 3 → false).
  - `ItemBonusTests`: `tonic` cộng Might 1, không cộng Speed; 2 thẻ cùng chỉ số cộng dồn; `spare_walkie` cộng 0; `Level` của (7, nợ 0) + 3 = 8; (1, nợ 2) + 1 = 2.
  - `LocalizationCoverageTests` thêm `hud.bag_full`, `hud.bag_slot_empty`.
  - Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code.
  - `CardEffects` không áp hiệu ứng của thẻ Item, trừ `GainWalkie`.
  - Nhặt Item từ sàn: `TryAddServer`; túi đầy thì không nhặt, prompt "Túi đầy".
  - `TraitsHud` hiện `Sức mạnh 5 (+1)` khi có phần cộng.
  - `BagHud` có 3 ô hiện tên thẻ.
  - Chạy generator bảng chuỗi, menu, Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - Nhặt `tonic` → Might +1 trên HUD, ô túi hiện tên.
  - Bỏ món ra bằng eval `SwapServer` → Might về mức cũ.
  - Nhặt đủ 3 món → món thứ 4 báo "Túi đầy".
  - Bật Haunt, cho client chết → túi client rỗng.
- [x] **Bước 4:** Commit: `feat: add the 3-slot bag and item bonuses while held`.

**Ghi chú khi làm:**
- Luật "Item không tự cộng chỉ số" đặt trong `CardResolver` (bỏ `ChangeTrait` khi thẻ là Item), không đặt trong `CardEffects` như plan, để có test: `CardResolverTests.Item_card_does_not_change_traits_on_its_own` và `Omen_card_still_changes_traits`.
- `PickupPrompt` thêm tham số `bagFull` và hàm `IsBagItem`. Bộ đàm dự phòng và Omen không bị chặn khi túi đầy. Có thêm 2 test trong `PickupPromptTests`. Phần này sẽ bị xoá ở Task 3.
- `PlayerLife.BecomeGhostServer` gọi thẳng `PlayerBag.ClearServer()` (cùng chỗ tắt bộ đàm), thay cho việc nghe `IsGhost`.
- Test: đỏ 9 (đều ở assert) → xanh 291/291. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Client nhặt `old_map` → Knowledge 5 (gốc 4), HUD "1. Old map", "Knowledge 5 (+1)"; host thấy cùng túi.
  - Đổi ô 1 `tonic` → `old_map` bằng eval → Might giảm 1, Knowledge tăng 1. Xoá túi → về mức gốc.
  - Túi 3 món → nhắm vào `chamomile_tea` ra prompt "Bag full (3 items)", yêu cầu nhặt bị bỏ qua, vật vẫn trên sàn. Còn 1 món → prompt "hud.pickup".
  - Túi đầy vẫn nhặt Omen `rusted_key` → Might gốc 4 → 5, túi không đổi.
  - Bật Haunt, client thành hồn ma → túi rỗng, HUD về "—".
  - Chưa có Item cộng Speed nên chưa thấy tốc độ đổi trong game; `FirstPersonController` đã đọc `Level`.

---

### Task 2: Bảng chỗ chứa theo phòng và khối xám

**Files:**
- Tạo: `Assets/Game/Scripts/Core/RoomClearance.cs`, `Assets/Game/Scripts/Core/RoomContainers.cs`, `Assets/Game/Scripts/Exploration/ContainerView.cs` (chưa tương tác, chỉ giữ chỉ số chỗ chứa và phần mở được)
- Sửa: `tools/unity/CreateRoomPrefabs.cs` (đặt khối xám theo bảng; tách hàm ra file mới nếu vượt 200 dòng)
- Test: `RoomClearanceTests.cs`, `RoomContainersTests.cs`

**Interfaces:**
- Produces (M5a Task 4 dùng lại `RoomClearance`):
  ```csharp
  public enum ContainerKind { Drawer, Cupboard, Wardrobe, Chest, Crate }
  public readonly struct ContainerSpot { ContainerKind Kind; Vector2 Position; float Yaw; float Height; }  // toạ độ phòng, mét; Height = độ cao đáy
  public static class RoomClearance {
      public const float CenterClearRadius = 2.5f;
      public const float DoorLaneWidth = 2.4f;
      public const float DoorLaneDepth = 3f;
      public const float WallMargin = 0.3f;
      bool Blocks(Vector2 position, Vector2 footprint, DoorMask doors);  // chắn tâm, dải trước cửa, hoặc thò ra ngoài tường
  }
  public static class RoomContainers {
      IReadOnlyList<ContainerSpot> For(string roomId);   // phòng lạ → danh sách rỗng
      Vector2 Footprint(ContainerKind kind);
      Vector3 WorldPosition(GridCell cell, int rotation, ContainerSpot spot);  // khớp với Quaternion.Euler(0, 90 * rotation, 0) của HouseView
  }
  ```
- Kích thước khối xám (rộng × sâu × cao, m): Drawer 0,6 × 0,5 × 0,2; Cupboard 0,8 × 0,4 × 0,7; Wardrobe 1,2 × 0,6 × 2,0; Chest 0,9 × 0,5 × 0,5; Crate 0,6 × 0,6 × 0,6. Mỗi khối có `BoxCollider`, con `Lid` (nắp hoặc mặt ngăn kéo) để Task 3 làm hoạt ảnh mở.
- Số chỗ chứa theo bảng ở mục 4.1 của thiết kế. Bếp: 6 Drawer cao 0,8 m dọc một tường và 4 Cupboard cao 1,6 m phía trên. Pantry: Chest và Crate trên sàn.

- [x] **Bước 1: Viết test hỏng.**
  - `RoomClearanceTests`:
    - `Blocks_detects_center`: món 1 × 1 ở (1, 0) → true.
    - `Blocks_detects_door_lane`: món 1 × 1 ở (0, 7) khi có cửa Bắc → true; không có cửa Bắc → false.
    - `Blocks_detects_outside_walls`: (7,9, 0) → true.
    - `Corner_is_fine`: (6, 6), đủ 4 cửa → false.
  - `RoomContainersTests`:
    - `Counts_match_design`: kitchen 10, library 10, pantry 8, study và sewing_room 6, bedroom và dining_room 5, nursery và parlor 4, bathroom và hall 3, gallery và chapel 2, hai phòng cầu thang 0.
    - `No_container_blocks`: dùng `DoorMask` của chính phòng trong `RoomCatalog`.
    - `Containers_do_not_overlap`: chỉ xét các chỗ có khoảng độ cao chồng nhau.
    - `World_position_matches_rotation`: (1, 0) xoay 1 → khớp `Quaternion.Euler(0, 90, 0) * (1, 0, 0)` cộng tâm ô.
  - Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code và dữ liệu cho 15 phòng. Chạy generator phòng, rồi Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - Mở hết cửa, chụp từng phòng; khối xám nằm sát tường, đúng nhóm như bảng.
  - `NavMesh.CalculatePath` từ sảnh tới giữa mọi phòng → `PathComplete`.
  - Đi sát khối xám không kẹt; boss của `walls_hunger` vẫn đuổi qua bếp được.
- [x] **Bước 4:** Commit: `feat: add per-room container layouts as greybox cabinets`.

**Ghi chú khi làm:**
- `RoomClearance` dùng `WallThickness = 0.2` và `InnerHalf = 7.8` (mặt trong của tường) thay cho `WallMargin = 0.3`. Lý do: chỗ chứa phải áp sát tường. Món nào vượt mặt trong của tường là `Blocks`. Có thêm hàm `Overlaps` (dùng chung với `RoomContainers.Overlap`).
- `RoomContainers` có thêm `Size(kind)`, `Overlap(a, b)` và `OnWall(kind, wall, along, height)`. Dữ liệu 15 phòng tách sang `RoomContainerLayouts.cs`.
- Quy ước `Yaw`: 0 = mặt trước quay +Z (đặt ở tường Nam), 90 = tường Tây, 180 = tường Bắc, 270 = tường Đông.
- Khối xám dựng bằng `Assets/Game/Editor/GreyboxContainerBuilder.cs`, gọi từ `GreyboxRoomBuilder`. `Game.Editor.asmdef` thêm tham chiếu `Game.Exploration`.
  - Mỗi chỗ chứa gồm `Body` và `Lid`. `Lid` là bản lề: ngăn kéo ở mặt trước, chạn và tủ ở mép trái, rương và thùng ở mép sau của nắp.
  - Hai vật liệu mới: `ContainerBody`, `ContainerLid`.
- Ngăn kéo và chạn treo trên tường còn lơ lửng (chưa có thân bàn bếp hay giá sách). M5a Task 4 làm phần thân.
- Test: đỏ 21 (đều ở assert) → xanh 319/319. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Mở hết 15 phòng → host và client đều đếm được 68 chỗ chứa, đúng số theo từng phòng.
  - NavMesh chỉ dựng khi Haunt bắt đầu, nên lúc kiểm gọi `RebuildServer` bằng tay. Đường từ sảnh tới giữa 15 phòng và tới điểm cách mặt trước mỗi chỗ chứa 0,9 m đều `PathComplete` (0 lỗi).
  - Đi thẳng vào ngăn kéo bếp thì dừng lại (0,08 m). Đi dọc tường đi được 3 m và 6 m, không kẹt.
  - Chụp ảnh bếp, phòng sách, pantry, phòng ngủ, sảnh.
  - Bật `walls_hunger` với host đứng trước ngăn kéo bếp: boss đi từ phòng xa nhất qua sảnh, nhà nguyện vào bếp trong ~18 giây và đánh trúng host.

---

### Task 3: Mở chỗ chứa qua mạng, bỏ đồ trên sàn

**Files:**
- Tạo: `Assets/Game/Scripts/Core/ContainerOpening.cs`, `Assets/Game/Scripts/Exploration/ContainerData.cs`, `Assets/Game/Scripts/Exploration/ExplorationNetwork.Containers.cs`, `Assets/Game/Scripts/Exploration/ContainersView.cs`
- Sửa: `ContainerView.cs` (thành `Interactable`, mở nắp/kéo ngăn 0,3 s), `ExplorationNetwork.cs` (`OnRoomPlaced` bỏ thẻ vào chỗ chứa; giữ bảng ô → `PlacedRoom`), `PickupPrompt.cs` → đổi thành `ContainerPrompt.cs`, `ui-strings.tsv`, `CreatePlayerAndHouseScene.cs`
- Xoá: `ExplorationNetwork.Pickups.cs`, `PickupView.cs`, `PickupsView.cs`, struct `PickupData` (`HeldOmenData` chuyển sang `HeldOmenData.cs`), `tools/unity/CreatePickupPrefabs.cs` và 2 prefab `PickupItem`/`PickupOmen`, `PickupPromptTests.cs`
- Test: `ContainerOpeningTests.cs`, `ContainerPromptTests.cs`, `LocalizationCoverageTests.cs`

**Interfaces:**
- Consumes: `ItemBag`, `PlayerBag.TryAddServer` (Task 1); `RoomContainers.For/WorldPosition` (Task 2).
- Produces:
  ```csharp
  public enum OpenOutcome { Nothing, Empty, TakeItem, BagFull, LeaveWalkie, TakeWalkie, Omen }
  public static class ContainerOpening {
      OpenOutcome Resolve(bool alreadyOpen, string cardId, int bagCount, bool hasWalkie);  // cardId rỗng = trống
  }
  public struct ContainerData : INetworkSerializable, IEquatable<ContainerData> { ushort Id; int X, Z, Floor; byte Spot; bool Open; FixedString32Bytes CardId; }
  // ExplorationNetwork: IEnumerable<ContainerData> Containers; event Action ContainersChanged;
  //   [Rpc(SendTo.Server)] RequestOpenRpc(ushort containerId); bool TryFind(GridCell cell, int spot, out ContainerData data)
  public static class ContainerPrompt { string KeyFor(bool open, string cardId, int bagCount, bool hasWalkie); }  // null = không nhắm được
  ```
- Luật `Resolve`:
  - Chỗ chứa đã mở và trống → `Nothing`.
  - Mở lần đầu và trống → `Empty`.
  - Item, túi còn chỗ → `TakeItem`; túi đầy → `BagFull`.
  - Bộ đàm dự phòng → `TakeWalkie` khi chưa có bộ đàm, `LeaveWalkie` khi đã có.
  - Omen → `Omen`, chỉ khi chưa mở. Omen được lấy ra ngay lúc mở, nên chỗ chứa đã mở không bao giờ còn Omen.
- Máy chủ khi nhận `RequestOpenRpc`:
  - Kiểm người sống và khoảng cách tới `WorldPosition` ≤ 3 m.
  - Đặt `Open = true`.
  - `TakeItem`: chuyển thẻ vào túi rồi hiện thẻ cho người mở, không áp hiệu ứng.
  - `TakeWalkie` và `Omen`: gọi `PlayCardServer` như M3. Với Omen thì thêm `heldOmens` và `OmenPickedServer`.
  - Xoá thẻ khỏi chỗ chứa khi đã chuyển đi.
- Prompt: `hud.container_open` (E: Mở / E: Open), `hud.container_take` (E: Lấy / E: Take), `hud.container_swap` (E: Đổi đồ (túi đầy) / E: Swap (bag full)), `hud.container_empty` (Trống / Empty), giữ `hud.pickup_have_walkie`. Xoá `hud.pickup`.

- [x] **Bước 1: Viết test hỏng.**
  - `ContainerOpeningTests`: đủ 7 kết quả; `Open_container_never_repeats_omen` (đã mở + thẻ Omen → `Nothing`); `Open_container_with_item_can_still_be_taken` (đã mở + Item + túi 1 món → `TakeItem`).
  - `ContainerPromptTests`: mỗi kết quả ra đúng khoá; đã mở và trống → `hud.container_empty`.
  - `LocalizationCoverageTests` thêm 4 khoá mới, bỏ `hud.pickup`.
  - Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, xoá phần đồ trên sàn. `ContainersView` gắn trạng thái mạng vào `ContainerView` theo (ô phòng, chỉ số chỗ chứa) và chạy hoạt ảnh mở khi `Open` đổi. Chạy generator bảng chuỗi, phòng, Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - Mở chỗ chứa trống → "Trống", hai máy thấy nắp mở.
  - Tìm phòng có Item → lấy vào túi, ô túi hiện tên.
  - Phòng có Omen → thẻ hiện, chỉ số đổi, số Omen +1; mở lại không đổi gì.
  - Hai máy gọi `RequestOpenRpc` cùng khung hình vào một chỗ chứa có Item → chỉ một túi nhận.
  - Không còn vật nào giữa sàn.
- [x] **Bước 4:** Commit: `feat: hide items and omens in room containers`.

**Ghi chú khi làm:**
- Không làm `ContainersView`. Mỗi `ContainerView` tự nghe `ContainersChanged`, tự tìm trạng thái bằng `TryFind(Cell, Spot)` (ô lấy từ vị trí gốc của phòng) và tự chạy hoạt ảnh. Không cần bộ gắn riêng.
- Phòng có sẵn lúc đầu (sảnh, cầu thang) không đi qua `RoomPlacedServer`. Vì vậy máy chủ tạo chỗ chứa trong `PlaceMissingContainers`, gọi lúc spawn và mỗi lần `LayoutChanged`. `OnRoomPlaced` chỉ còn lo Event.
- Khoảng cách dùng `house.Layout.TryGet(cell)` để lấy hướng xoay, không giữ bảng xoay riêng.
- `ContainerPrompt` thêm `SendsOpenRequest(key)`: chỉ "Mở" và "Lấy" gửi yêu cầu lên máy chủ. "Trống", "Đổi đồ", "Bạn đã có bộ đàm" không gửi; Task 4 dùng "Đổi đồ" để mở bảng.
- Item lấy ra cũng đi qua `PlayCardServer` để hiện thẻ. Hiệu ứng chỉ số của Item đã bị `CardResolver` bỏ qua từ Task 1.
- Bỏ khoá `hud.bag_full`: không còn chỗ nào dùng sau khi xoá `PickupPrompt`.
- Hoạt ảnh mở 0,3 s: ngăn kéo trượt ra 0,35 m; chạn và tủ xoay cánh 100°. Rương và thùng lật nắp 75°: mở 100° thì nắp ngả vào trong tường, không thấy.
- Test: đỏ 17 (đều ở assert) → xanh 332/332. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Hai máy đều gắn đủ 68 chỗ chứa và thấy cùng 8 thẻ trong 8 phòng có đồ.
  - Client mở thùng trống ở pantry: prompt "E: Open" → hai máy thấy nắp mở, prompt đổi thành "Empty"; bấm lại không gửi gì.
  - Client mở chạn bếp có `tonic` → vào túi, thẻ hiện, Might 5 (+1), chỗ chứa trống.
  - Host mở rương có `rusted_key` → thẻ hiện, Might gốc 4 → 5, số Omen 1 trên cả hai máy; gửi mở lại → không đổi gì.
  - Host và client gửi mở cùng lúc ngăn có `old_map` → chỉ host nhận, túi client giữ nguyên.
  - Client gửi mở từ cách 4 m → bị bỏ qua.
  - Bộ đàm dự phòng: host còn bộ đàm mở ra thì nó nằm lại, prompt "Bạn đã có bộ đàm"; client mất bộ đàm thì lấy được, túi không đổi.
  - Không còn vật nào giữa phòng (0 object `Pickup*`). Đã chụp bếp, nhà nguyện, cánh chạn mở, nắp thùng mở.

---

### Task 4: Bảng đổi đồ

**Files:**
- Tạo: `Assets/Game/Scripts/UI/SwapPanelHud.cs`
- Sửa: `ExplorationNetwork.Containers.cs` (thêm `RequestSwapRpc`), `ContainerView.cs` (túi đầy và chỗ chứa đang mở có Item → mở bảng), `Hud.uxml`, `ui-strings.tsv`, `CreateMenuAndNetworkAssets.cs`
- Test: `LocalizationCoverageTests.cs` (`swap.title`, `swap.keep`)

**Interfaces:**
- Consumes: `ItemBag.CanSwap`, `PlayerBag.SwapServer` (Task 1); `ContainerData` (Task 3).
- Produces: `[Rpc(SendTo.Server)] RequestSwapRpc(ushort containerId, byte slot, FixedString32Bytes expectedCardId)`. Máy chủ kiểm khoảng cách, `CanSwap` và Item; đổi món trong túi với món trong chỗ chứa rồi hiện thẻ món mới cho người đổi.
- Bảng đổi đồ:
  - Tiêu đề `swap.title` (Túi đầy, bỏ món nào? / Bag full, drop which?).
  - 3 nút mang tên 3 món trong túi, nút `swap.keep` (Giữ nguyên / Keep my items).
  - Lúc bảng mở thì khoá điều khiển và mở con trỏ như `HauntResultHud`. Esc hoặc đi xa quá 3 m thì đóng.

- [x] **Bước 1: Viết test hỏng.** Thêm 2 khoá vào `LocalizationCoverageTests`. Luật đổi đã có test ở Task 1 (`Swap_rejects_stale_card`, `Swap_rejects_bad_slot`). Chạy, kỳ vọng FAIL ở assert.
- [x] **Bước 2:** Viết code, chạy generator bảng chuỗi, menu, Player và scene nhà. Chạy toàn bộ EditMode, PASS. Build.
- [x] **Bước 3: Kiểm tra** 2 bản chạy:
  - Đầy túi, mở chỗ chứa có Item → bảng hiện; chọn ô 2 → món mới vào ô 2, món cũ nằm trong chỗ chứa, chỉ số đổi đúng.
  - Người kia mở lại chỗ chứa đó → lấy được món cũ.
  - Chọn "Giữ nguyên" → không đổi gì.
  - Đang mở bảng thì người kia lấy món trong chỗ chứa, sau đó bấm đổi → bị từ chối, túi giữ nguyên.
- [x] **Bước 4:** Commit: `feat: let players swap items when the bag is full`.

**Ghi chú khi làm:**
- Thêm `ContainerOpening.CanSwap(open, expected, actual, items, slot, hasWalkie)`: chỗ chứa phải đang mở, món trong đó phải là Item mà túi đầy mới đổi được, rồi mới gọi `ItemBag.CanSwap`. Có test riêng `ContainerSwapTests`.
- `RequestSwapRpc` nằm ở file mới `ExplorationNetwork.Swap.cs` để `ExplorationNetwork.Containers.cs` dưới 200 dòng. Phần kiểm người còn sống và trong 3 m tách thành `TryReach`, dùng chung cho mở và đổi.
- `ContainerView` có sự kiện tĩnh `SwapRequested`; bấm E lúc prompt "Đổi đồ" thì bảng mở, không gửi gì lên máy chủ.
- `Game.UI.asmdef` thêm `Unity.InputSystem` để đọc phím Esc.
- `FirstPersonController` chỉ mở con trỏ lúc despawn, nên `SwapPanelHud` tự mở con trỏ khi hiện bảng và khoá lại khi đóng. Lúc mở bảng thì tắt cả `FirstPersonController` lẫn `PlayerInteractor`.
- Test: đỏ 2 (đều ở assert) → xanh 341/341. Build macOS Development OK.
- Kiểm tra 2 bản chạy:
  - Host đầy túi (3 `tonic`) mở chạn bếp có `chamomile_tea` → chỗ chứa mở, prompt "E: Đổi đồ (túi đầy)", bấm E thì bảng hiện 3 nút tên món, con trỏ mở, điều khiển khoá.
  - "Giữ nguyên" → bảng đóng, túi và chỗ chứa không đổi, điều khiển mở lại.
  - Chọn ô 2 → túi `[tonic, chamomile_tea, tonic]`, Might 7 → 6, Sanity 4 → 5; chỗ chứa còn `tonic` trên cả hai máy; thẻ "Trà hoa cúc" hiện.
  - Client lấy được món cũ (`tonic`) trong chỗ chứa đó.
  - Host mở bảng, client lấy món trước, host bấm đổi → bị từ chối, túi host giữ nguyên.
  - Client đầy túi đổi `old_map` ở ngăn kéo phòng ngủ (giao diện tiếng Anh) → túi `[old_map, chamomile_tea, tonic]`, Knowledge +1, hai máy thấy chỗ chứa còn `tonic`.
  - Đang mở bảng mà đi xa 5 m hoặc bấm Esc → bảng đóng, điều khiển mở lại.

---

### Task 5: Chơi thử chỗ chứa và túi đồ

**Files:**
- Tạo: `docs/playtests/containers-playtest-checklist.md`
- Sửa: plan này (đánh dấu và ghi chú)

- [x] **Bước 1:** Build Windows và macOS Universal như M4 (`Builds/IndieGame-containers-*.zip`).
- [x] **Bước 2:** Viết checklist cho 3–5 người. Gồm:
  - Lục đủ chỗ chứa ở bếp, phòng sách, pantry.
  - Đổi đồ; Omen áp chỉ số khi mở.
  - Bộ đàm dự phòng.
  - Chết mất đồ.
  - Item cộng vào xúc xắc và tốc độ.
  - Cảm nhận: số chỗ chứa nhiều quá hay ít quá, có muốn tìm tiếp không.
- [ ] **Bước 3:** Gửi bản build và checklist cho bạn. Ghi kết quả vào `docs/playtests/<ngày>-containers-playtest.md`; mục hỏng mở issue riêng.
- [x] **Bước 4:** Commit: `docs: add containers playtest checklist`.

**Ghi chú khi làm:**
- Build Windows và macOS Universal (x86_64 + arm64) Development OK: `Builds/IndieGame-containers-windows.zip`, `Builds/IndieGame-containers-macos.zip`.
- Checklist: `docs/playtests/containers-playtest-checklist.md`, 22 mục kiểm tra và phần cảm nhận.
- Bộ thẻ hiện chưa có Item cộng Tốc độ, nên checklist không kiểm "Item làm chạy nhanh hơn"; chỉ kiểm Item cộng xúc xắc và sức đánh.
- Bước 3 chờ buổi chơi thử của bạn.
