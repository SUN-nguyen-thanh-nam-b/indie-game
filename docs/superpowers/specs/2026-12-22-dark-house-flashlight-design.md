# Thiết kế: nhà tối, đèn pin, boss xuyên đồ, nhà hoang bừa bộn

Ngày: 2026-12-22. Bổ sung cho [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md), [nhà Victoria chia nhỏ](2026-12-21-cramped-victorian-house-design.md) (mục 4.5 Ánh sáng) và [độ chi tiết hình ảnh](2026-12-21-haunted-art-fidelity-design.md).

## 1. Mục đích

Hiện mỗi khu có đèn sáng đều, nên đứng trong phòng là thấy hết, không có gì đáng sợ. Bạn muốn:
- **Nhà tối hơn hẳn.** Người chơi tự soi đường bằng **đèn pin**.
- **Nhiều loại đồ hơn**: đống đất, cát, bao tải… Nhà phải **bừa bộn** như nhà hoang thật.
- **Boss được đi xuyên cửa và xuyên đồ.** Chỉ cần khối va chạm (hitbox) của boss lọt vừa khung cửa.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Phần lớn nhà tối mịt. Không bật đèn pin thì chỉ thấy lờ mờ vài mét quanh mình.
- Ai cũng có đèn pin, bấm **F** để bật/tắt. Người khác thấy luồng sáng của mình, kể cả hướng soi lên xuống.
- Boss lọt cửa 1,2 × 2,2 m và đi thẳng qua đồ đạc, không đi vòng.
- Thêm 14 loại đồ mới, trong đó có đống đất, đống cát và bao tải. Mọi khu có lớp rác vụn trên sàn và vài món đổ ngã.

**Ngoài phạm vi**
- Pin cạn và nhặt pin (cách B). Đèn pin là vật phẩm phải tìm (cách C). Bạn chọn **cách A** [đã chốt]. B có thể làm sau.
- Bật/tắt đèn trong nhà, công tắc, đèn bị ma làm tắt.
- Âm thanh bấm đèn pin (thuộc M5b âm thanh).
- Đổi lưới nhà, mặt bằng phòng con, luật chơi, Haunt.

**Điều phải tránh**
- Tối đến mức lạc đường hoặc không đọc được gì. Cửa, chỗ chứa và vật phẩm vẫn phải tìm được khi soi đèn.
- FPS tụt. Hiện thấp nhất là 131 FPS ở hall; sau thay đổi không dưới 90.
- Người chơi bị kẹt vì đồ mới chắn lối. Rác trên sàn không được có va chạm.
- Máu, xác, đồ hiện đại (sau khoảng năm 1900), nội dung của Betrayal, hình ảnh riêng của Invokyr.

## 3. Cách làm

### 3.1 Đèn pin [đã chốt: A]
| Cách | Vì sao chọn / không chọn |
|---|---|
| **A. Ai cũng có đèn pin, pin vô hạn, F bật/tắt** | **Được chọn.** Ít việc nhất. Nỗi sợ đến từ bóng tối. |
| B. Pin cạn dần, nhặt pin để nạp | Căng thẳng hơn nhưng cần vật phẩm pin và thanh hiển thị pin. Để sau. |
| C. Đèn pin là vật phẩm phải tìm | Đầu trận có thể tối mịt, dễ bế tắc. |

### 3.2 Độ tối [đã chốt: 2]
| Cách | Vì sao chọn / không chọn |
|---|---|
| 1. Giữ đèn, hạ độ sáng còn khoảng 1/4 | Nhà vẫn mờ mờ thấy đường, đèn pin chỉ để phụ. |
| **2. Tắt hết, chừa vài điểm sáng chập chờn** | **Được chọn.** Đèn pin thành bắt buộc, còn vài điểm sáng làm mốc để định hướng. |
| 3. Tối hoàn toàn | Dễ lạc, ảnh chụp kiểm tra khó đọc. |

