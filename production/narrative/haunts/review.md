# Duyệt nhất quán 16 kịch bản Haunt (ND-CONSISTENCY)

- Người duyệt: narrative-director. Ngày: 2026-12-22.
- Đối chiếu với: `canon-brief.md`, `brief.md` (mục 2 lore Wexley, mục 3 mẫu, mục 5 luật), 6 dữ kiện kỹ thuật đã xác minh trong code (đèn pin đồng bộ, bộ đàm cục bộ, win check 1 Boss, không nhận giọng, không thả/đưa đồ, chưa rõ host biết ai đang chạy).

## Kết luận: **CONCERNS**

- Không có mâu thuẫn phá nền canon. Cả 16 giữ đúng luật lõi: kẻ phản bội lộ ngay, quái theo phe kẻ phản bội, không xúc xắc khi đánh, đèn pin vô hạn, không máu me, không đồ sau 1900.
- Lore Wexley khớp brief (Augustin, Cordelia, Merrow, Ada/Edwin, Crane, Tiếng Vọng; mốc 1874/1881/1896/1899). Một chỗ lệch thời đại đã sửa (`the_last_seance`).
- Chữ hiển thị: 16/16 có `title`, `hero_goal`, `traitor_goal`/`boss_goal`; mọi ô VI+EN đủ, ≤120 ký tự, biến khớp hai ngôn ngữ (kiểm bằng script).
- Lỗi lặp lại nhiều nhất: viết như thể Omen nằm trong túi và đưa/thả được (6 file). Đã sửa.
- Còn lại là chuyện thiết kế: 3 cặp trùng ý, 1 chiến thuật "im lặng là thắng", 1 thế thua chắc, và chưa rõ các khu cố định có luôn xuất hiện trong mỗi trận.
- Không đối chiếu được với nội dung haunt của "Betrayal at House on the Hill" (không có nguồn để đọc). Chỉ xác nhận được: không dùng tên hay nhân vật của trò đó.

## Bảng 16 kịch bản

| id | Tên VI | Phản bội? | Chi phí (sau sửa) | Độ khác biệt | Khuyến nghị | Lý do |
|---|---|---|---|---|---|---|
| `portrait_gaze` | Ánh nhìn chân dung | Không | Thêm nhỏ | cao | **Làm sớm** | Một phép kiểm nón đèn trên host; khác hẳn `walls_hunger` |
| `count_in_the_dark` | Đếm trong bóng tối | Có | Thêm nhỏ | cao | **Làm sớm** | Không quái, dùng dữ liệu đèn có sẵn; trốn tìm thuần P1/P2 |
| `nannys_lullaby` | Lời ru của bà vú | Có | Thêm nhỏ | cao | **Làm sớm** | Đảo phe seal, một vật tương tác; khác rõ `midnight_rite` |
| `echo_in_the_wire` | Tiếng vọng trong bộ đàm | Không | Thêm nhỏ | cao | **Làm sớm** | Dùng lại seal + Boss; cờ bộ đàm dùng lại cho `hush_house`. Cần vá "im lặng là thắng" |
| `the_last_seance` | Buổi gọi hồn cuối | Không | Có sẵn | thấp | Làm sau | Rẻ nhất (chỉ dữ liệu) nhưng gần `midnight_rite` bỏ kẻ phản bội |
| `false_frequency` | Tần số giả | Có | Thêm nhỏ (đầu trên) | cao | Làm sau | Dùng nghe lén hay nhất, nhưng 4 thứ mới; nhóm 3 người ngã 1 là thua |
| `the_lamplighter` | Người thắp đèn | Có | Thêm nhỏ (đầu trên) | vừa | Làm sau | Hợp P1, nhưng trùng nhịp "trụ tới chuông" với `count_in_the_dark` |
| `caught_in_the_beam` | Bắt trong vệt sáng | Không | Thêm nhỏ (đầu trên) | vừa | Làm sau | Trùng "một soi, một đánh" với `portrait_gaze`, đắt hơn (ẩn hình phía client) |
| `shepherd_of_shades` | Người chăn bóng | Có | Thêm nhỏ | vừa | Làm sau | Luật dắt bầy bằng đèn khá hay; còn lại gần `midnight_rite` bỏ seal |
| `wexley_twins` | Cặp song sinh nhà Wexley | Không | Thêm nhỏ | vừa | Làm sau | Cần sửa win check cho 2 Boss; ép chia tổ tốt |
| `the_masters_keeper` | Người canh giấc ông chủ | Có | Thêm nhỏ | vừa | Làm sau | Vòng canh 12 m tạo khác biệt; vẫn là "giết Boss" |
| `last_way_out` | Lối ra cuối cùng | Không | Thêm nhỏ (đầu trên) | cao | Làm sau | Kịch bản thoát duy nhất, nhưng cần cơ chế thả/nhặt đồ mới |
| `hush_house` | Căn nhà nín thở | Không | Thêm nhỏ* (bản dự phòng); Cần hệ thống mới (bản mic) | vừa | Làm sau | *Phụ thuộc host biết ai đang chạy (chưa xác minh); trùng ý với `echo_in_the_wire` |
| `the_unwitting_heir` | Người thừa kế mù tịt | Có | Cần hệ thống mới | cao | Làm sau | Chuỗi lệnh riêng tư + giao diện mới; còn ca chưa định nghĩa (xem dưới) |
| `the_sleepwalker` | Đứa trẻ mộng du | Không | Cần hệ thống mới | cao | Làm sau | NPC hộ tống + đưa/thả Omen; đắt nhất |
| `servants_ledger` | Sổ của gia nhân | Có | Thêm nhỏ | thấp | Cân nhắc bỏ | Brief giữ vì "Có sẵn"; nay thành Thêm nhỏ (Boss trong kịch bản phản bội) nên mất lý do rẻ |

