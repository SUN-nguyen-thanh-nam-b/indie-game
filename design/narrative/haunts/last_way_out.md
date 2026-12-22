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
**Lấy chìa lớn ở phòng haunt, mang về `entry`, mở cửa trước, và đừng bỏ ai lại.**
- Chìa lớn [MỚI: `great_key`, Item] nằm trong phòng haunt (xa người sống nhất), chiếm 1 ô túi.
- Người cầm chìa chạy chậm hơn [MỚI: nhân tốc độ 0.75, đề xuất].
- Mở cửa: người cầm chìa đứng trong 2 m cửa lớn ở `entry`, giữ tương tác 5 giây. Lúc hoàn tất, ít nhất một nửa số người sống (làm tròn lên) phải đang ở trong khu `entry`.

## Phe phản bội hoặc boss: mục tiêu
**Ông Crane không cho ai ra.** Boss canh chìa, và khi chìa rời phòng thì đuổi người đang cầm nó. Mục tiêu: mọi người sống đã chết.

## Thiết lập khi Haunt bắt đầu
- Boss (Crane) và Shade xuất hiện trong và quanh phòng haunt (xa người sống nhất).
- Shade: 1 mỗi 2 người sống (làm tròn lên), đi tuần quanh phòng haunt, vào chế độ đuổi người sống gần nhất khi bị thấy trong 8 m.
- Cửa lớn ở `entry` có tiến trình mở 0/5 giây, chưa ai chạm vào.
- [ĐẾM NGƯỢC] "Chuông cửa": 8 phút kể từ lúc Haunt bắt đầu (đề xuất). Hết giờ Boss rời chỗ canh, đi đuổi người sống gần nhất cho tới hết trận.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss (Crane) | Có sẵn | Máu 6 mỗi người, sát thương 2, tốc độ 3. Hành vi canh/đuổi chìa [MỚI]. |
| Shade | Có sẵn | Máu 3, sát thương 1, tốc độ 3.5, tầm 1.8 m. |
| `great_key` | [MỚI] Item | "Chìa cửa trước, nặng như sắt tảng." Làm chậm người cầm. Rơi ra sàn và nhặt lại được [MỚI: game chưa có thả/đưa đồ ra sàn]. |
| Cửa lớn `entry` | [MỚI] vật tương tác | Giữ tương tác 5 giây, đứng trong 2 m, bị đánh trúng thì tiến trình về 0. |
| `tonic`, `chamomile_tea` | Có sẵn (Item) | Gợi ý: thêm vài cái ở dọc đường làm "chỗ nghỉ". |

## Luật thắng/thua
- Người sống thắng khi: (a) tiến trình mở cửa lớn đạt 5/5 giây **và** số người sống đang trong khu `entry` >= ceil(số người sống / 2); hoặc (b) Boss chết (đắt, vẫn hợp lệ).
- Nếu tiến trình đạt 5/5 mà chưa đủ người trong `entry`: tiến trình giữ ở 5/5, cửa mở ngay khi điều kiện đủ.
- Boss thắng khi: mọi người sống đã chết.
- Người cầm chìa chết: chìa rơi tại chỗ, tiến trình mở cửa về 0, ai cũng nhặt được. Boss không nhặt chìa.
- Cùng lúc cửa mở và người cuối chết: người sống thắng.
- Chống bế tắc: hết [ĐẾM NGƯỢC] 8 phút thì Boss đi săn; không thể ngồi yên mãi.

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
Theo canon: xem, nghe người sống, nói với nhau. Không thêm hành động. Nếu người cầm chìa đã thành hồn ma, hồn ma ấy vẫn thấy được hành trình của nhóm còn lại, và đó là phần thưởng của việc "đã gánh".

## Chi phí làm
**Thêm nhỏ** (đầu trên, 4 hành vi nhỏ). Danh sách mới:
1. Item `great_key` có hệ số tốc độ khi mang, và ô túi chiếm chỗ.
2. Cửa lớn: tiến trình giữ 5 giây, điều kiện số người trong khu `entry`.
3. Luật chọn mục tiêu của Boss: canh chìa, rồi đuổi người cầm chìa; [ĐẾM NGƯỢC] 8 phút chuyển sang đuổi người gần nhất.
4. Chìa rơi ra sàn khi người cầm chết, ai cũng nhặt lại được; chuyền chìa tay-đôi cũng cần cơ chế này (hiện game chỉ đổi đồ vào hộp chứa khi túi đầy).
Chỉ một Boss, nên điều kiện giết Boss dùng kiểm tra hiện có.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.last_way_out.title | Lối ra cuối cùng | The Last Way Out |
| haunt.last_way_out.hero_goal | Lấy chìa ở {area}, mang về cửa trước, và đừng bỏ ai lại. | Take the key from {area}, carry it to the front door, leave no one behind. |
| haunt.last_way_out.boss_goal | Không ai được ra khỏi nhà này. | No one leaves this house. |
| haunt.last_way_out.key_taken | {player} đã cầm chìa. Cả nhà biết rồi. | {player} has the key. The whole house knows. |
| haunt.last_way_out.key_dropped | Chìa đã rơi ở {area}. | The key has dropped in {area}. |
| haunt.last_way_out.door_waiting | Cửa chờ thêm người: cần {count} người ở lối vào. | The door waits for more of you: {count} must be at the entry. |
| haunt.last_way_out.bell_toll | Chuông cửa ngân. Ông Crane rời chỗ canh. | The gate bell tolls. Crane leaves his post. |
| haunt.last_way_out.win_heroes | Cánh cửa mở. Gió ngoài trời thổi vào. | The door opens. Cold night air floods in. |
| haunt.last_way_out.win_boss | Không ai ra khỏi cửa, và cửa lại khoá. | No one made it out, and the door locks again. |

## Câu hỏi mở
- Hệ số tốc độ người cầm chìa 0.75 có đủ để người cầm chìa thua Boss (tốc độ 3)? Cần biết tốc độ chạy cơ bản của người chơi (chưa có trong canon) rồi chỉnh.
- Cho phép giết Boss là đường thắng thứ hai, hay vô hiệu để buộc phải mở cửa? Hiện giữ cả hai.
- "Một nửa số người sống" tính cả hồn ma không? Hiện không.
- 8 phút [ĐẾM NGƯỢC] và 1 Shade mỗi 2 người cần thử thực tế.
- Có cần cho hồn ma một việc (ví dụ báo hiệu nhỏ ở cửa lớn) để tránh nhàm khi chết sớm? Hiện để trống.
