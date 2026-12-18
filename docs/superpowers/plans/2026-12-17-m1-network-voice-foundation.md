# M1 — Nền tảng mạng và voice: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** 2–5 người vào chung một phòng bằng mã, đi lại góc nhìn thứ nhất trong dãy phòng khối hộp, nói chuyện gần theo khoảng cách và qua bộ đàm; mất bộ đàm thì chỉ còn nói gần. Toàn bộ chữ có tiếng Việt và tiếng Anh.

**Kiến trúc:** Dự án Unity nằm ở gốc repo. Logic thuần (không phụ thuộc dịch vụ mạng) nằm trong assembly `Game.Core` và được test bằng EditMode test chạy từ dòng lệnh. Kết nối dùng Multiplayer Services (session = Lobby + Relay) với Netcode for GameObjects ở host mode. Voice dùng Vivox: một kênh theo vị trí cho nói gần, một kênh nhóm cho bộ đàm.

**Công nghệ:** Unity 6 (bản LTS mới nhất trên Unity Hub), Netcode for GameObjects, Multiplayer Services SDK, Vivox, Localization, Input System, UI Toolkit, URP, Unity Test Framework.

**Thiết kế:** `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md` — đọc mục 3, 5.7, 5.9, 5.11, 8.

## Ràng buộc chung

- Tối đa **5** người mỗi phòng, tính cả host (`MaxPlayers = 5`).
- Host mode; không có server riêng; kết nối qua Relay (`WithRelayNetwork()`).
- Mọi chữ hiển thị lấy từ bảng chuỗi Localization, hai locale `vi` và `en`; không viết chữ cứng trong code, prefab hay UXML.
- Dữ liệu gửi qua mạng chỉ mang mã/khóa, không mang chữ đã dịch.
- Nói gần: chỉ tính khoảng cách, không tính tường; đứng phòng bên cạnh còn nghe, xa hơn thì không.
- Ai cũng có bộ đàm từ đầu; nói qua bộ đàm phải giữ nút riêng.
- Tài liệu viết tiếng Việt; code, tên file, commit message tiếng Anh.
- Máy làm việc: macOS Apple Silicon; bản phát hành nhắm Windows.

## Điểm cần soi kỹ khi review

1. **Mã phòng gõ chữ thường hoặc thừa khoảng trắng** → vẫn vào được phòng. Test: Task 3, `JoinCodeTests`.
2. **Mã sai hoặc phòng đã đóng** → báo lỗi bằng ngôn ngữ đang chọn, vẫn ở menu, thử lại được. Kiểm tra tay: Task 3, bước 6.
3. **Host thoát giữa chừng** → mọi người khác quay về menu kèm thông báo "Host đã thoát", không treo. Kiểm tra tay: Task 3 bước 6 và Task 7.
4. **Mất bộ đàm trong lúc đang giữ nút bộ đàm** → giọng chuyển về chỉ nói gần ngay, không còn phát vào kênh radio. Test: Task 6, `VoiceRoutingTests.LosingWalkieWhileHoldingPushToTalk_FallsBackToProximity`.
5. **Vivox không đăng nhập được hoặc máy không cho dùng micro** → vẫn chơi được, không có voice, góc màn hình báo "Voice không khả dụng". Kiểm tra tay: Task 5, bước 6.

---

### Task 1: Dựng dự án Unity và chạy được test từ dòng lệnh

**Người làm:** bạn làm bước 1–3 (cài đặt, tài khoản); Claude làm phần còn lại.

**Files:**
- Tạo: `.gitignore` (mẫu Unity chuẩn, thêm `.test-results/`), `.gitattributes` (LFS cho `*.blend *.fbx *.png *.jpg *.psd *.wav *.ogg *.mp3`)
- Tạo (Unity sinh ra): `Assets/`, `Packages/manifest.json`, `ProjectSettings/`
- Tạo: `Assets/Game/Scripts/Core/Game.Core.asmdef`
- Tạo: `Assets/Game/Tests/EditMode/Game.Tests.EditMode.asmdef` (tham chiếu `Game.Core`, chỉ nền tảng Editor, bật `UNITY_INCLUDE_TESTS`)
- Tạo: `Assets/Game/Tests/EditMode/SmokeTests.cs`

