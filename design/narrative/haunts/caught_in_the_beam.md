# caught_in_the_beam — Bắt trong vệt sáng / Caught in the Beam

## Loại
- Không có kẻ phản bội (cả nhóm đấu bầy Shade).
- Không cần chọn kẻ phản bội. Bộ đàm an toàn: không ai nghe lén kênh.

## Kích hoạt ưu tiên
- Omen: `bone_whistle` (còi của Crane; người hầu nghe còi là đến).
- Khu: `lamp_room` (nơi cất đèn dầu của gia nhân).
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Trưởng gia nhân Crane từng ra lệnh cho người hầu: "Đừng để ai thấy các anh, nhất là ông chủ." Họ vâng lời quá tốt. Đến nay họ vẫn đi lại khắp các hành lang, vô hình trong bóng tối, và chỉ hiện hình khi có ánh sáng rọi thẳng vào, vì ánh sáng làm căn nhà "chậm lại" và làm họ nhớ ra mình từng có hình dáng. Họ không ác. Họ chỉ không chịu để bạn đi qua chỗ họ đang đứng.

## Phe người sống: mục tiêu
**Soi cho bạn thấy bóng, rồi đánh. Hạ đủ {count} bóng đen.**
- {count} = 2 × số người chơi lúc Haunt bắt đầu (3 người: 6; 5 người: 10).
- Bóng chỉ nhận đòn khi nằm trong vệt đèn pin của một người sống **khác** với người đánh. Một mình bạn không hạ nổi nó.

## Phe phản bội hoặc boss: mục tiêu
Không có Boss. Bầy Shade muốn đuổi kịp từng người sống: **hạ hết người sống** (ngã thành hồn ma). Chúng không nghe, không nhìn; chúng biết bạn ở đâu theo hướng đi thẳng tới người sống gần nhất.

## Thiết lập khi Haunt bắt đầu
- Kho Shade: {count} con, tất cả sinh ra ở phòng haunt (xa người sống nhất).
- Cùng lúc có tối đa N Shade (N = số người chơi lúc bắt đầu). Mỗi con chết, con kế tiếp trong kho xuất hiện ở phòng haunt sau 10 giây (bộ đếm host, không phải đếm ngược trong truyện).
- Không seal, không Boss. Vật phẩm rải sẵn của căn nhà (`tonic`, `spare_walkie`) vẫn còn trong tủ.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú (chỉ số, hành vi) |
|---|---|---|
| Shade | Có sẵn + hành vi [MỚI] | Máu 3, 3 xúc xắc, tốc độ 3.5, tầm 1.8 m. [MỚI] vô hình với người sống; hiện hình khi nằm trong vệt đèn pin của một người sống đang bật đèn |
| Shade trong vệt sáng | [MỚI] | Tốc độ giảm còn một nửa (1.75) khi đang nằm trong vệt sáng của bất kỳ người sống |
| Cổng đòn đánh | [MỚI] | Host chỉ tính sát thương lên Shade khi nó đang nằm trong vệt sáng của một người sống khác người đánh |
| Hồn ma thấy Shade | [MỚI] | Hồn ma luôn nhìn thấy Shade, không cần vệt sáng |
| `tonic` | Có sẵn | Cho thêm Might: đánh nhanh hạ Shade hơn |

## Luật thắng/thua
- Người sống thắng khi: số Shade đã chết = {count}.
- Bầy Shade thắng khi: không còn người sống nào (mọi người đã thành hồn ma).
- Cùng lúc: nếu cú đánh hạ Shade cuối và cú chạm hạ người sống cuối rơi vào cùng một tick, host xử lý theo thứ tự nhận; hạ Shade được xử lý trước, người sống thắng.
- Không bế tắc: kho Shade luôn sinh thêm, Shade luôn đuổi tới người sống, nên đứng yên không giữ được hoà.

## Nhịp diễn biến
1. **Mở màn:** tiếng chân đi lại ở nơi không có ai. Một người bật đèn quét qua hành lang và bắt gặp một bóng người đứng sững, rồi nó biến mất khi vệt đèn rời đi.
2. **Leo thang:** nhóm tự rút ra luật: một người giữ đèn, một người ra đòn. Những người đơn lẻ bị bám đuôi và mất máu.
3. **Khủng hoảng:** có người ngã. Còn hai người sống, hai người khó vừa soi vừa tránh; phải dùng chỗ có đèn dầu làm mốc.
4. **Kết:** con cuối cùng hiện hình trong vệt sáng và tan; nhà im, hay đèn pin nào cũng đã tắt.

