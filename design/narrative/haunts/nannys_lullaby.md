# nannys_lullaby — Lời ru của bà vú / Nanny's Lullaby

## Loại
- Có kẻ phản bội.
- Cách chọn: người đang giữ `cracked_doll` lúc Haunt bắt đầu (Omen không nằm trong ô túi và hiện không đưa/thả được, nên đó là người đã mở ra nó). Dự phòng: chưa ai tìm thấy búp bê thì người mở Omen làm Haunt nổ ra.
- Chỉ có một `cracked_doll`, nên không có chuyện hai người cùng thoả. Nếu người mở Omen cũng là người cầm búp bê thì chọn người đó.

## Kích hoạt ưu tiên
- Omen: `cracked_doll`.
- Khu: `nursery` hoặc `night_nursery`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Bà Merrow vẫn ru hai đứa trẻ nhà Wexley như mọi đêm, kể cả khi Ada và Edwin không còn ở đó. Bà chưa từng quên rằng phải đủ ba chiếc nôi thì căn phòng mới yên. Búp bê của Ada chọn một người ở nhóm làm đôi tay mới của bà: người đó không muốn hại ai, chỉ thấy mình hát khẽ rồi đi từng phòng một. Bà vú tận tụy, không độc ác. Đó mới là điều đáng sợ.

## Phe người sống: mục tiêu
**Đừng để 3 chiếc nôi cùng ngủ. Hạ người ru, hoặc lay tỉnh nôi trước khi đủ ba.**
- Người sống thắng ngay khi người ru (kẻ phản bội) chết.
- Nôi nào đã ngủ có thể lay tỉnh lại: đứng trong 2 m và giữ 3 giây.

## Phe phản bội hoặc boss: mục tiêu
**Ru ngủ cả 3 chiếc nôi cùng lúc.** Kẻ phản bội đứng trong 2 m của nôi và ru liên tục 10 giây để nôi ngủ. Nôi ngủ giữ nguyên cho tới khi có người sống lay tỉnh. Cũng thắng nếu mọi người sống đã chết.

## Thiết lập khi Haunt bắt đầu
- Kẻ phản bội hiện ngay là "người mặc đen"; xuất hiện tại phòng haunt (xa người sống nhất).
- 3 chiếc nôi [MỚI], mỗi chiếc ở một khu khác nhau trong cánh trẻ con: `nursery`, `night_nursery`, `nanny_room`, `schoolroom`, `toy_store`. Chọn ngẫu nhiên 3 trong 5 khu, mỗi khu một nôi.
- Shade: 1 cho mỗi 2 người sống, làm tròn lên (khác `midnight_rite`, nơi Shade nhiều hơn).
- Không có Boss. Không có seal.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Kẻ phản bội | Có sẵn | Người chơi bình thường, góc nhìn thứ nhất |
| Shade "đứa bé trong bóng" | Có sẵn (máu 3, sát thương 1, tốc độ 3.5) | Theo phe kẻ phản bội |
| Nôi (vật tương tác) | [MỚI] | Trạng thái: thức / đang ru / ngủ. Chỉ lưu id và trạng thái |
| Hành động "ru" | [MỚI] | Chỉ kẻ phản bội dùng. Đứng trong 2 m, giữ 10 s, rời tầm hoặc bị đánh thì tiến độ về 0 |
| Hành động "lay tỉnh" | [MỚI] | Chỉ người sống dùng. Đứng trong 2 m, giữ 3 s |
| `cracked_doll` | Có sẵn (Omen) | Chỉ dùng để chọn kẻ phản bội |

## Luật thắng/thua
- Người sống thắng khi: kẻ phản bội chết (một chỉ số về mức thấp nhất).
- Kẻ phản bội thắng khi: tại một thời điểm, cả 3 nôi đều đang ở trạng thái "ngủ", HOẶC số người sống (không tính kẻ phản bội) bằng 0.
- Cùng lúc: nếu kẻ phản bội chết trong cùng tick nôi thứ 3 ngủ thì người sống thắng. Host xử lý cái chết trước.
- Nôi đã bị lay tỉnh quay về "thức", tiến độ ru về 0.
- Hoà: không có. Kẻ phản bội đứng yên mãi ở nôi cũng không làm gì được ngoài ru; người sống cứ thế có thể lay tỉnh hoặc vây đánh.

