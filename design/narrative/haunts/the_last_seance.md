# the_last_seance — Buổi gọi hồn cuối / The Last Séance

## Loại
- Không có kẻ phản bội (cả nhóm đấu boss).
- Không cần luật chọn kẻ phản bội.

## Kích hoạt ưu tiên
- Omen: `black_candle` (nến của Hội Nến Đen).
- Khu: `chapel` hoặc `candle_passage`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Đêm Nến Đen năm 1896, bà Cordelia gọi hồn trong nhà nguyện và có thứ trả lời. Buổi lễ chưa bao giờ được khép: ba ngọn nến nghi lễ bị bỏ cháy dở, mỗi ngọn ở một nơi khác nhau vì khách bỏ chạy mỗi người một hướng. "Vị khách" được gọi lên không có gì ác ý, chỉ là chưa ai nói lời tiễn. Giờ các bạn là những người ngồi vào bàn, sau ngần ấy năm. Căn nhà muốn buổi lễ kéo dài mãi, và bầy bóng là những khách còn ngồi lại.

## Phe người sống: mục tiêu
**Đọc xong lời tiễn ở cả 3 ngọn nến nghi lễ (seal), rồi vị khách sẽ ra đi.**
- Nến nằm ở phòng ngẫu nhiên xa điểm xuất phát. Đứng trong 2 m để đọc, thời gian = max(2 s, 8 s - 0.5 s x Knowledge) theo Knowledge cao nhất trong tầm.
- Không cần giết Boss. Giết được thì tốt vì nó bớt đuổi, nhưng không phải điều kiện thắng.

## Phe phản bội hoặc boss: mục tiêu
**Giữ buổi lễ không bao giờ kết thúc.** Boss "Vị Khách" và các Shade "khách ngồi lại" săn người sống gần nhất (AI có sẵn); người đứng đọc ở nến thường bị tìm tới trước. Chúng thắng khi không còn ai sống.

## Thiết lập khi Haunt bắt đầu
- 1 Boss "Vị Khách" ở phòng haunt (xa người sống nhất).
- Shade: số người chơi trừ 1 (3 người thì 2 Shade, 5 người thì 4), xuất hiện rải ở các khu gần phòng haunt.
- 3 seal = 3 ngọn nến nghi lễ, ở phòng ngẫu nhiên xa điểm xuất phát.
- Không có phản bội; mọi người sống cùng phe.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss "Vị Khách" | Có sẵn (máu 6 mỗi người, 5 xúc xắc, tốc độ 3) | Đánh bằng đòn tâm linh (tuỳ chọn boss tâm linh của Milestone 10). Không cần giết để thắng |
| Shade "khách ngồi lại" | Có sẵn (3 xúc xắc, tốc độ 3.5, tầm 1.8 m) | Số = số người chơi lúc bắt đầu trừ 1 |
| 3 seal "nến nghi lễ" | Có sẵn | Chỉ đổi chữ |
| `black_candle` | Có sẵn (Omen) | Người giữ nó đọc lời tiễn như có thêm +2 Knowledge |

## Luật thắng/thua
- Người sống thắng khi: cả 3 seal đã phá (đã đọc lời tiễn).
- Phe quái thắng khi: số người sống bằng 0.
- Cùng lúc: nếu người cuối chết trong cùng tick seal thứ 3 vỡ thì người sống thắng (lời tiễn đã đọc xong).
- Boss hay Shade chết không đổi điều kiện nào ở trên.
- Hoà: không có.

## Nhịp diễn biến
1. **Mở màn:** nến nghi lễ bừng sáng một lần trong nhà nguyện, rồi tắt. Boss ở phòng haunt, bầy Shade bắt đầu lang thang.
2. **Leo thang:** nhóm tìm nến. Nến là ánh sáng nhỏ trong bóng tối, và cũng là nơi quái đã biết sẽ có người đến.
3. **Khủng hoảng:** người Knowledge cao phải đứng yên đọc trong lúc đồng đội cầm chân quái. Ai đọc lâu nhất là người dễ bị vây.
4. **Kết:** ngọn nến cuối tắt, tiếng ghế kéo vang cả căn nhà, rồi im.