**Interfaces:**
- Produces: assembly `Game.Core`; lệnh chạy test ghi trong `CLAUDE.md`, thoát mã 0 khi mọi test pass.

- [ ] **Bước 1 (bạn):** Cài Unity Hub, rồi Unity 6 LTS mới nhất kèm module *Windows Build Support (Mono)*. Cài Git LFS: `brew install git-lfs && git lfs install`.
- [ ] **Bước 2 (bạn):** Trong Unity Hub tạo dự án **Universal 3D** ngay tại thư mục repo `~/Projects/indie-game` (dự án nằm ở gốc repo, cạnh `docs/`).
- [ ] **Bước 3 (bạn):** Trong Editor: *Edit → Project Settings → Services*, liên kết với một Unity Cloud project mới. Trên Unity Cloud Dashboard bật **Relay**, **Lobby**, **Vivox**.
- [ ] **Bước 4:** Thêm package qua Package Manager (để Unity chọn bản mới nhất tương thích, ghi lại vào `manifest.json`): `com.unity.netcode.gameobjects`, `com.unity.services.multiplayer`, `com.unity.services.vivox`, `com.unity.localization`, `com.unity.inputsystem`, `com.unity.test-framework`.
- [ ] **Bước 5:** Viết `SmokeTests.Core_assembly_is_reachable` khẳng định `typeof(Game.Core.CoreAssemblyMarker).Assembly.GetName().Name == "Game.Core"`; tạo `CoreAssemblyMarker` rỗng trong `Game.Core`.
- [ ] **Bước 6:** Không cần script riêng: Unity CLI đã có lệnh chạy test (xem `CLAUDE.md`).
- [ ] **Bước 7:** Chạy `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly` (Editor đang mở) hoặc `unity test . --mode EditMode` (Editor đã đóng). Kỳ vọng: mã thoát 0, `SmokeTests` Passed.
- [ ] **Bước 8:** Commit: `chore: set up Unity project, packages and EditMode test runner`.

---

### Task 2: Hai ngôn ngữ Việt/Anh

**Files:**
- Tạo: `Assets/Game/Scripts/Core/LanguagePreference.cs`
- Tạo: `Assets/Game/Tests/EditMode/LanguagePreferenceTests.cs`
- Tạo: `Assets/Game/Localization/` — Localization Settings, locale `vi` và `en`, bảng chuỗi `UI` (sinh bằng `tools/unity/CreateLocalizationAssets.cs`, chạy qua `unity command script run`)
- Tạo: `Assets/Game/Scripts/UI/Game.UI.asmdef`, `Assets/Game/Scripts/UI/LanguageController.cs`

**Interfaces:**
- Produces: `LanguagePreference.Resolve(string savedCode, SystemLanguage systemLanguage) -> string` trả `"vi"` hoặc `"en"`; hằng `LanguagePreference.Vietnamese = "vi"`, `English = "en"`, `PlayerPrefsKey = "language"`.
- Produces: lớp tĩnh `LanguageController` — `SetLanguage(string code)` đổi `LocalizationSettings.SelectedLocale` và lưu `PlayerPrefs`; `CurrentCode`; tự áp ngôn ngữ đã lưu lúc khởi động (`RuntimeInitializeOnLoadMethod`), không phụ thuộc scene.
- Produces: bảng chuỗi `UI` với các khóa bên dưới; các task sau chỉ dùng khóa trong bảng này.

