# M2 — Căn nhà ghép ngẫu nhiên: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Người chơi bắt đầu ở sảnh, mở một cánh cửa chưa có gì phía sau thì host bốc một phòng ngẫu nhiên đặt vào; mọi người (kể cả người vào sau) thấy cùng một căn nhà 2 tầng, tối đa 15 phòng khối hộp.

**Kiến trúc:** Luật đặt phòng (lưới, cửa, xoay, bốc phòng) là logic thuần trong `Game.Core`, test bằng EditMode. Assembly mới `Game.House` giữ dữ liệu phòng (ScriptableObject), đồng bộ mạng và hình ảnh: host giữ `HouseExplorer` và ghi kết quả vào hai `NetworkList`; mọi máy dựng lại bố cục và prefab phòng từ hai danh sách đó. Phòng là hình học tĩnh, không phải NetworkObject.

**Công nghệ:** như M1 (Unity 6000.7.1f1, Netcode for GameObjects 3.3.0, Input System, UI Toolkit, Localization, Unity Test Framework).

**Thiết kế:** `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md` — đọc mục 2 (điều phải tránh), 5.1, 5.7, 5.9, 5.11, 8. Code M1 đã có: `docs/superpowers/plans/2026-12-17-m1-network-voice-foundation.md`.

## Ràng buộc chung