## Nhịp diễn biến
1. **Mở màn:** nhạc ru khe khẽ vang lên từ cánh trẻ con. Một bạn của nhóm đã mặc đen, mắt nhìn xa xăm.
2. **Leo thang:** nôi thứ nhất ngủ, tiếng ru đổi nhịp. Nhóm chia người đi giữ nôi hai và ba.
3. **Khủng hoảng:** hai nôi đã ngủ, nôi cuối đang chạy đồng hồ ru. Cần người sống lao tới lay tỉnh ngay một nôi cũ.
4. **Kết:** kẻ phản bội ngã xuống và tiếng ru dứt, hoặc cả ba nôi lặng im.

## Vai trò của voice/bộ đàm và đèn pin
- Kẻ phản bội nghe lén bộ đàm nên người sống bàn "ai đi nôi nào" phải nói gọn, hoặc nói bằng voice gần ở chỗ kín.
- Nôi đang ru phát tiếng ru nghe được ở khu đó (âm thanh, không cần mic): người sống nghe là biết nôi nào bị động.
- Đèn pin: bật thì thấy nôi và Shade, nhưng cũng cho kẻ phản bội biết đồng đội ở đâu. Người lay nôi nên tắt đèn khi đến gần.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau trên kênh ma. Không có hành động mới. Hồn ma thấy được nôi nào sắp ngủ và nói với nhau, nhưng không báo cho người sống được.

## Chi phí làm
**Thêm nhỏ.**
- [MỚI] Vật tương tác "nôi" với 3 trạng thái (thức, đang ru, ngủ) và hai hành động giữ nút (ru, lay tỉnh).
- [MỚI] Một điều kiện thắng đếm: "cả 3 nôi đang ngủ".
- Dùng sẵn: chọn kẻ phản bội theo Omen, Shade, win check "kẻ phản bội chết" và "mọi người sống chết".
- Cơ chế giống seal nhưng đổi phe và có trạng thái đảo ngược, nên không dùng lại nguyên được.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.nannys_lullaby.title | Lời ru của bà vú | Nanny's Lullaby |
| haunt.nannys_lullaby.hero_goal | Đừng để ba chiếc nôi cùng ngủ. Hạ người ru hoặc lay nôi tỉnh dậy. | Never let three cradles sleep at once. Stop the singer or wake them. |
| haunt.nannys_lullaby.traitor_goal | Ru cả ba chiếc nôi ngủ cùng lúc. Bà vú đang chờ. | Lull all three cradles at once. Nanny is waiting. |
| haunt.nannys_lullaby.cradle_asleep | Nôi ở {area} đã ngủ. Còn {remaining} nôi chưa ngủ. | The cradle in {area} sleeps. {remaining} cradles still awake. |
| haunt.nannys_lullaby.cradle_woken | {player} đã lay nôi ở {area} tỉnh dậy. | {player} woke the cradle in {area}. |
| haunt.nannys_lullaby.lullaby_near | Tiếng ru đang đến gần {area}. | A lullaby is drifting toward {area}. |
| haunt.nannys_lullaby.win_heroes | Tiếng ru dứt. Cả nhà thở ra, và {player} nhớ lại tên mình. | The song stops. The house exhales, and {player} remembers their name. |
| haunt.nannys_lullaby.win_traitor | Ba chiếc nôi đều lặng im. Bà vú mỉm cười, đêm nay đủ cả. | All three cradles are still. Nanny smiles. They are all here. |

## Câu hỏi mở
- Số giây ru (10) và lay tỉnh (3) cần playtest; đây là con số khởi đầu, chưa phải thiết kế chốt.
- Người ru có nên bị chậm lại khi đang giữ nút để người sống kịp phản ứng?
- Cho kẻ phản bội thấy vị trí nôi trên bản đồ, hay để cả hai phe tự tìm?
- Có cần chữ riêng "người mặc đen là người cầm búp bê" khi nó là người chơi bình thường, hay chỉ nói "{player}"?
