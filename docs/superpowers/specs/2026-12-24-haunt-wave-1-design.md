# Thiết kế: Haunt đợt 1 — khung kịch bản chung và 3 kịch bản mới

Ngày: 2026-12-24. Dựa trên các quyết định đã chốt trong `design/narrative/haunts/`:
- [`the_last_seance.md`](../../../design/narrative/haunts/the_last_seance.md)
- [`nannys_lullaby.md`](../../../design/narrative/haunts/nannys_lullaby.md)
- [`count_in_the_dark.md`](../../../design/narrative/haunts/count_in_the_dark.md)

Mỗi file có mục "Quyết định đã chốt"; khi mục đó mâu thuẫn với phần trên của chính file đó thì mục "Quyết định đã chốt" thắng.

Ký hiệu:
- **[đã chốt]** = chủ dự án chọn.
- **[đề xuất]** = Claude quyết, sửa được.
- **[để người làm]** = người làm tự quyết.

## 1. Ý định

Game hiện có 2 Haunt: `walls_hunger` (cả nhóm đấu Boss) và `midnight_rite` (kẻ phản bội, Shade, 3 ấn). Chơi vài ván là lặp lại.

Đợt 1 thêm 3 kịch bản mà luật đã chốt và **không phụ thuộc tính năng nào chưa làm**:

| Kịch bản | Chất riêng |
|---|---|
| `the_last_seance` | Cả nhóm đấu Boss tâm linh; đọc lời tiễn ở 3 ngọn nến trong 90 giây kể từ ngọn đầu, trễ thì nến cháy lại |
| `nannys_lullaby` | Đảo phe phá ấn: kẻ phản bội đi ru 3 chiếc nôi, người sống đi lay tỉnh |
| `count_in_the_dark` | Trốn tìm trong tối tới hồi chuông cuối; kẻ phản bội nhìn xuyên tường, chết thì sống lại |

Thêm 3 kịch bản vào cách làm hiện tại (mỗi kịch bản một `if` trong luật thắng chung) thì file chung phình to và dễ làm hỏng kịch bản cũ. Vì vậy đợt 1 dựng trước một **khung kịch bản chung** [đã chốt: cách B].

Đợt 2 (`echo_in_the_wire`, `false_frequency`) cần thể lực #83 và hồn ma #84. Hai tính năng đó thiết kế riêng, rồi thêm vào plan thành phần 2.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Khung kịch bản chung. `walls_hunger` và `midnight_rite` chuyển sang khung, chơi y như cũ.
- 3 kịch bản mới chơi trọn được trong ván có 3–5 người, cả host lẫn client.
- Chọn kẻ phản bội theo luật riêng của từng kịch bản, thay cho chọn ngẫu nhiên.
- Hồi sinh người chơi (cho kẻ phản bội của `count_in_the_dark`).
- Chữ hiển thị Việt/Anh qua bảng Localization "UI".