## Vai trò của voice/bộ đàm và đèn pin
- Đèn pin là vũ khí: bật = lộ vị trí mình và làm bóng hiện hình; tắt = trốn nhưng không còn ai soi cho bạn đánh.
- Giọng gần đi xuyên tường nên hai người đứng cạnh có thể gọi "soi ở đây!". Người xa dùng bộ đàm để gọi ai đó tới soi.
- Người mất bộ đàm (`static_burst`) chỉ gọi được người ở phòng kế bên: phải ở gần đội.
- Không có luật phụ thuộc vào việc ai đang bấm nút bộ đàm.

## Hồn ma làm gì
Theo canon (xem, nghe người sống ở gần, nói với nhau trên kênh hồn ma) và **[MỚI]** thấy Shade mọi lúc. Hồn ma không báo được cho người sống, nhưng có thể nhìn nhóm bị bao vây mà không ai nghe, đúng chất P6.

## Chi phí làm
**Thêm nhỏ.** Cái mới:
- Cờ hiển thị Shade phía client: chỉ hiện khi nằm trong hình nón đèn pin của người sống. Vệt đèn pin vốn đã đồng bộ vì người khác thấy được.
- Kiểm tra trên host trước khi trừ máu: Shade có đang trong vệt sáng của người khác không.
- Hệ số tốc độ Shade khi trong vệt sáng.
- Kho Shade {count} và bộ hồi sinh 10 giây ở phòng haunt.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.caught_in_the_beam.title | Bắt trong vệt sáng | Caught in the Beam |
| haunt.caught_in_the_beam.hero_goal | Soi để bạn mình thấy bóng, rồi đánh. Hạ đủ {count} bóng đen. | Light them so a friend can strike. Take down {count} shades. |
| haunt.caught_in_the_beam.boss_goal | Bóng đen đi săn trong chỗ tối. Chúng thắng khi không còn ai đứng. | The shades hunt in the dark. They win when no one is left standing. |
| haunt.caught_in_the_beam.shades_left | Còn {count} bóng đen. | {count} shades left. |
| haunt.caught_in_the_beam.shade_lit | Bóng đen hiện hình trong vệt sáng của {player}! | A shade shows itself in {player}'s beam! |
| haunt.caught_in_the_beam.win_heroes | Bóng cuối cùng tan đi. Căn nhà lại im. | The last shade dissolves. The house falls quiet. |
| haunt.caught_in_the_beam.win_shades | Đèn pin nào cũng đã tắt. Bóng tối thắng. | Every flashlight has gone out. The dark wins. |

## Quyết định đã chốt (2026-12-24)
- Giữ cả kịch bản này và `portrait_gaze`. Làm `portrait_gaze` trước; phép kiểm "nằm trong vệt đèn" của nó dùng lại ở đây.
- Khi chỉ còn một người sống, đèn của chính người đó cũng tính, nhưng người đó đổ ít hơn 1 xúc xắc khi đánh. Hồn ma luôn thấy Shade và có thể báo vị trí bằng tín hiệu hiện hình (issue #84).
- Đánh vào Shade chưa được người khác soi: đòn đi xuyên như đánh vào không khí, không hiện chữ nào, kể cả "Trượt". Bỏ chữ `hit_blocked`.
- Số Shade cùng lúc = số người chơi lúc bắt đầu. Tổng phải hạ = 2 × số người chơi.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- `hero_goal` bỏ số đếm; số bóng còn lại hiện thành dòng riêng "Còn {0} bóng đen." cho mọi người.
- Bỏ chữ `shade_lit` (sẽ hiện liên tục) và `boss_goal` (không ai chơi phe này).
- Bóng rời vệt sáng thì còn hiện hình, còn chậm và còn nhận đòn thêm 0,25 giây, để đèn rung nhẹ không làm bóng chớp tắt.
- Người đứng chắn giữa đèn và bóng thì che mất ánh sáng, như ở `portrait_gaze`.

## Câu hỏi mở
- Tổng Shade phải hạ và độ trễ hồi sinh 10 giây chỉnh sau khi chơi thử.