### 3.3 Boss xuyên đồ
Chỉ có một cách hợp lý: thu nhỏ hitbox của boss và dựng bản đồ đường đi (NavMesh) chỉ từ tường và sàn. Cách khác là giữ đồ trong NavMesh rồi cho boss "đẩy" đồ. Cách này phải đồng bộ vật lý của hàng nghìn món qua mạng, và đi ngược ý bạn là boss đi xuyên đồ.

### 3.4 Đồ mới
Theo quy trình cũ:
1. Tìm trên Poly Haven trước (CC0).
2. Không có hoặc lệch phong cách thì tự dựng trong Blender, cùng phong cách với đồ hiện có.

## 4. Thiết kế

### 4.1 Ánh sáng trong nhà
- **Bỏ mọi đèn khu** do `AreaLightBuilder` tạo: đèn chính và đèn phụ, trong mọi khu.
- **Giữ lại mọi món đèn** (đèn chùm, đèn treo) làm đồ trang trí, không phát sáng: nhà hoang, đèn đã tắt từ lâu.
  - Hiện `RoomShellDresser` treo món đèn theo vị trí từng `Light`. Cần tách ra: vị trí treo đèn vẫn sinh như cũ, nhưng chỉ các khu ở danh sách dưới mới có `Light`.
- **5 khu có điểm sáng** [Claude đề xuất]:

  | Khu | Lý do |
  |---|---|
  | hall | Khu xuất phát |
  | kitchen | Bếp lò còn hơi lửa |
  | chapel | Nến bàn thờ |
  | library | Đèn dầu bàn đọc |
  | bedroom | Nến đầu giường |

  - Mỗi khu 1 đèn điểm đặt tại **một món phát sáng nhỏ** (đèn dầu `wooden_lantern_01` hoặc nến) trên bàn hay kệ ở khu chính: lấy món có sẵn trong bố cục, khu nào chưa có thì thêm một món. Đèn chùm và đèn treo trên trần đều tắt.
  - Màu 2000 K (ánh nến). Độ sáng 1,5. Tầm 5 m. Không đổ bóng.
  - **Chập chờn**: độ sáng dao động 60–100 % theo nhiễu Perlin. Chỉ là hiệu ứng trên từng máy, không đồng bộ qua mạng.
- **Ánh sáng nền** giảm từ (0,02; 0,022; 0,03) xuống khoảng **(0,006; 0,007; 0,01)**. Sương mù 3–18 m và far clip giữ nguyên.

### 4.2 Đèn pin
- **Phím F**: action mới `Flashlight` trong `GameControls`, cạnh Walkie và Interact.
- **Đèn**: một `Light` kiểu Spot, con của `Eyes` (camera), lệch xuống và sang phải một chút như cầm tay.
  - Tầm 15 m. Góc ngoài 55°, góc trong 30°. Màu 4000 K.
  - Độ sáng chỉnh sao cho một bức tường cách 5 m nhìn rõ và không cháy trắng.
  - Có thể thêm cookie để luồng sáng có vệt, tuỳ người làm.
- **Bóng đổ**:
  - Đèn của chính mình đổ bóng mềm.
  - Đèn của người khác không đổ bóng, để giữ FPS khi có 5 người.
- **Đồng bộ**:
  - Trạng thái bật/tắt là `NetworkVariable<bool>`, người sở hữu ghi, mặc định **bật** khi vào trận.
  - Góc ngẩng/cúi (pitch) hiện chỉ có trên máy chủ nhân vật; `NetworkTransform` chỉ đồng bộ góc xoay ngang. Cần thêm một `NetworkVariable` pitch, người sở hữu ghi, gửi khi thay đổi quá khoảng 2°. Máy khác dùng nó để xoay `Eyes` của nhân vật đó, cho luồng sáng chĩa đúng hướng.
- **Ánh sáng quanh người**: một đèn điểm rất mờ, chỉ có trên máy mình.
  - Tầm 3 m. Độ sáng khoảng 0,3. Không đổ bóng.
  - Mục đích: khi tắt đèn pin vẫn thấy lờ mờ chỗ chân, không đen kịt.
