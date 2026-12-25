# hush_house — Căn nhà nín thở / The Hushed House

## Loại
- Không có kẻ phản bội (cả nhóm đấu một Boss mù).
- Cách chọn kẻ phản bội: không áp dụng.

## Kích hoạt ưu tiên
- Omen: `cracked_doll` (bà vú Merrow vẫn "suỵt" cho cả nhà im).
- Khu: `chapel` hoặc `nursery`.
- (Hiện host chọn ngẫu nhiên; mục này để dùng sau.)

## Cốt truyện
Sau Đêm Nến Đen, bà Cordelia ra lệnh "Giờ Lặng": cả nhà phải im để nghe thứ đã trả lời. Cả nhà im thật, và không bao giờ nói lại được. Thứ trả lời, **Người Nghe** [MỚI: biệt danh của Boss], không có mắt, chỉ có tai. Nó học được rằng tiếng động nghĩa là có người. Tối nay các bạn là thứ ồn nhất trong nhà.

## Phe người sống: mục tiêu
**Sửa then cửa phòng haunt, dụ Người Nghe vào trong rồi cài then nhốt nó lại.**
- Phòng haunt (xa người sống nhất) có một cánh cửa nặng với then cài bị hỏng ở phía ngoài [MỚI]. Đóng búa tổng cộng 20 giây (cộng dồn) thì then dùng được.
- Không có mồi sẵn: một người phải tự gây tiếng động để dụ nó vào phòng rồi lặng lẽ lách ra.
- Không giết được Người Nghe; đánh nó chỉ gây thêm tiếng động.

## Phe phản bội hoặc boss: mục tiêu
Người Nghe muốn tới chỗ có tiếng động và bắt từng người. Nó không thấy đèn pin, không thấy người đứng yên. Mục tiêu: mọi người sống đều chết.

## Thiết lập khi Haunt bắt đầu
- Boss [MỚI: mù] xuất hiện ở `hall`; không có Shade, không có seal.
- Phòng haunt (xa người sống nhất): cửa có then cài ngoài đang hỏng, tiến trình sửa 0/20 giây.
- Không ai bị gọi tên hay chỉ đường; chỉ có thông báo một lần về khu của phòng haunt (`haunt_room`).

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss "Người Nghe" | Có sẵn, hành vi [MỚI: mù] | 5 xúc xắc, tốc độ 3, không nhận sát thương. Không phản ứng với ánh đèn hay người đứng im, nhưng đánh ai ở trong tầm 1.8 m. |
| Tiếng động (noise event) | [MỚI] | Điểm có toạ độ + bán kính; Boss chỉ nghe được nếu đang nằm trong bán kính. |
| Then cài phòng haunt | [MỚI] | Sửa: đóng búa tổng cộng 20 giây, tiếng búa vang 15 m. Cài: giữ tương tác 2 giây, đứng ngoài phòng. |
| `spare_walkie`, `tonic` | Có sẵn | Walkie dự phòng quan trọng vì bộ đàm có thể hỏng. |

**Nguồn tiếng động** (bán kính là số khởi đầu):

| Nguồn | Bán kính |
|---|---|
| Nói, từ 0,5 giây liền trở lên (Vivox báo ai đang nói) | 8 m |
| Bấm nói bộ đàm | 8 m quanh người bấm |
| Chạy | 10 m |
| Đánh vào Người Nghe | 10 m |
| Bấm F bật/tắt đèn | 6 m |
| Đóng búa sửa then | 15 m |

Đi bộ và đứng im không gây tiếng.

## Luật thắng/thua
- Người sống thắng khi: then đã sửa xong **và** hoàn tất cài then (giữ 2 giây) lúc Boss đang ở trong phòng haunt.
- Boss thắng khi: mọi người sống đã chết (chuyển thành hồn ma).
- Khi then cài hoàn tất mà Boss vừa bước ra khỏi phòng: không tính, tiến trình bị huỷ, kéo lại được.
- Cùng lúc (người cuối chết đúng tick then cài hoàn tất lúc Boss trong phòng): người sống thắng.
- Chống bế tắc: nếu 40 giây liền không có tiếng động nào, Boss đi tới khu có người sống gần nhất (chỉ biết khu, không biết vị trí chính xác) rồi nghe tiếp.

## Nhịp diễn biến
1. **Mở màn:** nhà im đến lạ. Thông báo khu có phòng haunt. Mọi người bỗng thấy tiếng bước chân của chính mình quá to.
2. **Leo thang:** Boss đi theo từng tiếng động; ai nói, chạy hoặc bật đèn thì bị lần ra. Người đóng búa sửa then cần người khác dụ nó đi chỗ khác.
3. **Khủng hoảng:** then đã sửa xong, phải có người dụ nó vào phòng rồi lách ra; một người khác đứng ngoài ở then cài. Boss bắt một người, tiếng chết của người đó là tiếng động lớn nhất trận.
4. **Kết:** then cài sập xuống, hoặc ngôi nhà hoàn toàn nín thở.

