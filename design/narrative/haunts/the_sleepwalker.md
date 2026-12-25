# the_sleepwalker — Đứa trẻ mộng du / The Sleepwalker

## Loại
- Không có kẻ phản bội (cả nhóm hộ tống một NPC trước bầy Shade).
- Không cần chọn kẻ phản bội.

## Kích hoạt ưu tiên
- Omen: `cracked_doll` (búp bê của Ada).
- Khu: `nursery`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Ada Wexley đi trong giấc ngủ từ mùa đông 1896. Cô bé chưa bao giờ tỉnh. Mỗi đêm cô đi tìm đường tới nhà nguyện, nơi đêm Nến Đen đã bắt đầu, như muốn kết thúc nó. Những cái bóng đi theo cô bé không phải để bảo vệ: chúng muốn chạm vào cô bé để giữ cô lại trong nhà mãi mãi. Cô chỉ đi theo bàn tay đang nắm tay mình, trong bóng tối yên tĩnh.

## Phe người sống: mục tiêu
**Nắm tay Ada và dẫn cô bé tới khu đích.**
- Bấm tương tác với Ada thì cô bé đi theo người đó; người khác bấm là đổi người dẫn.
- Đích: vùng tâm khu đích (ưu tiên `chapel`), bán kính 4 m.

## Phe phản bội hoặc boss: mục tiêu
Không có Boss. Bầy Shade muốn **chạm vào Ada ba lần**. Chúng ưu tiên cô bé hơn người sống, và chỉ quay sang người sống khi họ cản đường.

## Thiết lập khi Haunt bắt đầu
- Khu đi và khu đích: `nursery` và `chapel` nếu cả hai đã mở và cách nhau ít nhất 3 khu; không thì hai khu đã mở xa nhau nhất.
- Ada **[MỚI]** xuất hiện ở khu đi, còn ngủ. Shade không chạm được Ada cho tới khi có người nắm tay lần đầu.
- Shade: tối đa N con cùng lúc (N = số người chơi), sinh ở khu đã mở xa Ada nhất. Con nào mất thì 30 giây sau có con khác.
- Không seal, không Boss.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú (chỉ số, hành vi) |
|---|---|---|
| Ada Wexley | [MỚI] NPC | Không có máu. Đi bộ 1.5 m/s, giữ khoảng cách 2 m sau người dẫn; dừng nếu người đó cách quá 12 m |
| Ada bị chói | [MỚI] | Khi nằm trong vệt đèn pin của bất kỳ người sống (tường chắn ánh sáng), Ada đứng sững cho tới khi hết bị soi |
| Chạm Ada | [MỚI] | Shade trong tầm 1.8 m tính 1 lần chạm rồi tan biến; sau mỗi lần chạm Ada được bảo vệ 3 giây |
| Shade | Có sẵn | Máu 3, 3 xúc xắc, tốc độ 3.5; ưu tiên Ada nếu cô bé đã được dẫn và cách dưới 15 m, ngoài ra săn người sống gần nhất |

## Luật thắng/thua
- Người sống thắng khi: Ada đứng trong vùng đích **và** người dẫn còn sống, cách Ada không quá 4 m, liên tục 5 giây.
- Bầy Shade thắng khi: Ada bị chạm đủ 3 lần, **hoặc** không còn người sống nào.
- Người dẫn chết: Ada đứng lại tới khi có người khác nắm tay.
- Cùng lúc: nếu đủ 5 giây đích và lần chạm thứ 3 xảy ra cùng một tick, người sống thắng (đã đủ điều kiện trước).
- Không bế tắc: Shade cứ 30 giây lại có con mới, người sống đứng yên là hao máu dần; Ada chỉ đi khi có người dẫn.

## Nhịp diễn biến
1. **Mở màn:** Ada đứng ngủ trong bóng tối, đôi mắt nhắm. Ai đó nắm tay, và cô bé đi theo, im lặng.
2. **Leo thang:** các bạn nhận ra đèn pin làm cô bé đứng sững. Họ phải tắt đèn khi đi cùng cô, nhưng bóng cũng đang tới, và bóng không cần ánh sáng.
3. **Khủng hoảng:** Ada đã bị chạm hai lần. Người dẫn sắp gục, người khác phải nắm lấy tay cô bé giữa lúc bị rượt.
4. **Kết:** Ada bước vào giữa khu đích và đứng lại. Năm giây im lặng, hoặc tiếng ru dứt hẳn.

## Vai trò của voice/bộ đàm và đèn pin
- Đèn pin: bật đèn soi Ada làm cô đứng sững, tắt đèn thì mù; nhóm chia việc: một người dẫn trong tối, người khác soi đường phía trước, tránh soi vào cô bé.
- Giọng gần đi xuyên tường: tiếng nói nhỏ không làm Ada tỉnh. Bộ đàm dùng để báo "bóng đang đi từ hướng nào", không có kẻ nghe lén.
- Người dẫn báo máu của mình để người khác kịp thay.

