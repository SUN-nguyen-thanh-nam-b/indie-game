# Thiết kế: nhà kiểu Victoria, phòng chia nhỏ, nhiều đồ

Ngày: 2026-12-21. Bổ sung cho mục 5.1 và mục 7 ("chi tiết phong cách hình ảnh") của [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md).

## 1. Mục đích

Căn nhà hiện tại nhìn như nhà kho: mỗi phòng 16 × 16 m, tường trát trơn, 3–7 món đồ, đứng ở cửa là thấy hết phòng. Bạn muốn căn nhà **chật chội, nhiều ngóc ngách, đầy đồ**, nhìn giống phong cách của game Invokyr (Ludogram, 2026).

**Chỉ lấy phần nhìn, không lấy cơ chế nào của Invokyr** [đã chốt]. Luật chơi (khám phá ghép phòng, xúc xắc, Event/Item/Omen, chỗ chứa, Haunt) giữ nguyên.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Mỗi ô 16 m chia thành 3–7 phòng con và hành lang hẹp. Đứng ở một chỗ không nhìn thấy hết ô.
- Kiến trúc Victoria: ốp gỗ chân tường, giấy dán tường hoa văn tối màu, phào trần, khung cửa vòm, cửa sổ giả có rèm hoặc đóng ván, đèn treo có hoa trần.
- Mỗi ô có khoảng 40–70 món: đồ lớn có va chạm và đồ vụn không va chạm (sách, giấy, nến, chai lọ, ấm chén…).
- Ánh sáng tối hơn, nhiều vùng tối giữa các phòng con.

**Ngoài phạm vi**
- Cơ chế của Invokyr (bàn cờ, tượng, xúc xắc bị nguyền, cửa hàng, nhiều bàn chơi).
- Đèn pin (đã ghi ngoài phạm vi ở M5a; xem mục 7).
- Cửa thật giữa các phòng con. Phòng con nối bằng ô cửa vòm để trống, không có cánh, không mở/đóng.
- Thay đổi lưới nhà, số ô, luật đặt phòng, mạng, voice.

**Điều phải tránh**
- Sao chép hình ảnh cụ thể của Invokyr: quái, tượng, bàn cờ, bố cục hay nội thất của từng phòng. Chỉ lấy phong cách chung (nhà cổ Victoria u ám, chật, bừa bộn), vốn phổ biến trong dòng game kinh dị.
- Quái kẹt hoặc người chơi kẹt vì hành lang hẹp và đồ dày.
- Tụt khung hình vì nhiều đèn và nhiều đồ.

## 3. Cách làm [đã chốt: B]

| Cách | Vì sao chọn / không chọn |
|---|---|
| A. Thu nhỏ ô lưới còn 8 m, mỗi ô một phòng | Dễ nhất, nhưng mỗi ô vẫn là một hộp vuông, ít ngóc ngách. Nhà nhỏ đi 4 lần, phải tăng số phòng. |
| **B. Giữ ô 16 m, chia mỗi ô thành phòng con và hành lang** | **Được chọn.** Có cảm giác mê cung nhất. Lưới, luật ghép phòng, mạng, voice và Haunt không đổi, vì luật chơi vẫn tính theo ô. |
| C. Như A, thêm loại ô hành lang hẹp | Phải thêm luật sinh nhà cho loại ô mới. |

## 4. Thiết kế

### 4.1 Ô và phòng con
- **Ô 16 m vẫn là một "phòng" của luật chơi** (gọi là *khu*). Mở cửa đặt khu, lần đầu vào khu, Event/Item/Omen, dấu niêm, boss xuất hiện: tất cả vẫn tính theo khu như cũ.
- Bên trong khu là các **phòng con**: hình chữ nhật, xếp kín mặt sàn. Ví dụ khu Bếp gồm bếp chính, phòng rửa, kho thực phẩm, hành lang gia nhân.
- **Tường trong tự sinh** ở cạnh chung của hai phòng con, trừ khi hai phòng được khai báo "thông nhau". Hai phòng có tường ở giữa nối nhau bằng **ô cửa vòm** rộng 1,2 m, cao 2,2 m, cùng cỡ cửa ngoài.
- Mặt bằng xoay theo khu, giống đồ đạc và chỗ chứa hiện nay.

### 4.2 Luật mặt bằng (kiểm bằng test tự động)
| Luật | Con số | Vì sao |
|---|---|---|
| Phòng con nằm trong khu, không chồng nhau, phủ kín sàn | — | Sàn và trần dựng theo phòng con, không được có lỗ |
| Phòng chính chứa vùng trống giữa khu | Bán kính 2,5 m, cách tường trong ≥ 2,5 m | Dấu niêm (đường kính 4 m) và boss xuất hiện ở tâm khu, code Haunt không đổi |
| Lối cửa ngoài nằm trọn trong một phòng con | 2,4 × 3 m như hiện nay | Không bị tường trong chặn ngay sau cửa |
| Khu cầu thang: vùng cầu thang nằm trọn trong một phòng con | Như `StairZone` hiện nay | Không cắt ngang dốc |
| Cạnh ngắn nhất của phòng con (phần đi lại được) | ≥ 1,6 m | Boss rộng 1,04 m vẫn đi được hành lang |
| Tường trong dày | 0,15 m, cao bằng trần | — |
| Ô cửa vòm cách góc tường | ≥ 0,3 m | Có chỗ cho khung vòm |
| Mọi phòng con đi tới được từ phòng chính | — | Không có phòng kín, chỗ chứa nào cũng tới được |