## Vai trò của voice/bộ đàm và đèn pin
- Nói gần cũng bị nghe trong 8 m, nên chỉ nói khi nó ở xa. Bộ đàm nói được xa nhưng báo vị trí người bấm.
- Đèn pin: bấm F có tiếng; để đèn bật thì Boss không thấy, nhưng đồng đội thấy đường và bạn đỡ phải chạy. Tắt đèn đi rón rén an toàn hơn nhưng dễ đụng nhau.
- Muốn dụ nó thì chỉ cần lên tiếng: giọng nói vừa là mồi vừa là cái bẫy.

## Hồn ma làm gì
Xem, nghe người sống, nói với nhau trên kênh hồn ma (không tính là tiếng động), và dùng tín hiệu hiện hình (issue #84).

## Chi phí làm
**Thêm nhỏ, ở đầu trên.** Cái mới:
1. Hành vi Boss mù: đi tới tiếng động, luật 40 giây im lặng.
2. Tiếng động có bán kính từ các nguồn ở trên.
3. Cờ "đang nói" gửi từ client lên host, lấy từ Vivox (`SpeechDetected`); cờ "đang bấm bộ đàm" đã có (`PlayerWalkie.IsTransmitting`). Cờ "đang chạy" cũng cần gửi, vì hiện chỉ máy người chơi biết.
4. Sửa then và cài then; kiểm tra Boss đang ở trong phòng haunt.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.hush_house.title | Căn nhà nín thở | The Hushed House |
| haunt.hush_house.hero_goal | Sửa then cửa ở {area}, dụ kẻ mù vào trong rồi nhốt nó lại. Đừng gây tiếng động. | Mend the bolt at {area}, lure the blind thing inside and lock it in. Make no noise. |
| haunt.hush_house.boss_goal | Nghe. Đi tới mọi tiếng động. Bắt từng người một. | Listen. Walk toward every sound. Take them one by one. |
| haunt.hush_house.haunt_room | Có một cánh cửa then cài ở {area}. | There is a door with a bolt at {area}. |
| haunt.hush_house.heard | Nó nghe thấy bạn. | It heard you. |
| haunt.hush_house.bolt_ready | Then cửa đã sửa xong. Dụ nó vào {area}. | The bolt is mended. Lure it into {area}. |
| haunt.hush_house.too_quiet | Im quá. Nó bắt đầu lần theo hơi thở. | Too quiet. It starts following the breathing. |
| haunt.hush_house.win_heroes | Then cài sập xuống. Cả nhà thở ra. | The bolt drops. The whole house exhales. |
| haunt.hush_house.win_boss | Không còn ai thở trong nhà. | No one is left breathing in the house. |

## Quyết định đã chốt (2026-12-25)
Thay cho các mục ở trên khi chúng mâu thuẫn.

- **Giọng nói gây tiếng động**, nghe được trong 8 m. Vivox đã báo sẵn ai đang nói, nên không cần hệ thống nhận giọng mới. Chỉ tính khi nói liền từ 0,5 giây.
- **Hai bước:** đóng búa sửa then tổng cộng 20 giây (cộng dồn, tiếng búa vang 15 m), rồi dụ Người Nghe vào phòng và giữ then 2 giây từ bên ngoài. Bỏ dây chuông.
- **Không giết được Người Nghe.** Đòn đánh không có tác dụng và gây tiếng động 10 m. Nhốt là cách thắng duy nhất.
- Người đứng im không bị phát hiện, nhưng ở trong tầm 1.8 m thì vẫn bị đánh.
- Im lặng 40 giây thì nó đi tới khu có người gần nhất.
- Chỉ người vừa gây tiếng động thấy "Nó nghe thấy bạn"; không thông báo cả nhóm.
- Hồn ma dùng tín hiệu hiện hình (issue #84).
- Giữ kịch bản, xếp làm sau, vì còn gần `echo_in_the_wire`.
- Đánh nhau theo luật xúc xắc ngầm của Milestone 10 (`docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`).

## Chọn khi làm (2026-12-25)
- Phòng nhốt là khu đã mở xa người sống nhất, không phải sảnh và có ít nhất một cửa đang mở. Then nằm ở cửa phía gần sảnh.
- Người Nghe bắt đầu ở sảnh; nếu có người đang đứng trong sảnh thì nó bắt đầu ở phòng nhốt.
- Đứng ngoài cửa trong vòng 2 m là đóng búa hoặc cài then, không cần giữ nút. Nhiều người cùng đứng không làm nhanh hơn.
- Nhiều tiếng động cùng lúc thì nó đi tới tiếng nghe rõ nhất (bán kính trừ khoảng cách lớn nhất).
- 40 giây tính từ lần cuối nó nghe thấy gì, không phải từ lần cuối có tiếng động trong nhà. Nếu không, người chơi có thể gây tiếng ở xa mãi mà nó không bao giờ tới.
- Khi quá im, nó đi tới giữa khu có người gần nhất, và cả nhóm thấy thông báo.
- "Nó nghe thấy bạn" hiện tối đa 4 giây một lần cho mỗi người.
- Đánh vào nó hiện chữ "Vô hiệu".
- Tiếng chết không tính là tiếng động.

## Câu hỏi mở
- Tiếng quạt, tiếng gõ phím có bị Vivox nhận nhầm là đang nói không? Chưa thử; kiểm tra khi làm.
- Các bán kính, 20 giây và 40 giây là số khởi đầu; chỉnh sau khi chơi thử.
