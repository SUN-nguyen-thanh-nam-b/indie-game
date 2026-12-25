# the_lamplighter — Người thắp đèn / The Lamplighter

## Loại
- Có kẻ phản bội.
- Cách chọn: người đang giữ `black_candle` lúc Haunt bắt đầu (chỉ có một ngọn; Omen không nằm trong ô túi và không đưa/thả được).
  - Không ai cầm `black_candle`: người mở Omen làm Haunt nổ ra, nhận một `black_candle` [MỚI: cấp tự động] để có "dụng cụ" dập đèn.

## Kích hoạt ưu tiên
- Omen: `black_candle` ("burns without smoke or heat").
- Khu: `lamp_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Trước khi nhà bị khoá, có người đi thắp đèn mỗi tối. Đêm Nến Đen, ngọn nến đen của hội đã nói với nhà một điều: đèn nào tắt thì nhà "thức" thêm một chút. Mỗi khu chỉ còn một ngọn đèn nhỏ, và nó biết điều đó. Tối nay ai cầm ngọn nến đen là người đi dập từng ngọn đèn trong nhà.

## Phe người sống: mục tiêu
**Giữ đèn sáng cho tới khi chuông sáng ngân lên [ĐẾM NGƯỢC].**
- Chuông ngân từ `bell_room` đúng 10 phút (600 giây, đề xuất) sau khi Haunt bắt đầu. Người sống thắng nếu lúc đó còn ít nhất 1 người sống **và** số đèn tắt <= 7 trong 15 đèn.
- Người sống thắng ngay nếu kẻ phản bội chết.

## Phe phản bội hoặc boss: mục tiêu
**Dập đèn, để bóng đứng đầy trong nhà.** Mỗi đèn tắt thêm một Shade. Mục tiêu: để mọi người sống chết, hoặc để quá nhiều khu chìm vào tối.

## Thiết lập khi Haunt bắt đầu
- 15 ngọn đèn nhỏ, mỗi khu một ngọn (đèn mốc của khu), tất cả đang sáng. [MỚI: đèn có trạng thái sáng/tắt]
- Kẻ phản bội xuất hiện ở phòng haunt (xa người sống nhất), kèm 2 Shade.
- Không có Boss, không có seal.
- Đồng hồ [ĐẾM NGƯỢC] bắt đầu, báo nhắc ở còn 180 giây, 60 giây, 10 giây.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Đèn khu (15) | Có sẵn dạng vật trang trí; **trạng thái và tương tác [MỚI]** | Dập: đứng trong 2 m, giữ 3 giây (chỉ kẻ phản bội). Thắp lại: đứng trong 2 m, giữ 4 giây (chỉ người sống). |
| Shade | Có sẵn | 3 xúc xắc, tốc độ 3.5, tầm 1.8 m. Mỗi lần dập thành công sinh 1 Shade ở khu có đèn đó. |
| Trần Shade [MỚI] | Luật | Tổng Shade đang sống tối đa bằng số người chơi trừ 1 (tính cả 2 con lúc đầu); chạm trần thì dập đèn vẫn tính đèn tối, không sinh Shade. |
| `black_candle` | Có sẵn | Kẻ phản bội dùng để dập; người sống không cần. |
| `tonic`, `chamomile_tea` | Có sẵn | Gợi ý: để vài cái gần `lamp_room` và `bell_room` làm điểm nghỉ. |

## Luật thắng/thua
Host kiểm tra theo thứ tự này mỗi tick:
1. Kẻ phản bội chết: **người sống thắng**.
2. Mọi người sống đã chết: **kẻ phản bội thắng**.
3. Số đèn tắt >= 12 (trên 15): **kẻ phản bội thắng** ngay (nhà đã chìm).
4. Đến lúc chuông ngân (600 giây): nếu còn ít nhất 1 người sống và đèn tắt <= 7, **người sống thắng**; nếu đèn tắt >= 8, **kẻ phản bội thắng**.
- Cùng lúc: kẻ phản bội chết đúng tick người cuối chết thì người sống thắng (mục 1 đứng trước mục 2).
- Đèn vừa được thắp lại: không sinh lại Shade, không xoá Shade đã sinh. Đèn có thể bị dập lại; mỗi lần dập thành công lại sinh Shade (theo trần).
- Không có bế tắc: có đồng hồ cứng 600 giây và điều kiện đếm đèn.

## Nhịp diễn biến
1. **Mở màn:** 15 ngọn đèn nhỏ, kẻ phản bội ở xa, 2 Shade bên cạnh. Một thông báo khi có đèn tắt đầu tiên.
2. **Leo thang:** đèn tắt dần, khu chìm vào tối. Người sống chia ra, mỗi người giữ một vùng. Shade nhiều lên.
3. **Khủng hoảng:** còn 180 giây, chuông báo. Đèn tắt gần ngưỡng 8; bất kỳ ai ngã xuống cũng có thể làm đảo thế trận.
4. **Kết:** chuông sáng ngân từ `bell_room`, hoặc cả nhà tối hẳn.

## Vai trò của voice/bộ đàm và đèn pin
- Mỗi đèn tắt có thông báo "đèn ở {area} đã tắt" cho tất cả; người sống phải dùng bộ đàm để chia khu thắp lại, mà kẻ phản bội nghe lén, nên nói "tôi đi khu X" là báo luôn cho kẻ phản bội biết khu nào sẽ được thắp.
- Đèn pin: khu tối không còn mốc; người sống phải bật đèn để định hướng và thắp lại, vệt đèn lộ vị trí cho Shade và cho kẻ phản bội.
- Voice gần: người sống đứng thành cụm trong khu còn sáng thì an toàn hơn, nhưng cụm thì không thắp được nhiều đèn.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau. Hồn ma thấy số đèn sáng/tắt, nhưng không báo được cho người sống. Không thêm hành động.

## Chi phí làm
**Thêm nhỏ** (đầu trên, 4 thứ nhỏ). Danh sách mới:
1. Đèn khu có trạng thái sáng/tắt, hai tương tác giữ (dập, thắp).
2. Sinh Shade khi một đèn bị dập, với trần theo số người sống.
3. Đồng hồ 600 giây có báo nhắc, và điều kiện thắng đếm số đèn tắt.
4. Cấp `black_candle` cho người mở Omen khi không ai cầm.
Không có Boss nên không đụng giới hạn "một Boss". Thắng "giết kẻ phản bội" dùng kiểm tra hiện có.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.the_lamplighter.title | Người thắp đèn | The Lamplighter |
| haunt.the_lamplighter.hero_goal | Thắp lại đèn và sống tới tiếng chuông sáng. Không để quá 7 đèn tắt. | Relight the lamps and live to the dawn bell. Keep 7 or fewer dark. |
| haunt.the_lamplighter.traitor_goal | Dập từng ngọn đèn. Mỗi ngọn tắt, một cái bóng bước ra. | Snuff every lamp. For each one that dies, a shadow steps out. |
| haunt.the_lamplighter.lamp_out | Một ngọn đèn vừa tắt. Còn {count} đèn sáng. | A lamp just went out. {count} lamps still lit. |
| haunt.the_lamplighter.lamp_lit | {player} thắp lại đèn ở {area}. | {player} relit the lamp in {area}. |
| haunt.the_lamplighter.bell_warning | Chuông sáng sắp ngân. Còn {seconds} giây. | The dawn bell is near. {seconds} seconds left. |
| haunt.the_lamplighter.win_heroes | Chuông ngân. Đèn còn sáng. Nhà chậm lại. | The bell tolls. The lamps still burn. The house slows. |
| haunt.the_lamplighter.win_traitor | Quá nhiều đèn đã tắt. Cả nhà thức dậy. | Too many lamps have died. The whole house wakes. |

## Quyết định đã chốt (2026-12-24)
- Giữ kịch bản này cùng `count_in_the_dark`: một bên giữ đèn (giành lãnh thổ), một bên trốn tìm.
- Trần Shade: tổng Shade đang sống tối đa bằng số người chơi trừ 1, tính cả 2 con lúc đầu.
- Kẻ phản bội được Might +2 khi lộ mặt. Giết kẻ phản bội vẫn là người sống thắng ngay.
- Thông báo đèn tắt không nói khu: "Một ngọn đèn vừa tắt. Còn {count} đèn sáng." Người sống tự tìm khu tối; hồn ma chỉ đường bằng tín hiệu hiện hình (issue #84).
- Cần thêm một ngọn đèn nhỏ cho mỗi khu (game hiện chỉ có 5 đèn mốc ở `hall`, `kitchen`, `chapel`, `library`, `bedroom`), có trạng thái sáng/tắt.
- Một bộ ngưỡng cho mọi cỡ nhóm (10 phút, 7/8 đèn, 12 đèn thua ngay); chỉnh khi chơi thử.
- Chuông ngân mà có từ 8 đèn tắt thì kẻ phản bội thắng.
- Không thêm luật đèn sáng làm Shade chậm.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- Mỗi khu đã mở lúc Haunt bắt đầu có một đèn. Khu mở sau đó không có đèn.
- Mốc thắng thua tính theo số đèn: chuông ngân mà không quá nửa số đèn tắt thì người sống thắng; tắt tới 80% (làm tròn lên) thì thua ngay. Với 15 đèn là 7 và 12.
- Đứng cạnh đèn là tắt (3 giây) hoặc thắp (4 giây), không cần giữ nút. Bước ra xa thì tính lại từ đầu; bị đánh trúng thì không.
- Không tự phát thêm `black_candle`.
- Thông báo thắp đèn chỉ nêu khu, không nêu tên người thắp.

## Câu hỏi mở
- Các con số chỉnh sau khi chơi thử.
