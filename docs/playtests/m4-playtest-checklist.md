# Chơi thử M4 — danh sách kiểm tra

Dùng file này trong buổi chơi thử. Chơi xong, chép sang `docs/playtests/<ngày chơi>-m4-playtest.md`, điền kết quả rồi commit (`docs: add M4 playtest notes`).

## Chuẩn bị

- 3–5 người, mỗi người một máy, đeo tai nghe có micro.
- Bản build M4 (Development), cài như M3:
  - Windows: `IndieGame-m4-windows.zip` → giải nén → chạy `IndieGame.exe`.
  - macOS: `IndieGame-m4-macos.zip` → giải nén → `xattr -dr com.apple.quarantine <đường dẫn>/IndieGame.app` rồi mở app.
- Phím:
  - WASD đi, Shift chạy, chuột nhìn.
  - **E** mở cửa và nhặt đồ, giữ **V** nói bộ đàm.
  - **Chuột trái** đánh (chỉ sau khi Haunt bắt đầu).
  - **Esc** nhả chuột.
  - **F9** giả lập mất/nhặt lại bộ đàm.
  - **F10** (chỉ máy host): bắt đầu Haunt ngay. Dùng khi ván kéo quá lâu, hoặc để chơi lại kịch bản còn lại.
- Haunt bắt đầu thế nào:
  - Mỗi lần có người nhặt điềm báo, game tung 4 viên xúc xắc (mặt 0, 0, 1, 1, 2, 3).
  - Tổng nhỏ hơn 2 × số điềm báo đã nhặt thì Haunt bắt đầu. Đến điềm báo thứ 4 thì chắc chắn bắt đầu.
- Kịch bản do game chọn ngẫu nhiên:
  - **Cơn đói trong tường**: cả nhóm cùng phe. Một con boss to màu đỏ sẫm xuất hiện ở phòng xa nhóm nhất. Giết được boss thì thắng; boss giết hết người thì thua.
  - **Nghi lễ nửa đêm**: một người là kẻ phản bội (thân màu đen); mỗi người còn lại kéo theo một bóng ma (Shade) sinh ra cạnh kẻ phản bội.
    - Người sống thắng khi phá đủ 3 dấu niêm (đĩa đỏ phát sáng giữa phòng; đứng trong đĩa để phá) hoặc giết được kẻ phản bội.
    - Kẻ phản bội thắng khi giết hết những người còn lại.
- Sau khi Haunt bắt đầu, lần nào bị mất chỉ số mà chỉ số đó rơi xuống mức 1 thì chết và thành hồn ma.
- Hồn ma bay xuyên tường, không mở cửa hay nhặt đồ được, và nói chuyện trên kênh riêng của hồn ma.

## Thông tin buổi chơi

| Mục | Ghi lại |
|---|---|
| Ngày, giờ | |
| Người chơi (máy, hệ điều hành, ngôn ngữ chọn) | |
| Ai làm host | |
| Mạng (cùng nhà / khác nhà) | |
| Số ván đã chơi, mỗi ván kịch bản nào, ai thắng | |

## Các mục kiểm tra

Ghi **Đạt / Không đạt** và ghi chú ngắn (lỗi gì, ai gặp).

### Bắt đầu Haunt (#23, #24)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 1 | Nhặt điềm báo → mọi người thấy dòng "Haunt: … (dưới n thì bắt đầu)" với cùng các mặt xúc xắc | |
| 2 | Haunt bắt đầu sau bao nhiêu điềm báo, sau bao nhiêu phút chơi (ghi cho từng ván) | |
| 3 | Khi Haunt bắt đầu: bảng lớn giữa màn hình hiện tên kịch bản, vai của mình và mục tiêu, tự ẩn sau khoảng 8 giây; dòng mục tiêu ngắn còn lại ở trên cùng | |
| 4 | Nghi lễ nửa đêm: kẻ phản bội thấy "Bạn là kẻ phản bội"; người khác thấy "Kẻ phản bội đã lộ mặt"; thân kẻ phản bội màu đen trên máy mọi người | |
| 5 | Mỗi phe hiểu mục tiêu của mình mà không cần hỏi lại | |

