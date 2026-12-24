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
- Shade: 1 cho mỗi 2 người sống, làm tròn lên (khác `midnight_rite`, nơi Shade nhiều hơn). Shade xuất hiện gần các nôi để canh nôi, không đứng ngẫu nhiên.
- Kẻ phản bội được Might +2 khi lộ mặt.
- Không có Boss. Không có seal.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Kẻ phản bội | Có sẵn | Người chơi bình thường, góc nhìn thứ nhất. Có cả đòn vật lý (chuột trái) và đòn tâm linh "lời ru" (chuột phải) dù không cầm planchette |
| Shade "đứa bé trong bóng" | Có sẵn (3 xúc xắc khi đánh và khi đỡ, tốc độ 3.5) | Theo phe kẻ phản bội; canh gần nôi |
| Nôi (vật tương tác) | [MỚI] | Trạng thái: thức / đang ru / ngủ. Chỉ lưu id và trạng thái |
| Hành động "ru" | [MỚI] | Chỉ kẻ phản bội dùng. Đứng trong 2 m, giữ 10 s. Rời tầm, hoặc bị một đòn **trúng** (trừ ít nhất 1 điểm), thì tiến độ về 0; đòn trượt không làm mất tiến độ |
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
- Dùng lại đòn tâm linh của Milestone 10; chỉ thêm quyền cho kẻ phản bội dùng mà không cần planchette.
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

## Quyết định đã chốt (2026-12-24)
- Kẻ phản bội được Might +2 khi lộ mặt. Không sống lại: hạ kẻ phản bội vẫn là đường thắng chính của người sống.
- Shade xuất hiện gần các nôi để canh nôi.
- Bà vú có đòn tâm linh "lời ru" (trừ Sanity/Knowledge) mà không cần planchette, cùng với đòn vật lý.
- Chỉ đòn trúng mới làm tiến độ ru về 0; đòn trượt thì không.
- Kẻ phản bội không bị chậm lại khi đang ru, vì đã phải đứng yên trong 2 m.
- Kẻ phản bội thấy vị trí cả 3 nôi. Người sống tự tìm, nghe tiếng ru và đọc dòng chữ "Nôi ở {area} đã ngủ".
- Không cần chữ riêng cho người cầm búp bê; dùng "{player}".
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Câu hỏi mở
- Số giây ru (10) và lay tỉnh (3) là số khởi đầu; chỉnh sau khi chơi thử.