- [ ] **Bước 1: Viết test hỏng** trong `LanguagePreferenceTests`:
  - `Resolve("en", SystemLanguage.Vietnamese) == "en"` (đã lưu thì theo đã lưu)
  - `Resolve("vi", SystemLanguage.English) == "vi"`
  - `Resolve(null, SystemLanguage.Vietnamese) == "vi"` (chưa lưu → máy tiếng Việt thì tiếng Việt)
  - `Resolve(null, SystemLanguage.Japanese) == "en"` (ngôn ngữ máy khác → tiếng Anh)
  - `Resolve("fr", SystemLanguage.Vietnamese) == "vi"` (mã lưu lạ → bỏ qua, theo ngôn ngữ máy)
- [ ] **Bước 2:** Chạy test (lệnh trong `CLAUDE.md`). Kỳ vọng: FAIL ở các assert (không phải lỗi biên dịch — tạo sẵn method trả `null` trước).
- [ ] **Bước 3:** Viết `LanguagePreference.Resolve`.
- [ ] **Bước 4:** Chạy lại. Kỳ vọng: PASS.
- [ ] **Bước 5:** Tạo Localization Settings, hai locale, bảng chuỗi `UI` với các khóa sau:

| Khóa | vi | en |
|---|---|---|
| `menu.create` | Tạo phòng | Create room |
| `menu.join` | Vào phòng | Join room |
| `menu.code_placeholder` | Nhập mã phòng | Enter room code |
| `menu.language` | Ngôn ngữ | Language |
| `menu.quit` | Thoát | Quit |
| `status.connecting` | Đang kết nối… | Connecting… |
| `status.room_code` | Mã phòng: {0} | Room code: {0} |
| `status.join_failed` | Không vào được phòng. Kiểm tra lại mã. | Could not join. Check the code. |
| `status.create_failed` | Không tạo được phòng. Thử lại sau. | Could not create a room. Try again later. |
| `status.host_left` | Host đã thoát. | The host has left. |
| `status.voice_unavailable` | Voice không khả dụng | Voice unavailable |
| `hud.walkie_ready` | Bộ đàm: giữ V để nói | Walkie: hold V to talk |
| `hud.walkie_talking` | Đang nói qua bộ đàm | Talking on walkie |
| `hud.walkie_lost` | Mất bộ đàm | Walkie lost |

- [ ] **Bước 6:** Viết `LanguageController` (lớp tĩnh, dùng `LocalizationSettings.AvailableLocales.GetLocale(code)`); nút chọn ngôn ngữ thêm vào menu ở Task 3.
- [ ] **Bước 7:** Commit: `feat: add Vietnamese/English localization and language preference`.

---

### Task 3: Tạo phòng và vào phòng bằng mã

**Files:**
- Tạo: `Assets/Game/Scripts/Core/JoinCode.cs`, `Assets/Game/Tests/EditMode/JoinCodeTests.cs`
- Tạo: `Assets/Game/Scripts/Net/Game.Net.asmdef`, `Assets/Game/Scripts/Net/SessionService.cs`
- Tạo: `Assets/Game/Scripts/UI/MainMenuController.cs`, `Assets/Game/UI/MainMenu.uxml`, `Assets/Game/UI/MainMenu.uss`
- Tạo: `Assets/Game/Resources/NetworkRoot.prefab` (`NetworkManager` + `UnityTransport` + `SessionService`), sinh ra một lần lúc khởi động bởi `NetworkRootBootstrap` để không bị nhân đôi khi quay về menu
- Tạo: `Assets/Game/Scenes/MainMenu.unity`, `Assets/Game/Scenes/GreyboxHouse.unity` (sinh bằng `tools/unity/CreateMenuAndNetworkAssets.cs`)
- Tạo: `Assets/Game/Scripts/Core/CommandLineArgs.cs` + test (đọc `-authProfile`), sửa `Assets/PlayerAuthentication/PlayerAuthentication.cs`

