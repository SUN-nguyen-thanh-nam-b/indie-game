# Chơi thử M1 — danh sách kiểm tra

Dùng file này trong buổi chơi thử. Chơi xong, chép sang `docs/playtests/<ngày chơi>-m1-playtest.md`, điền kết quả rồi commit (`docs: add M1 playtest notes`).

## Chuẩn bị

- 3–5 người, mỗi người một máy, **ai cũng đeo tai nghe có micro** (không có micro thì chỉ nghe được, HUD báo "Voice không khả dụng").
- Bản build M1 (Development):
  - Windows: `IndieGame-m1-windows.zip` → giải nén → chạy `IndieGame.exe`. Nếu Windows hỏi SmartScreen: *More info → Run anyway*. Nếu tường lửa hỏi: cho phép.
  - macOS (cả Intel lẫn Apple Silicon): `IndieGame-m1-macos.zip` → giải nén → mở Terminal chạy `xattr -dr com.apple.quarantine <đường dẫn>/IndieGame.app` rồi mở app. Lần đầu macOS hỏi quyền micro: chọn cho phép.
- Phím: WASD đi, Shift chạy, chuột nhìn, giữ **V** nói bộ đàm, **Esc** nhả chuột, click để khóa chuột lại, **F9** giả lập mất/nhặt lại bộ đàm (chỉ có trong bản Development).
- Một người bấm **Tạo phòng** rồi đọc mã phòng (góc trên bên phải) cho mọi người; người khác nhập mã rồi bấm **Vào phòng**.

## Thông tin buổi chơi

| Mục | Ghi lại |
|---|---|
| Ngày, giờ | |
| Người chơi (máy, hệ điều hành, ngôn ngữ chọn) | |
| Ai làm host | |
| Mạng (cùng nhà / khác nhà) | |

## Các mục kiểm tra

Ghi **Đạt / Không đạt** và ghi chú ngắn (lỗi gì, ai gặp).

### Phòng (#3)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 1 | Host tạo phòng, thấy mã phòng | |
| 2 | Mọi người vào được bằng mã, kể cả gõ chữ thường hoặc thừa dấu cách | |
| 3 | Nhập sai mã → báo lỗi, vẫn ở menu | |
| 4 | Host thoát → mọi người về menu, thấy "Host đã thoát." / "The host has left." | |

### Ngôn ngữ (#2)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 5 | Đổi ngôn ngữ ở menu → mọi chữ trên menu và HUD đúng ngôn ngữ | |
| 6 | Hai người chọn hai ngôn ngữ khác nhau vẫn vào chung phòng, chơi bình thường | |
| 7 | Tắt game mở lại → vẫn giữ ngôn ngữ đã chọn | |

### Di chuyển (#4)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 8 | Thấy người khác di chuyển mượt, không giật | |
| 9 | Chuột chỉ xoay camera của mình | |
| 10 | Không ai đi xuyên tường | |

### Voice nói gần (#5)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 11 | Cùng phòng nghe rõ | |
| 12 | Phòng bên cạnh nghe nhỏ hơn | |
| 13 | Cách hai phòng không nghe | |
| 14 | Tiếng có lệch trái/phải đúng hướng người nói | |

### Bộ đàm (#6) — đứng cách nhau từ ba phòng trở lên

| # | Kiểm tra | Kết quả |
|---|---|---|
| 15 | Giữ V → người kia nghe; thả V → không nghe | |
| 16 | Bấm F9 (mất bộ đàm) → HUD báo mất; giữ V cũng không ai nghe | |
| 17 | Mất bộ đàm, đi lại gần → nghe bằng voice nói gần | |
| 18 | Đang giữ V mà bấm F9 → người kia ngừng nghe ngay | |

## Cảm nhận

| Mục | Ghi lại |
|---|---|
| Độ trễ voice (ước lượng, ví dụ "gần như tức thì" / "khoảng nửa giây") | |
| Khoảng cách nghe có hợp lý không (xa quá / gần quá) | |
| Đề xuất chỉnh `VoiceSettings` (nghe xa 14 m, nghe rõ 3 m, độ giảm 1.0) | |
| Lỗi khác, crash, chỗ khó chịu | |

## Kết luận

- Mục không đạt → mở issue mới, ghi số issue vào đây.
- M1 đạt khi các mục 1–18 đạt, hoặc mục không đạt đã có issue và không chặn M2.
