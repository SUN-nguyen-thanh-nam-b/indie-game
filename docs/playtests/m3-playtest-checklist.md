# Chơi thử M3 — danh sách kiểm tra

Dùng file này trong buổi chơi thử. Chơi xong, chép sang `docs/playtests/<ngày chơi>-m3-playtest.md`, điền kết quả rồi commit (`docs: add M3 playtest notes`).

## Chuẩn bị

- 3–5 người, mỗi người một máy, đeo tai nghe có micro.
- Bản build M3 (Development), cài như M2:
  - Windows: `IndieGame-m3-windows.zip` → giải nén → chạy `IndieGame.exe`.
  - macOS: `IndieGame-m3-macos.zip` → giải nén → `xattr -dr com.apple.quarantine <đường dẫn>/IndieGame.app` rồi mở app.
- Phím: WASD đi, Shift chạy, chuột nhìn, **E** mở cửa và nhặt đồ, giữ **V** nói bộ đàm, **Esc** nhả chuột, **F9** giả lập mất/nhặt lại bộ đàm.
- Mỗi người bắt đầu với 4 chỉ số ở mức 4 (góc dưới bên phải): Sức mạnh, Tốc độ, Tinh thần, Hiểu biết. Mức thấp nhất là 1, cao nhất là 8. Mất quá mức 1 thì phần mất thêm hiện thành số đỏ trong ngoặc, ví dụ "Sức mạnh 1 (−2)"; lần tăng sau trả phần đó trước.
- Trong 12 phòng bốc có:
  - 4 phòng có **sự kiện**: người đầu tiên bước vào gặp một thẻ, có thể phải tung xúc xắc. Mỗi phòng chỉ có sự kiện một lần.
  - 4 phòng có **đồ vật** (khối vàng giữa phòng) và 4 phòng có **điềm báo** (quả cầu tím phát sáng). Nhìn vào, bấm E để nhặt; đồ có tác dụng ngay.
- Xúc xắc mỗi viên có 6 mặt **0, 0, 1, 1, 2, 3**. Số viên bằng mức của chỉ số mà thẻ yêu cầu.

## Thông tin buổi chơi

| Mục | Ghi lại |
|---|---|
| Ngày, giờ | |
| Người chơi (máy, hệ điều hành, ngôn ngữ chọn) | |
| Ai làm host | |
| Mạng (cùng nhà / khác nhà) | |

## Các mục kiểm tra

Ghi **Đạt / Không đạt** và ghi chú ngắn (lỗi gì, ai gặp).

### Sự kiện khi bước vào phòng (#19)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 1 | Bước vào phòng có sự kiện → bảng thẻ hiện ở giữa phía trên màn hình: tên, mô tả, dòng xúc xắc quay khoảng 1 giây rồi dừng, câu kết quả, hiệu ứng | |
| 2 | Số viên xúc xắc bằng mức chỉ số ghi trên dòng xúc xắc; tổng cộng đúng | |
| 3 | Chỉ số ở góc dưới bên phải đổi đúng như dòng hiệu ứng | |
| 4 | Người thứ hai bước vào cùng phòng (kể cả gần như cùng lúc) → không gặp gì | |
| 5 | Vẫn đi lại được khi bảng thẻ đang hiện; bảng tự ẩn sau khoảng 7 giây | |
| 6 | Mỗi người thấy chữ trên thẻ đúng ngôn ngữ mình chọn | |

### Chỉ số (#18)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 7 | Chỉ số của người khác đổi thì HUD của mình không đổi | |
| 8 | Nếu có người bị mất chỉ số khi đang ở mức 1 → hiện số đỏ "(−n)"; lần tăng sau trả số đỏ trước (có thể không gặp trong một ván, ghi "Không gặp") | |
| 9 | Ai có Tốc độ khác nhau thì giữ Shift chạy nhanh/chậm khác nhau thấy rõ (Tốc độ 1: 4,25 m/s; 4: 5 m/s; 8: 6 m/s) | |

### Đồ vật và điềm báo (#20)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 10 | Nhìn đồ vật/điềm báo ở gần → "E: Nhặt lên" / "E: Pick up"; bấm E → bảng thẻ hiện, chỉ số đổi, vật biến mất trên máy mọi người | |
| 11 | Nhặt điềm báo → góc trên bên trái mọi người hiện "Điềm báo: n" / "Omens: n", n tăng đúng | |
| 12 | Hai người cùng bấm E vào một vật → chỉ một người nhận | |
| 13 | Người vào sau (hoặc vào lại) → thấy đúng các vật còn trên sàn và đúng số điềm báo | |
| 14 | Cửa vẫn mở bằng E như M2; cửa khóa vẫn báo "Cửa không mở được" | |

### Bộ đàm (#19, #20)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 15 | Gặp "Tiếng rè chói tai" và tung thấp → mất bộ đàm, HUD báo "Mất bộ đàm", giữ V không nói qua bộ đàm được | |
| 16 | Còn bộ đàm mà nhìn "Bộ đàm dự phòng" → "Bạn đã có bộ đàm", bấm E không có gì | |
| 17 | Đã mất bộ đàm thì nhặt được "Bộ đàm dự phòng" → HUD báo có lại, giữ V nói người ở xa nghe được | |

## Cảm nhận

| Mục | Ghi lại |
|---|---|
| Xúc xắc: ngưỡng của các thẻ quá dễ hay quá khó (thường tung được bao nhiêu với 4 viên?) | |
| Thẻ có đủ rùng rợn không, câu chữ có chỗ nào khó hiểu | |
| Bảng thẻ có che tầm nhìn, hiện lâu/ngắn quá không | |
| Đồ vật và điềm báo có dễ thấy không, có ai bỏ sót | |
| Tốc độ chạy theo chỉ số có tạo khác biệt đáng kể không | |
| Lỗi khác, crash, chỗ khó chịu | |

## Kết luận

- Mục không đạt → mở issue mới, ghi số issue vào đây.
- M3 đạt khi các mục 1–7 và 9–17 đạt, hoặc mục không đạt đã có issue và không chặn M4. Mục 8 tùy ván có gặp hay không.