**Interfaces:**
- Produces: `JoinCode.TryNormalize(string raw, out string code) -> bool`.
- Produces: `SessionService` (MonoBehaviour, một bản duy nhất):
  - `Task<string> CreateAsync()` — khởi tạo Unity Services, đăng nhập ẩn danh, `CreateSessionAsync(new SessionOptions { MaxPlayers = 5 }.WithRelayNetwork())`, host nạp scene `GreyboxHouse` qua `NetworkManager.SceneManager.LoadScene`, trả về `session.Code`.
  - `Task JoinAsync(string code)` — đăng nhập ẩn danh, `JoinSessionByCodeAsync(code)`.
  - `string CurrentSessionId { get; }`
  - `event Action<string> Failed` — tham số là khóa trong bảng `UI` (`status.join_failed`, `status.create_failed`, `status.host_left`).
  - `event Action<string> SessionStarted` — tham số là session id; Task 5 dùng để vào kênh voice.

- [ ] **Bước 1: Viết test hỏng** trong `JoinCodeTests`:
  - `TryNormalize(" ab12cd ", out c)` → `true`, `c == "AB12CD"`
  - `TryNormalize("ab 12 cd", out c)` → `true`, `c == "AB12CD"`
  - `TryNormalize("", out _)` → `false`
  - `TryNormalize("   ", out _)` → `false`
  - `TryNormalize(null, out _)` → `false`
- [ ] **Bước 2:** Chạy test. Kỳ vọng: FAIL ở assert.
- [ ] **Bước 3:** Viết `JoinCode.TryNormalize` (bỏ mọi khoảng trắng, viết hoa).
- [ ] **Bước 4:** Chạy test. Kỳ vọng: PASS.
- [ ] **Bước 5:** Viết `SessionService` và menu: ô nhập mã, nút Tạo phòng/Vào phòng/Ngôn ngữ/Thoát, dòng trạng thái. Mọi exception khi tạo/vào phòng đều bắt lại, phát `Failed` với khóa tương ứng, giữ nguyên menu. Khi client bị ngắt vì host thoát (`NetworkManager.OnClientStopped` mà không phải tự rời), về `MainMenu` và hiện `status.host_left`. Mã phòng hiện ở góc màn hình của host trong `GreyboxHouse` (`status.room_code`).
- [ ] **Bước 6: Kiểm tra** với 2 bản chạy trên cùng máy: Editor (host) + bản build macOS Development chạy với `-authProfile p2` (`PlayerAuthentication` đọc tham số này rồi gọi `InitializationOptions.SetProfile`). Bản build bật Pipeline runtime (`settings.runtime_pipeline` → `enable-in-development-builds`) để điều khiển bằng `unity command --runtime IndieGame`. Đạt khi:
  - Bản A tạo phòng, thấy mã. Bản B gõ mã chữ thường kèm khoảng trắng, vào được.
  - Bản B gõ mã sai → thấy `status.join_failed` đúng ngôn ngữ đang chọn, vẫn ở menu.
  - Bản A thoát game → bản B về menu với `status.host_left`.
- [ ] **Bước 7:** Commit: `feat: create and join rooms by code via Multiplayer Services sessions`.

---

### Task 4: Người chơi góc nhìn thứ nhất trong dãy phòng khối hộp

**Files:**
- Tạo: `Assets/Game/Scripts/Player/Game.Player.asmdef`, `Assets/Game/Scripts/Player/FirstPersonController.cs`, `Assets/Game/Scripts/Player/PlayerSpawner.cs`
- Tạo: `Assets/Game/Scripts/Core/PlayerMotion.cs` + `Assets/Game/Tests/EditMode/PlayerMotionTests.cs` (tốc độ đi/chạy, đi chéo không nhanh hơn, giới hạn góc nhìn ±85°)
- Tạo: `tools/unity/CreatePlayerAndGreyboxRooms.cs` — sinh prefab, vật liệu khối hộp và dựng lại phòng trong scene
- Tạo: `Assets/Game/Prefabs/Player.prefab` (`NetworkObject`, `NetworkTransform` với quyền của chủ sở hữu, `CharacterController`, camera con chỉ bật cho chủ sở hữu, thân hình capsule)
- Sửa: `Assets/Game/Scenes/GreyboxHouse.unity` — 3 phòng khối hộp 8 m × 8 m, cao 3 m, nối thẳng hàng bằng cửa rộng 1,2 m; 5 điểm xuất hiện trong phòng giữa
- Tạo: `Assets/Game/Input/GameControls.inputactions` — Move (WASD), Look (chuột), Sprint (Shift), Walkie (V)

