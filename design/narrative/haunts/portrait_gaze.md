# portrait_gaze — Ánh nhìn chân dung / The Portrait's Gaze

## Loại
- Không có kẻ phản bội (cả nhóm đấu boss).
- Cách chọn kẻ phản bội: không áp dụng.

## Kích hoạt ưu tiên
- Omen: `black_candle` (ngọn nến cháy không khói, hợp với chuyện ánh sáng và cái nhìn).
- Khu: `portrait_room`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Augustin Wexley cho vẽ chân dung mình năm 1881 và bắt hoạ sĩ vẽ lại ba lần, vì "đôi mắt chưa đủ chăm chú". Bức thứ ba treo ở `portrait_room`. Người hầu kể nó chỉ nhúc nhích khi không ai nhìn. Đêm nay khung tranh trống rỗng, và thứ từng nằm trong đó đang đi qua nhà. Nó muốn được nhìn mãi mãi, nên không chịu nổi bị soi vào: ánh sáng làm nó đứng sững như tranh, bóng tối làm nó sống lại.

## Phe người sống: mục tiêu
**Soi nó cho đứng yên, rồi giết nó.**
- Một người giữ vệt đèn pin trên Boss, những người khác đánh.
- Boss đứng im khi bị vệt đèn của ít nhất một người sống chiếu trúng, nhưng chỉ được tổng cộng 5 giây rồi nó vùng ra (xem "Quyết định đã chốt").

## Phe phản bội hoặc boss: mục tiêu
Boss (cái bóng của Augustin) muốn thoát khỏi mọi vệt sáng và đuổi người sống gần nhất. Nó không săn theo âm thanh, chỉ theo khoảng cách. Mục tiêu của nó: hạ hết người sống.

## Thiết lập khi Haunt bắt đầu
- 1 Boss xuất hiện ở phòng haunt (xa người sống nhất). Máu: 6 mỗi người sống, như canon.
- Shade: 1 mỗi 2 người sống, làm tròn lên (3-5 người: 2-3 Shade). Xuất hiện rải ở các khu giữa Boss và người sống.
- Không có seal.
- Khung tranh trống ở `portrait_room` chỉ là bối cảnh, không có tác dụng luật.
- Không có kẻ phản bội, không ai bị đánh dấu "đen".

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss (Augustin) | Có sẵn | 5 xúc xắc, tốc độ 3 khi không bị soi |
| Boss bị soi | [MỚI] hành vi | Tốc độ 0, không tấn công, vẫn nhận sát thương |
| Boss thoát sáng | [MỚI] hành vi | Tốc độ [MỚI: 4,5] trong lúc bị soi mất; trở lại 3 sau 3 giây |
| Shade | Có sẵn + luật chọn mục tiêu [MỚI] | Máu 3, 3 xúc xắc, tốc độ 3,5; đèn không làm nó chậm hay đứng im, nhưng nó ưu tiên đuổi người đang soi trúng Boss |
| Đèn pin | Có sẵn | Là "vũ khí" chính: vệt đèn đóng băng Boss |

"Bị soi" = ngực Boss (cao 1,4 m) nằm trong hình nón vệt đèn pin đang bật của một người **còn sống**, có tầm nhìn thẳng (không qua tường). Ánh đèn dầu/nến của khu không tính.

## Luật thắng/thua
- Người sống thắng khi: Boss về máu 0.
- Boss thắng khi: không còn người sống nào (mọi người đã thành hồn ma).
- Cùng lúc: nếu Boss về máu 0 và người sống cuối cùng chết trong cùng một lần host xử lý, tính người sống thắng (host áp sát thương lên Boss trước).
- Shade chết hay còn không ảnh hưởng kết quả.
- Không có hoà, vì Boss luôn đuổi và luôn bị giết được.

## Nhịp diễn biến
1. **Mở màn:** tiếng khung tranh kẽo kẹt ở `portrait_room`, rồi bước chân chậm, đều, đang đến.
2. **Học luật:** người đầu tiên vô tình soi trúng Boss thấy nó đông cứng giữa bước đi. Cả nhóm hiểu: đèn là chìa khoá.
3. **Leo thang:** Shade buộc người cầm đèn rời mắt khỏi Boss; chỉ cần một giây lệch vệt là Boss lao tới.
4. **Khủng hoảng:** người cầm đèn chết hoặc hết chỗ đứng, nhóm phải chuyền "ánh nhìn" cho người khác giữa lúc Boss đang lao.
5. **Kết:** Boss ngã trong vệt sáng cuối, hoặc cả nhà tối hẳn.

