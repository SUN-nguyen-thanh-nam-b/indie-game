# Thiết kế: nâng cấp hình ảnh — nhà ma chi tiết

Ngày: 2026-12-21. Tiếp nối [nhà kiểu Victoria, phòng chia nhỏ](2026-12-21-cramped-victorian-house-design.md) (#44–#50 xong). Bổ sung mục 7 ("phong cách hình ảnh") của [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md).

## 1. Mục đích

Sau #50 mỗi khu đã có 42–70 món, nhưng hình ảnh vẫn **đơn điệu và đơn giản**:
- đồ là khối hộp vát cạnh, phủ chung một vật liệu cho mỗi loại (gỗ, vải, kim loại);
- giấy dán tường là texture sần nhuộm màu, không có hoa văn;
- 53 loại đồ, lặp lại nhiều.

Bạn muốn hình ảnh **chi tiết và đẹp** như video Invokyr ([link](https://www.youtube.com/watch?v=4sVAK514uGo&t=21s)), **nhiều đồ hơn và nhiều loại đồ hơn**. Game làm cho PC nên không cần đơn sơ [đã chốt].

Không khí [đã chốt]: **nhà từng sang trọng, giờ bị lãng quên**. Thêm rêu mốc, cây dại, mạng nhện [đã chốt].

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- **Chi tiết:** đồ có chạm khắc, tay vịn, chân tiện, đinh tán, nếp vải. Vật liệu PBR có texture riêng từng món, không còn khối hộp phủ màu chung.
- **Giấy dán tường hoa văn damask** cho các phòng sang trọng.
- **Đa dạng:** từ 53 lên **≥ 110 loại đồ**. Đồ hay gặp (ghế, bàn, kệ, khung tranh, nến) có 2–3 biến thể [Claude đề xuất].
- **Dày hơn:** **≥ 70 món mỗi khu** (hiện tối thiểu 42) [Claude đề xuất]. Phòng chính được lấp thêm, nhưng vùng trống tâm khu bán kính 2,5 m vẫn giữ (dấu niêm, boss).
- **Cách đếm** [Claude đề xuất]: cả hai con số chỉ đếm đồ thật: đồ to, đồ trang trí, đồ vụn, kể cả đồ đặt trên mặt đồ khác. Mỗi biến thể là một model riêng nên tính là một loại. **Không đếm** mạng nhện, rêu, mốc, cây dại, cửa sổ. Vì vậy cần khoảng 57 loại đồ mới và thêm khoảng 28 món thật mỗi khu. Nếu phải sửa bố cục trong `RoomDressingLayouts.*` để đủ chỗ thì sửa, nhưng giữ nguyên các luật xếp đồ ở 4.7.
- **Hai mức cũ** [đã chốt]:
  - **Cũ nhẹ** (mọi khu): bụi phủ mặt trên, vải phai, gỗ xước cạnh, kim loại xỉn, thảm mòn lối đi.
  - **Xuống cấp nặng** (pantry, kitchen, bathroom, nursery): giấy tường bong, gạch nứt, đồ đổ vỡ, gỉ, vết nước.
- **Rêu mốc, cây dại, mạng nhện** theo bảng 4.6 [đã chốt].
- **Cùng một phong cách:** đồ tải về và đồ tự dựng nhìn như thuộc về một căn nhà [đã chốt].
- **Ánh sáng và không khí** [đã chốt: làm ngay ở giai đoạn 1]: đèn ấm, vùng tối giữa các phòng con, sương, hạt bụi bay. Đây là phần ánh sáng của #51 (Task 8 plan nhà chật: ambient tối hơn, sương tuyến tính, `Dust` ở phòng chính, cường độ đèn phụ), kéo vào milestone này để bạn duyệt đúng hình ảnh cuối.

**Ngoài phạm vi**
- Cơ chế chơi, mặt bằng phòng con, lưới nhà, mạng, voice.
- Đồ vật lý (đẩy, đổ), đồ phá được, cửa thật giữa phòng con, đèn pin.

**Điều phải tránh**
- **Lệch phong cách:** một món tả thực bóng loáng đứng cạnh món khối hộp; đồ hiện đại (sau ~1900) trong nhà Victoria.
- **Cả nhà một màu nâu xám:** cũ và bẩn mà mất màu đỏ sẫm, xanh rêu, vàng đồng của nhà sang.
- **Sao chép Invokyr:** quái, tượng, bàn cờ, bố cục hay nội thất cụ thể từng phòng.
- **Máu me:** kinh dị ở không khí, không ở xác hay máu.
- **Hỏng lối đi:** người chơi hoặc boss kẹt vì đồ mới; rêu, cây dại, mạng nhện có va chạm.
- **Tụt FPS** dưới 60 (mục 3).
- **Asset không rõ giấy phép:** mọi asset phải CC0 hoặc tự làm, ghi trong `docs/art-credits.md`.

## 3. Ràng buộc
- Unity 6000.7.1f1, URP, Blender 5.3.1. Mọi model và vật liệu sinh lại được bằng script trong `tools/` như hiện nay: không sửa tay file nhị phân.
- Nguồn ngoài: chỉ Poly Haven (CC0) và ambientCG (CC0). Xác nhận câu giấy phép trên trang của Poly Haven khi bắt đầu, ghi vào `art-credits.md` như ambientCG.
- FPS: build Development, 1920×1080, máy Mac đang build (Apple M4), không khoá FPS, **≥ 60 ở khu nặng nhất** [đã chốt]. Hiện sảnh đạt 124.
- Kích thước chỗ chứa và chỗ đặt chỗ chứa (`RoomContainerLayouts`) giữ nguyên, để không đổi luật mở chỗ chứa và các test nhắm, mở.
- File code < 200 dòng. Chữ hiện trên màn hình qua bảng Localization "UI" (đợt này dự kiến không thêm chữ).

## 4. Thiết kế

### 4.1 Cách làm [đã chốt: hướng C cho nguồn đồ, cách 1 cho thứ tự làm]

| Cách lấy đồ | Vì sao |
|---|---|
| A. Tự dựng hết bằng Blender | Đồng bộ nhất nhưng khó đạt độ chi tiết như video |
| B. Dùng gói asset có sẵn | Nhanh nhưng lẫn phong cách, ít đồ Victoria CC0 |
| **C. Kết hợp** | **Được chọn.** Đồ to và đồ trang trí lấy từ Poly Haven; chỗ chứa (có nắp mở) và đồ riêng của game tự dựng chi tiết hơn; đồ có sẵn không hợp không khí nhà ma thì dựng mới |

| Thứ tự làm | Vì sao |
|---|---|
| **1. Làm mẫu 2 khu, duyệt, rồi nhân ra** | **Được chọn.** Sai phong cách chỉ sửa 2 khu; đo FPS thật sớm để chốt trần tam giác |
| 2. Từng lớp cho cả 15 khu | Chỉ thấy hình hoàn chỉnh ở lớp cuối |
| 3. Dựng hết kho đồ rồi mới xếp | Duyệt đồ khi chưa có bối cảnh và ánh sáng |

### 4.2 Các giai đoạn
1. **Khu mẫu:** **parlor** (cũ nhẹ) và **nursery** (xuống cấp nặng) đạt chất lượng cuối: vật liệu, giấy damask, đồ Poly Haven qua pipeline, chỗ chứa dựng lại, đồ mới, cả hai mức cũ, rêu, cây dại, mạng nhện, **ánh sáng và không khí**. Ánh sáng là thiết lập chung cả nhà (ambient, sương) cộng đèn từng phòng con, nên khu khác cũng đổi theo; chỉ 2 khu mẫu được chỉnh kỹ. Chụp ảnh trong game + đo FPS có đủ đèn, sương, bụi. **Dừng để bạn duyệt ảnh.** Chưa duyệt thì không sang giai đoạn 2.
2. **Nhân ra 13 khu còn lại, theo lớp:**
   1. vật liệu bề mặt và giấy dán tường;
   2. thay đồ to bằng đồ Poly Haven hoặc đồ dựng lại;
   3. đồ mới và mật độ;
   4. lớp cũ, rêu mốc, cây dại, mạng nhện;
   5. chỉnh đèn từng khu theo mẫu đã duyệt.
3. **Kiểm tổng:** cả bộ test, build, 2 bản chơi, ảnh 15 khu, FPS, cập nhật tài liệu.

Thành **milestone 8** "Nhà ma chi tiết", làm trước #51 và #52. Phần ánh sáng của #51 đã làm trong milestone 8; #51 chỉ còn đo FPS toàn nhà và các bước giảm tải nếu thiếu, #52 (kiểm tổng M7) giữ nguyên. Playtest #43 dời ra sau cùng [đã chốt].

### 4.3 Một lớp phủ chung cho mọi vật liệu (cách giữ đồng bộ) [Claude đề xuất]
Đồ Poly Haven có UV và texture riêng, nên không dùng được kiểu "một vật liệu chung cho mỗi vai trò" như hiện nay. Vì vậy mọi vật liệu (đồ, tường, sàn, trần, chỗ chứa, đồ nhặt) dùng **chung một shader** của dự án, gồm:
- **Ảnh gốc PBR** của từng món: màu, normal, roughness.
- **Chỉnh màu theo bảng màu nhà:**
  - giảm bão hoà nhẹ;
  - kéo về tông ấm tối;
  - giữ 4 màu chủ đạo (đỏ sẫm, xanh rêu, xanh đen, vàng đồng).
  
  Đây là thứ làm đồ tải về và đồ tự dựng khớp nhau.
- **Bụi:** phủ theo toạ độ thế giới lên mặt hướng lên.
- **Bẩn:** ở chân và cạnh, dùng nhiễu theo toạ độ thế giới để các món cạnh nhau bẩn liền mạch.
- **Mức cũ:** mỗi vật liệu có hai bản, *nhẹ* và *nặng*. Khu xuống cấp nặng dùng bản *nặng*: bụi và bẩn dày hơn, màu phai hơn, thêm vệt ố.

Shader viết bằng HLSL dạng text, tương thích SRP Batcher. Cách viết cụ thể để builder quyết.

### 4.4 Pipeline đồ Poly Haven
1. **Tải về:** một script trong `tools/art/` tải model và texture từ API Poly Haven theo danh sách asset. Danh sách ghi tên asset, độ phân giải, vai trò trong nhà và mức trần tam giác.
2. **Xử lý trong Blender:**
   - đưa về quy ước prop: tâm sàn ở gốc, lưng áp tường ở −Z;
   - giảm tam giác xuống dưới trần;
   - đặt tên vật liệu theo asset;
   - xuất FBX vào `Assets/Game/Art/Models/Props`.
3. **Trong Unity:** một generator tạo vật liệu bằng shader chung (bản nhẹ và nặng) và đo kích thước thật vào `PropSizes`.
4. **Lọc phong cách:** mỗi món phải hợp thời Victoria (trước khoảng năm 1900) và hợp nhà ma sau khi chỉnh màu. Món không hợp thì dựng mới trong Blender, không ép dùng.

**Trần tam giác** [Claude đề xuất, chốt lại bằng số đo FPS ở giai đoạn 1]:

| Nhóm | Trần |
|---|---|
| Đồ nổi bật (đèn chùm, giường, đồng hồ đứng, lò sưởi) | 30k |
| Đồ to có va chạm | 15k |
| Đồ vụn | 4k |
| Rêu, cây dại, mạng nhện | 3k |

**Texture:** 2K cho đồ nổi bật và bề mặt lớn (tường, sàn); 1K cho đồ còn lại.

### 4.5 Đồ tự dựng
| Thứ | Làm gì |
|---|---|
| Chỗ chứa (chest, crate, cupboard, drawer, wardrobe) | Dựng lại chi tiết: ván ghép, chạm, bản lề, khoá đồng. Giữ kích thước ngoài và tâm xoay nắp |
| Đồ nhặt (8 món Item/Omen) | Dựng lại chi tiết hơn, cùng shader chung |
| Giấy dán tường damask | Tự vẽ hoa văn bằng script: 3 phối màu đỏ sẫm, xanh rêu, xanh đen; thêm bản bong tróc cho khu nặng |
| Mạng nhện | Nhiều kiểu: góc trần, giăng ngang, phủ trùm đồ |
| Dây leo | Script Blender sinh dây leo bò trên tường, chui qua cửa sổ đóng ván |
| Mảng mốc | Mảng mốc dán tường và trần, vài kiểu |
| Đồ Poly Haven không có | Dựng mới khi cần, ví dụ đồ chơi cũ cho nursery. Đồ chơi phải là đồ chơi Victoria (ngựa gỗ, búp bê sứ, hộp nhạc), không lấy búp bê "cracked_doll" của game làm mẫu |
| 53 loại đồ hiện có | Món nào có bản Poly Haven hợp thì thay; món còn lại dựng lại chi tiết. Hết milestone không còn món nào kiểu khối hộp cũ |

**Texture cho đồ tự dựng** [Claude đề xuất]: đồ tự dựng không bake texture riêng cho từng món.
- **Vật liệu:** dùng texture lặp CC0, với nhiều loại gỗ, vải, đồng, sứ hơn hiện nay (lấy thêm từ Poly Haven và ambientCG).
- **Vệt mòn ở cạnh và bẩn ở hốc:** script Blender tính độ cong và độ khuất sáng của từng đỉnh, rồi lưu vào vertex color khi xuất FBX. Shader chung (4.3) đọc vertex color này để vẽ mòn cạnh và bẩn hốc.
- **Vì sao:** đồ tự dựng và đồ Poly Haven có cùng kiểu mòn và bẩn mà không cần thêm bước unwrap/bake hay hàng chục texture 1–2K.
- **Ngoại lệ:** đồ Poly Haven không có vertex color thì shader dùng nhiễu theo toạ độ thế giới.

### 4.6 Rêu mốc, cây dại, mạng nhện [đã chốt]
| Thứ | Khu cũ nhẹ | Khu xuống cấp nặng |
|---|---|---|
| Mạng nhện | Góc trần, sau tủ, trên đèn chùm, trên khung tranh | Dày, giăng ngang góc phòng, phủ lên đồ đạc |
| Rêu mốc | Vệt ố nhẹ quanh cửa sổ và chân tường | Mảng mốc lớn trên tường và trần; rêu ở chân tường, kẽ gạch |
| Cây dại | Vài cọng lọt vào ở cửa sổ đóng ván | Dây leo qua cửa sổ bò lên tường, cỏ dại qua sàn nứt, rễ xuyên vách |

- **chapel** và **stairs_lower**: tường đá có rêu ở mức vừa.
- **Không va chạm:** rêu, cây dại và mạng nhện đều không có collider, nên không ảnh hưởng NavMesh, đường boss hay đường người chơi.

### 4.6b Đồ vải [đã chốt 2026-12-22, bổ sung sau khi xem ảnh giai đoạn 1]
Bạn muốn nhiều đồ vải hơn: khăn trải bàn, thảm sàn, rèm cửa. Vải phải trông như vải thật, có nếp, có độ rủ, có hoa văn; không phải khối phẳng như `rug` và rèm của cửa sổ giả hiện nay.

- **Làm ở đâu, khi nào** [đã chốt]: thêm vào 2 khu mẫu ngay trong giai đoạn 1, duyệt chung với ảnh giai đoạn 1. Giai đoạn 2 nhân ra các khu khác.
- **Cách dựng hình** [đã chốt: cách A]:

  | Cách | Đánh đổi |
  |---|---|
  | **A. Mô phỏng vải (cloth) trong Blender, bake thành mesh tĩnh** | **Được chọn.** Nếp và độ rủ thật; tốn công hơn, phải giảm tam giác |
  | B. Nếp vải giả bằng sóng sin | Nhanh nhưng nếp đều, nhìn ra là giả |
  | C. Chỉ dùng đồ có sẵn | Poly Haven không có thảm, rèm, khăn trải bàn |

  Thảm sàn vốn phẳng: chỉ quăn mép nhẹ, không cần mô phỏng.
- **Vật liệu mới** (Poly Haven, CC0): `rough_linen` (tấm phủ, khăn lanh), `floral_jacquard` (khăn trải bàn), `dirty_carpet` (thảm chạy), `poly_wool_herringbone` (chăn, gối).
- **Thảm Ba Tư tự vẽ:** 2–3 mẫu hoa văn (viền, ô giữa, tua rua), làm bằng script như damask. Khu nặng dùng bản sờn, bạc màu, có vết ố.
- **Khăn trải bàn:** khớp từng loại bàn đang dùng, rủ qua mép. Đồ bày trên bàn vẫn đặt lên được.
- **Rèm cửa sổ:** nhung xếp nếp, có dây vén. Khu nặng dùng bản rách, sờn gấu.
- **Tấm phủ bụi** [Claude đề xuất, bạn đồng ý]: vải trắng trùm sofa, ghế bành, piano, gương. Mỗi món là một model riêng, kích thước và va chạm giữ như đồ gốc.
- **Gối và chăn:** gối tự dựng (nhung, vải hoa) tựa lưng sofa và chăn vắt trên ghế. (Gối `throw_pillows_01` của Poly Haven có hoa văn zigzag hiện đại nên không dùng.)
- **Bày:** parlor có thảm lớn, khăn trải bàn, rèm mới, phủ bụi một phần. Nursery có thảm sờn, chăn gối, rèm rách, phủ bụi nhiều hơn.
- **Luật giữ nguyên:** trần tam giác, không chắn lối, FPS ≥ 60, ghi nguồn mọi asset.
- **Để builder quyết:** số mẫu thảm cụ thể, cách xếp từng món trong phòng.

### 4.7 Không đổi
- Mặt bằng phòng con và luật xếp đồ của #50: lối cửa, vùng trống tâm khu, lối trước chỗ chứa, khe hẹp. Đồ mới vẫn đi qua `RoomFurnisher`.
- Chỗ đặt và kích thước chỗ chứa, đồ nhặt, luật chơi, mạng.

## 5. Kiểm chứng
- **Test tự động:**
  - số loại đồ ≥ 110;
  - mỗi khu ≥ 70 món;
  - trần tam giác theo nhóm;
  - trần kích thước texture;
  - mỗi asset Poly Haven có trong danh sách tải và trong `art-credits.md`;
  - mọi vật liệu dùng shader chung;
  - khu nặng dùng bản vật liệu *nặng*;
  - rêu, cây dại, mạng nhện không có collider;
  - các test xếp đồ hiện có vẫn qua.
- **Hai bản chơi:**
  - NavMesh tới các tâm phòng con và mặt trước chỗ chứa;
  - nhắm trúng 119/119 chỗ chứa;
  - mở chỗ chứa, host và client thấy giống nhau;
  - boss tới được người chơi.
- **Ảnh:** mỗi khu một ảnh, ghép thành ảnh lưới. Giai đoạn 1 dừng chờ bạn duyệt.
- **FPS:** đo ở cuối giai đoạn 1 và cuối giai đoạn 2.

## 6. Rủi ro
| Rủi ro | Cách xử lý |
|---|---|
| Đồ Poly Haven quá sạch, quá mới | Lớp phủ chung (4.3); không hợp thì dựng mới |
| Tụt FPS vì nhiều tam giác, texture | Trần tam giác, đo ở giai đoạn 1; nếu thiếu: LOD cho đồ nổi bật, gộp mesh đồ vụn, hạ texture xuống 1K |
| Bản build và repo phình to | Texture JPG/PNG 1–2K; đo dung lượng ở giai đoạn 1 và ghi lại |
| Ánh sáng mới làm tối quá, không thấy đường | Ảnh duyệt ở giai đoạn 1; mục cảm nhận ở playtest #43 |
| Kích thước đồ mới khác đồ cũ, xếp đồ hỏng | Đo kích thước thật vào `PropSizes`; test `Every_requested_prop_finds_a_place` bắt lỗi |
| Không đồng bộ giữa 2 khu mẫu và 13 khu sau | Mọi khu dùng chung shader, chung bảng màu, chung danh sách asset |

## 7. Claude tự quyết (bạn xem lại)
- Khu mẫu: parlor và nursery. Khu nặng: pantry, kitchen, bathroom, nursery.
- Mục tiêu ≥ 110 loại đồ, ≥ 70 món mỗi khu, 2–3 biến thể cho đồ hay gặp; cách đếm ở mục 2.
- Đồ tự dựng dùng texture lặp + vertex color, không bake texture riêng (4.4).
- Shader chung với chỉnh màu, bụi và bẩn theo toạ độ thế giới, hai mức cũ.
- Trần tam giác và kích thước texture ở 4.4.
- Giấy damask và dây leo tự làm bằng script.

## 8. Để builder quyết
- Danh sách asset cụ thể cho từng khu, trong khuôn mục 4.4–4.6.
- Cách viết shader và cách đặt bản vật liệu *nặng* cho khu nặng.
- Cách dựng mảng mốc (decal hay mặt phẳng trong suốt).
- Chia issue và task trong plan.