- Lưới ô vuông **16 m × 16 m** (đổi từ 8 m sau khi xong Task 5 để phòng rộng gấp 4), phòng cao **3,8 m**, hai tầng cách nhau **4 m**; sàn và trần dày 0,1 m nên trần tầng dưới và sàn tầng trên lấp kín khoảng giữa hai tầng; cửa rộng **1,2 m**, cao **2,2 m**, nằm giữa bức tường.
- Tọa độ ô: `x, z ∈ [-3, 3]`; tầng `0` = tầng trệt, `1` = tầng trên. Không có tầng hầm trong M2.
- Hướng: North = +Z, East = +X. Xoay phòng theo bước 90°, chiều kim đồng hồ nhìn từ trên xuống (North → East → South → West), ứng với góc Y dương của Unity.
- Căn nhà có **15 phòng**: 3 phòng cố định lúc bắt đầu + 12 phòng bốc ngẫu nhiên, mỗi phòng bốc được tối đa một lần.
- **Host quyết định** đặt phòng. Client chỉ gửi yêu cầu (ô, hướng cửa). Dữ liệu qua mạng mang id phòng, không mang chữ.
- Id và nội dung phòng tự đặt, không lấy tên hay hình ảnh phòng của Betrayal. M2 chưa hiện tên phòng.
- Mọi chữ hiển thị đi qua bảng chuỗi `UI` (vi/en).
- Tài liệu tiếng Việt; code, tên file, commit message tiếng Anh. File code dưới 200 dòng.
- Chơi thử M1 (#7) chưa diễn ra: kết quả có thể đổi `VoiceSettings`, không chặn M2.
- Chạy test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly` (Editor đang mở).

**Claude tự quyết** (thiết kế để mục này cho người làm; bạn xem lại): kích thước lưới và giới hạn 7 × 7 ô mỗi tầng; phòng chiếm đúng 1 ô; được xoay phòng để khớp cửa; cầu thang là cặp phòng cố định lúc bắt đầu (không bốc); cửa không mở được thì bị khóa vĩnh viễn; voice vẫn chỉ tính khoảng cách nên đứng ngay tầng trên (cách 4 m) vẫn nghe.

## Điểm cần soi kỹ khi review

1. **Hai người mở hai cửa cùng dẫn vào một ô trống, gần như cùng lúc** → chỉ một phòng được đặt; cửa thứ hai mở nếu phòng mới có cửa ở phía đó, không thì bị khóa. Test: Task 2, `HouseExplorerTests.Second_door_into_filled_cell_*`.
2. **Hết phòng để bốc hoặc không phòng nào khớp tầng/cửa** → cửa bị khóa, HUD báo "Cửa không mở được", bấm lại không làm gì. Test: Task 2, `Door_is_sealed_when_deck_is_empty`, `Room_is_only_placed_on_an_allowed_floor`; kiểm tra tay Task 5.
3. **Cửa sát mép lưới** → khóa ngay, không bao giờ đặt phòng ra ngoài lưới. Test: Task 2, `HouseLayoutTests.Door_facing_grid_edge_is_sealed`.
4. **Người vào phòng sau khi nhà đã có nhiều phòng** → thấy đúng căn nhà và đúng trạng thái từng cửa như người khác. Kiểm tra tay: Task 4, bước 6.
5. **Yêu cầu mở cửa không hợp lệ** (ô không có phòng, phía không có cửa, người gửi đứng xa hơn 3 m) → host bỏ qua, không đặt phòng. Test: Task 2, `Rejects_a_door_that_does_not_exist`; kiểm tra tay Task 4, bước 6.

---

### Task 1: Lưới ô và cửa

**Files:**
- Tạo: `Assets/Game/Scripts/Core/DoorSide.cs` (`DoorSide`, `DoorMask`, `Doors`), `Assets/Game/Scripts/Core/GridCell.cs`, `Assets/Game/Scripts/Core/HouseGrid.cs` (`HouseGrid`, `FloorMask`)
- Test: `Assets/Game/Tests/EditMode/DoorsTests.cs`, `Assets/Game/Tests/EditMode/HouseGridTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public enum DoorSide { North, East, South, West }
  [Flags] public enum DoorMask { None = 0, North = 1, East = 2, South = 4, West = 8 }
  public static class Doors {
      public static DoorSide Opposite(DoorSide side);
      public static DoorMask ToMask(DoorSide side);
      public static DoorSide Rotate(DoorSide side, int quarterTurns);   // âm được
      public static DoorMask Rotate(DoorMask mask, int quarterTurns);
  }
  public readonly struct GridCell : IEquatable<GridCell> {
      public GridCell(int x, int z, int floor); public int X, Z, Floor { get; }
      public GridCell Neighbor(DoorSide side);                          // cùng tầng
  }
  [Flags] public enum FloorMask { None = 0, Ground = 1, Upper = 2 }
  public static class HouseGrid {
      public const float CellSize = 8f, FloorHeight = 4f, RoomHeight = 3f, DoorWidth = 1.2f, DoorHeight = 2.2f;
      public const int MinCoord = -3, MaxCoord = 3, FloorCount = 2;
      public static bool InBounds(GridCell cell);
      public static FloorMask ToFloorMask(int floor);
      public static Vector3 ToWorld(GridCell cell);                     // tâm sàn của ô
      public static Vector3 DoorWorldPosition(GridCell cell, DoorSide side); // tâm ô cửa
  }
  ```

- [x] **Bước 1: Viết test hỏng.**
  - `DoorsTests`: `Opposite(North) == South`, `Opposite(East) == West`; `Rotate(North, 1) == East`, `Rotate(West, 1) == North`, `Rotate(North, -1) == West`, `Rotate(South, 4) == South`; `Rotate(North | East, 1) == East | South`, `Rotate(None, 2) == None`, `Rotate(North | East | South | West, 3)` giữ nguyên.
  - `DoorsTests.Neighbor_moves_one_cell_on_the_same_floor`: `new GridCell(0, 0, 1).Neighbor(North) == new GridCell(0, 1, 1)`, `.Neighbor(East) == new GridCell(1, 0, 1)`.
  - `HouseGridTests`: `InBounds(3, -3, 1)` đúng; `(4, 0, 0)`, `(0, 0, 2)`, `(0, 0, -1)` sai. `ToWorld(new GridCell(1, -2, 1)) == (8, 4, -16)`. `DoorWorldPosition(new GridCell(0, 0, 0), East) == (4, 1.1, 0)`. `ToFloorMask(0) == Ground`, `ToFloorMask(1) == Upper`.
- [x] **Bước 2:** Viết khung rỗng để biên dịch được, chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 3:** Viết code thật.
- [x] **Bước 4:** Chạy test. Kỳ vọng: PASS.
- [x] **Bước 5:** Commit: `feat: add house grid and door math`.

---

### Task 2: Bố cục nhà và luật bốc phòng

**Files:**
- Tạo: `Assets/Game/Scripts/Core/RoomSpec.cs` (`RoomSpec`, `PlacedRoom`, `DoorState`), `Assets/Game/Scripts/Core/HouseLayout.cs`, `Assets/Game/Scripts/Core/HouseExplorer.cs` (`HouseExplorer`, `OpenDoorResult`)
- Test: `Assets/Game/Tests/EditMode/HouseLayoutTests.cs`, `Assets/Game/Tests/EditMode/HouseExplorerTests.cs`

**Interfaces:**
- Consumes: Task 1.
- Produces:
  ```csharp
  public readonly struct RoomSpec { public RoomSpec(string id, FloorMask floors, DoorMask doors); Id, Floors, Doors }
  public readonly struct PlacedRoom { public string Id; public GridCell Cell; public int Rotation; public DoorMask Doors; } // Doors đã xoay
  public enum DoorState { NoDoor, Unexplored, Open, Sealed }
  public sealed class HouseLayout {
      public IReadOnlyCollection<PlacedRoom> Rooms { get; }
      public bool TryGet(GridCell cell, out PlacedRoom room);
      public PlacedRoom Place(RoomSpec spec, GridCell cell, int rotation); // ô bị chiếm hoặc ngoài lưới → InvalidOperationException
      public void Seal(GridCell cell, DoorSide side);
      public DoorState GetDoorState(GridCell cell, DoorSide side);
  }
  public enum OpenDoorResult { Rejected, AlreadyOpen, Placed, Sealed }
  public sealed class HouseExplorer {
      public HouseExplorer(HouseLayout layout, IEnumerable<RoomSpec> deck, int seed);
      public OpenDoorResult OpenDoor(GridCell cell, DoorSide side, out PlacedRoom placed);
  }
  ```
- Luật `GetDoorState(cell, side)`, xét theo thứ tự: không có phòng ở `cell` hoặc phòng không có cửa phía `side` → `NoDoor`; ô bên kia ngoài lưới → `Sealed`; ô bên kia có phòng → `Open` nếu phòng đó có cửa phía `Opposite(side)`, không thì `Sealed`; cửa đã `Seal` → `Sealed`; còn lại → `Unexplored`.
- Luật `OpenDoor`: `NoDoor` → `Rejected`; `Open` → `AlreadyOpen`; `Sealed` → `Sealed`; `Unexplored` → lọc trong bộ bài các phòng có `Floors` chứa tầng của ô đích và có ít nhất một hướng xoay có cửa phía `Opposite(side)`; chọn ngẫu nhiên đều một phòng, rồi chọn ngẫu nhiên đều một hướng xoay hợp lệ, đặt phòng, bỏ phòng khỏi bộ bài → `Placed`. Không phòng nào hợp lệ → `Seal(cell, side)` → `Sealed`. Ngẫu nhiên dùng `System.Random(seed)`.

- [x] **Bước 1: Viết test hỏng** `HouseLayoutTests` (tự tạo `RoomSpec` trong test):
  - `Door_into_empty_cell_is_unexplored`
  - `Side_without_doorway_is_NoDoor`
  - `Door_facing_grid_edge_is_sealed`: phòng ở `(3, 0, 0)` có cửa East → `Sealed`.
  - `Rooms_with_facing_doors_are_open_both_ways`
  - `Door_facing_a_wall_is_sealed`: phòng bên kia không có cửa đối diện → `Sealed`.
  - `Rotated_room_uses_rotated_doors`: phòng chỉ có cửa North, đặt với `rotation 1` → East có cửa, North là `NoDoor`.
  - `Placing_on_occupied_or_out_of_bounds_cell_throws`
  - `Sealed_door_opens_when_a_matching_room_arrives_from_elsewhere`: `Seal((0,0,0), East)` rồi đặt phòng có cửa West ở `(1, 0, 0)` → `Open`.
- [x] **Bước 2: Viết test hỏng** `HouseExplorerTests` (seed cố định `42`):
  - `Opening_an_unexplored_door_places_a_room_that_connects_back`: kết quả `Placed`, có phòng ở ô bên kia, `GetDoorState` của cửa vừa mở là `Open`.
  - `Each_room_is_drawn_once`: bộ bài 2 phòng, mở 2 cửa → 2 id khác nhau.
  - `Door_is_sealed_when_deck_is_empty`: mở cửa thứ ba → `Sealed`, `GetDoorState` là `Sealed`, mở lại vẫn `Sealed`.
  - `Room_is_only_placed_on_an_allowed_floor`: bộ bài chỉ có phòng `Upper`, mở cửa tầng 0 → `Sealed`.
  - `Second_door_into_filled_cell_seals_when_room_has_no_door_there`: phòng A ở `(0,0,0)` cửa East, phòng B ở `(1,1,0)` cửa South, bộ bài một phòng chỉ có cửa West; A mở East → `Placed`; B mở South → `Sealed`, bộ bài không đổi.
  - `Second_door_into_filled_cell_opens_when_room_has_a_door_there`: như trên nhưng phòng trong bộ bài có cả 4 cửa → B nhận `AlreadyOpen`.
  - `Same_seed_builds_the_same_house`: hai explorer cùng seed, cùng chuỗi thao tác → cùng danh sách `PlacedRoom`.
  - `Rejects_a_door_that_does_not_exist`: ô không có phòng → `Rejected`; phía không có cửa → `Rejected`.
- [x] **Bước 3:** Viết khung rỗng, chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 4:** Viết code thật.
- [x] **Bước 5:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 6:** Commit: `feat: add house layout and room drawing rules`.

---

### Task 3: Phòng khối hộp và danh mục phòng

**Files:**
- Tạo: `Assets/Game/Scripts/House/Game.House.asmdef` (tham chiếu `Game.Core`, `Unity.Netcode.Runtime`, `Unity.Collections`, `Unity.InputSystem`)
- Tạo: `Assets/Game/Scripts/House/RoomDefinition.cs`, `Assets/Game/Scripts/House/RoomCatalog.cs`, `Assets/Game/Scripts/House/DoorView.cs`
- Tạo: `tools/unity/CreateRoomPrefabs.cs` — sinh `Assets/Game/House/Rooms/<id>.prefab`, `Assets/Game/House/Rooms/<id>.asset` và `Assets/Game/House/RoomCatalog.asset`
- Sửa: `Assets/Game/Tests/EditMode/Game.Tests.EditMode.asmdef` (thêm `Game.House`)
- Test: `Assets/Game/Tests/EditMode/RoomCatalogTests.cs`

**Interfaces:**
- Consumes: Task 1, 2.
- Produces:
  ```csharp
  public sealed class RoomDefinition : ScriptableObject { string Id; FloorMask Floors; DoorMask Doors; GameObject Prefab; public RoomSpec ToSpec(); }
  [Serializable] public sealed class StartingRoom { public RoomDefinition Room; public int X, Z, Floor, Rotation; }
  public sealed class RoomCatalog : ScriptableObject {
      public IReadOnlyList<StartingRoom> StartingRooms { get; }
      public IReadOnlyList<RoomDefinition> Deck { get; }
      public RoomDefinition Find(string id);   // không thấy → null
  }
  public sealed class DoorView : MonoBehaviour {
      public DoorSide LocalSide { get; }   // hướng trong prefab chưa xoay, generator đặt
      public GridCell Cell { get; } public DoorSide WorldSide { get; } public DoorState State { get; }
      public void Bind(GridCell cell, int rotation);   // WorldSide = Doors.Rotate(LocalSide, rotation)
      public void Apply(DoorState state);
  }
  ```
- Danh mục phòng (Claude tự đặt; cửa ở hướng chưa xoay). Id là khóa nội bộ bằng từ chung chỉ loại phòng, không hiển thị; tên hiển thị tự viết ở M3/M5:

  | Id | Tầng | Cửa | Ghi chú |
  |---|---|---|---|
  | `hall` | trệt | N E S W | cố định ở `(0,0,0)`, xoay 0, có điểm xuất hiện |
  | `stairs_lower` | trệt | S | cố định ở `(0,1,0)`, dốc lên tầng trên, không trần |
  | `stairs_upper` | trên | E W N | cố định ở `(0,1,1)`, sàn khoét lỗ trên dốc |
  | `parlor` | trệt | N S | |
  | `kitchen` | trệt | N E | |
  | `dining_room` | trệt | N E S W | |
  | `pantry` | trệt | S | |
  | `library` | trệt, trên | N E S | |
  | `study` | trệt, trên | S W | |
  | `bathroom` | trệt, trên | S | |
  | `chapel` | trệt, trên | N E S | |
  | `gallery` | trên | N S | |
  | `bedroom` | trên | S E | |
  | `nursery` | trên | S | |
  | `sewing_room` | trên | N E S W | |

- Prefab khối hộp, gốc ở tâm sàn của ô: sàn `16 × 0,1 × 16` (mặt trên y = 0); tường cao 3,8 m (`stairs_lower` cao 3,9 m để chạm sàn tầng trên), dày 0,2 m, lùi vào trong 0,1 m (tâm tường cách tâm ô 7,9 m) để tường hai phòng cạnh nhau không chồng lên nhau; phía có cửa thì tường chừa lỗ 1,2 × 2,2 m kèm một tấm cửa `1,2 × 2,2 × 0,1` gắn `DoorView`; trần `16 × 0,1 × 16` ở y = 3,8 (trừ `stairs_lower`); một point light ở y = 3,4, range 16; mỗi phòng một màu sàn riêng để phân biệt. `stairs_lower`: dốc rộng 2 m, chạy từ z = −3 (y = 0) lên z = +3 (y = 4), dốc khoảng 34°. `stairs_upper`: sàn khoét lỗ `2,4 × 6,4` m ở giữa, đúng phía trên dốc.
- `DoorView.Apply`: `Unexplored` → tấm cửa màu gỗ, có collider; `Open` → tắt tấm cửa và collider; `Sealed` → tấm cửa màu tối, có collider.

- [x] **Bước 1: Viết test hỏng** `RoomCatalogTests`: nạp `Assets/Game/House/RoomCatalog.asset` bằng `AssetDatabase` (đường dẫn chưa có → test FAIL vì catalog null):
  - `Room_ids_are_unique`
  - `Every_room_has_a_prefab_and_a_door`
  - `House_has_15_rooms`: số phòng cố định + số phòng trong bộ bài = 15.
  - `Starting_rooms_fit_and_connect`: đặt các phòng cố định vào `HouseLayout` không lỗi; cửa North của `hall` là `Open`.
  - `Both_floors_have_at_least_four_rooms_to_draw`
  - `Every_prefab_door_matches_its_definition`: các `DoorView.LocalSide` trong prefab khớp đúng `Doors` của definition.
- [x] **Bước 2:** Chạy test. Kỳ vọng: FAIL ở assert.
- [x] **Bước 3:** Viết `RoomDefinition`, `RoomCatalog`, `DoorView` và generator; chạy `unity command script run --file tools/unity/CreateRoomPrefabs.cs --entry CreateRoomPrefabs.Run`. Generator chạy lại được nhiều lần (ghi đè prefab, giữ GUID).
- [x] **Bước 4:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 5:** Commit: `feat: add greybox room prefabs and room catalog`.

**Ghi chú khi làm:** phần dựng hình tách sang `Assets/Game/Editor/GreyboxRoomBuilder.cs` (assembly `Game.Editor`, chỉ chạy trong Editor) để file generator dưới 200 dòng, vì `script run` chỉ nhận một file. Thêm test `Rooms_are_found_by_id` cho `RoomCatalog.Find`.

---

### Task 4: Căn nhà đồng bộ qua mạng

**Files:**
- Tạo: `Assets/Game/Scripts/House/HouseNetworkData.cs` (`PlacedRoomData`, `SealedDoorData`), `Assets/Game/Scripts/House/HouseNetwork.cs`, `Assets/Game/Scripts/House/HouseView.cs`
- Đổi tên và sửa: `tools/unity/CreatePlayerAndGreyboxRooms.cs` → `tools/unity/CreatePlayerAndHouseScene.cs`: bỏ 3 phòng khối hộp của M1; thêm vào `GreyboxHouse` một GameObject `House` gồm `NetworkObject` + `HouseNetwork` + `HouseView` (gán `RoomCatalog`); giữ `PlayerSpawner` và 5 điểm xuất hiện quanh tâm `hall`.

**Interfaces:**
- Consumes: Task 2, 3; `SessionService` của M1.
- Produces:
  ```csharp
  public struct PlacedRoomData : INetworkSerializable, IEquatable<PlacedRoomData> { FixedString32Bytes Id; int X, Z, Floor; byte Rotation; }
  public struct SealedDoorData : INetworkSerializable, IEquatable<SealedDoorData> { int X, Z, Floor; byte Side; }
  public sealed class HouseNetwork : NetworkBehaviour {
      public static HouseNetwork Instance { get; }
      public HouseLayout Layout { get; }               // bản sao trên mọi máy, dựng lại từ hai NetworkList
      public event Action LayoutChanged;
      [Rpc(SendTo.Server, RequireOwnership = false)]
      public void RequestOpenDoorRpc(int x, int z, int floor, DoorSide side, RpcParams rpcParams = default);
  }
  ```
- Phía host khi spawn: đặt các phòng cố định của catalog, tạo `HouseExplorer` với bộ bài = `Deck`, seed = `Environment.TickCount`, rồi ghi vào `NetworkList<PlacedRoomData>`. Khi nhận `RequestOpenDoorRpc`: bỏ qua nếu `PlayerObject` của người gửi cách `HouseGrid.DoorWorldPosition(...)` quá **3 m**; nếu không thì gọi `OpenDoor`: `Placed` → thêm vào danh sách phòng; `Sealed` → thêm vào danh sách cửa khóa (nếu chưa có). Đây là chỗ duy nhất đổi bố cục.
- Mọi máy: mỗi lần một trong hai `NetworkList` đổi (kể cả lúc mới vào), dựng lại `Layout` từ danh sách rồi phát `LayoutChanged`. `HouseView` tạo prefab cho phòng chưa có tại `ToWorld(cell)` với `Quaternion.Euler(0, 90 * rotation, 0)`, gọi `DoorView.Bind`, rồi `Apply(Layout.GetDoorState(Cell, WorldSide))` cho mọi cửa.

- [x] **Bước 1:** Viết code và chạy lại generator. Biên dịch sạch; toàn bộ EditMode vẫn PASS.
- [x] **Bước 2:** Build bản macOS Development (lệnh trong `CLAUDE.md`).
- [x] **Bước 3: Kiểm tra** với 2 bản chạy (Editor host + bản build client, script `unity command ... script eval` như M1): host vào phòng, thấy đủ 3 phòng cố định; cả hai đứng ở sảnh.
- [x] **Bước 4:** Client gọi `RequestOpenDoorRpc` cho cửa East của `hall`. Đạt khi: host và client có cùng danh sách phòng (so chuỗi `id@x,z,floor,rot` của cả hai bên); cửa East của `hall` là `Open` trên cả hai máy.
- [x] **Bước 5:** Lên tầng trên bằng dốc (dịch chuyển hoặc đi bằng phím giả lập) và mở một cửa của `stairs_upper` → phòng mới xuất hiện ở tầng 1.
- [x] **Bước 6:** Kiểm tra "Điểm cần soi kỹ" 1, 4, 5: (a) gửi liền hai yêu cầu vào cùng một ô trống từ hai cửa khác nhau → chỉ một phòng mới; (b) client yêu cầu mở cửa ở xa hơn 3 m → không có gì đổi; (c) mở 4–5 phòng rồi cho client thứ hai vào sau (hoặc client thoát rồi vào lại) → danh sách phòng và trạng thái cửa giống host.
- [x] **Bước 7:** Commit: `feat: sync randomly placed rooms across players`.

**Ghi chú khi làm:**
- Thêm `HouseSnapshot.Rebuild` (dựng `HouseLayout` từ hai danh sách mạng, bỏ qua id lạ) và `HouseSnapshotTests` (6 test) để phần dựng lại có unit test. `HouseView` lấy catalog qua `HouseNetwork.Catalog`, không giữ tham chiếu riêng.
- Bước 6a làm bằng 3 yêu cầu cùng một cửa gửi gần như cùng lúc (2 từ client trong một khung hình, 1 từ host) → chỉ một phòng mới. Trường hợp hai cửa khác nhau cùng dẫn vào một ô đã có test `Second_door_into_filled_cell_*`.
- Bước 6c: người chơi mới (profile khác) vào sau thấy đúng 7 phòng và 16 cửa như host. Client bị tắt đột ngột rồi vào lại bằng **cùng profile** thì bị từ chối: `SessionException: player is already a member of the session` — lỗi phần session của M1, chưa sửa trong M2.

---

### Task 5: Mở cửa bằng phím E

**Files:**
- Sửa: `Assets/Game/Input/GameControls.inputactions` — thêm action `Interact` (Button, `<Keyboard>/e`) vào map `Player`
- Tạo: `Assets/Game/Scripts/House/DoorInteractor.cs` (gắn vào Player prefab qua generator)
- Tạo: `Assets/Game/Scripts/UI/DoorPromptHud.cs`; sửa `Assets/Game/UI/Hud.uxml` (nhãn `door-prompt` giữa, sát đáy màn hình); `Game.UI` tham chiếu `Game.House`
- Sửa: `tools/unity/CreateLocalizationAssets.cs` thêm `("hud.door_open", "E: Mở cửa", "E: Open door")`, `("hud.door_sealed", "Cửa không mở được", "The door won't open")` rồi chạy lại; `tools/unity/CreateMenuAndNetworkAssets.cs` gắn `DoorPromptHud` vào HUD

**Interfaces:**
- Consumes: `HouseNetwork.Instance`, `DoorView` (Task 3, 4).
- Produces:
  ```csharp
  public sealed class DoorInteractor : NetworkBehaviour {   // chỉ chạy với chủ sở hữu
      public DoorView Target { get; }      // cửa đang nhìn, trong 2,5 m tính từ camera; không có → null
      public event Action TargetChanged;
  }
  ```
- Bấm `Interact` khi `Target.State == Unexplored` → gọi `RequestOpenDoorRpc(Target.Cell..., Target.WorldSide)`. `Sealed` hoặc `null` → không gửi gì. `DoorPromptHud` tìm `DoorInteractor` của người chơi local theo cách `WalkieHud` tìm `PlayerWalkie`; hiện `hud.door_open` khi cửa `Unexplored`, `hud.door_sealed` khi `Sealed`, ẩn khi không nhìn cửa nào.

- [x] **Bước 1:** Viết code, chạy lại các generator liên quan. Kiểm tra bảng chuỗi tăng đúng 2 key, không trùng key cũ.
- [x] **Bước 2: Kiểm tra** 2 bản chạy: nhìn cửa chưa mở → HUD "E: Mở cửa" (đúng ngôn ngữ từng máy); bấm E → phòng mới hiện trên cả hai máy; nhìn cửa khóa → "Cửa không mở được", bấm E không đổi gì; quay đi → HUD ẩn.
- [x] **Bước 3:** Chạy toàn bộ EditMode. Kỳ vọng: PASS.
- [x] **Bước 4:** Commit: `feat: open doors with the interact key`.

**Ghi chú khi làm:** thêm `DoorPrompt` (chọn key HUD theo trạng thái cửa, cửa nào được gửi yêu cầu mở) kèm `DoorPromptTests`. Kiểm tra 2 bản chạy với host tiếng Việt, client tiếng Anh: mở hết bộ bài → 15 phòng, 9 cửa khóa, 35 cửa khớp trạng thái trên cả hai máy.

---

### Task 6: Chơi thử M2

**Files:**
- Tạo: `docs/playtests/m2-playtest-checklist.md` (cùng khuôn với checklist M1)

- [x] **Bước 1:** Build bản Windows và macOS (Universal) Development, nén như M1.
- [x] **Bước 2:** Viết checklist M2: mở cửa ra phòng mới; mọi người thấy cùng căn nhà; người vào sau thấy đúng nhà; hai người cùng mở cửa vào một ô; cửa sát mép lưới và cửa hết phòng bị khóa; lên xuống cầu thang; voice giữa hai tầng (đứng ngay trên/dưới nhau có nghe không, có nên giảm `audibleDistance` không).
- [ ] **Bước 3 (bạn + bạn bè):** Chơi thử, điền checklist; Claude viết biên bản `docs/playtests/<ngày>-m2-playtest.md`.
- [ ] **Bước 4:** Commit: `docs: add M2 playtest notes`.
