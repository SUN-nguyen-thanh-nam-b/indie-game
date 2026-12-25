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
**Hạ người thừa kế 3 lần trước khi họ xong lệnh thứ ba.**
- Người sống thấy danh sách 4 khu, trong đó 3 khu là thật. Xong lệnh nào thì khu đó bị gạch đi.
- Đoán khu kế tiếp để tới chặn; đánh trúng người thừa kế lúc đang làm lễ thì 10 giây tính lại từ đầu.

## Phe phản bội hoặc boss: mục tiêu
**Làm xong ba lệnh theo thứ tự.** Người thừa kế chỉ thấy khu của lệnh đang làm, không thấy lệnh sau và không biết kết quả. Shade giúp họ như bản năng của căn nhà.

## Thiết lập khi Haunt bắt đầu
- Kẻ phản bội hiện ngay là "người mặc đen", xuất hiện tại phòng haunt (xa người sống nhất).
- Shade: 1 cho mỗi 2 người sống, làm tròn lên.
- Không Boss, không seal.
- Host chọn 4 khu đã mở, lấy 3 khu làm lệnh theo thứ tự ngẫu nhiên. Người sống thấy cả 4 khu; kẻ phản bội chỉ nhận lệnh 1.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Kẻ phản bội | Có sẵn | Might +2 khi lộ mặt. Hai lần chết đầu thì sống lại sau 15 giây ở khu xa người sống nhất |
| Shade | Có sẵn (máu 3, 3 xúc xắc, tốc độ 3.5) | Theo phe kẻ phản bội; bị hạ thì không trở lại |
| Chuỗi 3 lệnh riêng tư | [MỚI] | Chỉ gửi cho kẻ phản bội, mỗi lần một lệnh, bằng id lệnh |
| Làm lễ | [MỚI] | Cả ba lệnh dùng chung: đứng làm lễ 10 giây ở khu được chỉ, chỉ khác lời dẫn |
| Danh sách 4 khu | [MỚI] | Người sống thấy; khu nào xong thì bị gạch |
| Số đếm | [MỚI] | "Lệnh: x/3" và "Đã hạ: x/3", mọi người đều thấy |

## Luật thắng/thua
- Người sống thắng khi: kẻ phản bội bị hạ lần thứ ba.
- Kẻ phản bội thắng khi: hoàn thành lệnh 3, HOẶC số người sống (không tính kẻ phản bội) bằng 0.
- Lệnh theo thứ tự host đã chọn. Kẻ phản bội chết thì lệnh đang làm về 0 giây, lệnh đã xong giữ nguyên.
- Cùng lúc: kẻ phản bội bị hạ lần thứ ba trong cùng tick lệnh 3 xong thì người sống thắng. Host xử lý cái chết trước.
- Hoà: không có. Kẻ phản bội đứng yên không làm gì cũng không thắng, nhưng người sống có thể tìm và đánh.

## Nhịp diễn biến
1. **Mở màn:** người mặc đen bước đi như mộng du. Cả nhóm hỏi nhau họ đang làm gì.
2. **Leo thang:** lệnh 1 xong, một khu trong danh sách bị gạch. Nhóm đoán khu kế tiếp và chia người canh.
3. **Khủng hoảng:** lệnh 2 xong, chỉ còn 2 khu để đoán. Người thừa kế vừa bị hạ sẽ trở lại sau 15 giây ở nơi xa.
4. **Kết:** lệnh cuối hoàn thành, hoặc người thừa kế gục xuống lần thứ ba.

## Vai trò của voice/bộ đàm và đèn pin
- Kẻ phản bội nghe lén bộ đàm; người sống phải bàn đoán mục tiêu bằng voice gần, nhưng tách nhóm để chặn thì cần bộ đàm. Đây là đánh đổi chính.
- Người thừa kế không biết danh sách 4 khu, nên người sống lỡ nói tên khu trên bộ đàm là để lộ nơi mình canh.
- Đèn pin: vệt đèn bị thấy từ xa. Người sống có thể tắt đèn phục kích ở khu mình đoán.