### 4.3 Phòng con theo khu [Claude đề xuất, bạn duyệt ảnh mặt bằng ở Task 2 của plan]
| Khu | Phòng con |
|---|---|
| Sảnh | Sảnh chính, phòng gửi áo, phòng chờ, hai hành lang |
| Cầu thang dưới | Gian cầu thang, kho gầm thang, hành lang |
| Cầu thang trên | Chiếu nghỉ, hành lang, phòng vải lanh |
| Phòng khách | Phòng khách chính, phòng hút thuốc, phòng đàn |
| Bếp | Bếp chính, phòng rửa, phòng gia nhân, hành lang gia nhân, kho thực phẩm |
| Phòng ăn | Phòng ăn, phòng soạn đồ, hành lang |
| Kho | Kho chính, hai buồng chứa, hành lang hẹp |
| Phòng sách | Phòng sách chính, hai hốc đọc, phòng lưu trữ |
| Phòng làm việc | Phòng làm việc, phòng hồ sơ, phòng chờ |
| Phòng tắm | Phòng tắm, phòng thay đồ, buồng vệ sinh, hành lang |
| Nhà nguyện | Gian thờ, phòng áo lễ, hành lang nến |
| Phòng tranh | Hành lang tranh hình chữ U, hai phòng trưng bày nhỏ |
| Phòng ngủ | Phòng ngủ, phòng thay đồ, phòng tắm nhỏ |
| Phòng trẻ | Phòng trẻ, phòng vú em, kho đồ chơi |
| Phòng may | Phòng may, kho vải, phòng ủi |

Ví dụ khu Bếp (cửa ngoài Bắc và Đông), nhìn từ trên xuống:
```
┌──────────┬─────────────┬───────────┐
│ phòng    │  bếp chính  ╵ phòng rửa │
│ gia nhân ╵  (tâm khu)  ├────╴ ╶────┤
│          │             │ hành lang ═ cửa Đông
├────╴ ╶───┴────╴ ╶──────┴───────────┤
│ kho thực phẩm                      │
└────────────────────────────────────┘
╵ ╴ ╶ = ô cửa vòm, ═ = cửa ngoài (cửa Bắc ở giữa cạnh trên)
```

### 4.4 Phong cách hình ảnh
- **Tường:** ốp gỗ tối cao khoảng 1,1 m có ô pa-nô nổi, phía trên là giấy dán tường hoa văn đỏ sẫm, xanh rêu hoặc xanh đen tuỳ phòng con. Có nẹp tranh, phào trần và len chân tường. Kho, phòng rửa và hành lang gia nhân dùng tường trát ố.
- **Trần:** trần gỗ ô cờ cho phòng chính của các khu sang trọng (phòng sách, phòng khách, phòng ăn), trần trát có hoa trần cho phòng còn lại.
- **Cửa:** khung cửa vòm gỗ cho ô cửa trong. Cửa ngoài giữ model hiện có.
- **Cửa sổ giả:** gắn sát mặt tường ngoài, không khoét lỗ (vì phía sau có thể là khu khác). Kính phát sáng xanh lạnh yếu, có rèm dày hoặc đóng ván.
- **Đồ vụn:** giấy rải sàn, chồng sách, nến, chai lọ, ấm chén, ghế phủ khăn, mạng nhện. Không va chạm, nên không ảnh hưởng đường đi.
- Chất liệu bán tả thực như M5a. Texture CC0 hoặc tự làm, ghi nguồn trong `docs/art-credits.md`.

### 4.5 Ánh sáng
- Mỗi phòng con có một đèn, trừ phòng nhỏ dưới 4 m². Chỉ đèn phòng chính đổ bóng, nên số đèn đổ bóng vẫn là một đèn mỗi khu như hiện nay.
- Tối hơn M5a; đèn phòng phụ yếu và ấm. Cửa sổ giả có ánh xanh lạnh. Phòng chính có hạt bụi bay.
- Mục tiêu: build Development, 1920×1080, Apple M4 không khoá FPS, ≥ 90 FPS ở sảnh và tầng trên (M5a đo được 161–169).

### 4.6 Không đổi
`HouseGrid` (ô 16 m, tầng 4 m, cửa 1,2 × 2,2 m), `HouseLayout`, `HouseExplorer`, mạng, voice, tâm khu dùng cho dấu niêm và boss, NavMesh xây lúc chạy từ collider.

## 5. Rủi ro
| Rủi ro | Cách xử lý |
|---|---|
| Quái kẹt ở ô cửa vòm hoặc hành lang | Luật 4.2 và test; kiểm bằng `clip-probe` (từ #41) và đường NavMesh tới từng phòng con |
| Chỗ chứa nằm trong phòng con không tới được | Test: chỗ chứa nằm trong phòng con và phía trước chỗ chứa trống |
| Tụt FPS | Một đèn đổ bóng mỗi khu; đồ vụn gộp mesh theo khu nếu cần; đo ở Task 8 của plan |
| Nhà quá tối, không thấy đường | Đèn phụ mỗi phòng con; mục cảm nhận ở playtest #43 |
| File dữ liệu bày đồ quá dài (> 200 dòng) | Tách theo nhóm khu (partial class) |

## 6. Claude tự quyết (bạn xem lại)
- Phòng chính luôn chứa tâm khu, để code Haunt không đổi.
- Phòng con nối bằng ô cửa vòm không cánh.
- Danh sách phòng con ở 4.3 và số chỗ chứa mỗi khu (bảng ở Task 7 của plan).
- Dựng model bằng script Blender như M5a, không dùng bộ model có sẵn.

## 7. Để sau
- Đèn pin: Invokyr dựa nhiều vào đèn pin. Nên quyết sau playtest #43, khi biết nhà mới có quá tối không.
- Cửa thật giữa các phòng con (mở/đóng, chặn quái).
