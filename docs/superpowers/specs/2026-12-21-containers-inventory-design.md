# Thiết kế: chỗ chứa đồ và túi đồ

Ngày: 2026-12-21. Bổ sung cho mục 5.4 của [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md).

## 1. Mục đích

Người chơi phải lục lọi căn phòng để tìm đồ, thay vì thấy đồ nằm giữa sàn. Đồ cầm trên người mới có tác dụng, nên chọn mang món nào là một quyết định. Omen thì khác: chạm vào là dính, không bỏ ra được.

**Hiện tại (hết M4):** Item và Omen nằm giữa phòng; bấm E là nhặt. Item cộng chỉ số vĩnh viễn rồi biến mất. Chưa có túi đồ.

## 2. Luật chơi [đã chốt]

| | Item | Omen |
|---|---|---|
| Để ở đâu | Trong chỗ chứa (ngăn kéo, chạn, tủ, rương, thùng…), không bao giờ nằm trên sàn | Giống Item |
| Khi nào có tác dụng | Chỉ khi đang ở trong túi; bỏ ra là mất phần cộng | Ngay lúc mở chỗ chứa có Omen; không cần cầm lên |
| Chiếm ô | Túi có 3 ô | Không chiếm ô; Omen tự về người mở |
| Khi chết (sau Haunt) | Mất luôn | — |

- **Túi đầy mà mở chỗ chứa có Item:** hiện bảng đổi đồ. Chọn 1 món trong túi bỏ vào chỗ chứa, lấy món mới ra. Không chọn gì thì món mới vẫn nằm trong chỗ chứa, quay lại lấy sau được.
- **Bộ đàm có ô riêng**, không tính vào 3 ô. Bộ đàm dự phòng trong chỗ chứa chỉ lấy được khi đã mất bộ đàm; ai còn bộ đàm thì nó nằm lại.
- **Số chỗ chứa tuỳ phòng và nhiều.** Ví dụ: bếp có ngăn dưới bàn và chạn phía trên; phòng ngủ có ngăn bàn và tủ quần áo; phòng sách có rất nhiều ngăn tủ; chỗ chứa đồ cũ có nhiều thùng, rương, hòm.

## 3. Cách làm [đã chốt: cách A]

| Cách | Vì sao chọn / không chọn |
|---|---|
| **A. Plan luật chơi riêng, làm trước M5a** | Được chọn. Luật mới kiểm được ngay bằng 2 instance. Bảng vị trí chỗ chứa chỉ có một chỗ, M5a dùng lại để đặt model thật. |
| B. Gộp vào M5a | Luật phải chờ đường ống Blender; khó biết lỗi do luật hay do model. |
| C. Chỗ chứa ngẫu nhiên quanh tường | Không ra được kiểu "mỗi phòng một bộ ngăn tủ riêng". |

Plan này dùng khối xám có nắp hoặc ngăn kéo. M5a thay bằng model thật, đặt đúng theo bảng vị trí.

## 4. Thiết kế

### 4.1 Bảng vị trí chỗ chứa theo phòng
- Mỗi kiểu phòng có một danh sách chỗ chứa. Mỗi chỗ có: vị trí và hướng trong phòng (toạ độ của phòng, xoay theo phòng), loại chỗ chứa (`Drawer`, `Cupboard`, `Wardrobe`, `Chest`, `Crate`).
- Mọi phòng đều có chỗ chứa, kể cả phòng không có đồ. Vì vậy người chơi không biết trước phòng nào có đồ.
- Chỗ chứa không được đặt ở lối cửa, ở vùng trống giữa phòng (bán kính 2,5 m, dành cho dấu niêm và boss) hay ngoài tường. Có test tự động kiểm điều này; M5a dùng lại cùng luật cho đồ đạc.

**Số lượng ban đầu (Claude đề xuất, chỉnh khi chơi thử):**