Tổng: 8 có phản bội / 8 không. Chi phí: 1 Có sẵn, 13 Thêm nhỏ, 2 Cần hệ thống mới. Brief dự kiến 5 Có sẵn; người viết đã hạ đúng `the_masters_keeper`, `servants_ledger`, `wexley_twins` xuống Thêm nhỏ vì win check chỉ biết 1 Boss, và `shepherd_of_shades` vì luật đèn.

Phân bố Omen kích hoạt cân: `bone_whistle` 4, `black_candle` 4, `cracked_doll` 4, `rusted_key` 3, không Omen 1.

## Đã sửa

- `caught_in_the_beam.md`: câu hỏi mở "vệt đèn có đồng bộ dạng nón không" → ghi đã xác minh là làm được.
- `echo_in_the_wire.md`: thêm luật 0 cho lúc chưa ai bấm bộ đàm (trước đó không định nghĩa Boss đi đâu): đuổi người gần nhất bằng AI có sẵn. Bỏ ý "ném bộ đàm hỏng" (game không thả đồ được), thay bằng bộ đàm hỏng vì `static_burst`.
- `last_way_out.md`: `bone_whistle` (Omen) bị liệt kê như vật rải dọc đường → `chamomile_tea`. `great_key` "thả được, nhặt lại được" → đánh dấu [MỚI], thêm mục 4 vào Chi phí, nhãn thành "đầu trên". Chữ `door_waiting` VI "ở sảnh" → "ở lối vào" (`sảnh` là `hall`, cửa ở `entry`).
- `nannys_lullaby.md`, `servants_ledger.md`, `the_masters_keeper.md`, `the_lamplighter.md`: luật chọn kẻ phản bội viết "giữ Omen trong túi", "nhiều bản", "để trong rương/rơi dưới đất" → sửa thành: người giữ Omen (Omen không chiếm ô túi, chỉ có một chiếc, không đưa/thả được); chưa ai tìm thấy thì người mở Omen.
- `the_lamplighter.md`: `win_traitor` "Đèn cuối cùng tắt" không khớp luật (thắng ở 12 đèn tắt hoặc ≥8 khi chuông ngân) → "Quá nhiều đèn đã tắt" / "Too many lamps have died".
- `shepherd_of_shades.md`: bỏ `bone_whistle` khỏi dòng vật rải; câu hỏi mở gọi nó là "Item" → "Omen"; luật dắt bầy bằng đèn ghi "chưa xác minh" → đã xác minh.
- `the_last_seance.md`: "sau gần một thế kỷ" ngầm chốt thời hiện tại (~1990), canon chưa chốt → "sau ngần ấy năm". Quái "ưu tiên người gần nến" là luật AI mới, mâu thuẫn nhãn Có sẵn → đổi thành AI có sẵn (người gần nhất).
- `the_sleepwalker.md`: búp bê "trong túi", "túi đầy thì rơi xuống chân" → Omen không chiếm ô túi; rơi khi chết và chuyền tay đánh dấu [MỚI], thêm vào Chi phí; sửa `hero_goal` VI+EN ("trong túi" → "bên mình" / "with you"); trả lời câu hỏi mở về thả đồ bằng dữ kiện đã xác minh.
- `the_unwitting_heir.md`: kích hoạt ghi `old_map` (Item) là Omen → `rusted_key`. Đoạn "vật bị đoạt", "bỏ vào túi" → viết lại theo luật Omen/không đưa-thả.
- `wexley_twins.md`: `twin_down` luôn báo "tiếng ngân nga tắt" kể cả khi Edwin chết trước → tách `twin_down_ada` / `twin_down_edwin`. `lose_heroes` "hai bóng gặp nhau" không đúng mọi ca thua → viết lại.

