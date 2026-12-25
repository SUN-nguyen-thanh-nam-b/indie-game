# last_way_out — Lối ra cuối cùng / The Last Way Out

## Loại
- Không có kẻ phản bội (cả nhóm vừa chạy vừa mang chìa, một Boss canh giữ).
- Cách chọn kẻ phản bội: không áp dụng.

## Kích hoạt ưu tiên
- Omen: `rusted_key` ("heavier than it looks, what does it open?" nay có câu trả lời).
- Khu: `hall` hoặc `east_porch`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Năm 1899 ông gác cổng Crane khoá cửa trước theo lệnh, và giữ chìa lớn cho tới tận bây giờ. Lệnh của ông là *không để mất thứ gì*, kể cả khách. Tối nay cửa trước vẫn còn nguyên đó, chỉ là không ai tới được, vì chìa nằm ở nơi xa nhất, và ông Crane chưa bao giờ rời vị trí.

## Phe người sống: mục tiêu
**Lấy chìa lớn ở phòng haunt, mang về `hall`, mở cửa trước, và đừng bỏ ai lại.**
- Chìa lớn [MỚI: `great_key`] nằm trong phòng haunt (xa người sống nhất), không chiếm ô túi.
- Người cầm chìa chạy chậm hơn [MỚI: nhân tốc độ 0.75].
- Mở cửa: người cầm chìa đứng trong 2 m cửa lớn ở `hall`, giữ tương tác 5 giây. Lúc hoàn tất, mọi người còn sống phải đang ở trong khu `hall`.

## Phe phản bội hoặc boss: mục tiêu
**Ông Crane không cho ai ra.** Boss canh chìa và đánh ai bước vào khu đó, không đuổi ra ngoài; khi chìa bị lấy thì đuổi người đang cầm nó. Mục tiêu: mọi người sống đã chết.

## Thiết lập khi Haunt bắt đầu
- Boss (Crane) và Shade xuất hiện trong và quanh phòng haunt (xa người sống nhất).
- Shade: 1 mỗi 2 người sống (làm tròn lên), đuổi người sống gần nhất. Con bị hạ thì 30 giây sau có con khác ở phòng haunt, không vượt số tối đa.
- Cửa lớn ở `hall` có tiến trình mở 0/5 giây, chưa ai chạm vào.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss (Crane) | Có sẵn | Máu 6 mỗi người, 5 xúc xắc, tốc độ 3. Hành vi canh/đuổi chìa [MỚI]. Hết máu thì gục 20 giây rồi đứng dậy với đầy máu [MỚI]. |
| Shade | Có sẵn | Máu 3, 3 xúc xắc, tốc độ 3.5, tầm 1.8 m. |
| `great_key` | [MỚI] vật mang riêng | "Chìa cửa trước, nặng như sắt tảng." Làm chậm người cầm. Bấm một phím để đặt xuống, ai cũng nhặt lên được; người cầm chết thì rơi tại chỗ. Chỉ làm cho chìa này. |
| Cửa lớn ở `hall` | [MỚI] vật tương tác | Giữ tương tác 5 giây, đứng trong 2 m, bị đánh trúng thì tiến trình về 0. |
| `tonic`, `chamomile_tea` | Có sẵn (Item) | Gợi ý: thêm vài cái ở dọc đường làm "chỗ nghỉ". |

## Luật thắng/thua
- Người sống thắng khi: tiến trình mở cửa lớn đạt 5/5 giây **và** mọi người còn sống đang trong khu `hall`. Hạ Boss không phải là thắng.
- Nếu tiến trình đạt 5/5 mà chưa đủ người trong `hall`: tiến trình giữ ở 5/5, cửa mở ngay khi điều kiện đủ.
- Boss thắng khi: mọi người sống đã chết.
- Người cầm chìa chết: chìa rơi tại chỗ, tiến trình mở cửa về 0, ai cũng nhặt được. Boss không nhặt chìa.
- Cùng lúc cửa mở và người cuối chết: người sống thắng.
- Chống bế tắc: Shade cứ 30 giây lại có con mới, nên ngồi yên là hao máu dần.

## Nhịp diễn biến
1. **Mở màn:** thông báo cửa trước, và chìa nằm ở khu xa. Cả nhóm phải đi đúng hướng ngược lại với mọi bản năng muốn chạy ra cửa.
2. **Leo thang:** một nhóm nhỏ lẻn vào phòng haunt, dụ Shade ra, một người lấy chìa. Người cầm chìa nhận ra mình nặng và chậm.
3. **Khủng hoảng:** Boss bám người cầm chìa; cả nhóm phải chọn ai đỡ, ai chuyền chìa, ai bỏ lại.
4. **Kết:** cánh cửa lớn mở ra, hoặc chìa nằm lại sàn nhà lạnh.

## Vai trò của voice/bộ đàm và đèn pin
- Bộ đàm: điều phối "người cầm chìa đang ở đâu, đường nào còn thông" trong lúc cả nhóm tản ra. Bộ đàm hỏng làm mất liên lạc đúng lúc cần chuyền chìa.
- Voice gần: chuyền chìa tại chỗ là lúc cần nói nhanh, mà Shade ở ngay phía sau.
- Đèn pin: người cầm chìa chạy chậm nên bật đèn thì thấy đường nhưng lộ vị trí cho Boss; tắt đèn thì mù, đi đâm vào tường. Người đi trước soi đường cho người cầm chìa phía sau.