## Hồn ma làm gì
Xem, nghe người sống ở gần, nói với nhau, và dùng tín hiệu hiện hình (issue #84) để báo hướng Shade.

## Chi phí làm
**Thêm nhỏ, ở đầu trên**; một trong những kịch bản tốn công nhất vì Ada là nhân vật đi theo đầu tiên của game. Làm sau `portrait_gaze`. Cái mới:
- NPC Ada: đi theo người dẫn, đổi người dẫn bằng nút tương tác, đồng bộ vị trí qua mạng.
- Ada đứng sững khi bị soi (dùng chung phép kiểm tra đèn với `portrait_gaze`).
- Shade ưu tiên Ada, chạm rồi tan biến, đếm số lần chạm, thời gian bảo vệ.
- Shade trở lại sau 30 giây (chung ý với `last_way_out`).
- Chọn khu đi và khu đích; kiểm tra vùng đích liên tục 5 giây.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.the_sleepwalker.title | Đứa trẻ mộng du | The Sleepwalker |
| haunt.the_sleepwalker.hero_goal | Nắm tay Ada, dẫn cô bé tới {area}. Đừng soi đèn vào cô bé. | Take Ada's hand and lead her to {area}. Keep your beam off her. |
| haunt.the_sleepwalker.boss_goal | Bóng đen muốn chạm vào Ada ba lần để giữ cô bé lại. | The shades want to touch Ada three times and keep her here. |
| haunt.the_sleepwalker.ada_touched | Ada bị chạm: {count} trên 3. | Ada was touched: {count} of 3. |
| haunt.the_sleepwalker.take_hand | Nắm tay Ada | Take Ada's hand |
| haunt.the_sleepwalker.ada_waits | {player} đã buông tay. Ada đứng lại chờ. | {player} has let go. Ada stops and waits. |
| haunt.the_sleepwalker.ada_frozen | Ánh sáng làm Ada đứng sững. Tắt đèn đi. | The light has frozen Ada in place. Turn it off. |
| haunt.the_sleepwalker.ada_arrived | Ada đã tới nơi. Ở lại với cô bé thêm vài giây. | Ada has arrived. Stay with her a few more seconds. |
| haunt.the_sleepwalker.win_heroes | Ada tỉnh dậy, và tiếng ru tắt hẳn. | Ada wakes, and the lullaby stops for good. |
| haunt.the_sleepwalker.win_shades | Ada không đi được nữa. Căn nhà giữ thêm một đứa trẻ. | Ada can walk no more. The house keeps one more child. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

- **Nắm tay thay cho búp bê:** bấm tương tác với Ada thì cô bé đi theo người đó; người khác bấm là đổi người dẫn; người dẫn chết thì Ada đứng lại chờ. Không cần đưa/thả Omen. (`cracked_doll` chỉ trừ Sanity một lần lúc nhặt, nên không có lý do phải chuyền.)
- **Ada an toàn tới khi được nắm tay lần đầu.** Shade chạm được Ada thì tan biến, mỗi con chỉ chạm một lần; Ada được bảo vệ 3 giây sau mỗi lần chạm. Đủ 3 lần chạm là thua.
- **Khu đi và khu đích:** ưu tiên `nursery` và `chapel` nếu đã mở và cách nhau ít nhất 3 khu; không thì hai khu đã mở xa nhau nhất. Màn hình ghi tên khu đích.
- Shade: tối đa bằng số người chơi, con nào mất thì 30 giây sau có con khác, xuất hiện ở khu đã mở xa Ada nhất. Bỏ luật tăng dần tới gấp đôi.
- Đèn soi vào Ada thì cô bé đứng sững; tường chắn được ánh sáng. Chỉ người đang soi thấy thông báo `ada_frozen`.
- Thắng khi người dẫn đứng cạnh Ada ở khu đích 5 giây liên tục.
- Hình Ada giống trong `wexley_twins`: nhỏ, mắt xanh nhạt.
- Hồn ma dùng tín hiệu hiện hình (issue #84).
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- Khu xuất phát là nơi Ada đứng, khu đích ghi trên màn hình. Khi phải lấy hai khu xa nhau nhất, khu mở trước là khu xuất phát.
- Người chơi đi xuyên được qua Ada, để cô bé không chặn cửa.
- Ada dừng khi người dẫn cách quá 12 m, và tự đi tiếp khi người đó quay lại gần.
- "Tới nơi" nghĩa là Ada ở trong khu đích và người dẫn cách cô bé không quá 4 m, đủ 5 giây liền.
- Bóng xuất hiện ở khu đã mở xa Ada nhất, kể cả đợt đầu.
- Chữ không nêu tên người dẫn. Màn hình luôn hiện khu đích, số lần chạm và Ada đang ở đâu.
- Ada dùng chung hình với Ada trong `wexley_twins` như đã chốt, nên nhìn vẫn giống quái.

## Câu hỏi mở
- Tốc độ 1,5 m/s, 3 lần chạm, 30 giây và 3 khu là số khởi đầu; chỉnh sau khi chơi thử.
