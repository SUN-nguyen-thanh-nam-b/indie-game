# echo_in_the_wire — Tiếng vọng trong bộ đàm / Echo on the Wire

## Loại
- Không có kẻ phản bội (cả nhóm đấu boss).
- Không cần luật chọn kẻ phản bội.

## Kích hoạt ưu tiên
- Omen: `bone_whistle` (tiếng hú không ai thổi, hợp với thứ học giọng qua dây).
- Khu: `bell_room` (chuông và tiếng rè cùng một nhịp).
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Tiếng Vọng trả lời Đêm Nến Đen năm 1896 nhưng chưa bao giờ có miệng. Nó chỉ học: học nhịp chuông, học lời ru, và giờ là học giọng các bạn qua tiếng rè của bộ đàm. Mỗi lần ai đó bấm nút và nói, nó nghe được giọng đó rõ như đứng sát tai, rồi đi tìm. Ba chuông cộng hưởng trong nhà giữ nó lại; vỡ cả ba thì nó mất chỗ bám. Muốn phá chuông phải phối hợp, mà phối hợp thì phải nói.

## Phe người sống: mục tiêu
**Phá 3 chuông cộng hưởng (seal) để Tiếng Vọng mất chỗ bám, hoặc hạ nó.**
- Chuông đặt ở phòng ngẫu nhiên, xa điểm xuất phát. Phá bằng cách đứng trong 2 m, thời gian = max(2 s, 8 s - 0.5 s x Knowledge) theo Knowledge cao nhất trong tầm.
- Hạ Boss cũng thắng (đường phụ, rất khó vì máu 6 mỗi người).

## Phe phản bội hoặc boss: mục tiêu
**Tìm người vừa lên tiếng trên bộ đàm và loại họ khỏi cuộc chơi.** Tiếng Vọng không muốn gì khác ngoài giọng nói. Nó thắng khi không còn ai sống.

## Thiết lập khi Haunt bắt đầu
- 1 Boss "Tiếng Vọng" xuất hiện ở phòng haunt (xa người sống nhất).
- Không có Shade.
- 3 seal ở phòng ngẫu nhiên xa điểm xuất phát.
- Mọi bộ đàm còn nguyên; `spare_walkie` vẫn có trong nhà như cũ.

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss "Tiếng Vọng" | Có sẵn (Boss: máu 6 mỗi người, 5 xúc xắc, đòn cận chiến vật lý, tốc độ 3 m/s) | Khác Boss thường: đi xuyên tường, xuyên vật cản, xuyên trần/sàn và dịch chuyển được (xem "Quyết định đã chốt") |
| Luật săn theo bộ đàm | [MỚI] | Mục tiêu = người đang bấm nút nói bộ đàm (xem bên dưới) |
| Cờ mạng "đang bấm bộ đàm" | [MỚI] | Host hiện chưa biết ai đang bấm; client phải gửi cờ này |
| 3 seal "chuông cộng hưởng" | Có sẵn | Chỉ đổi chữ |

**Luật mục tiêu của Boss (host kiểm tra mỗi tick):**
0. Từ lúc Haunt bắt đầu tới lần bấm đầu tiên: Boss đuổi người sống gần nhất (AI Boss có sẵn).
1. Có người sống đang bấm bộ đàm: Boss đi thẳng tới người gần Boss nhất trong số đó (xa mấy cũng tính, tường không cản).
2. Không ai bấm: Boss đi tới vị trí người cuối cùng nhả nút, đứng yên ở đó tới khi có người bấm lại.
3. Boss luôn đánh người sống nào lọt vào tầm 1.8 m, bất kể luật 1-2.
4. Nói bằng giọng gần (proximity) không làm Boss đổi mục tiêu. Hồn ma nói trên kênh ma cũng không.

## Luật thắng/thua
- Người sống thắng khi: cả 3 seal đã phá, HOẶC Boss hết máu.
- Boss thắng khi: số người sống bằng 0 (mọi người đã thành hồn ma).
- Cùng lúc: người sống chết hết trong cùng tick với seal thứ 3 vỡ thì Boss thắng (người cuối đã chết trước khi chuông kịp vỡ). Host xử lý theo thứ tự sự kiện trong tick.
- Hoà: không có. Nếu mọi bộ đàm hỏng thì Boss đứng yên ở điểm cuối và người sống vẫn phá được seal trong im lặng.

## Nhịp diễn biến
1. **Mở màn:** tiếng rè đều đều lan khắp nhà. Ai bấm nút lần đầu sẽ thấy Boss quay hướng về mình.
2. **Leo thang:** nhóm quyết định tách ra phá chuông. Ai báo vị trí qua bộ đàm là kéo Boss về phía mình, người khác được yên.
3. **Khủng hoảng:** bộ đàm hỏng vì `static_burst`, có người phải chọn giữa im lặng và gọi cứu. Có người cố tình bấm để câu Boss khỏi chuông.
4. **Kết:** chuông thứ ba vỡ, hoặc kênh im lặng vì không còn ai nói.