**Interfaces:**
- Consumes: `NetworkManager` từ Task 3. Player prefab chỉ nằm trong `DefaultNetworkPrefabs`, không đặt làm player prefab mặc định (nếu đặt thì người chơi bị tạo ngay ở menu); `PlayerSpawner` trong `GreyboxHouse` tạo người chơi phía server khi client vào xong scene (`SynchronizeComplete` / `LoadComplete`).
- Produces: `Player.prefab`; `FirstPersonController` (chỉ xử lý input khi `IsOwner`). Phòng 8 m là kích thước tạm cho M1; M2 sẽ chốt lưới phòng.

- [ ] **Bước 1:** Dựng scene và prefab như trên. Tốc độ đi 3 m/s, chạy 5 m/s (tạm, M3 sẽ nối với Speed).
- [ ] **Bước 2: Kiểm tra tay** 2 bản chạy: mỗi người thấy người kia di chuyển mượt; chuột chỉ điều khiển camera của mình; không ai đi xuyên tường.
- [ ] **Bước 3:** Commit: `feat: add networked first-person player and greybox rooms`.

---

### Task 5: Voice nói gần theo khoảng cách

**Files:**
- Tạo: `Assets/Game/Scripts/Core/VoiceChannelNames.cs`, `Assets/Game/Tests/EditMode/VoiceChannelNamesTests.cs`
- Tạo: `Assets/Game/Scripts/Voice/Game.Voice.asmdef`, `Assets/Game/Scripts/Voice/VoiceService.cs`, `Assets/Game/Scripts/Voice/VoicePositionUpdater.cs`
- Tạo: `Assets/Game/Scripts/Voice/VoiceSettings.cs` (ScriptableObject) và asset `Assets/Game/Settings/VoiceSettings.asset`
- Tạo: `Assets/Game/Scripts/Voice/VoiceState.cs` (`Off`, `Connecting`, `Connected`, `Failed`), `Assets/Game/Scripts/UI/VoiceStatusHud.cs` + nhãn `voice-status` trong `Hud.uxml`
- Sửa: `tools/unity/CreateMenuAndNetworkAssets.cs` (gắn `VoiceService` vào NetworkRoot, đặt `PlayerSettings.macOS.microphoneUsageDescription`, gắn `VoiceStatusHud`), `tools/unity/CreatePlayerAndGreyboxRooms.cs` (gắn `VoicePositionUpdater` vào Player)
- Ghi chú khi làm: tên kênh Vivox chỉ nhận chữ, số và `=+-_.!~()%`, tối đa 200 ký tự (`ChannelId.IsValidName` trong package) → ký tự khác đổi thành `_`, quá dài thì cắt. HUD báo `status.voice_unavailable` khi Vivox lỗi hoặc máy không có micro (`Microphone.devices` rỗng); khi đó vẫn nghe được người khác.

**Interfaces:**
- Consumes: `SessionService.SessionStarted`, `SessionService.CurrentSessionId`.
- Produces: `VoiceChannelNames.Proximity(string sessionId) -> string`, `VoiceChannelNames.Radio(string sessionId) -> string`.
- Produces: `VoiceService`:
  - `bool IsAvailable { get; }`
  - `Task StartAsync(string sessionId)` — khởi tạo Vivox, đăng nhập, `JoinPositionalChannelAsync(Proximity(id), <ChatCapability chỉ audio>, new Channel3DProperties(audible, conversational, fade, model))`.
  - `Task StopAsync()` — rời mọi kênh khi về menu.
  - Task 6 thêm hai method vào lớp này.