## Vai trò của voice/bộ đàm và đèn pin
- Người đọc nến không nên bật đèn pin: vệt sáng dẫn quái tới. Nhưng tắt đèn thì không thấy đường tới nến kế.
- Bộ đàm báo "nến này xong rồi" tiện cho cả nhóm, nhưng đừng nói quá nhiều: người nói to ở nhà nguyện sẽ kéo bầy bóng về đó.
- Cân nhắc đổi chỗ: người Knowledge thấp dẫn quái đi vòng, người Knowledge cao ngồi đọc.

## Hồn ma làm gì
Theo canon: nghe người sống, nói với nhau trên kênh ma. Hồn ma thấy bầy Shade đang đi hướng nào và có thể bàn nhau, nhưng không nói với người sống được. Nhịp kịch bản đặt hồn ma ở vai "khán giả buổi lễ", không có hành động mới.

## Chi phí làm
**Dùng hệ thống có sẵn.** Chỉ đổi dữ liệu và chữ:
- Boss 1, Shade bằng số người, 3 seal.
- Điều kiện thắng là "phá 3 seal"; thua là "mọi người sống chết". Không cần giết Boss và không có phản bội.
- Không có mục [MỚI].

Lưu ý: win check hiện chỉ biết Boss của `walls_hunger`. Kịch bản này không dùng "giết Boss" nên không đụng tới điểm đó.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.the_last_seance.title | Buổi gọi hồn cuối | The Last Séance |
| haunt.the_last_seance.hero_goal | Đọc lời tiễn ở ba ngọn nến. Vị khách sẽ đi khi buổi lễ khép lại. | Read the farewell at three candles. The guest leaves when the rite ends. |
| haunt.the_last_seance.boss_goal | Buổi lễ không được kết thúc. Giữ lại từng người ngồi bàn. | The rite must not end. Keep every guest at the table. |
| haunt.the_last_seance.seal_broken | Lời tiễn thứ {count} đã đọc xong. Còn {remaining} ngọn nến. | Farewell {count} is read. {remaining} candles remain. |
| haunt.the_last_seance.candle_found | {player} đã tìm thấy một ngọn nến nghi lễ ở {area}. | {player} has found a ritual candle in {area}. |
| haunt.the_last_seance.win_heroes | Ngọn nến cuối tắt. Vị khách cúi đầu, rồi không còn ở đó nữa. | The last candle dies. The guest bows, and is gone. |
| haunt.the_last_seance.lose_heroes | Bàn vẫn còn chỗ trống. Buổi lễ sẽ không bao giờ kết thúc. | The table still has empty seats. The rite will never end. |

## Quyết định đã chốt (2026-12-24)
- Giữ kịch bản này. Hai điểm làm nó khác `midnight_rite`:
  - Boss "Vị Khách" đánh bằng đòn tâm linh (trừ Sanity/Knowledge), bật bằng tuỳ chọn boss tâm linh có sẵn từ Milestone 10.
  - Nến cháy lại: đọc xong ngọn nến đầu tiên thì bắt đầu đếm 90 giây. Hết 90 giây mà chưa đọc xong cả 3 ngọn thì mọi ngọn đã đọc cháy lại, phải đọc từ đầu. Nhóm phải tách ra mỗi người một nến.
- Shade = số người chơi lúc bắt đầu trừ 1.
- Đọc nến theo thứ tự bất kỳ.
- Người giữ `black_candle` đọc như có thêm +2 Knowledge.
- Chi phí đổi từ "Có sẵn" thành **Thêm nhỏ**: một bộ đếm 90 giây và luật cháy lại, thêm lợi ích của `black_candle`.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Câu hỏi mở
- 90 giây là số khởi đầu; chỉnh sau khi chơi thử.