## Vai trò của voice/bộ đàm và đèn pin
- Đèn pin: người sống phải bật đèn để giữ Boss, nhưng ai soi trúng Boss thì Shade đuổi người đó. Ngừng soi là thoát sự chú ý của Shade, nhưng thả Boss.
- Giọng gần: "Giữ đèn! Đừng nhúc nhích!" phải hét kịp, vì chỉ người gần mới nghe. Bộ đàm dùng để báo Boss đang ở khu nào.
- Phân công theo vai: một người soi, những người khác đánh từ bên hông để khỏi chắn vệt.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau. Hồn ma không dùng đèn pin nên không giữ được Boss.

## Chi phí làm
**Thêm nhỏ.**
- [MỚI] Host kiểm tra "Boss có nằm trong nón đèn pin của người sống không" mỗi tick; đóng băng Boss khi có.
- [MỚI] Hằng số tốc độ khi thoát sáng (4,5) và thời gian hồi (3 giây).
- [MỚI] Bộ đếm "quen sáng" của Boss (soi dồn 5 giây, miễn nhiễm 6 giây).
- [MỚI] Shade ưu tiên người đang soi trúng Boss.
- Dùng lại: Boss, Shade, kiểm tra thắng khi giết Boss, kiểm tra thua khi hết người sống.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.portrait_gaze.title | Ánh nhìn chân dung | The Portrait's Gaze |
| haunt.portrait_gaze.hero_goal | Soi nó cho đứng im, rồi hạ nó. Đừng để vệt đèn trượt. | Pin it in your beam, then bring it down. Don't let the light slip. |
| haunt.portrait_gaze.boss_goal | Thoát khỏi ánh sáng. Rồi đến lượt chúng nó. | Slip out of the light. Then it is their turn. |
| haunt.portrait_gaze.boss_free | Nó thoát khỏi vệt sáng! | It breaks free of the light! |
| haunt.portrait_gaze.win_heroes | Khung tranh lại trống. Không ai nhìn nó nữa. | The frame is empty again. No one is looking. |
| haunt.portrait_gaze.lose_heroes | Cả nhà chìm vào tối. Nó ngắm các bạn mãi. | The whole house goes dark. It watches you forever. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

**Boss "quen sáng":**
- Bị soi dồn đủ 5 giây thì Boss vùng ra và đèn vô hiệu trong 6 giây. Nó lao 4,5 m/s trong 3 giây đầu, rồi về 3 m/s.
- Khi không bị soi, thời gian đã dồn giảm dần, nên tắt bật đèn liên tục không lách được luật.
- Nhiều người cùng soi không kéo dài thêm, nên không cần luật đẩy lùi Boss.
- Giữ máu 6 mỗi người.

**Shade:**
- Khi có người đang soi trúng Boss, Shade ưu tiên đuổi người đó. Không ai soi thì đuổi người gần nhất như thường.
- Giữ số lượng 1 mỗi 2 người sống, làm tròn lên. Shade chết không sinh lại.

**Khác:**
- Chỉ đèn pin mới tính; đèn dầu và nến trong khu không ảnh hưởng Boss. Soi qua tường không tính.
- Vệt đèn trượt khỏi Boss trước khi đủ 5 giây: Boss cũng lao 4,5 m/s trong 3 giây, nhưng soi trúng lại thì vẫn đứng im.
- Hiện máu Boss "Augustin: x%", dùng `BossHealthKey` trong `HauntScenarios` như `echo_in_the_wire`.
- Bỏ chữ `boss_frozen`. `boss_free` chỉ hiện khi Boss tự vùng ra.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).
- Thời gian đã dồn giảm 0,5 giây cho mỗi giây không bị soi (chốt khi làm).
- Người hoặc Shade đứng giữa đèn và Boss cũng che vệt đèn; hồn ma thì không (chốt khi làm).
- Làm trước `shepherd_of_shades` và `caught_in_the_beam`: hai kịch bản đó dùng lại phép kiểm "nằm trong vệt đèn".

## Câu hỏi mở
- Mốc 5 giây, 6 giây, 3 giây, tốc độ 4,5 m/s và nhịp giảm thời gian đã dồn là số khởi đầu; chỉnh sau khi chơi thử.