- **Ma** (người chết, `IsGhost`): đèn pin tắt và không bật được.
- **Gợi ý phím**: chữ "F: đèn pin" trên HUD, cùng chỗ và cùng cách hiện với gợi ý bộ đàm (`hud.walkie_ready`).
  - Key mới `hud.flashlight` trong bảng Localization "UI".
  - Tiếng Việt: "F: đèn pin". Tiếng Anh: "F: flashlight".

### 4.3 Boss lọt cửa, xuyên đồ
- **Hitbox boss**: bán kính 0,7 xuống **0,45 m**, tức rộng 0,9 m, mỗi bên cửa còn 0,15 m. Cao giữ 2 m, cửa cao 2,2 m.
  - Thu mô hình `BossBody` theo tỉ lệ để thân không lẹm ra ngoài hitbox quá 0,05 m.
  - Shade giữ nguyên (bán kính 0,35, cao 1,9).
- **NavMesh chỉ dựng từ tường, sàn, cầu thang và khung cửa** của khu: tức phần vỏ khu do `RoomShellDresser` dựng. Bỏ va chạm của đồ đạc và chỗ chứa ra khỏi nguồn dựng.
  - Hệ quả: boss và Shade đi thẳng qua đồ, đúng như bạn chấp nhận.
  - Người chơi vẫn va chạm với đồ như cũ.
  - Cách lọc nguồn (layer riêng cho đồ hay danh sách loại trừ) do người làm chọn.
  - **Cửa đóng vẫn chặn** (`DoorView.blocker`): cửa đóng dẫn ra chỗ chưa có khu, boss không được đi vào khoảng trống. "Xuyên cửa" nghĩa là lọt qua ô cửa đang mở.
- **Bán kính agent khi dựng NavMesh** tăng 0,35 lên **0,45**, bằng boss, để boss không lẹm vào tường.
  - Khe đi được ở cửa còn 1,2 − 2 × 0,45 = 0,3 m. Kích thước voxel phải đủ nhỏ để khe này không bị lấp: ép `overrideVoxelSize`, ví dụ 0,05 m.
  - Shade dùng chung NavMesh này. Hẹp hơn với Shade nhưng an toàn.
- **Kiểm tra**:
  - Test EditMode: dựng NavMesh cho mỗi khu đứng riêng, có đủ đồ, và mỗi cửa mở của khu đều nối được tới tâm khu.
  - Lần kiểm 2 máy (script `test-furnish.py nav` trong scratchpad, đếm số đường đi từ tâm tới từng cửa trên cả nhà) vẫn ra `complete=134`.
  - Đo bằng `boss46.py`: boss không lẹm vào khung cửa quá 0,05 m.

### 4.4 Đồ mới và độ bừa bộn
**Đồ mới** (14 loại, tên dự kiến) [Claude đề xuất]:

| Nhóm | Món | Va chạm |
|---|---|---|
| Đất, cát | `dirt_pile` (đống đất thấp ≤ 0,25 m), `sand_pile`, `dirt_patch` (vệt đất phẳng trên sàn), `coal_spill` (than vãi cạnh bếp) | Không |
| Bao tải | `sack_full`, `sack_slumped` (xẹp), `sack_torn` (rách, đổ hạt ra sàn) | Có, trừ `sack_torn` phần vãi ra |
| Bao tải | `sack_stack` (3 bao chồng, sát tường) | Có |
| Đổ nát | `rubble_pile` (gạch vữa), `plaster_chunks` (vữa trần rơi), `broken_planks` | Không, trừ `rubble_pile` cao > 0,3 m |
| Đổ nát | `broken_crockery` (bát đĩa vỡ), `dead_leaves` (lá khô dưới cửa sổ), `fallen_beam` (xà gỗ đổ chéo sát tường, chỉ ở khu nặng) | Không, trừ `fallen_beam` |

