# Chơi thử M2 — danh sách kiểm tra

Dùng file này trong buổi chơi thử. Chơi xong, chép sang `docs/playtests/<ngày chơi>-m2-playtest.md`, điền kết quả rồi commit (`docs: add M2 playtest notes`).

## Chuẩn bị

- 3–5 người, mỗi người một máy, đeo tai nghe có micro.
- Bản build M2 (Development), cài như M1:
  - Windows: `IndieGame-m2-windows.zip` → giải nén → chạy `IndieGame.exe`.
  - macOS: `IndieGame-m2-macos.zip` → giải nén → `xattr -dr com.apple.quarantine <đường dẫn>/IndieGame.app` rồi mở app.
- Phím: WASD đi, Shift chạy, chuột nhìn, **E** mở cửa, giữ **V** nói bộ đàm, **Esc** nhả chuột, **F9** giả lập mất/nhặt lại bộ đàm.
- Căn nhà bắt đầu với 3 phòng: sảnh (nơi mọi người xuất hiện), phòng cầu thang ở phía Bắc sảnh, và phòng trên đầu cầu thang ở tầng trên. Có thêm 12 phòng bốc ngẫu nhiên khi mở cửa.
- Người bị văng game cần chờ khoảng **30 giây** (host mới nhận ra là mất kết nối) rồi mới vào lại được bằng mã cũ.

## Thông tin buổi chơi

| Mục | Ghi lại |
|---|---|
| Ngày, giờ | |
| Người chơi (máy, hệ điều hành, ngôn ngữ chọn) | |
| Ai làm host | |
| Mạng (cùng nhà / khác nhà) | |

## Các mục kiểm tra

Ghi **Đạt / Không đạt** và ghi chú ngắn (lỗi gì, ai gặp).

### Mở cửa (#12)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 1 | Nhìn cửa gỗ chưa mở (đứng gần, khoảng 2 m) → hiện "E: Mở cửa" / "E: Open door" đúng ngôn ngữ của từng người | |
| 2 | Bấm E → cửa mở, phía sau có một phòng mới, đi qua được | |
| 3 | Quay đi chỗ khác hoặc lùi xa → dòng nhắc biến mất | |
| 4 | Cửa tối màu → hiện "Cửa không mở được" / "The door won't open"; bấm E không có gì xảy ra | |

### Căn nhà chung (#11)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 5 | Một người mở cửa → mọi người thấy cùng phòng mới ở cùng chỗ (hỏi nhau màu sàn, hướng cửa) | |
| 6 | Hai người đứng ở hai cửa khác nhau cùng dẫn vào một chỗ trống, đếm 1-2-3 cùng bấm E → chỉ một phòng mới, không có hai phòng chồng lên nhau | |
| 7 | Mở 4–5 phòng, rồi một người mới vào phòng (hoặc người chưa vào lần nào) → thấy đúng căn nhà, cửa nào mở/khóa giống mọi người | |
| 8 | Cửa ở rìa căn nhà (đi thẳng một hướng 3 phòng liền) → cửa phía ngoài cùng bị khóa | |
| 9 | Mở hết cửa cho tới khi hết phòng (tối đa 15 phòng) → các cửa còn lại đều bị khóa, không ai bị kẹt | |
| 9b | Một người buộc thoát game (Alt+F4 / Cmd+Q khi đang chơi), mở lại, chờ khoảng 30 giây rồi nhập mã cũ → vào lại được, thấy đúng căn nhà (#14) | |

### Cầu thang (#10)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 10 | Đi lên dốc từ phòng cầu thang lên tầng trên, không bị kẹt | |
| 11 | Đi xuống dốc lại tầng trệt | |
| 12 | Ở tầng trên, đi sát mép lỗ cầu thang → có rơi xuống không, rơi có bị kẹt không | |
| 13 | Mở cửa ở tầng trên → phòng mới xuất hiện ở tầng trên | |

### Voice giữa hai tầng

| # | Kiểm tra | Kết quả |
|---|---|---|
| 14 | Một người tầng trệt, một người tầng trên, đứng gần như thẳng trên/dưới nhau → có nghe nhau không, to cỡ nào | |
| 15 | Cùng hai người đó, lệch nhau một phòng theo chiều ngang → có nghe không | |

## Cảm nhận

| Mục | Ghi lại |
|---|---|
| Nghe xuyên tầng có hợp lý không (nên nghe / nên tắt hẳn / nên nhỏ hơn) | |
| Đề xuất chỉnh `VoiceSettings` (nghe xa 28 m để nghe tới giữa phòng bên cạnh — phòng 16 m, hai tầng cách nhau 4 m) | |
| Căn nhà có đủ rối để lạc không, phòng có quá giống nhau không | |
| Lỗi khác, crash, chỗ khó chịu | |

## Kết luận

- Mục không đạt → mở issue mới, ghi số issue vào đây.
- M2 đạt khi các mục 1–13 đạt, hoặc mục không đạt đã có issue và không chặn M3. Mục 14–15 là để chỉnh voice, không chặn.
