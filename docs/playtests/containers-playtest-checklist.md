# Chơi thử chỗ chứa và túi đồ — danh sách kiểm tra

Dùng file này trong buổi chơi thử. Chơi xong, chép sang `docs/playtests/<ngày chơi>-containers-playtest.md`, điền kết quả rồi commit (`docs: add containers playtest notes`).

## Chuẩn bị

- 3–5 người, mỗi người một máy, đeo tai nghe có micro.
- Bản build (Development), cài như M4:
  - Windows: `IndieGame-containers-windows.zip` → giải nén → chạy `IndieGame.exe`.
  - macOS: `IndieGame-containers-macos.zip` → giải nén → `xattr -dr com.apple.quarantine <đường dẫn>/IndieGame.app` rồi mở app.
- Phím:
  - WASD đi, Shift chạy, chuột nhìn.
  - **E** mở cửa, mở chỗ chứa, lấy đồ; giữ **V** nói bộ đàm.
  - **Chuột trái** đánh (chỉ sau khi Haunt bắt đầu).
  - **Esc** nhả chuột, hoặc đóng bảng đổi đồ.
  - **F9** giả lập mất/nhặt lại bộ đàm.
  - **F10** (chỉ máy host): bắt đầu Haunt ngay.
- Luật mới:
  - Item và Omen không còn nằm trên sàn. Chúng nằm trong ngăn kéo, chạn, tủ áo, rương, thùng. Mỗi phòng có Item/Omen giấu món đồ trong một chỗ chứa ngẫu nhiên.
  - Nhìn vào chỗ chứa sẽ thấy dòng nhắc: "E: Mở", "E: Lấy", "E: Đổi đồ (túi đầy)", "Trống", "Bạn đã có bộ đàm".
  - Mỗi người có túi 3 ô (góc dưới bên trái). Item chỉ cộng chỉ số khi đang nằm trong túi; chỉ số được cộng hiện "(+n)" màu xanh.
  - Bộ đàm có ô riêng, không chiếm túi.
  - Omen không vào túi: mở chỗ chứa có Omen là chỉ số gốc đổi ngay, và game tung xúc xắc Haunt như trước.
  - Chết thành hồn ma (sau Haunt) thì mất hết đồ trong túi.
- Đồ trong ván:

  | Loại | Tên | Tác dụng |
  |---|---|---|
  | Item | Lọ thuốc bổ | Sức mạnh +1 khi cầm |
  | Item | Bản đồ cũ | Hiểu biết +1 khi cầm |
  | Item | Trà hoa cúc | Tinh thần +1 khi cầm |
  | Item | Bộ đàm dự phòng (2 cái) | Cho người đã mất bộ đàm |
  | Omen | Chìa khóa gỉ | Sức mạnh gốc +1 |
  | Omen | Nến đen | Hiểu biết gốc +1 |
  | Omen | Còi xương | Tốc độ gốc +1 |
  | Omen | Búp bê nứt | Tinh thần gốc −1 |

  Hiện chưa có Item cộng Tốc độ, nên chưa kiểm được Item làm chạy nhanh hơn.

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

### Chỗ chứa trong phòng (#32, #33)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 1 | Bếp có 10 chỗ chứa (6 ngăn kéo dưới, 4 chạn treo trên), mở được hết | |
| 2 | Phòng sách có 10 ngăn kéo (2 hàng), mở được hết | |
| 3 | Pantry có 8 chỗ chứa (4 thùng, 4 rương), mở được hết | |
| 4 | Mở chỗ chứa → ngăn trượt ra / cánh xoay / nắp lật trên máy mọi người; mở lại không được nữa, dòng nhắc thành "Trống" | |
| 5 | Không có đồ nào nằm trên sàn hay giữa phòng | |
| 6 | Chỗ chứa không chắn cửa, không chắn lối đi; đi sát tường không bị kẹt | |
| 7 | Hai người mở cùng một chỗ chứa cùng lúc → chỉ một người lấy được đồ, không ai bị nhân đôi | |

### Túi đồ và Item (#31, #33)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 8 | Lấy Item → món đó hiện trong túi, thẻ hiện, chỉ số tăng có "(+1)" màu xanh | |
| 9 | Item cộng vào xúc xắc: cầm Lọ thuốc bổ gặp "Tủ kẹt" (tung theo Sức mạnh), cầm Bản đồ cũ gặp "Nhật ký phai mực" (Hiểu biết), cầm Trà hoa cúc gặp "Tường thì thầm" (Tinh thần) → số viên xúc xắc tăng thêm 1 | |
| 10 | Sau Haunt, cầm Lọ thuốc bổ đánh người hoặc quái có mạnh hơn không (cảm nhận) | |
| 11 | Bị mất chỉ số (Event, bị đánh) thì chỉ số gốc giảm, phần "(+n)" của Item vẫn giữ | |

### Đổi đồ khi túi đầy (#34)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 12 | Túi đủ 3 món, mở chỗ chứa có Item → dòng nhắc "E: Đổi đồ (túi đầy)", bấm E hiện bảng "Túi đầy, bỏ món nào?" với tên 3 món, nhả chuột, nhân vật đứng yên | |
| 13 | Chọn một ô → món mới vào ô đó, món cũ nằm lại trong chỗ chứa, chỉ số đổi đúng; người khác mở lại chỗ chứa đó lấy được món cũ | |
| 14 | "Giữ nguyên", Esc, hoặc đi xa → bảng đóng, không đổi gì, điều khiển trở lại | |
| 15 | Đang mở bảng thì người khác lấy mất món, bấm đổi → không đổi gì, túi giữ nguyên | |

### Omen (#33)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 16 | Mở chỗ chứa có Omen → thẻ hiện, chỉ số gốc đổi ngay (không có "(+n)"), túi không đổi | |
| 17 | Mở Omen → mọi người thấy dòng tung xúc xắc Haunt như M4; Haunt bắt đầu đúng luật | |

### Bộ đàm dự phòng (#33)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 18 | Người còn bộ đàm nhìn vào chỗ chứa có Bộ đàm dự phòng → "Bạn đã có bộ đàm", đồ nằm lại | |
| 19 | Người đã mất bộ đàm (Event hoặc F9) lấy được, nói bộ đàm lại được; túi không đổi | |

### Chết mất đồ (#31)

| # | Kiểm tra | Kết quả |
|---|---|---|
| 20 | Sau Haunt, người đang cầm đồ chết thành hồn ma → túi trống, chỉ số không còn "(+n)" | |
| 21 | Hồn ma không mở được chỗ chứa | |

### Ngôn ngữ

| # | Kiểm tra | Kết quả |
|---|---|---|
| 22 | Dòng nhắc chỗ chứa, túi đồ, bảng đổi đồ, tên món trong túi đúng ngôn ngữ từng người chọn | |

## Cảm nhận

| Mục | Ghi lại |
|---|---|
| Số chỗ chứa nhiều quá hay ít quá; lục hết một phòng mất bao lâu | |
| Có muốn tìm tiếp không, hay chán vì phần lớn là trống | |
| Túi 3 ô có đủ không; có phải đổi đồ thường không | |
| Thời gian từ lúc vào ván tới Haunt so với M4 (dài hơn / ngắn hơn) | |
| Lỗi khác, crash, chỗ khó chịu | |

## Kết luận

- Mục không đạt → mở issue mới, ghi số issue vào đây.
- Đạt khi các mục 1–9, 11–22 đạt, hoặc mục không đạt đã có issue và không chặn M5a. Mục 10 và phần cảm nhận dùng để chỉnh số chỗ chứa và cân bằng.
