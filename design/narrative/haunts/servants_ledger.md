# servants_ledger — Sổ của gia nhân / The Servants' Ledger

> **Đã bỏ (2026-12-25).** Không làm kịch bản này; giữ file để tham khảo.
> - Mọi phần chính đã có ở kịch bản khác: phá 3 seal và kẻ phản bội ngăn phá seal (`midnight_rite`), kẻ phản bội đi cùng Boss (`the_masters_keeper`), ông Crane canh giữ đồ vật (`last_way_out`).
> - Lý do giữ ban đầu là không tốn công, nhưng thực ra vẫn phải làm thêm luật đi tuần cho Boss.
> - Ý chưa dùng, có thể lấy cho kịch bản khác: kẻ phản bội thổi còi gọi Boss tới chỗ mình, 30 giây một lần, cả nhà đều nghe.

## Loại
- Có kẻ phản bội.
- Cách chọn: người đang giữ `bone_whistle` khi Haunt bắt đầu (chỉ có một chiếc; Omen không nằm trong ô túi và không đưa/thả được). Nếu chưa ai tìm thấy, chọn người mở Omen làm Haunt nổ ra.
- Luật dự phòng: người mở Omen là người duy nhất không thể hoà; luôn có kết quả.

## Kích hoạt ưu tiên
- Omen: `bone_whistle`.
- Khu: `servants_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Ông gác cổng Crane giữ một cuốn sổ ghi mọi khoản nợ của gia nhân: tiền công, lỗi vặt, "những bữa ăn chưa trả". Trước khi biến mất ông gọi hết người hầu bằng còi và bắt họ ký. Cuốn sổ rách thành ba trang giấu ở những phòng xa. Đêm nay Crane đi tuần để giữ sổ nguyên vẹn, và một người trong các bạn đã nghe còi, đã ký, và nhận làm thay ông. Ai ghi tên vào sổ thì ở lại nhà.

## Phe người sống: mục tiêu
**Tìm và xé ba trang sổ.**
- Mỗi trang xé bằng cách đứng sát trang một lúc, như phá seal.
- Giết kẻ phản bội không kết thúc trận, và Boss vẫn tiếp tục tuần.

## Phe phản bội hoặc boss: mục tiêu
**Hạ hết người sống**, trước khi đủ ba trang bị xé. Kẻ phản bội và Boss (Crane) cùng canh sổ.

## Thiết lập khi Haunt bắt đầu
- 3 seal = 3 trang sổ, đặt ở phòng ngẫu nhiên xa điểm xuất phát. Gợi ý bối cảnh: `servants_room`, `porter_room`, `lamp_room` (chỉ để viết chữ, không ép vị trí).
- 1 Boss (Crane) xuất hiện ở phòng haunt (xa người sống nhất). Máu 6 mỗi người sống.
- Không có Shade.
- Kẻ phản bội hiện "đen", giữ bộ đàm, nghe lén kênh được.
- Chuông ở `bell_room` ngân một hồi khi Haunt bắt đầu và mỗi lần một trang bị xé (để tính {count}).

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss Crane | Có sẵn | Sát thương 2, tốc độ 3, đi xuyên đồ đạc, phải lọt cửa |
| Luật "đi tuần" của Crane | [MỚI] hành vi | Không đuổi ở xa: đi vòng giữa các trang chưa xé; đuổi người sống trong 8 m |
| Seal ở dạng "trang sổ" | Có sẵn, đổi chữ | Phá trong max(2 s, 8 s - 0,5 s x Knowledge cao nhất tại chỗ) |
| `bone_whistle` | Có sẵn | Chỉ dùng làm điều kiện chọn kẻ phản bội |
| Chuông `bell_room` | [MỚI] chỉ âm thanh | Báo số trang còn lại cho cả nhà |

## Luật thắng/thua
- Người sống thắng khi: cả 3 seal (trang sổ) đã bị phá.
- Kẻ phản bội thắng khi: không còn người sống nào.
- Cùng lúc: nếu trang cuối bị phá và người sống cuối chết trong cùng một lần xử lý, tính người sống thắng (host kiểm seal trước).
- Kẻ phản bội chết **không** là điều kiện thắng. Boss tiếp tục theo phe kẻ phản bội dù người đó đã thành hồn ma.
- Boss chết: không thắng; ý nghĩa duy nhất là bớt một mối đe doạ.
- Seal đã phá không dựng lại được.

## Nhịp diễn biến
1. **Mở màn:** tiếng còi khẽ, rồi chuông. Một người trong nhóm hiện đen và nói mình "đã ký sổ".
2. **Săn trang:** người sống chia ra tìm trang; Crane đi tuần chậm chạp và đều đặn giữa những trang còn lại.
3. **Leo thang:** trang đầu rách, chuông ngân. Crane đổi lộ trình, chỉ còn hai điểm cần canh, nên dày đặc hơn.
4. **Khủng hoảng:** người xé trang cuối phải trụ thêm vài giây trong tầm Crane và kẻ phản bội, trong khi cả hai đang tiến lại.
5. **Kết:** trang cuối rách, chuông ngân lần cuối; hoặc người sống cuối ngã xuống.

## Vai trò của voice/bộ đàm và đèn pin
- Bộ đàm: kẻ phản bội nghe lén. Nói "trang ở {area}" là chỉ đường cho Crane. Phải nói bằng mật hiệu hoặc im.
- Đèn pin: xé trang cần đứng yên vài giây; bật đèn để thấy trang thì lộ, nên người xé phải quyết định có bật hay không.
- Giọng gần: người canh ngoài cửa phải thì thầm để không dụ kẻ phản bội.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau. Hồn ma của người sống thấy được vị trí Crane khi nó rẽ vào phòng, nhưng không báo được (canon).

## Chi phí làm
**Thêm nhỏ** (theo xác nhận kỹ thuật: win check hiện chỉ biết Boss của `walls_hunger`; Boss trong kịch bản có kẻ phản bội cần đổi luật).
- Điều kiện thắng 3 seal và "hết người sống" đã có; **bỏ** điều kiện giết kẻ phản bội.
- [MỚI] Boss trong kịch bản phản bội (luật thắng không phụ thuộc Boss).
- [MỚI] AI đi tuần giữa các seal chưa phá.
- [MỚI] Chọn kẻ phản bội theo `bone_whistle`.

## Khác với `midnight_rite`
| Điểm | `midnight_rite` | `servants_ledger` |
|---|---|---|
| Quái | Shade (nhiều, đuổi) | 1 Boss Crane (ít, tuần) |
| Giết kẻ phản bội | Cũng thắng | Không thắng |
| Áp lực | Số đông | Một mối đe doạ lớn, phải lách |
| Chủ đề | Nghi lễ | Món nợ, tờ giấy |

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.servants_ledger.title | Sổ của gia nhân | The Servants' Ledger |
| haunt.servants_ledger.hero_goal | Tìm và xé ba trang sổ. Giết kẻ phản bội không đủ. | Find and tear out three ledger pages. Killing the traitor is not enough. |
| haunt.servants_ledger.traitor_goal | Giữ sổ nguyên vẹn, cùng Crane. Đừng để ai rời nhà. | Keep the ledger whole, beside Crane. Let no one leave. |
| haunt.servants_ledger.page_torn | Một trang sổ đã rách. Còn {count} trang. | A ledger page is torn. {count} pages remain. |
| haunt.servants_ledger.bell_toll | Chuông gọi người hầu ngân lên. Crane đổi hướng. | The servants' bell tolls. Crane changes course. |
| haunt.servants_ledger.win_heroes | Sổ rách hết. Không còn khoản nợ nào giữ các bạn. | The ledger is in tatters. No debt holds you. |
| haunt.servants_ledger.win_traitor | Sổ còn nguyên. Tên các bạn đã ở trong đó. | The ledger is whole. Your names are written in it. |

## Câu hỏi mở
- Kẻ phản bội có biết vị trí ba trang không? Nếu không biết thì cần thêm cách canh; nếu biết thì phải [MỚI] chỉ báo.
- Crane phải chết được không? Nếu Boss luôn sống thì nhóm 3 người rất khó.
- `bone_whistle` tạo kẻ phản bội nhưng không dùng lại trong trận. Có nên cho kẻ phản bội thổi để gọi Crane tới (hành vi [MỚI])?
- Chuông báo trang rách chỉ báo số, hay báo cả khu? Báo khu sẽ giúp kẻ phản bội nhiều.
