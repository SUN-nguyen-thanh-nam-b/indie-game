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
**Dụ Người Nghe vào phòng haunt rồi cài then cửa nhốt nó lại.**
- Phòng haunt (xa người sống nhất) có một cánh cửa nặng với then cài ở phía ngoài [MỚI].
- Trong phòng có dây chuông gọi người hầu [MỚI]: kéo thì chuông reo rất to 15 giây, đủ giữ Người Nghe ở lại trong phòng.
- Giết Người Nghe cũng là thắng, nhưng đắt: máu 6 mỗi người sống, sát thương 2.

## Phe phản bội hoặc boss: mục tiêu
Người Nghe muốn tới chỗ có tiếng động và bắt từng người. Nó không thấy đèn pin, không thấy người đứng yên. Mục tiêu: mọi người sống đều chết.

## Thiết lập khi Haunt bắt đầu
- Boss [MỚI: mù] xuất hiện ở `hall`; không có Shade, không có seal.
- Phòng haunt (xa người sống nhất): cửa có then cài ngoài, dây chuông ở sát tường trong cùng.
- Không ai bị gọi tên hay chỉ đường; chỉ có thông báo một lần về khu của phòng haunt (`haunt_room`).

## Quái và vật phẩm dùng
| Thứ | Có sẵn / [MỚI] | Ghi chú |
|---|---|---|
| Boss "Người Nghe" | Có sẵn, hành vi [MỚI: mù] | Máu 6 mỗi người, sát thương 2, tốc độ 3. Không phản ứng với đèn pin hay người đứng im. |
| Tiếng động (noise event) | [MỚI] | Điểm có toạ độ + bán kính; Boss chỉ nghe được nếu đang nằm trong bán kính. |
| Then cài phòng haunt | [MỚI] | Giữ tương tác 2 giây, đứng ngoài phòng. |
| Dây chuông phòng haunt | [MỚI] | Tạo tiếng động bán kính 30 m, kéo dài 15 giây tại chỗ dây. |
| `spare_walkie`, `tonic` | Có sẵn | Walkie dự phòng quan trọng vì bộ đàm có thể hỏng. |

**Nguồn tiếng động, hai bản.** Bán kính đều là đề xuất, cần chỉnh khi thử.
- *Bản đầy đủ* (mic): giọng nói lớn trong 6 m; chạy 10 m; bấm F 6 m. Bộ đàm không tạo tiếng. Cần nhận giọng từ mic, hiện **chưa có**.
- *Bản dự phòng* (**khuyên dùng**, không cần mic): chạy 10 m; bấm F bật/tắt đèn 6 m; bấm nói bộ đàm 8 m (tiếng rè); dây chuông 30 m. Nói chuyện trực tiếp gần nhau thì miễn phí, nên đứng sát nhau để bàn bạc, và trả giá khi phải gọi bộ đàm.

## Luật thắng/thua
- Người sống thắng khi: (a) hoàn tất then cài (giữ 2 giây) lúc Boss đang nằm trong thể tích phòng haunt; hoặc (b) Boss chết.
- Boss thắng khi: mọi người sống đã chết (chuyển thành hồn ma).
- Khi then cài hoàn tất mà Boss vừa bước ra khỏi phòng: không tính, tiến trình bị huỷ, kéo lại được.
- Cùng lúc (người cuối chết đúng tick then cài hoàn tất lúc Boss trong phòng): người sống thắng.
- Chống bế tắc: nếu 40 giây liền không có tiếng động nào, Boss đi tới khu có người sống gần nhất (chỉ biết khu, không biết vị trí chính xác) rồi nghe tiếp.

## Nhịp diễn biến
1. **Mở màn:** nhà im đến lạ. Thông báo khu có phòng haunt. Mọi người bỗng thấy tiếng bước chân của chính mình quá to.
2. **Leo thang:** Boss đi theo từng tiếng động; ai chạy hoặc bật đèn thì bị lần ra. Cả nhóm bắt đầu nói thì thầm, đi thật chậm.
3. **Khủng hoảng:** phải có người đi tới phòng haunt kéo dây chuông; một người khác phải đứng ngoài ở then cài. Boss bắt một người, tiếng chết của người đó là tiếng động lớn nhất trận.
4. **Kết:** then cài sập xuống, hoặc ngôi nhà hoàn toàn nín thở.