- Produces: `VoiceSettings` với giá trị khởi đầu: `audibleDistance = 14`, `conversationalDistance = 3`, `audioFadeIntensity = 1.0`, `fadeModel = InverseByDistance` (đối chiếu đúng tên enum của Vivox khi làm). 14 m ≈ từ giữa phòng này nghe tới giữa phòng bên cạnh, không tới phòng thứ ba (phòng 8 m của Task 4). Chỉnh lại sau khi M2 chốt lưới phòng.

- [ ] **Bước 1: Viết test hỏng** trong `VoiceChannelNamesTests`:
  - `Proximity("abc") == "prox_abc"`, `Radio("abc") == "radio_abc"`
  - `Proximity("abc") != Radio("abc")`
  - `Proximity(null)` và `Proximity("")` ném `ArgumentException`; tương tự `Radio`.
- [ ] **Bước 2:** Chạy test. Kỳ vọng: FAIL ở assert.
- [ ] **Bước 3:** Viết `VoiceChannelNames`. Khi làm, đối chiếu giới hạn ký tự/độ dài tên kênh trong tài liệu Vivox; nếu session id vi phạm thì thêm bước làm sạch và test cho nó.
- [ ] **Bước 4:** Chạy test. Kỳ vọng: PASS.
- [ ] **Bước 5:** Viết `VoiceService` và `VoicePositionUpdater` (gắn vào Player prefab, chỉ chạy với chủ sở hữu, cập nhật vị trí 3D lên kênh gần 5 lần/giây bằng `Set3DPosition` của Vivox). Mọi lỗi khởi tạo/đăng nhập/vào kênh đều bắt lại: `IsAvailable = false`, HUD hiện `status.voice_unavailable`, game chạy tiếp. Trên macOS thêm mô tả quyền micro (*Player Settings → Microphone Usage Description*).
- [ ] **Bước 6: Kiểm tra tay** 2 bản chạy (2 máy, hoặc 1 máy + tai nghe để tránh hú):
  - Đứng cùng phòng nghe rõ; sang phòng bên cạnh nghe nhỏ dần; cách hai phòng thì không nghe.
  - Tắt mạng trước khi vào phòng hoặc từ chối quyền micro → vẫn đi lại được, thấy `status.voice_unavailable`.
- [ ] **Bước 7:** Commit: `feat: add Vivox proximity voice`.

---

### Task 6: Bộ đàm

**Files:**
- Tạo: `Assets/Game/Scripts/Core/VoiceRouting.cs`, `Assets/Game/Tests/EditMode/VoiceRoutingTests.cs`
- Tạo: `Assets/Game/Scripts/Player/PlayerWalkie.cs` (NetworkBehaviour trên Player prefab)
- Tạo: `Assets/Game/Scripts/UI/WalkieHud.cs`, `Assets/Game/UI/Hud.uxml`
- Sửa: `Assets/Game/Scripts/Voice/VoiceService.cs` — thêm `Task SetRadioJoinedAsync(bool joined)` (vào/rời kênh nhóm `Radio(id)` bằng `JoinGroupChannelAsync` / `LeaveChannelAsync`) và `Task SetTransmitAsync(VoiceTarget target)` (gọi `SetChannelTransmissionModeAsync`)
- Thực tế khi làm: hai method trên nằm trong `VoiceService.Radio.cs` (partial) để file chính dưới 200 dòng; thêm `Assets/Game/Scripts/Player/WalkieStatus.cs` (`Ready`, `Talking`, `Lost`); gắn `PlayerWalkie` vào Player và `WalkieHud` vào HUD qua hai generator trong `tools/unity/`.
- F9 kiểm tra `Debug.isDebugBuild` lúc chạy (cả phía client lẫn server) vì Unity 6.7 bỏ directive `DEVELOPMENT_BUILD`.

**Interfaces:**
- Produces trong `Game.Core`:
  ```csharp
  public enum VoiceTarget { Proximity, ProximityAndRadio }
  public readonly struct VoiceRoute { public bool InRadio { get; } public VoiceTarget Transmit { get; } }
  public static class VoiceRouting { public static VoiceRoute Resolve(bool hasWalkie, bool pushToTalkHeld); }
  ```
  Kênh gần luôn tham gia khi còn sống nên không có trong `VoiceRoute`. Khi giữ nút bộ đàm, giọng phát cả vào kênh gần (người đứng cạnh vẫn nghe mình nói vào bộ đàm) — Claude tự quyết, ghi lại để bạn xem.