## Hồn ma làm gì
Xem, nghe người sống, nói với nhau, và dùng tín hiệu hiện hình (issue #84). Nếu người cầm chìa đã thành hồn ma, hồn ma ấy vẫn thấy được hành trình của nhóm còn lại, và đó là phần thưởng của việc "đã gánh".

## Chi phí làm
**Thêm nhỏ** (đầu trên, 4 hành vi nhỏ). Danh sách mới:
1. `great_key`: hệ số tốc độ khi mang, đặt xuống, nhặt lên, rơi khi người cầm chết.
2. Cửa lớn: tiến trình giữ 5 giây, điều kiện mọi người còn sống ở trong khu `hall`.
3. Luật chọn mục tiêu của Boss: canh chìa, rồi đuổi người cầm chìa.
4. Boss gục 20 giây rồi đứng dậy với đầy máu (chung ý với `wexley_twins`).
5. Shade trở lại sau 30 giây (chung ý với `shepherd_of_shades`).
Dòng máu Boss dùng lại của `echo_in_the_wire`.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.last_way_out.title | Lối ra cuối cùng | The Last Way Out |
| haunt.last_way_out.hero_goal | Lấy chìa ở {area}, mang về cửa trước, và đừng bỏ ai lại. | Take the key from {area}, carry it to the front door, leave no one behind. |
| haunt.last_way_out.boss_goal | Không ai được ra khỏi nhà này. | No one leaves this house. |
| haunt.last_way_out.key_taken | {player} đã cầm chìa. Cả nhà biết rồi. | {player} has the key. The whole house knows. |
| haunt.last_way_out.key_dropped | Chìa đã rơi ở {area}. | The key has dropped in {area}. |
| haunt.last_way_out.door_waiting | Cửa chờ đủ người: còn thiếu {count} người ở sảnh. | The door waits for all of you: {count} still missing from the hall. |
| haunt.last_way_out.crane_down | Ông Crane gục xuống. Chạy ngay! | Crane is down. Run! |
| haunt.last_way_out.crane_up | Ông Crane đã đứng dậy. | Crane is on his feet again. |
| haunt.last_way_out.win_heroes | Cánh cửa mở. Gió ngoài trời thổi vào. | The door opens. Cold night air floods in. |
| haunt.last_way_out.win_boss | Không ai ra khỏi cửa, và cửa lại khoá. | No one made it out, and the door locks again. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

- **Chỉ thắng bằng mở cửa.** Ông Crane hết máu thì gục 20 giây rồi đứng dậy với đầy máu; đánh ông chỉ để mua thời gian.
- **Không bỏ ai lại:** mọi người còn sống phải ở trong khu `hall` thì cửa mới mở. Người đã chết không tính.
- **Bỏ đồng hồ 8 phút.** Shade bị hạ thì 30 giây sau có con khác, tối đa 1 con cho mỗi 2 người sống (làm tròn lên). Shade đuổi người gần nhất, không đi tuần.
- **Chìa:** không chiếm ô túi; bấm một phím để đặt xuống, người khác nhặt lên; người cầm chết thì chìa rơi tại chỗ. Không làm hệ thống thả đồ chung.
- Cửa trước đặt ở `hall`, vì khu này luôn có; tầng trệt không có khu `entry`.
- Người cầm chìa đi với tốc độ nhân 0,75. Với Speed 4, xen kẽ chạy và đi bộ thì trung bình khoảng 3,1 m/s, so với 3 m/s của ông Crane.
- Khi chìa chưa bị lấy, ông Crane đánh ai bước vào khu đó, không đuổi ra ngoài.
- Bị đánh trúng khi đang mở cửa thì 5 giây tính lại từ đầu.
- Hiện dòng máu "Ông Crane: x%". Hồn ma dùng tín hiệu hiện hình (issue #84).
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- Cửa chính nằm ở tường nam của phòng để giày, trong khu sảnh. Lời mục tiêu nói rõ chỗ này.
- Chìa không bao giờ xuất hiện ở sảnh.
- Người cầm chìa đứng cách cửa dưới 2 m là cửa mở dần, không cần giữ nút. Bước ra xa hoặc bị đánh trúng thì tính lại từ đầu. Mở đủ rồi thì cửa giữ nguyên, trừ khi người cầm chìa chết.
- Chìa rơi dưới đất thì Crane đuổi người sống gần nhất.
- Phím G để đặt chìa xuống.
- Chữ không nêu tên người cầm, vì game chưa có tên người chơi.
- Màn hình luôn hiện chìa đang ở đâu, cửa mở bao nhiêu phần trăm, còn thiếu mấy người và bao lâu nữa Crane đứng dậy.

## Câu hỏi mở
- Mốc 0,75, 20 giây, 30 giây và 5 giây là số khởi đầu; chỉnh sau khi chơi thử.
