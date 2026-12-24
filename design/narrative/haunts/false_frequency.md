# false_frequency — Tần số giả / False Frequency

## Loại
- Có kẻ phản bội (1 người).
- Chọn kẻ phản bội: người có Knowledge cao nhất khi Haunt bắt đầu. Hoà thì người mở Omen làm Haunt nổ ra, nếu người đó không nằm trong nhóm hoà thì chọn ngẫu nhiên trong nhóm hoà (host rút).
- Kẻ phản bội lộ diện ngay, giữ bộ đàm và nghe lén được kênh bộ đàm.

## Kích hoạt ưu tiên
- Omen: `black_candle` (nến của Hội, +Knowledge).
- Khu: `bell_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Nhà Wexley có mạng ống nói bằng đồng nối các phòng với nhau, để chủ nhà gọi người hầu mà không phải rời ghế. Từ đêm Nến Đen, Tiếng Vọng sống trong những ống đó. Nó học giọng người, và nó đã chọn một người trong nhóm, người hiểu nó nhất, làm tai của nó. Ba cần gạt đồng ở ba phòng xa nhau có thể đồng loạt ngắt mạng ống, nhưng chỉ khi được kéo cùng lúc, đúng như cách Augustin từng khoá nhà vào ban đêm.

## Phe người sống: mục tiêu
**Kéo các cần gạt đồng cùng một lúc để ngắt đường dây của Tiếng Vọng.**
- Mỗi cần gạt sau khi kéo giữ vị trí xuống 5 giây rồi bật lên.
- Thắng khi đủ số cần xuống cùng lúc.
- Số cần cần xuống R = min(3, số người sống phe sống).
- Cần ở 3 khu khác nhau, xa nhau: phải hẹn giờ qua bộ đàm hoặc cử người đứng sẵn.

## Phe phản bội hoặc boss: mục tiêu
Kẻ phản bội: **nghe ra kế hoạch qua bộ đàm và chặn nó**; thắng khi người sống còn ít hơn 2 (không còn đủ tay kéo). Shade giúp kẻ phản bội.

## Thiết lập khi Haunt bắt đầu
- 3 cần gạt đồng **[MỚI]**, đặt ở 3 phòng ngẫu nhiên thuộc 3 khu khác nhau, xa điểm xuất phát (dùng lại cách đặt seal). Không ai biết vị trí trước, phải tìm.
- Shade: số người chơi trừ 1, sinh ở phòng haunt (xa người sống nhất), phe kẻ phản bội.
- Không Boss, không seal. Kẻ phản bội xuất hiện tại chỗ mình đứng.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú (chỉ số, hành vi) |
|---|---|---|
| Cần gạt đồng | [MỚI] | Vật tương tác: người sống trong 1.5 m bấm tương tác để kéo; xuống 5 giây rồi bật lên |
| Kẹt cần | [MỚI] | Kẻ phản bội tương tác với cần: cần bị kẹt 15 giây (không kéo được); mỗi cần chỉ bị kẹt một lần mỗi 30 giây |
| Shade | Có sẵn | 3 xúc xắc, tốc độ 3.5; săn người sống gần nhất |
| Nghe lén kênh | Có sẵn | Kẻ phản bội nghe kênh bộ đàm sau khi lộ diện |
| `spare_walkie` | Có sẵn | Thay bộ đàm hỏng; rải trong vài phòng |

## Luật thắng/thua
- Người sống thắng khi: số cần đang ở vị trí xuống ≥ R, tính tại mọi tick host. R = min(3, số người sống phe sống) tại tick đó.
- Kẻ phản bội thắng khi: số người sống phe sống ≤ 1.
- Kẻ phản bội chết: không kết thúc trận; Shade vẫn săn. Cần không còn bị kẹt nữa.
- Cùng lúc: nếu đủ cần xuống và người sống thứ hai từ cuối ngã trong cùng một tick, người sống thắng (cần xuống được kiểm tra trước).
- Không bế tắc: Shade luôn săn nên đứng yên là bị tìm ra; kẻ phản bội cũng không thể canh cả ba cần.

## Nhịp diễn biến
1. **Mở màn:** người có kiến thức cao nhất đổi sang đồ đen và nghe tiếng rè trong ống tường. Các bạn tản ra tìm cần gạt.
2. **Leo thang:** phát hiện cần đầu tiên, rồi cần thứ hai. Có người đề nghị hẹn giờ qua bộ đàm, và ai cũng nhận ra kẻ phản bội nghe thấy.
3. **Khủng hoảng:** lần kéo đầu bị gián đoạn vì có người vừa hô "ba, hai, một" thì kẻ phản bội đã đứng cạnh cần. Một người ngã; số cần cần xuống giảm.
4. **Kết:** các cần hạ xuống cùng một nhịp thở, mạng ống nói tắt hẳn, hoặc người sống thứ hai cuối cùng ngã.

## Vai trò của voice/bộ đàm và đèn pin
- Bộ đàm đi xa nhưng bị nghe lén; giọng gần an toàn nhưng chỉ tới phòng kế bên. Muốn đồng bộ ba người ở ba khu thì buộc phải dùng bộ đàm, nên phải bàn mật hiệu trước khi tản ra (ví dụ "đèn dầu ở khu mình tắt thì kéo").
- Nói sai kênh là lộ kế hoạch. Nói giả cũng được: lừa kẻ phản bội chạy tới cần sai.
- Đèn pin: vệt đèn chỉ cho kẻ phản bội thấy bạn đang tiến tới cần. Tắt đèn để tới cần, nhưng cần gạt không tìm thấy khi mù.
- Không có luật nào phụ thuộc việc ai đang bấm nói hay lời nói cụ thể.

## Hồn ma làm gì
Theo canon (xem, nghe người sống ở gần, nói với nhau). Hồn ma thấy kẻ phản bội đi đâu nhưng không báo được cho người sống. Đề xuất để mở: xem Câu hỏi mở.

## Chi phí làm
**Thêm nhỏ (mức trên cùng).** Cái mới:
- Cần gạt: vật tương tác, trạng thái xuống 5 giây, đồng bộ cho mọi máy.
- Kiểm tra thắng: đếm cần xuống mỗi tick, R tính theo số người sống.
- Luật kẹt cần của kẻ phản bội (vật tương tác phía phản bội).
- Luật phản bội thắng khi còn ít hơn 2 người sống.
- Kịch bản có kẻ phản bội cùng Shade đã có (giống `midnight_rite`); không cần biết ai đang bấm nút bộ đàm, không dùng nhận giọng nói.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.false_frequency.title | Tần số giả | False Frequency |
| haunt.false_frequency.hero_goal | Kéo {count} cần đồng cùng lúc để ngắt đường dây của Tiếng Vọng. | Pull {count} brass levers at once to cut the Echo's line. |
| haunt.false_frequency.traitor_goal | Nghe kênh bộ đàm, tìm ra kế hoạch, và chặn các cần gạt. | Listen to the radio, learn their plan, and block the levers. |
| haunt.false_frequency.lever_down | Cần ở {area} đã hạ xuống. Giữ trong 5 giây. | The lever in {area} is down. It holds for 5 seconds. |
| haunt.false_frequency.lever_up | Cần ở {area} đã bật lên. | The lever in {area} has sprung back up. |
| haunt.false_frequency.lever_jammed | {player} làm kẹt cần ở {area}. | {player} has jammed the lever in {area}. |
| haunt.false_frequency.win_heroes | Mạng ống tắt hẳn. Tiếng rè dứt, căn nhà im lặng. | The tubes go dead. The static stops and the house is silent. |
| haunt.false_frequency.win_traitor | Không còn đủ tay để kéo. Kênh vẫn rè, và nó vẫn nghe. | Not enough hands left to pull. The line still hisses, and it still listens. |

## Quyết định đã chốt (2026-12-24)
Thay cho phần mục tiêu, luật thắng/thua và hồn ma ở trên khi chúng mâu thuẫn.

**Hồn ma giúp người sống** (luật chung mới cho hồn ma, issue riêng, thiết kế sau khi xem xong các kịch bản):
- Hồn ma nghe cả kênh bộ đàm (chỉ nghe, không nói), ngoài người sống ở gần.
- Người sống không nghe được hồn ma.
- Tín hiệu "hiện hình": hồn ma bấm một phím thì chỗ nó đứng loé sương lạnh mờ kèm tiếng rít khẽ trong 2 giây; hồi 8 giây. Mọi người đều thấy, kể cả kẻ phản bội.

**Gọi hồn vào cần gạt** [MỚI]:
- Người sống đứng ở cần, giữ nút 3 giây để gọi hồn vào cần đó. Từ đó hồn ma cũng gạt được cần này, tới hết trận.
- Kẻ phản bội vẫn làm kẹt được cần đã gọi hồn.
- Người sống phải biết hồn ma đợi ở cần nào; họ chỉ nói được, hồn ma chỉ ra tín hiệu được.

**Luật thắng/thua mới:**
- R tính một lần lúc bắt đầu: min(3, số người sống phe sống lúc đó). Không đổi giữa trận.
- Người sống thắng khi số cần đang xuống ≥ R. Cần do người sống hay hồn ma gạt đều được tính.
- Kẻ phản bội thắng khi không còn người sống phe sống nào (chỉ người sống gọi hồn vào cần được).
- Kẻ phản bội chết: trận chưa kết thúc, Shade vẫn săn, cần không còn bị kẹt nữa.

**Khác:**
- Shade = số người chơi trừ 1. Kẻ phản bội không được cộng Might.
- Mốc 5 giây (cần giữ), 15 giây (kẹt), 3 giây (gọi hồn) là số khởi đầu.
- Shade không tính là người sống.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Câu hỏi mở
- Các mốc thời gian chỉnh sau khi chơi thử.