### Đánh nhau (#26)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 6 | Trước Haunt bấm chuột trái vào người khác → không ai mất máu | |
| 7 | Sau Haunt, đánh phe địch ở gần (khoảng 2 m, trước mặt) → bị đánh mất 1 Sức mạnh; thân chớp trắng trên máy mọi người; viền đỏ chỉ hiện ở máy người bị đánh | |
| 8 | Bấm liên tục cũng chỉ trúng khoảng 1 lần mỗi 0,7 giây; đứng xa hay đánh người cùng phe → không trúng | |
| 9 | Trúng/trượt có cảm giác công bằng không (có lúc tưởng trúng mà trượt, hoặc ngược lại?) | |

### Quái (#27, #28, #29)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 10 | Quái đuổi qua cửa và lên xuống cầu thang, không bị kẹt (ghi chỗ kẹt nếu có) | |
| 11 | Quái không đánh hồn ma; Shade không đánh kẻ phản bội | |
| 12 | Cơn đói trong tường: boss xuất hiện ở phòng xa nhóm; mọi người thấy "Cơn đói: n%" giảm khi boss bị đánh | |
| 13 | Boss bao lâu thì chết (hoặc bao lâu thì giết hết nhóm); quá mạnh hay quá yếu? | |
| 14 | Nghi lễ nửa đêm: Shade mới sinh ra có giết ngay người đứng gần kẻ phản bội không, có bất công không | |

### Hồn ma (#25)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 15 | Chết → thấy "Bạn đã chết. Giờ bạn là hồn ma."; người sống không còn thấy thân mình | |
| 16 | Hồn ma bay được (lên xuống, xuyên tường), không mở cửa, không nhặt đồ | |
| 17 | Hồn ma nói chuyện được với hồn ma khác ở bất kỳ đâu; người sống không nghe hồn ma | |
| 18 | Hồn ma vẫn nghe được người sống ở gần | |
| 19 | Người vào ván sau khi Haunt đã bắt đầu → thành hồn ma ngay | |

### Dấu niêm (#29)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 20 | Có 3 đĩa đỏ ở 3 phòng; mọi người thấy "Dấu niêm đã phá: n/3" | |
| 21 | Người sống đứng trong đĩa thấy "Đang phá dấu niêm: x%" tăng dần; đứng ra thì dừng, không mất phần đã phá | |
| 22 | Kẻ phản bội đứng trong đĩa → không phá được | |
| 23 | Phá xong: đĩa biến mất trên máy mọi người, số n tăng | |
| 24 | Thời gian phá (Hiểu biết 4 khoảng 6 giây) có hợp lý không, có quá nhanh/chậm khi bị đánh lén không | |

### Kết thúc ván (#28, #29)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 25 | Ván kết thúc đúng lúc: boss chết / cả nhóm chết / đủ 3 dấu niêm / kẻ phản bội chết / người sống chết hết | |
| 26 | Mọi người thấy bảng kết quả đúng phe thắng; chuột được nhả ra; quái đứng yên; không ai đánh được nữa | |
| 27 | Kẻ phản bội thoát game giữa Haunt → người còn lại thấy người sống thắng (có thể chờ tới khoảng 30 giây) | |
| 28 | Bấm "Về menu" → về menu chính. Người khác (không phải host) về menu thì host vẫn ở lại. Host về menu thì những người còn lại thấy gì (ghi lại) | |

### Ngôn ngữ

| # | Kiểm tra | Kết quả |
|---|---|---|
| 29 | Mọi chữ mới của M4 (bảng Haunt, mục tiêu, hồn ma, thanh máu boss, dấu niêm, bảng kết quả) đúng ngôn ngữ từng người chọn | |

## Cảm nhận

| Mục | Ghi lại |
|---|---|
| Ván dài bao lâu tới Haunt, Haunt kéo dài bao lâu; có quá dài/ngắn không | |
| Kịch bản nào vui hơn, vì sao | |
| Đánh nhau có đã tay không; thiếu gì (âm thanh, hiệu ứng, chỉ báo)? | |
| Làm hồn ma có chán không, có muốn làm gì thêm không | |
| Quái và boss có đáng sợ không | |
| Lỗi khác, crash, chỗ khó chịu | |

## Kết luận

- Mục không đạt → mở issue mới, ghi số issue vào đây.
- M4 đạt khi các mục 1, 3–4, 6–8, 10–12, 15–17, 19–23 và 25–29 đạt, hoặc mục không đạt đã có issue và không chặn M5. Các mục 2, 5, 9, 13, 14, 18 và 24 là cảm nhận, dùng để chỉnh cân bằng.