## Hồn ma làm gì
Nghe người sống, nói với nhau, bám theo người thừa kế, và dùng tín hiệu hiện hình (issue #84).

## Chi phí làm
**Thêm nhỏ.**
- [MỚI] Chọn 4 khu, giao 3 lệnh lần lượt; chỉ người thừa kế nhận khu đang làm, chỉ người sống nhận danh sách.
- [MỚI] Đếm số lần hạ và cho sống lại sau 15 giây (dùng lại cơ chế trở lại của `count_in_the_dark`).
- [MỚI] Làm lễ 10 giây (gần cơ chế ru nôi của `nannys_lullaby`).
- Dùng sẵn: chọn kẻ phản bội theo người mở Omen, Shade, điều kiện "mọi người sống chết".

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.the_unwitting_heir.title | Người thừa kế mù tịt | The Unwitting Heir |
| haunt.the_unwitting_heir.hero_goal | Đoán nơi người thừa kế sắp tới. Hạ họ ba lần trước khi xong lệnh thứ ba. | Guess where the heir goes next. Bring them down three times before the third order is done. |
| haunt.the_unwitting_heir.traitor_goal | Căn nhà sẽ nói từng lệnh. Làm theo, đừng hỏi vì sao. | The house will speak one order at a time. Obey, and ask nothing. |
| haunt.the_unwitting_heir.order_1 | Tới {area} và gọi tên ngôi nhà. | Go to {area} and speak the name of the house. |
| haunt.the_unwitting_heir.order_2 | Đứng ở {area} cho tới khi ngôi nhà cho phép đi. | Stand in {area} until the house lets you go. |
| haunt.the_unwitting_heir.order_3 | Thắp ngọn nến ở {area}. Đừng rời nó. | Light the candle in {area}. Do not leave it. |
| haunt.the_unwitting_heir.step_done | Người thừa kế đã xong lệnh {count}/3 ở {area}. | The heir has finished order {count}/3 in {area}. |
| haunt.the_unwitting_heir.heir_down | Người thừa kế đã ngã {count}/3 lần. Căn nhà đang gọi họ dậy. | The heir has fallen {count}/3 times. The house is calling them back. |
| haunt.the_unwitting_heir.win_heroes | Người thừa kế ngã xuống, và căn nhà mất người nó chọn. | The heir falls, and the house loses the one it chose. |
| haunt.the_unwitting_heir.win_traitor | Ngọn nến cháy. Căn nhà đã có chủ mới. | The candle burns. The house has a new master. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

- **Hạ 3 lần:** người sống thắng khi hạ người thừa kế lần thứ ba. Hai lần đầu, người thừa kế sống lại sau 15 giây ở khu xa người sống nhất.
- **Ba lệnh chung một luật:** tới khu được chỉ và đứng làm lễ 10 giây, chỉ khác lời dẫn. Bỏ lệnh mang vật và ba chuỗi cố định; host chọn từ các khu đã mở.
- **Danh sách 4 khu:** người sống thấy 4 khu, 3 khu là thật; xong lệnh nào thì khu đó bị gạch. Người thừa kế chỉ thấy khu của lệnh đang làm.
- Bị đánh trúng khi làm lễ thì 10 giây tính lại từ đầu; lệnh đã xong giữ nguyên.
- Might +2 khi lộ mặt, như `midnight_rite` và `nannys_lullaby`.
- Shade: 1 con cho mỗi 2 người sống (làm tròn lên), không trở lại sau khi bị hạ.
- Hiện "Lệnh: x/3" và "Đã hạ: x/3" cho mọi người.
- Hồn ma dùng tín hiệu hiện hình (issue #84).
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- Kẻ phản bội là người mở Omen. Nếu người đó không còn trong trận thì lấy người có Knowledge thấp nhất.
- Lễ tính lại từ đầu khi bị đánh trúng, bước ra xa quá 2 m hoặc bị hạ.
- Người sống thấy 4 khu và dấu trên sàn ở từng khu; khu đã xong bị gạch và mất dấu. Người thừa kế chỉ thấy lệnh và dấu của khu đang làm.
- Thứ tự lệnh chỉ gửi cho máy của người thừa kế, và danh sách 4 khu được xáo riêng nên không lộ thứ tự.
- Người thừa kế thoát trận thì người sống thắng.
- Dòng trạng thái và dòng thông báo giờ xếp trong cùng một cột, vì danh sách 4 khu dài làm chúng đè lên nhau.

## Câu hỏi mở
- Mốc 3 lần hạ, 15 giây, 10 giây và 4 khu là số khởi đầu; chỉnh sau khi chơi thử.
