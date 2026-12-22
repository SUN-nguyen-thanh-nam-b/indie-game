# the_unwitting_heir — Người thừa kế mù tịt / The Unwitting Heir

## Loại
- Có kẻ phản bội.
- Cách chọn: người mở Omen làm Haunt nổ ra. Nếu người đó đã chết hoặc rời trận (chưa thể xảy ra vì chưa có Haunt), không cần luật dự phòng khác. Nếu host không xác định được người mở thì chọn người có Knowledge thấp nhất; hoà thì chọn ngẫu nhiên do host.

## Kích hoạt ưu tiên
- Omen: `rusted_key`. (`old_map` là Item, không phải Omen; chỉ hợp về bối cảnh.)
- Khu: `study` hoặc `map_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Augustin Wexley vẽ bản đồ những căn phòng chưa tồn tại, rồi xây chúng. Ông luôn tin ngôi nhà cần một người thừa kế biết cách giữ nó. Căn nhà chọn một người trong nhóm, và nói với người đó từng lệnh một, như thể sợ nói hết một lần sẽ bị từ chối. Người được chọn không biết mình đang làm gì. Họ chỉ biết mỗi lệnh đều có cảm giác đúng, như đã làm từ lâu. Những người còn lại phải đoán mục đích trước khi đến lệnh cuối.

## Phe người sống: mục tiêu
**Giết người thừa kế (kẻ phản bội) trước khi họ hoàn thành lệnh thứ ba.**
- Mỗi khi kẻ phản bội xong một lệnh, cả nhóm được báo loại lệnh và nơi xảy ra. Từ đó đoán lệnh kế tiếp.
- Cũng có thể ngăn lệnh 3 bằng cách ép kẻ phản bội rời vòng 2 m khi đang thắp.

## Phe phản bội hoặc boss: mục tiêu
**Làm xong ba lệnh theo thứ tự rồi thắp ngọn nến cuối.** Người thừa kế chỉ được thấy lệnh đang làm, không thấy lệnh sau và không biết kết quả. Shade giúp họ như bản năng của căn nhà.

## Thiết lập khi Haunt bắt đầu
- Kẻ phản bội hiện ngay là "người mặc đen", xuất hiện tại phòng haunt (xa người sống nhất).
- Shade: 1 cho mỗi 2 người sống, làm tròn lên.
- Không Boss, không seal.
- Host chọn ngẫu nhiên một "chuỗi lệnh" từ danh sách cố định (xem dưới) và chỉ gửi lệnh 1 cho kẻ phản bội.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Kẻ phản bội | Có sẵn | Người chơi bình thường |
| Shade | Có sẵn (máu 3, sát thương 1, tốc độ 3.5) | Theo phe kẻ phản bội |
| Chuỗi 3 lệnh riêng tư | [MỚI] | Chỉ gửi cho kẻ phản bội, mỗi lần một lệnh, bằng id lệnh |
| Điểm "thắp nến" ở lệnh 3 | [MỚI] | Vật tương tác ở phòng đích, giữ 10 s trong 2 m |
| Thông báo hoàn thành lệnh cho mọi người | [MỚI] | Gửi loại lệnh và area id |

**Chuỗi lệnh (mẫu, 3 chuỗi cố định, host chọn 1):**
| Chuỗi | Lệnh 1: mang | Lệnh 2: đứng | Lệnh 3: thắp |
|---|---|---|---|
| A | Mang `old_map` tới `map_room` | Đứng 15 s ở `portrait_room` | Thắp nến ở phòng haunt |
| B | Mang `rusted_key` tới `safe_room` | Đứng 15 s ở `study` | Thắp nến ở phòng haunt |
| C | Mang `bone_whistle` tới `bell_room` | Đứng 15 s ở `servants_room` | Thắp nến ở phòng haunt |

Lệnh 1 chỉ ra được nếu vật đó chưa nằm trong tay một người sống khác; nếu đã nằm trong tay người sống, host chọn chuỗi khác từ đầu. Vật chỉ cần ở trong tay kẻ phản bội lúc đến nơi (`old_map` trong túi; `rusted_key`, `bone_whistle` là Omen, không chiếm ô túi). Game chưa có đưa/thả đồ, nên vật không bị đoạt giữa đường.

## Luật thắng/thua
- Người sống thắng khi: kẻ phản bội chết.
- Kẻ phản bội thắng khi: hoàn thành lệnh 3 (giữ nến đủ 10 s trong 2 m), HOẶC số người sống (không tính kẻ phản bội) bằng 0.
- Lệnh theo thứ tự cố định; làm sai thứ tự không tính.
- Cùng lúc: kẻ phản bội chết trong cùng tick nến thứ 3 thành thì người sống thắng. Host xử lý cái chết trước.
- Hoà: không có. Kẻ phản bội đứng yên không làm gì cũng không thắng, nhưng người sống có thể tìm và đánh.

## Nhịp diễn biến
1. **Mở màn:** người mặc đen bước đi như mộng du. Cả nhóm hỏi nhau họ đang làm gì.
2. **Leo thang:** lệnh 1 xong, thông báo "mang vật tới {area}". Nhóm bắt đầu đoán, và lập luận bằng bản đồ.
3. **Khủng hoảng:** lệnh 2 xong. Đã rõ: mang, đứng, và có nến. Ai đoán sai thì lệnh 3 đã gần.
4. **Kết:** nến cuối bốc cháy hoặc người thừa kế gục xuống.

## Vai trò của voice/bộ đàm và đèn pin
- Kẻ phản bội nghe lén bộ đàm; người sống phải bàn đoán mục tiêu bằng voice gần, nhưng tách nhóm để chặn thì cần bộ đàm. Đây là đánh đổi chính.
- Nói to "nó sắp tới phòng haunt" cho cả kẻ phản bội nghe cũng là cách ép nó đổi đường, vì nó không biết mình đang đi đâu.
- Đèn pin: người thắp nến cần ánh sáng nhỏ, nhưng vệt đèn bị thấy từ xa. Người sống có thể tắt đèn phục kích ở phòng haunt.

## Hồn ma làm gì
Theo canon: nghe người sống (kể cả kẻ phản bội), nói với nhau. Hồn ma bám theo kẻ phản bội, thấy hết bước đi và có thể đoán lệnh, nhưng không báo được cho người sống. Đây là nỗi bứt rứt cố ý, không thêm luật mới.

## Chi phí làm
**Cần hệ thống mới.**
- [MỚI] Chuỗi nhiệm vụ riêng tư gửi từng bước cho một người, kèm giao diện nhận lệnh.
- [MỚI] Ba kiểu lệnh (mang vật tới khu, đứng ở khu, thắp nến) và việc host kiểm tra từng cái.
- [MỚI] Thông báo công khai khi xong lệnh.
- Dùng sẵn: chọn kẻ phản bội theo người mở Omen, Shade, win check "kẻ phản bội chết" và "mọi người sống chết".

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.the_unwitting_heir.title | Người thừa kế mù tịt | The Unwitting Heir |
| haunt.the_unwitting_heir.hero_goal | Đoán lệnh kế tiếp và hạ người thừa kế trước lệnh thứ ba. | Guess the next order and stop the heir before the third. |
| haunt.the_unwitting_heir.traitor_goal | Căn nhà sẽ nói từng lệnh. Làm theo, đừng hỏi vì sao. | The house will speak one order at a time. Obey, and ask nothing. |
| haunt.the_unwitting_heir.order_1 | Mang {item} tới {area}. | Bring the {item} to {area}. |
| haunt.the_unwitting_heir.order_2 | Đứng yên ở {area} cho tới khi ngôi nhà cho phép đi. | Stand still in {area} until the house lets you go. |
| haunt.the_unwitting_heir.order_3 | Thắp ngọn nến ở {area}. Đừng rời nó. | Light the candle in {area}. Do not leave it. |
| haunt.the_unwitting_heir.step_done | Người thừa kế đã xong lệnh {count}/3 ở {area}. | The heir has finished order {count}/3 in {area}. |
| haunt.the_unwitting_heir.win_heroes | Người thừa kế ngã xuống, và căn nhà mất người nó chọn. | The heir falls, and the house loses the one it chose. |
| haunt.the_unwitting_heir.win_traitor | Ngọn nến cháy. Căn nhà đã có chủ mới. | The candle burns. The house has a new master. |

## Câu hỏi mở
- Số giây đứng ở lệnh 2 (15) và thắp ở lệnh 3 (10) cần playtest.
- Người sống nên biết trước ba loại lệnh (mang, đứng, thắp), hay chỉ biết sau khi lệnh 1 xong? Hiện: biết ngay từ đầu để có thể đoán.
- Nếu muốn giảm chi phí: có thể rút còn 2 lệnh và không cần UI riêng (báo bằng văn bản đặt ở màn hình), thành Thêm nhỏ.
- Chuỗi A/B/C hiện đủ 3 để thử; có thể thêm chuỗi mới sau mà không đổi luật.
- Cần Omen thật cho kịch bản này không, hay chọn kẻ phản bội theo người mở Omen bất kỳ như đã ghi?