| Phòng | Số chỗ | Gồm |
|---|---|---|
| kitchen | 10 | 6 ngăn dưới bàn, 4 chạn trên |
| library | 10 | ngăn tủ sách |
| pantry | 8 | thùng, rương, hòm |
| study, sewing_room | 6 | ngăn bàn, tủ |
| bedroom, dining_room | 5 | ngăn bàn đầu giường, ngăn bàn, tủ quần áo / tủ chén |
| nursery, parlor | 4 | tủ, rương đồ chơi, ngăn bàn |
| bathroom, hall | 3 | tủ, ngăn |
| gallery, chapel | 2 | rương |
| stairs_lower, stairs_upper | 0 | — |

Nhà hiện có 2 tầng, không có tầng hầm. Vì vậy "tầng hầm nhiều thùng, rương" đổi thành **pantry** (kho thức ăn). Thêm tầng hầm là một việc riêng, không nằm trong plan này.

### 4.2 Bỏ đồ vào chỗ chứa khi lật phòng
- Phòng mới lật ra: máy chủ tạo trạng thái cho từng chỗ chứa của phòng đó (đóng, trống).
- Phòng có `RoomFeature.Item` hoặc `Omen`: máy chủ rút 1 thẻ như hiện tại rồi đặt vào **1 chỗ chứa ngẫu nhiên** của phòng.
- Event vẫn xảy ra khi bước vào phòng như cũ.

### 4.3 Mở chỗ chứa
- Đứng gần, nhìn vào, bấm E. Máy chủ kiểm tra khoảng cách như nhặt đồ hiện nay.
- Chỗ chứa mở ra (nắp lật / ngăn kéo trượt), mọi máy đều thấy và giữ trạng thái mở.

| Bên trong | Điều xảy ra |
|---|---|
| Trống | Hiện "Trống" |
| Item, túi còn chỗ | Hiện thẻ như hiện nay; món đồ vào túi |
| Item, túi đầy | Bảng đổi đồ (mục 2) |
| Bộ đàm dự phòng | Mất bộ đàm thì lấy luôn vào ô bộ đàm; còn bộ đàm thì nằm lại |
| Omen | Hiện thẻ; áp chỉ số cho người mở **vĩnh viễn**; Omen về người mở; tung haunt roll như hiện nay; chỗ chứa trở thành trống |

### 4.4 Chỉ số từ Item [Claude đề xuất]
- Chỉ số dùng cho xúc xắc, đánh nhau và hiển thị = **mức gốc + tổng cộng từ Item trong túi**, tối đa 8.
- Event và sát thương trừ vào mức gốc (cùng cơ chế nợ chỉ số hiện có); Item không bị trừ.
- Bỏ Item ra thì chỉ số tụt ngay.

### 4.5 Giao diện
- HUD có 3 ô Item, 1 ô bộ đàm và danh sách Omen đang giữ.
- Có bảng đổi đồ.
- Mọi chữ đi qua bảng Localization "UI"; dữ liệu qua mạng chỉ mang mã thẻ.

## 5. Ngoài phạm vi
- Model 3D cho chỗ chứa và đồ vật (M5a Task 3–4).
- Cầm đồ trên tay, Item dùng một lần.
- Bỏ đồ vào chỗ chứa trống khi không có gì để đổi.
- Đưa đồ cho người khác; tầng hầm.

## 6. Ảnh hưởng tới phần đã có
- Bỏ đồ nằm giữa phòng (`PickupData`, `PickupsView`, `RequestPickupRpc`); chuyển sang chỗ chứa.
- Item không còn cộng vĩnh viễn: phải sửa `CardEffects` cho Item.
- Sửa câu "nhặt Omen" trong mục 2 và 5.4 của bản thiết kế chính thành "mở chỗ chứa có Omen".
- Plan M5a: Task 3 đặt model đồ vào trong chỗ chứa; Task 4 làm model chỗ chứa theo bảng vị trí.
- Checklist chơi thử M4 (#30) vẫn chơi theo luật cũ, vì làm trước thay đổi này.