## Vai trò của voice/bộ đàm và đèn pin
- Bộ đàm là mồi: nói để phối hợp thì bị săn, im lặng thì mù thông tin. Kẻ gọi mồi phải chạy.
- Voice gần an toàn hơn nhưng chỉ nghe được tới phòng kế bên. Nhóm phải học cách ra hiệu bằng vệt đèn pin (bật tắt F).
- Đèn pin không ảnh hưởng luật Boss: nó săn tiếng chứ không săn ánh sáng, nên tắt đèn không giúp tránh bộ đàm.
- Người có bộ đàm bị `static_burst` làm hỏng buộc phải im lặng trên kênh (chỉ còn voice gần) tới khi tìm được `spare_walkie`.

## Hồn ma làm gì
Theo canon: nghe người sống, nói với nhau trên kênh ma. Kênh ma không tính là bấm bộ đàm. Hồn ma thấy rõ Boss đang đi tới ai nên có thể bàn với nhau, nhưng người sống không nghe được.

## Chi phí làm
**Thêm nhỏ.**
- [MỚI] Cờ mạng "đang bấm bộ đàm" (client gửi host) vì hiện trạng thái bấm là cục bộ.
- [MỚI] Một luật chọn mục tiêu AI cho Boss (mục 3 ở trên).
- Còn lại dùng seal, Boss, điều kiện thắng đã có. Điều kiện "hết máu Boss" khớp win check hiện có (1 Boss).

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.echo_in_the_wire.title | Tiếng vọng trong bộ đàm | Echo on the Wire |
| haunt.echo_in_the_wire.hero_goal | Phá ba chuông cộng hưởng. Mỗi lần bấm bộ đàm là gọi nó tới. | Break three resonance bells. Every radio call draws it in. |
| haunt.echo_in_the_wire.boss_goal | Tìm người vừa lên tiếng trên kênh. Đừng để ai im lặng sống sót. | Find whoever just spoke on the channel. Leave no one silent alive. |
| haunt.echo_in_the_wire.seal_broken | Chuông cộng hưởng thứ {count} đã vỡ. Còn {remaining} chuông. | Resonance bell {count} is broken. {remaining} left. |
| haunt.echo_in_the_wire.boss_locked | Nó nghe giọng {player} trên kênh và đang tới. | It heard {player} on the channel and is coming. |
| haunt.echo_in_the_wire.boss_waiting | Kênh im lặng. Nó đứng lại ở {area}, lắng nghe. | The channel is silent. It waits in {area}, listening. |
| haunt.echo_in_the_wire.win_heroes | Tiếng rè tắt hẳn. Căn nhà nín lặng, và các bạn ra được. | The static dies. The house falls quiet, and you can leave. |
| haunt.echo_in_the_wire.lose_heroes | Kênh vẫn còn rè, nhưng không ai trả lời nữa. | The channel still hisses, but no one answers anymore. |

## Quyết định đã chốt (2026-12-24)
Thay cho "Luật mục tiêu của Boss" ở trên. Boss có 3 trạng thái, host kiểm mỗi tick:

| Trạng thái | Boss làm gì | Chuyển khi |
|---|---|---|
| Đứng chờ | Đứng yên tại chỗ | Có người sống trong bán kính 8 m (tính xuyên tường) thì sang Đuổi người đó. Quá 30 giây không ai vào thì sang Đi săn người sống gần nhất |
| Đuổi / Đi săn | Lướt thẳng về phía mục tiêu với tốc độ 3 m/s (bằng người đi bộ), xuyên tường, vật cản, trần và sàn | Mục tiêu ra xa quá 15 m thì quay về Đứng chờ tại chỗ đó, đếm lại 30 giây |
| Bất kỳ trạng thái nào | Có người bấm bộ đàm: Boss hiện ra cách người đó khoảng 2 m, rít tiếng rè khoảng 1 giây rồi đánh, sau đó Đuổi người đó | Giữa hai lần dịch chuyển phải cách 10 giây. Ai bấm trong 10 giây đó thì Boss chuyển sang Đuổi người vừa bấm, không dịch chuyển. Hai người bấm cùng lúc: tới người bấm trước |

- Boss đánh cận chiến vật lý (trừ Might/Speed), theo luật xúc xắc ngầm của Milestone 10. Không dùng đòn tâm linh.
- Boss đi 3 m/s, bằng người đi bộ, nên kịch bản này **cần cơ chế thể lực (stamina)** cho người chơi: chạy làm cạn thể lực, buộc người chơi đi bộ chờ hồi. Thể lực là tính năng chung cho mọi kịch bản, thiết kế riêng.
- Nói bằng giọng gần, hoặc hồn ma nói trên kênh ma, không làm Boss dịch chuyển.
- `static_burst` giữ như cũ.
- Bỏ dòng chữ `boss_locked` và `boss_waiting`: cách Boss hiện ra đã đủ rõ.
- Chi phí vẫn là thêm nhỏ: di chuyển thẳng bỏ qua bản đồ đường đi, dịch chuyển, bộ máy 3 trạng thái, cờ "đang bấm bộ đàm" từ client lên host.

## Câu hỏi mở
- Bán kính 8 m, ngưỡng bỏ đuổi 15 m, 30 giây và 10 giây là số khởi đầu; chỉnh sau khi chơi thử và sau khi có thể lực.
