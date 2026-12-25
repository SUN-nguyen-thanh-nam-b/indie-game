# shepherd_of_shades — Người chăn bóng / The Shade Shepherd

## Loại
- Có kẻ phản bội (một người trong nhóm trở thành người chăn).
- Cách chọn: người có **Sanity thấp nhất** lúc Haunt bắt đầu.
  - Hoà: nếu người mở Omen nằm trong nhóm hoà thì chọn người đó; nếu không, host chọn ngẫu nhiên trong nhóm hoà.
  - Luôn có người thoả (ai cũng có Sanity), nên không cần luật thứ ba. Nhóm tối thiểu 3 người nên luôn còn ít nhất 2 người sống phe người.

## Kích hoạt ưu tiên
- Omen: `bone_whistle` (còi của Crane, "hum though nobody blew it").
- Khu: `servants_room` hoặc `porter_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Mỗi đêm ông Crane dẫn người hầu đi tuần, và họ đi thành một hàng sau ngọn đèn đi đầu. Giờ người hầu chỉ còn là bóng, nhưng bóng vẫn biết đi theo ánh đèn. Ngôi nhà chọn ra người nào nó nghe rõ nhất (người đang yếu bóng vía nhất) và đặt ngọn đèn vào tay người đó.

## Phe người sống: mục tiêu
**Hạ người chăn.** Bầy bóng sẽ tan ngay khi người chăn gục.
- Người chăn lộ ngay (hiện "màu đen"), cầm đèn pin như mọi người, nên vệt sáng của họ cũng là vệt sáng dẫn đường cho bầy.
- Đây là đường thắng duy nhất. Hạ Shade chỉ để câu giờ, vì bầy sinh lại quanh người chăn.

## Phe phản bội hoặc boss: mục tiêu
**Dắt bầy bóng đến từng người một.** Mọi người còn lại (phe người sống) phải chết. Người chăn tự đánh thì yếu, mạnh nhất khi giơ đèn chỉ cho bầy.

## Thiết lập khi Haunt bắt đầu
- Người chăn xuất hiện ở phòng haunt (xa người sống nhất), kèm bầy Shade: **số người chơi trừ 1**, xuất hiện quanh người chăn trong 6 m.
- Không có seal, không có Boss.
- Người chăn giữ bộ đàm và nghe lén được kênh bộ đàm; người sống vẫn giữ bộ đàm của mình.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Shade | Có sẵn | Máu 3, 3 xúc xắc, tốc độ 3.5, tầm 1.8 m. Luôn theo phe người chăn. |
| Luật "chăn bằng đèn" | [MỚI] | Nếu người chăn đang bật đèn pin và vệt sáng chạm một người sống trong 15 m, mọi Shade trong 12 m của người chăn đổi mục tiêu sang người đó. Đèn tắt hoặc không chạm ai: Shade theo AI thường (đuổi người gần nhất). |
| `tonic`, `chamomile_tea` | Có sẵn (Item) | Gợi ý đặt thêm để người sống chịu được vài đòn. |

**Khác `midnight_rite` ở đâu:** không có seal nên không có việc "canh nghi lễ"; không ai phải đi phá cái gì. Người sống không có mục tiêu địa điểm, chỉ có một người để tìm và một vệt đèn để tránh. Người chăn phải chọn giữa đèn bật (bầy hợp sức, nhưng lộ) và đèn tắt (kín, nhưng bầy tản).

## Luật thắng/thua
- Người sống (phe người) thắng khi: người chăn chết.
- Người chăn thắng khi: mọi người sống phe người đã chết (thành hồn ma).
- Cùng lúc (người chăn chết đúng tick người cuối chết): người sống thắng, vì bầy tan trước.
- Không có tình huống ngồi chờ: Shade luôn tự đuổi người gần nhất khi đèn người chăn tắt, nên người chăn không thể trốn mà thắng.

## Nhịp diễn biến
1. **Mở màn:** thông báo ai là người chăn. Phía xa trong nhà có một vệt đèn và tiếng chân rất nhiều.
2. **Leo thang:** người sống lùi vào chỗ tối, tắt đèn pin cho đỡ lộ, bầy tới theo từng vệt sáng.
3. **Khủng hoảng:** bầy vây một người; người này phải bật đèn để thấy lối thoát hoặc ở trong bóng tối và bị Shade đuổi theo AI thường.
4. **Kết:** nhóm tập trung đánh một lần vào người chăn, hoặc bầy xoá sổ nhóm.

## Vai trò của voice/bộ đàm và đèn pin
- Đèn pin của người chăn là vũ khí và dấu hiệu lộ vị trí cùng một lúc; người sống nhìn vệt đèn để biết chỗ người chăn đang tới.
- Người sống: chiếu đèn vào người chăn thì không sao (luật chỉ tính vệt sáng của người chăn), nhưng phải bật đèn mới thấy bầy và đường.
- Bộ đàm: người chăn nghe lén, nên kế hoạch "dụ người chăn vào góc rồi vây" không nên nói qua bộ đàm; dùng voice gần khi tụ lại.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau. Hồn ma của người sống thấy rõ bầy đang đi đâu, nhưng không báo được cho ai. Không thêm hành động.

## Chi phí làm
**Thêm nhỏ** (khuyên dùng). Danh sách mới:
1. Luật chọn mục tiêu của AI Shade theo vệt đèn của người chăn (đã xác minh: bật/tắt đèn và góc nhìn được đồng bộ, host tính được hình nón vệt đèn).
2. Nhịp sinh lại Shade cạnh người chăn (20 giây một con, tới trần).
- Phiên bản **Dùng hệ thống có sẵn** (bỏ cả hai điều trên) giống `midnight_rite` trừ seal, nên khác biệt mỏng; không khuyên.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.shepherd_of_shades.title | Người chăn bóng | The Shade Shepherd |
| haunt.shepherd_of_shades.hero_goal | Hạ người chăn. Tránh vệt đèn của nó. | Take down the shepherd. Stay out of its beam. |
| haunt.shepherd_of_shades.traitor_goal | Giơ đèn lên, bầy sẽ tới. Đừng để ai sống. | Raise your light and the flock will come. Leave no one alive. |
| haunt.shepherd_of_shades.shepherd_named | {player} đang dắt bầy. Ánh đèn của họ là tiếng gọi. | {player} leads the flock. Their light is the call. |
| haunt.shepherd_of_shades.flock_turns | Cả bầy quay về phía {player}. | The whole flock turns toward {player}. |
| haunt.shepherd_of_shades.win_heroes | Người chăn gục, bầy tan vào tường. | The shepherd falls and the flock fades into the walls. |
| haunt.shepherd_of_shades.win_traitor | Bầy đã đi hết một vòng. Không còn ai. | The flock has made its round. No one is left. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

- Người sống chỉ có một đường thắng: hạ người chăn. Bỏ đường thắng "hạ hết Shade".
- Trần Shade = số người chơi lúc bắt đầu trừ 1. Lúc đầu có đủ trần; khi thiếu thì cứ 20 giây một Shade mới hiện ra cạnh người chăn, tới khi đủ.
- Luật soi đèn:
  - Có tường chắn giữa đèn và người bị soi thì không tính là soi trúng.
  - Vệt đèn trúng nhiều người thì bầy lao vào người gần người chăn nhất.
  - Người bị soi thoát khỏi vệt đèn thì bầy đuổi thêm 3 giây, rồi mới về đuổi người gần nhất.
- Giữ tầm soi 15 m (bằng tầm đèn pin trong game), tầm gọi bầy 12 m và tốc độ Shade 3,5 m/s.
- Người chăn không được tăng chỉ số. `bone_whistle` không làm chậm Shade.
- Hồn ma dùng tín hiệu hiện hình (issue #84) để báo hướng bầy.
- Bỏ chữ `win_flock_gone` và `flock_count`.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).
- Phép kiểm "nằm trong vệt đèn" dùng chung với `portrait_gaze` và `caught_in_the_beam`.

## Chọn khi làm (2026-12-25)
- Bỏ chữ `shepherd_named` (thông báo mở màn đã nói ai là kẻ phản bội). `flock_turns` thành "Cả bầy quay về phía bạn." và chỉ gửi cho người đang bị bầy nhắm tới, vì game chưa có tên người chơi.
- Shade ở ngoài 12 m không nghe lệnh. Con nào đã nghe rồi thì đuổi tiếp dù ra khỏi 12 m, tới khi hết 3 giây.
- Người chăn mất kết nối thì tính như đã gục: người sống thắng.

## Câu hỏi mở
- Nhịp 20 giây, 3 giây, bán kính 15 m và 12 m là số khởi đầu; chỉnh sau khi chơi thử.
