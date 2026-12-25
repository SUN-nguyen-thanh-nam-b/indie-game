# portrait_gaze: Kế hoạch thực hiện

> Dành cho agent thực hiện: dùng superpowers:executing-plans.

**Mục tiêu:** Thêm kịch bản Haunt `portrait_gaze`: đèn pin giữ Boss đứng im, nhưng Boss quen sáng dần rồi vùng ra.

**Thiết kế:** `design/narrative/haunts/portrait_gaze.md`, mục "Quyết định đã chốt (2026-12-25)".

**Kiến trúc:** luật thuần nằm trong `Game.Core` và có EditMode test; phần chạy trên host là một component `IHauntScenario` trên `House`, như các kịch bản đợt 1.

## Con số

| Thứ | Số |
|---|---|
| Soi dồn tới khi vùng ra | 5 giây |
| Đèn vô hiệu sau khi vùng ra | 6 giây |
| Lao khi thoát sáng | 4,5 m/s trong 3 giây |
| Tốc độ thường | 3 m/s |
| Thời gian đã dồn giảm khi không bị soi | 0,5 giây mỗi giây (số khởi đầu, thiết kế để mở) |
| Shade | 1 mỗi 2 người sống, làm tròn lên |

## Việc

- [x] **1. Luật thuần:** `LightBeam.Contains` (điểm nằm trong nón đèn), `PortraitBossRules` (quen sáng, vùng ra, tốc độ), `HauntRooms.Between` (chỗ đặt Shade giữa Boss và người sống).
- [x] **2. Đăng ký:** `HauntScenarios.PortraitGaze`, dòng máu "Augustin: x%", dòng `boss_free`, chữ vi và en.
- [x] **3. Phần chạy trên host:**
  - `SightLine.Clear` tách từ `PsychicCaster` để dùng chung; tường, đồ đạc và thân người đều chắn vệt đèn.
  - `PlayerFlashlight.Lights(điểm, mục tiêu)`: dùng lại cho `shepherd_of_shades`, `caught_in_the_beam`, `the_sleepwalker`.
  - `MonsterBrain`: giữ đứng im, đổi tốc độ, mục tiêu ưu tiên.
  - `PortraitGazeScenario`.
- [x] **4. Scene:** gắn component trong `CreatePlayerAndHouseScene`, chạy generator.
- [x] **5. Kiểm:** toàn bộ EditMode; chạy 2 máy: soi thì đứng im, vùng ra sau 5 giây, trượt đèn thì lao, Shade đuổi người soi, tường chắn, thắng, thua; chạy lại nhanh `walls_hunger` và đòn tâm linh.