**Ngoài phạm vi**
- Âm thanh: tiếng chuông, tiếng ru, tiếng tích tắc. Đợt này dùng chữ trên màn hình, thêm tiếng khi làm M5b (#76).
- "Kích hoạt ưu tiên" (Omen hay khu nào thì ra kịch bản nào). Host vẫn chọn kịch bản ngẫu nhiên.
- Thể lực (#83), hồn ma giúp người sống (#84), các kịch bản đợt 2.
- Cân bằng số liệu: mọi con số là số khởi đầu, chỉnh sau khi chơi thử.

**Điều phải tránh**
- Không máu me, không đồ vật sau khoảng năm 1900.
- Không lấy tên hay nội dung của board game gốc.
- Không làm `walls_hunger` hay `midnight_rite` chơi khác đi.
- Không thêm màn hình hay câu hỏi bật lên giữa trận.

## 3. Khung kịch bản chung [đã chốt: cách B]

### 3.1 Trách nhiệm của một kịch bản
Mỗi kịch bản là một component trên cùng GameObject với `HauntNetwork`, tự lo 3 việc:

| Việc | Khi nào | Ghi chú |
|---|---|---|
| Chọn kẻ phản bội | Ngay trước khi Haunt bắt đầu, trên host | Kịch bản không có kẻ phản bội thì bỏ qua |
| Dựng trận | Khi Haunt bắt đầu, trên host | Sinh quái, đặt vật thể, cộng chỉ số, bắt đầu bộ đếm |
| Báo ai thắng | Mỗi lần host kiểm (hiện 0,25 giây một lần) | Trả về `None` nếu trận chưa xong |

`HauntNetwork` chỉ hỏi kịch bản đang chạy, không biết gì về Boss, ấn hay nôi.
- Bỏ `HauntNetwork.BossAlive` và `HauntNetwork.SealsBroken`, cùng các nhánh theo id trong `HauntOutcome.Evaluate`.
- Danh sách kịch bản (`HauntScenarios.All`: id, có kẻ phản bội không, Boss đánh kiểu gì) giữ trong Game.Core như cũ.

### 3.2 Luật thuần trong Game.Core [đề xuất]
- Luật thắng và các con số của mỗi kịch bản viết thành hàm thuần trong Game.Core, test bằng EditMode giống `HauntOutcome` bây giờ.
- Component kịch bản chỉ gom trạng thái (ai còn sống, nôi nào ngủ, đồng hồ điểm mấy hồi) rồi gọi hàm thuần.
- Thứ tự xử lý khi hai việc xảy ra cùng lúc (ghi trong từng kịch bản dưới đây) nằm trong hàm thuần, có test riêng.

### 3.3 Thông tin chung mỗi lần kiểm thắng [đề xuất]
Host gom một lần rồi đưa cho kịch bản:
- số người sống phe người;
- kẻ phản bội còn sống không;
- kẻ phản bội còn trong trận không (đã rời trận hay chưa).

Hiện nay "kẻ phản bội chết" và "kẻ phản bội rời trận" bị gộp làm một. `count_in_the_dark` cần tách hai trường hợp này, vì kẻ phản bội chết thì sống lại, còn rời trận thì người sống thắng.

### 3.4 Chọn kẻ phản bội [đã chốt theo từng file]
| Kịch bản | Luật | Dự phòng |
|---|---|---|
| `midnight_rite` | Ngẫu nhiên (như cũ) | — |
| `count_in_the_dark` | Với mỗi người, lấy khoảng cách tới người sống gần nhất; ai có số lớn nhất là kẻ phản bội | Hoà (chênh dưới 0,5 m): người mở Omen làm Haunt nổ ra, nếu thuộc nhóm hoà; không thì Knowledge cao nhất trong nhóm hoà; vẫn hoà thì ngẫu nhiên |
| `nannys_lullaby` | Người giữ `cracked_doll` (danh sách Omen đang giữ đã có: `heldOmens`, gồm id thẻ và người giữ) | Chưa ai giữ thì người mở Omen làm Haunt nổ ra |

"Người mở Omen làm Haunt nổ ra" là `sender` của lần `OmenPickedServer` dẫn tới Haunt. Host phải giữ lại giá trị này cho tới lúc chọn.

### 3.5 Hồi sinh [đề xuất]
- Thêm cách đưa một hồn ma trở lại thành người sống trên host: đặt vị trí, đặt lại chỉ số, đặt phe.
- Mọi thứ cái chết đã tắt phải được bật lại: thân hình, va chạm, đánh nhau, kênh voice (từ kênh ma về voice gần và bộ đàm), HUD.
- Đây là phần dễ sót nhất, vì trạng thái hồn ma lan ra nhiều component. Người làm liệt kê đủ trước khi code, bằng cách đọc `HauntNetwork.Deaths` và các chỗ đọc `IsAlive`.
- Vị trí người chơi do máy chủ sở hữu (owner) quyết (`NetworkTransform` theo owner). Dời người chơi phải đi qua đường dời phía owner. Đường dời này dùng chung cho hồi sinh và cho việc đưa kẻ phản bội tới khu xa nhất (mục 5).
- Túi đồ và bộ đàm: lúc chết, `BecomeGhostServer` xoá túi đồ và lấy bộ đàm. Hồi sinh trả lại **đúng túi đồ và bộ đàm lúc chết**, nên phải lưu một bản trước khi xoá. [đề xuất]

### 3.6 Cộng chỉ số khi lộ mặt [đã chốt]
- Kẻ phản bội được **Might +2** khi Haunt bắt đầu, trong `count_in_the_dark` và `nannys_lullaby`.
- Áp như các lần đổi chỉ số khác, nên vẫn chặn ở mức tối đa của chỉ số.
- "Chỉ số lúc lộ mặt" = bộ chỉ số ngay sau khi cộng Might +2, tức chỉ số sau khám phá cộng thêm Might +2. Lưu một bản lúc này cho hồi sinh. [đề xuất]

### 3.7 Vật thể giữ nút của kịch bản [đề xuất]
Ba kịch bản đều có "đứng trong 2 m cạnh một vật":
- nến và bánh răng: tự tiến khi người phù hợp đứng gần, giống ấn của `midnight_rite`;
- nôi: ru và lay tỉnh.

Dùng lại cách của ấn:
- vị trí là một ô khu (`GridCell`);
- trạng thái nằm trong `NetworkList` của component kịch bản;
- host tính tiến độ mỗi lần tick;
- client vẽ theo danh sách.

Nôi **không** cần bấm nút: kẻ phản bội đứng trong 2 m là đang ru, người sống đứng trong 2 m là đang lay. Như vậy khớp cách ấn đang làm (đứng gần là tiến) và không cần thêm phím. [đề xuất; file `nannys_lullaby` ghi "giữ", ở đây hiểu là đứng giữ vị trí]

### 3.8 Đặt vật thể [đã chốt cho nôi; đề xuất cho phần còn lại]
- Nhà chỉ mở dần khi có người mở cửa: khu chưa ai mở thì không tồn tại khi Haunt bắt đầu. Mọi vật thể chỉ đặt vào **khu đã mở**.
- Nến, bánh răng: như ấn hiện có (`HauntRooms.PickSeals`). Mỗi vật một khu khác nhau, ưu tiên khu không phải phòng xuất phát.
- Nôi [đã chốt]: như trên; nếu `nursery` đã mở thì một nôi luôn nằm ở `nursery`.
- Trong một khu, vật đặt ở tâm khu như ấn hiện có [để người làm: dời sang chỗ trống gần tâm nếu tâm bị đồ đạc chiếm].

## 4. `the_last_seance` — Buổi gọi hồn cuối

| Mục | Luật |
|---|---|
| Kẻ phản bội | Không có |
| Boss "Vị Khách" | Sinh ở khu xa người sống nhất (như `walls_hunger`). **Đánh bằng đòn tâm linh** (`bossAttack: Psychic`, có sẵn từ Milestone 10). Giết được nhưng không thắng gì |
| Shade | Số người chơi trừ 1, sinh rải quanh khu của Boss |
| 3 ngọn nến | Đọc như phá ấn: thời gian = max(2 s, 8 s − 0,5 s × Knowledge), lấy Knowledge cao nhất trong tầm 2 m |
| `black_candle` | Người giữ nó đọc như có thêm **+2 Knowledge** (chỉ khi đọc nến; không đổi chỉ số thật) |
| Đọc dở | Không còn người sống nào trong tầm 2 m của một ngọn đang đọc dở: tiến độ ngọn đó **về 0** [đã chốt]. Khác ấn của `midnight_rite` (ấn giữ tiến độ), nên nến có luật tiến độ riêng |
| Nến cháy lại | Ngọn đầu tiên đọc xong thì bắt đầu đếm **90 giây**. Hết 90 giây mà chưa đủ 3 ngọn: **mọi ngọn**, cả đã đọc lẫn đang đọc dở, quay về tiến độ 0 [đã chốt], bộ đếm tắt; đọc xong ngọn đầu tiên lần nữa thì đếm lại từ đầu |
| Người sống thắng | Đủ 3 ngọn đã đọc |
| Quái thắng | Không còn người sống |
| Cùng lúc | Ngọn thứ 3 xong cùng lúc người cuối chết: người sống thắng |

**HUD**
- Số nến đã đọc dùng lại dòng đếm ấn có sẵn (`hud.seals`).
- Khi bộ đếm 90 giây đang chạy: thêm dòng "Nến sẽ cháy lại sau {seconds} giây".
- Nến cháy lại: báo "Các ngọn nến đã cháy lại".
- Chữ trong file kịch bản: `seal_broken`, `candle_found`, `win_*` [để người làm: `candle_found` có thể bỏ nếu không có lúc nào hợp để hiện].

Hình nến: dùng model nến có sẵn (`candles`) [đề xuất].

## 5. `nannys_lullaby` — Lời ru của bà vú

| Mục | Luật |
|---|---|
| Kẻ phản bội | Người giữ `cracked_doll` (xem 3.4). Might +2. Có **cả đòn vật lý (chuột trái) và đòn tâm linh (chuột phải) dù không cầm `planchette`** |
| Vị trí kẻ phản bội | Khi Haunt bắt đầu, kẻ phản bội được đưa tới khu đã mở xa người sống nhất (như chỗ sinh Boss) [đã chốt] |
| Shade | ceil(số người sống phe người / 2), không tính kẻ phản bội; sinh gần các nôi, chia đều cho các nôi |
| 3 nôi | Đặt theo 3.8. Trạng thái: thức / đang ru / ngủ |
| Ru | Kẻ phản bội còn sống, đứng trong 2 m: tiến độ tăng; đủ **10 giây** thì nôi ngủ |
| Mất tiến độ ru | Kẻ phản bội rời tầm 2 m, hoặc bị một đòn **trúng** (trừ ít nhất 1 điểm): tiến độ về 0. Đòn trượt không làm mất tiến độ |
| Lay tỉnh | Người sống đứng trong 2 m một nôi đang ngủ: đủ **3 giây** thì nôi thức lại, tiến độ ru về 0 |
| Cả hai cùng đứng cạnh nôi | Đang thức: kẻ phản bội vẫn ru được. Đang ngủ: người sống vẫn lay được [đề xuất] |
| Kẻ phản bội thấy nôi | Thấy vị trí cả 3 nôi xuyên tường, chỉ kẻ phản bội thấy. Người sống tự tìm |
| Người sống thắng | Kẻ phản bội chết |
| Kẻ phản bội thắng | Cả 3 nôi cùng ngủ, hoặc không còn người sống |
| Cùng lúc | Kẻ phản bội chết cùng lúc nôi thứ 3 ngủ: người sống thắng (xét cái chết trước) |
| Kẻ phản bội rời trận | Người sống thắng |

**Báo cho người chơi**
- Nôi ngủ: "Nôi ở {area} đã ngủ. Còn {remaining} nôi chưa ngủ." (mọi người).
- Nôi được lay: "{player} đã lay nôi ở {area} tỉnh dậy." (mọi người).
- Bắt đầu ru một nôi: "Tiếng ru đang đến gần {area}.", chỉ người sống ở **cùng khu** với nôi thấy. Dòng chữ này tạm thay tiếng ru cho tới khi có âm thanh.

**Hình nôi:** dùng model `crib` có sẵn [đề xuất]. Lúc ngủ phát một ánh sáng mờ [để người làm] để người tới gần nhận ra.

**Đòn tâm linh không cần item:** thêm một quyền "được dùng đòn tâm linh" do kịch bản cấp cho kẻ phản bội. Kiểm ở cả hai chỗ đang đọc `ItemBonus.HasPsychicAttack`: phía host (`PsychicCaster`) và HUD (`PsychicHud`).

## 6. `count_in_the_dark` — Đếm trong bóng tối

| Mục | Luật |
|---|---|
| Kẻ phản bội | Xem 3.4. Might +2. Không Boss, không Shade |
| Đồng hồ ở `hall` | 6 hồi. Hồi đầu điểm sau 60 giây, mỗi hồi sau cách 60 giây. Hồi thứ 6 là hồi cuối (tổng 360 giây nếu không ai phá bánh răng) |
| 3 bánh răng | Đặt như ấn (3.8). Phá như ấn, theo Knowledge người sống. Phá xong một cái thì **đồng hồ điểm ngay một hồi** (tính vào 6 hồi), và hồi kế tiếp đếm lại 60 giây từ lúc đó [đề xuất cách hiểu "nhảy nhanh thêm một hồi"] |
| Mỗi hồi chuông | Kẻ phản bội thấy **mọi người sống xuyên tường trong 5 giây**. Mọi người thấy "Chuông sảnh điểm. Còn {count} hồi." |
| Lúc khác | Kẻ phản bội thấy **vệt đèn pin đang bật** của người sống xuyên tường. Không thấy người tắt đèn |
| Kẻ phản bội chết | **Không** thành hồn ma bình thường [đã chốt]: màn hình tối, dòng chữ "Bạn sẽ trở lại ở hồi chuông kế tiếp" kèm đếm giây. Không di chuyển, không nhìn, không vào kênh ma, không nghe ai |
| Sống lại | Ở `hall` vào hồi chuông kế tiếp, với chỉ số lúc lộ mặt (3.6), túi đồ và bộ đàm lúc chết (3.5) |
| Người sống | Giữ nguyên chỗ đang đứng; không có điểm xuất hiện mới |
| Người sống thắng | Hồi cuối điểm và còn ít nhất 1 người sống. Hoặc kẻ phản bội rời trận |
| Kẻ phản bội thắng | Không còn người sống trước hồi cuối |
| Cùng lúc | Hồi cuối điểm cùng lúc người cuối chết: người sống thắng |

Giết kẻ phản bội không còn là đường thắng [đã chốt]; nó chỉ câu giờ cho tới hồi kế tiếp.

**Hồi cuối điểm đúng lúc kẻ phản bội đang chết:** người sống thắng, không hồi sinh.

**Nhìn xuyên tường** [đề xuất cách làm]:
- Chỉ vẽ trên máy của kẻ phản bội, không gửi gì thêm qua mạng. Vị trí người chơi và trạng thái đèn pin đã đồng bộ sẵn.
- Người sống: một hình bóng phát sáng mờ, vẽ đè lên tường (không bị che).
- Vệt đèn: một hình nón mờ theo hướng đèn pin, cũng vẽ đè lên tường.
- [để người làm] Chọn cách vẽ: vật liệu riêng vẽ không bị che, hoặc một lớp vẽ riêng của URP.

**Chữ:** theo bảng trong file kịch bản. `chime` cần `{count}` = số hồi còn lại.

## 7. Phần code bị ảnh hưởng (để người lập kế hoạch tham khảo)

| Chỗ | Việc |
|---|---|
| `Game.Core/HauntScenarios.cs` | Thêm 3 id. `Pick` giữ luật ≥ 2 người cho kịch bản có kẻ phản bội |
| `Game.Core/HauntOutcome.cs` | Thay bằng luật thắng thuần của từng kịch bản |
| `Game.Haunt/HauntNetwork*.cs` | Hỏi kịch bản đang chạy để chọn kẻ phản bội và biết ai thắng. Nhớ người mở Omen gây Haunt. Tách "kẻ phản bội chết" và "rời trận" |
| `WallsHungerScenario`, `MidnightRiteScenario`, `SealView` | Chuyển sang khung. Phần ấn dùng chung cho nến và bánh răng |
| `PlayerLife`, `HauntNetwork.Deaths` và các chỗ xử lý chết | Hồi sinh |
| `PsychicCaster`, `PsychicHud` | Quyền dùng đòn tâm linh do kịch bản cấp |
| Generator (`tools/unity/CreateMenuAndNetworkAssets.cs` hoặc chỗ đang gắn component kịch bản) | Gắn 3 component mới |
| `tools/unity/localization/ui-strings.tsv`, `HauntText` | Chữ mới; `HauntText.AllKeys` gồm cả chữ riêng từng kịch bản để test bắt key thiếu |
| Tên khu | Chưa có tên hiển thị cho khu. Thêm tên Việt/Anh cho 15 khu để điền `{area}` [đề xuất] |
| Màn kết quả | Hiện thêm câu kết riêng của kịch bản (`haunt.<id>.win_*`, `lose_heroes`) dưới dòng thắng/thua chung `result.*` [đề xuất] |
| `PlayerLife.BecomeGhostServer`, `VoiceRouting`, camera người chơi | Trạng thái "chờ sống lại" của kẻ phản bội `count_in_the_dark`: không bay, không kênh ma, màn hình tối |

## 8. Kiểm tra

**EditMode**
- Luật thắng của cả 5 kịch bản, kể cả mọi dòng "Cùng lúc".
- Chọn kẻ phản bội: xa nhất, hoà dưới 0,5 m, người giữ `cracked_doll`, chưa ai giữ.
- Đồng hồ: điểm theo 60 giây; bánh răng làm điểm ngay và đếm lại; hồi cuối.
- Nến: rời tầm thì về 0; 90 giây, cháy lại cả ngọn đang đọc dở, đếm lại; +2 Knowledge của `black_candle`.
- Nôi: ru 10 giây, lay 3 giây, đòn trúng làm mất tiến độ còn đòn trượt thì không.
- Đặt vật thể: chỉ vào khu đã mở; ưu tiên `nursery`.
- Mọi key chữ có trong bảng Localization.
- `walls_hunger` và `midnight_rite`: test cũ vẫn xanh sau khi chuyển khung.

**2 bản chạy (host trong Editor, client bản build)**
- Mỗi kịch bản mới chơi tới cả hai kết cục. Chữ hiện đúng ngôn ngữ trên cả hai máy.
- `count_in_the_dark`: kẻ phản bội chết thì thấy màn hình tối, không nghe kênh ma; sống lại ở `hall` với túi đồ cũ, đi lại, đánh, nói được.
- `the_last_seance`: rời nến đang đọc dở thì tiến độ về 0.
- `nannys_lullaby`: kẻ phản bội xuất hiện ở khu xa người sống nhất.
- `nannys_lullaby`: client làm kẻ phản bội bắn được đòn tâm linh dù không cầm `planchette`.
- `walls_hunger`, `midnight_rite` vẫn thắng thua như cũ.

## 9. Để người làm tự quyết
- Tên lớp, interface hay lớp cha cho khung kịch bản.
- Cách vẽ xuyên tường, ánh sáng của nôi, cách dời vật khỏi đồ đạc.
- Chữ HUD phụ không có trong file kịch bản (bộ đếm nến, nến cháy lại): người làm đặt key, Việt/Anh theo giọng của file kịch bản.

## 10. Đã quyết thêm sau lần đọc độc lập (2026-12-24)
- [đã chốt] Kẻ phản bội `count_in_the_dark` chết thì chờ trong màn hình tối, không thành hồn ma bình thường.
- [đã chốt] Nến đọc dở về 0 khi không còn ai trong tầm; nến cháy lại xoá cả ngọn đang đọc dở.
- [đã chốt] Kẻ phản bội `nannys_lullaby` được đưa tới khu xa người sống nhất khi Haunt bắt đầu.
- [đề xuất] Hồi sinh trả lại túi đồ và bộ đàm lúc chết, chỉ số lúc lộ mặt.
- [đề xuất] Thêm tên Việt/Anh cho 15 khu; màn kết quả hiện câu kết riêng của kịch bản.
- [đề xuất] Shade của `nannys_lullaby` tính theo người sống phe người.