- Produces: `PlayerWalkie.HasWalkie` (`NetworkVariable<bool>`, mặc định `true`, chỉ server ghi); `PlayerWalkie.SetHasWalkieServer(bool value)` để M3 gọi khi sự kiện làm mất/nhặt bộ đàm.
- Consumes: `VoiceService.StartAsync` và `VoiceChannelNames.Radio` từ Task 5.

- [ ] **Bước 1: Viết test hỏng** trong `VoiceRoutingTests`:
  - `HasWalkie_NotTalking`: `Resolve(true, false)` → `InRadio == true`, `Transmit == Proximity`
  - `HasWalkie_HoldingPushToTalk`: `Resolve(true, true)` → `InRadio == true`, `Transmit == ProximityAndRadio`
  - `NoWalkie_NotTalking`: `Resolve(false, false)` → `InRadio == false`, `Transmit == Proximity`
  - `LosingWalkieWhileHoldingPushToTalk_FallsBackToProximity`: `Resolve(false, true)` → `InRadio == false`, `Transmit == Proximity`
- [ ] **Bước 2:** Chạy test. Kỳ vọng: FAIL ở assert.
- [ ] **Bước 3:** Viết `VoiceRouting.Resolve`.
- [ ] **Bước 4:** Chạy test. Kỳ vọng: PASS.
- [ ] **Bước 5:** Viết `PlayerWalkie` (phía chủ sở hữu: mỗi khi `HasWalkie` hoặc trạng thái nút V đổi thì gọi `Resolve` rồi áp vào `VoiceService`; `ProximityAndRadio` ứng với chế độ phát vào mọi kênh của Vivox, `Proximity` ứng với phát vào một kênh là kênh gần) và `WalkieHud` (hiện `hud.walkie_ready` / `hud.walkie_talking` / `hud.walkie_lost`). Thêm phím debug **F9** chỉ có trong bản Development: gửi yêu cầu lên server để đảo `HasWalkie` của mình — dùng cho tới khi M3 có sự kiện thật.
- [ ] **Bước 6: Kiểm tra tay** 2 bản chạy, đứng cách nhau từ ba phòng trở lên:
  - Giữ V nói → người kia nghe qua bộ đàm; thả V → không nghe.
  - A bấm F9 (mất bộ đàm) → HUD của A hiện `hud.walkie_lost`; A giữ V nói, B không nghe; A đi lại gần B → nghe được.
  - A đang giữ V thì bấm F9 → B ngừng nghe ngay.
- [ ] **Bước 7:** Commit: `feat: add walkie-talkie radio channel with push-to-talk`.

---

### Task 7: Bản build và buổi chơi thử M1

**Files:**
- Tạo: `docs/playtests/2026-xx-xx-m1-playtest.md` (ngày thật khi chơi thử)

- [ ] **Bước 1:** Build bản Windows (Development) và bản macOS. Gửi bản Windows cho ít nhất 1 người bạn.
- [ ] **Bước 2 (bạn + bạn bè): Chơi thử** 3–5 người qua Internet, mỗi người một máy, chạy lại các phần kiểm tra tay của Task 3, 5, 6. Thêm: đổi ngôn ngữ ở menu rồi vào phòng, mọi chữ đúng ngôn ngữ; hai người chọn hai ngôn ngữ khác nhau vẫn chơi chung được.
- [ ] **Bước 3:** Ghi biên bản chơi thử (tiếng Việt): đạt/không đạt từng mục, độ trễ voice cảm nhận, khoảng cách nghe có hợp lý không, đề xuất chỉnh `VoiceSettings`.
- [ ] **Bước 4:** Commit: `docs: add M1 playtest notes`.