## Vai trò của voice/bộ đàm và đèn pin
- Bản dự phòng: bộ đàm là thứ duy nhất nói được xa nhưng mỗi lần bấm là một tiếng rè báo vị trí; chọn "nói ngắn" hay "đi tìm nhau" là quyết định chính.
- Đèn pin: bấm F có tiếng; để đèn bật thì Boss không thấy, nhưng đồng đội thấy đường và bạn đỡ phải chạy. Tắt đèn đi rón rén an toàn hơn nhưng dễ đụng nhau.
- Bản đầy đủ: cả nhóm phải thì thầm trên mic; người cười, người ho cũng làm lộ cả nhóm.

## Hồn ma làm gì
Theo canon: xem, nghe người sống, nói với nhau trên kênh hồn ma. Người sống không nghe được. Không thêm hành động nào; hồn ma xem được vòng nghe của Người Nghe, nhưng chỉ nói được với nhau, nên không giúp được phe sống. Giữ nguyên để khỏi tạo luật "gian lận".

## Chi phí làm
- Bản dự phòng (khuyên dùng): **Thêm nhỏ, ở đầu trên**. Danh sách mới: (1) hành vi Boss mù đi tới tiếng động; (2) tiếng động có bán kính từ chạy, bấm F, bấm bộ đàm; (3) then cài và dây chuông; (4) đồng bộ cờ "đang bấm nói bộ đàm" để host biết (hiện trạng thái này chỉ nằm ở client).
- Bản đầy đủ: **Cần hệ thống mới**, vì thêm nhận giọng nói từ mic (hiện không có trong code game).
- Thể tích "bên trong phòng haunt" cần có sẵn để kiểm tra điều kiện thắng; hiện chưa xác minh.

## Chữ hiển thị
| key | Tiếng Việt | English |
|---|---|---|
| haunt.hush_house.title | Căn nhà nín thở | The Hushed House |
| haunt.hush_house.hero_goal | Dụ kẻ mù vào phòng cuối rồi cài then nhốt nó lại. Đừng gây tiếng động. | Lure the blind thing into the far room and bolt it in. Make no noise. |
| haunt.hush_house.boss_goal | Nghe. Đi tới mọi tiếng động. Bắt từng người một. | Listen. Walk toward every sound. Take them one by one. |
| haunt.hush_house.haunt_room | Có một cánh cửa then cài ở {area}. | There is a door with a bolt at {area}. |
| haunt.hush_house.heard | Nó vừa nghe thấy ai đó. | It just heard someone. |
| haunt.hush_house.too_quiet | Im quá. Nó bắt đầu lần theo hơi thở. | Too quiet. It starts following the breathing. |
| haunt.hush_house.bell_rung | Chuông gọi người hầu reo ở {area}. | The servants' bell is ringing in {area}. |
| haunt.hush_house.win_heroes | Then cài sập xuống. Cả nhà thở ra. | The bolt drops. The whole house exhales. |
| haunt.hush_house.win_boss | Không còn ai thở trong nhà. | No one is left breathing in the house. |

## Câu hỏi mở
- Chọn bản dự phòng hay chờ làm nhận giọng nói? (Khuyên bản dự phòng; mic có thể thêm sau làm "chế độ khó".)
- "Chạy" có đo được trên host không (vận tốc hay trạng thái chạy)? Cần xác minh trước khi chốt nguồn tiếng động.
- Bán kính tiếng động và 40 giây "quá im" cần thử thực tế.
- Người cuối cùng còn sống có nên được báo "nó đang nghe bạn" không, hay giữ bất ngờ?
- Boss không có Shade: có cần thêm Shade để người sống không thể ngồi yên một chỗ? Hiện luật 40 giây đã xử lý.