## Cần người dùng quyết

1. **Khu cố định có luôn xuất hiện không?** Bố cục ngẫu nhiên, 15 khu lấy từ danh sách ~60 tên. Các kịch bản chốt khu: `hall` (đồng hồ, chỗ Boss xuất hiện), `entry` (cửa trước), 3/5 khu cánh trẻ con (nôi), `nursery`→`chapel` (Ada), `map_room`/`safe_room`/`portrait_room`... (chuỗi lệnh). Cần lập trình viên xác nhận, hoặc chốt một luật chung: khu thiếu thì thay bằng phòng xa người sống nhất.
2. **`echo_in_the_wire`: im lặng là thắng.** Không ai bấm bộ đàm thì Boss đứng yên, nhóm phá seal thong thả. Đề xuất: im quá N giây thì Boss đuổi người gần nhất (như luật 40 giây của `hush_house`).
3. **Cơ chế thả/nhặt/chuyền đồ** (`last_way_out`, `the_sleepwalker`, một phần `the_unwitting_heir`): làm một cơ chế chung một lần hay bỏ các luật đó?
4. **Cặp trùng ý, chọn một cho đợt đầu:** `caught_in_the_beam` ↔ `portrait_gaze` (soi rồi đánh); `count_in_the_dark` ↔ `the_lamplighter` (kẻ phản bội, trụ tới chuông); `echo_in_the_wire` ↔ `hush_house` (Boss săn theo tiếng).
5. **Đồng hồ trong truyện** ở `count_in_the_dark` (360 s), `last_way_out` (8 phút), `the_lamplighter` (600 s): duyệt dùng [ĐẾM NGƯỢC] cho 3 kịch bản?
6. **`caught_in_the_beam`: người sống cuối cùng không gây được sát thương** (cần người khác soi), nên thua chắc. Chấp nhận, hay cho tự soi với nửa sát thương như người viết đề xuất?
7. **Giữ hay bỏ `servants_ledger` và `the_last_seance`:** cả hai gần `midnight_rite`. `the_last_seance` là kịch bản duy nhất không tốn code.
8. **`the_unwitting_heir`: chưa định nghĩa khi cả 3 vật của chuỗi A/B/C đều đang trong tay người sống.** Cần luật dự phòng (ví dụ bỏ lệnh 1).
9. **`shepherd_of_shades`: thêm đường thắng "hạ hết Shade"**, lệch brief ("cách thắng duy nhất"). Duyệt hay thay bằng sinh thêm Shade theo thời gian?
10. **`hush_house`: chọn bản dự phòng (không mic)**, và cần xác minh host có biết ai đang chạy không trước khi chốt.

## Đề xuất 4 kịch bản làm trước

| # | id | Vì sao |
|---|---|---|
| 1 | `portrait_gaze` | Rẻ: một phép kiểm "Boss trong nón đèn" trên host (đã xác minh làm được) và 2 hằng số. Khác `walls_hunger` ngay từ giây đầu. Dựng xong phép kiểm nón đèn thì dùng lại được cho `caught_in_the_beam`, `shepherd_of_shades`, `the_sleepwalker`. |
| 2 | `count_in_the_dark` | Không quái, không seal. Chỉ cần một lớp hiển thị riêng cho kẻ phản bội từ dữ liệu đèn có sẵn, cộng một đồng hồ. Trốn tìm trong tối là thể loại chưa có trong game, và là ca rõ nhất của P1/P2. |
| 3 | `nannys_lullaby` | Kịch bản phản bội khác `midnight_rite` nhất với giá thấp: một vật tương tác 3 trạng thái, đảo phe nghi lễ. Giọng truyện mạnh (bà vú tận tụy). |
| 4 | `echo_in_the_wire` | Kịch bản duy nhất biến bộ đàm thành mồi (P3). Dùng lại seal + Boss + win check 1 Boss. Cờ "đang bấm bộ đàm" làm một lần, dùng lại cho `hush_house`. Cần chốt mục 2 ở trên trước khi làm. |

Bộ 4 này gồm 2 có phản bội, 2 không; phủ đủ đèn pin (1, 2), giọng nói (4), nghi lễ (3); không cần 2 Boss, NPC hay thả đồ.