- Đồ thấp dưới 0,3 m thuộc nhóm **`clutter`** có sẵn: không va chạm, người chơi đi lên được, nhưng vẫn tính là đồ thật trong các ngưỡng đếm. Không dùng nhóm dressing (dressing không được đếm).
- Đồ cao hơn có va chạm và phải đặt sát tường.
- **Bước bày mới `Mess(area)`**, gọi cho mọi khu giống `Decay(area)`:
  - Rải rác vụn dọc tường và góc phòng, tránh lối cửa. Số món theo diện tích: khoảng 1 món / 4 m² đi lại được, tối thiểu 1, phòng con nhỏ (tủ, buồng vệ sinh) có thể 0–1.
  - Mỗi **phòng** đặt 1–2 món **đổ ngã** (ghế lật, khung tranh rơi): món có sẵn đặt thêm (có tính vào đếm), xoay nằm nghiêng, ở phòng con đủ rộng.
  - Khu có lão hoá nặng (`RoomAging.Heavy`) bày dày gấp khoảng 1,5 lần.
  - Bao tải và đất cát ưu tiên ở khu kho, bếp, hầm rượu, hành lang gia nhân. Các khu khác chỉ có vụn và đồ đổ.
- **Ngưỡng test**:
  - Mỗi phòng ≥ 80 món thật (hiện là ≥ 70).
  - ≥ 140 loại đồ thật (hiện ≥ 110, đang có 131).
  - Mỗi **phòng** (ô 16 m) có ≥ 20 món của `Mess` (phòng lão hoá nặng ≥ 30). Đếm theo phòng, không theo từng phòng con.
  - Lối cửa vẫn trống. `RoomDressing.Unplaced` vẫn rỗng.
- **Nguồn và giấy phép**: ghi vào `docs/art-credits.md` như mọi đồ khác.

### 4.5 Không đổi
- Lưới nhà, phòng con, cửa, chỗ chứa, vật phẩm, Event/Omen, Haunt, mạng, voice.
- Hậu kỳ: vignette 0,35, film grain 0,25, saturation −20.

## 5. Rủi ro
| Rủi ro | Cách giảm |
|---|---|
| Quá tối, ảnh kiểm tra và lần kiểm 2 máy khó đọc | Script chụp bật đèn pin. Chỉnh ánh sáng nền theo ảnh thật trước khi chốt. |
| Khe 0,3 m ở cửa bị voxel lấp, boss kẹt ngoài cửa | Ép voxel nhỏ. Test đường đi qua mọi cửa. |
| Boss xuyên đồ trông kỳ (thân lồi qua tủ) | Bạn đã chấp nhận. Chỉ giữ không lẹm khung cửa. |
| Nhiều đồ vụn làm tăng draw call | Đồ vụn dùng chung vật liệu, bật GPU instancing. Đo FPS cả 15 khu, ngưỡng ≥ 90. |
| Luồng sáng của người khác lệch hướng | Đồng bộ pitch. Kiểm trên 2 máy: chủ phòng nhìn lên trần, máy khách thấy luồng sáng chĩa lên. |

## 6. Claude tự quyết (bạn xem lại)
- 5 khu có điểm sáng: hall, kitchen, chapel, library, bedroom.
- Thông số đèn pin: 15 m, 55°/30°, 4000 K. Chỉ đèn của mình đổ bóng.
- Đèn pin bật sẵn khi vào trận.
- Ánh sáng mờ 3 m quanh người.
- Ma không dùng được đèn pin.
- Hitbox boss 0,45 m. NavMesh agent 0,45 m, voxel 0,05 m.
- Danh sách 14 đồ mới. Ngưỡng 80 món thật/phòng, 140 loại, 20–30 món `Mess`/phòng.
- Vụn thấp xếp nhóm `clutter` (tính vào đếm), không phải dressing.
- Điểm sáng đặt ở đèn dầu/nến trên bàn, không ở đèn trần.
- Cửa đóng vẫn chặn NavMesh.

## 7. Để sau
- Pin cạn và nhặt pin (cách B).
- Ma làm chập chờn hoặc tắt đèn pin khi boss đến gần.
- Âm thanh bấm đèn (M5b).
