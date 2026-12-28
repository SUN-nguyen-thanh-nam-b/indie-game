# Nhà ma co-op — Thiết kế game

Tên tạm: `indie-game` (tên thư mục, tên thật chưa đặt).
Trạng thái: đã duyệt. Ngày: 2026-12-17.

Ký hiệu: **[đã chốt]** = chủ dự án chọn. **[đề xuất]** = Claude quyết, đã nêu trong lúc bàn và không bị phản đối. **[để người làm]** = để người làm tự quyết khi xây dựng.

## 1. Ý tưởng

Game kinh dị nhiều người chơi, góc nhìn thứ nhất, dành cho **một nhóm bạn quen nhau**. Lấy cảm hứng từ *cơ chế* của board game *Betrayal at House on the Hill*: khám phá một căn nhà ma ám mở ra từng phòng một, tung xúc xắc khi gặp sự kiện, và đến một lúc thì "Haunt" bắt đầu, một người chơi trở thành kẻ phản bội.

Lý do: chủ dự án thích cách board game dùng xúc xắc khi khám phá và cú lật mặt của kẻ phản bội. Nhưng làm y nguyên kiểu chơi theo lượt thì người khác phải ngồi chờ. Game này giữ xúc xắc và kẻ phản bội, bỏ phần chờ lượt, dùng góc nhìn thứ nhất và voice chat theo khoảng cách trong game để tạo cảm giác sợ.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Mỗi ván một khác: nhà ngẫu nhiên, Haunt ngẫu nhiên, kẻ phản bội ngẫu nhiên.
- Không ai phải chờ: mọi người luôn di chuyển tự do theo thời gian thực.
- Nói chuyện là một phần của game: voice theo khoảng cách và bộ đàm có thể bị mất.
- Nhóm bạn chơi được mà không ai phải dựng hay trả tiền server riêng.
- Có lý do chơi lâu dài nhờ mở khóa dần giữa các ván.
- Chơi được bằng tiếng Việt hoặc tiếng Anh (xem 5.11).

**Ngoài phạm vi (hiện tại)**
- Ghép trận với người lạ, phòng công khai, chống gian lận.
- Chuyển host giữa ván (host thoát thì ván kết thúc).
- Chế độ chơi theo level thiết kế sẵn.
- Console, điện thoại.

**Điều phải tránh (có chạy được vẫn coi là thất bại)**
- Người chơi đứng yên chờ người khác tung xúc xắc.
- Sao chép nội dung của Betrayal: tên, tên và hình nhân vật, nội dung kịch bản Haunt, chữ trên lá bài, hình ảnh phòng. Chỉ lấy cơ chế; toàn bộ nội dung là của mình.
- Voice trễ hoặc rè đến mức cơ chế bộ đàm mất ý nghĩa.

## 3. Ràng buộc [đã chốt]

| Hạng mục | Lựa chọn |
|---|---|
| Engine | Unity, Netcode for GameObjects |
| Mô hình mạng | Host mode: một người chơi làm host (vừa là server vừa là client) |
| Kết nối | Unity Relay + Lobby: host tạo phòng, bạn bè nhập mã để vào |
| Voice | Unity Vivox: kênh theo vị trí (3D) cho nói chuyện gần + một kênh riêng cho bộ đàm |
| Model 3D | Blender |
| Số người chơi | 3–5 người mỗi ván **[đề xuất]** |
| Nền tảng | PC, Windows trước **[đề xuất]** |

## 4. Vòng chơi

1. **Phòng chờ** — host tạo phòng, bạn bè vào bằng mã, mỗi người chọn một nhân vật ở màn hình chính trước khi vào, được trùng nhau **[đã chốt 2026-12-28]**. Xem [thiết kế nhân vật](2026-12-28-player-characters-design.md).
2. **Khám phá** — góc nhìn thứ nhất, đi lại tự do. Mở một cánh cửa chưa có gì phía sau thì một phòng ngẫu nhiên được đặt vào. Phòng có thể có Event, Item hoặc Omen; Item và Omen nằm trong ngăn kéo, tủ, rương của phòng (xem `2026-12-21-containers-inventory-design.md`).
3. **Sự kiện** — một số sự kiện yêu cầu tung xúc xắc theo chỉ số; chỉ người gặp sự kiện tung, những người khác vẫn chơi tiếp.
4. **Kích hoạt Haunt** — mỗi khi có người mở chỗ chứa có Omen, game tung haunt roll; nhóm càng giữ nhiều Omen thì Haunt càng dễ bắt đầu **[đề xuất]**. Công thức cụ thể **[để người làm]**, chỉnh qua chơi thử.
5. **Haunt** — chọn ngẫu nhiên một kịch bản. Kẻ phản bội (nếu kịch bản có) **lộ mặt ngay với mọi người** **[đã chốt]**. Mỗi phe có mục tiêu riêng.
6. **Kết thúc** — thắng hay thua đều được điểm để mở khóa nội dung.

## 5. Các hệ thống

### 5.1 Căn nhà
- Phòng là **prefab dựng sẵn trên cùng một lưới ô, cửa ở vị trí cố định** **[đã chốt]**. Một phòng làm trong Blender = một prefab.
- Khi người chơi mở cánh cửa chưa nối với phòng nào, **host** chọn ngẫu nhiên một phòng hợp lệ (vừa lưới, khớp cửa, đúng tầng) rồi tạo phòng đó cho mọi người.
- Tầng: tầng trệt / tầng trên / tầng hầm như board game là được; luật nối tầng cụ thể **[để người làm]**.
- Số phòng cho bản chơi thử đầu tiên: xem mục 8.
- Mỗi khu 16 m chia thành 3–7 phòng con, có tường trong và cửa vòm; tâm khu chính để trống cho Haunt. Xem [nhà kiểu Victoria, phòng chia nhỏ](2026-12-21-cramped-victorian-house-design.md).

### 5.2 Nhân vật và chỉ số
Bốn chỉ số, mỗi chỉ số đồng thời quyết định sức mạnh khi chơi thời gian thực **[đã chốt]**:

| Chỉ số | Ảnh hưởng |
|---|---|
| Might | Sát thương cận chiến, khả năng chịu đòn |
| Speed | Tốc độ chạy, thể lực |
| Sanity | Sanity thấp → thấy ảo giác, nghe tiếng động giả |
| Knowledge | Giải câu đố, làm nghi thức trong kịch bản Haunt |

**Trước Haunt không ai chết** **[đã chốt]**. Chỉ số tụt đến mức thấp nhất thì dừng; phần bị trừ thêm được ghi thành số âm. Khi được tăng chỉ số, phải trả hết số âm trước rồi chỉ số mới tăng lên khỏi mức thấp nhất.

**Sau khi Haunt bắt đầu**, chỉ số chạm mức thấp nhất thì nhân vật chết và thành **hồn ma** **[đã chốt]**:
- đi lại tự do và quan sát được;
- nghe được người sống (theo cùng quy tắc khoảng cách **[đề xuất]**);
- người sống không nghe được hồn ma;
- các hồn ma nói chuyện với nhau qua một kênh chung, không phụ thuộc khoảng cách hay bộ đàm;
- hồn ma nghe cả kênh bộ đàm (chỉ nghe, không nói), không cần cầm bộ đàm **[đã chốt 2026-12-24, #84]**;
- hồn ma bấm F để "hiện hình": chỗ hồn ma đứng loé sương lạnh mờ trong 2 giây, hồi 8 giây; mọi người đều thấy, kể cả kẻ phản bội **[đã chốt 2026-12-24, #84]**.

Khoảng giá trị và chỉ số khởi đầu của từng nhân vật **[để người làm]**.

### 5.3 Xúc xắc
- Tung xúc xắc khi gặp sự kiện lúc khám phá, và **khi đánh nhau** (đọ xúc xắc ngầm, không hiển thị) **[đã chốt 2026-12-23, thay cho "không dùng khi đánh nhau"]**. Xem [thiết kế đánh nhau](2026-12-23-combat-stat-damage-design.md).
- Hiển thị bằng xúc xắc thật (trên tay hoặc trên màn hình); người tung không bị khóa di chuyển, nhưng lúc khám phá không nên bị nguy hiểm.
- Số xúc xắc = giá trị chỉ số liên quan, so với một ngưỡng mục tiêu. Mặt xúc xắc và xác suất **[để người làm]** (tự thiết kế, chỉnh qua chơi thử).

### 5.4 Event, Item, Omen
- Event: có chuyện xảy ra; có thể phải tung xúc xắc theo chỉ số; kết quả tăng/giảm chỉ số, cho/lấy vật phẩm, có thể làm hỏng hoặc mất bộ đàm.
- Item: vật dùng được (vũ khí, đèn, đồ hồi máu, **bộ đàm**). Mỗi người có túi 3 ô; Item chỉ có tác dụng khi đang ở trong túi; bộ đàm có ô riêng.
- Omen: vật phẩm đặc biệt; mở chỗ chứa có Omen thì Omen tự về người mở (không chiếm ô), chỉ số đổi ngay và game tung haunt roll.
- Nội dung (bao nhiêu, gồm những gì) **[để người làm]**, chữ tự viết hoàn toàn.

### 5.5 Đánh nhau [đã chốt]
Thời gian thực, góc nhìn thứ nhất: chạy, né, đánh, dùng vật phẩm. Từ 2026-12-23: mỗi đòn đánh là một lần đọ xúc xắc ngầm giữa hai bên (trúng thì trừ chỉ số theo cặp, trượt thì hiện "Miss"); đòn tâm linh bắn ra từ Item mang đòn tâm linh. Chi tiết: [thiết kế đánh nhau](2026-12-23-combat-stat-damage-design.md).

### 5.6 Kịch bản Haunt
- Hai loại **[đã chốt]**: kịch bản có kẻ phản bội (lộ mặt với mọi người) và kịch bản không có kẻ phản bội, cả nhóm cùng đối đầu một con boss.
- Trong kịch bản có kẻ phản bội, kẻ phản bội **vẫn là nhân vật góc nhìn thứ nhất**; quái tự hành động theo AI và đứng về phe kẻ phản bội **[đã chốt]**. Vì vậy AI quái/boss chỉ làm một lần, dùng lại cho kịch bản đánh boss.
- Chọn kịch bản nào: ngẫu nhiên, có thể phụ thuộc vào Omen hoặc phòng đã kích hoạt Haunt **[để người làm]**.

### 5.7 Voice và bộ đàm [đã chốt]
- Chỉ dùng voice trong game; cả nhóm thống nhất không mở Discord/Zalo khi chơi (luật của nhóm, game không ép được).
- **Nói chuyện gần**: kênh theo vị trí của Vivox, chỉ tính khoảng cách, không tính tường **[đã chốt]**. Đứng ở phòng bên cạnh còn nghe được, xa hơn thì không **[đã chốt]**. Khoảng cách cụ thể chỉnh theo lưới phòng **[để người làm]**.
- **Bộ đàm**: **ai cũng có sẵn từ đầu** **[đã chốt]**. Người cầm bộ đàm ở trong một kênh "radio" riêng, không theo vị trí, có lọc tiếng rè rè. Nói qua bộ đàm phải bấm một nút riêng; nói bình thường chỉ người đứng gần nghe **[đề xuất]**.
- Mất hoặc hỏng bộ đàm (do sự kiện) thì rời kênh radio; chỉ nói chuyện được khi đến gần bạn bè. Có thể nhặt bộ đàm dự phòng ở một số phòng **[đề xuất]**.
- Kẻ phản bội vẫn giữ bộ đàm và **nghe lén** được kênh radio sau khi lộ mặt **[đề xuất]**.
- **Kênh hồn ma**: xem 5.2.

### 5.8 Cấu trúc ván và mở khóa [đã chốt]
- Mỗi ván độc lập và ngẫu nhiên (nhà, Omen, Haunt, kẻ phản bội).
- Giữa các ván, người chơi được điểm để mở khóa nhân vật, kịch bản Haunt, vật phẩm, sau này là căn nhà với chủ đề mới.
- Tiến trình lưu trên máy từng người **[đề xuất]** (không có server riêng).
- Trong một ván, kịch bản Haunt và vật phẩm lấy theo phần đã mở của **host**; mỗi người chọn trong các nhân vật **mình** đã mở **[đề xuất]**.

### 5.9 Quy tắc mạng
- Host quyết định cuối cùng về: đặt phòng, kết quả xúc xắc, haunt roll, chọn kịch bản và kẻ phản bội, đòn đánh trúng.
- Host biết hết bí mật; giữa bạn bè thì chấp nhận được.
- Host thoát → ván kết thúc. Một người chơi khác mất kết nối thì nhân vật xử lý ra sao **[để người làm]**.

### 5.10 Độ dài ván [đã chốt]
Không đặt giờ cố định. Nhịp ván theo luật như board game (Haunt kích hoạt bằng haunt roll, ván kết thúc khi một phe đạt mục tiêu kịch bản). Di chuyển tự do sẽ làm cả phần khám phá lẫn Haunt ngắn hơn board game; chỉnh qua chơi thử chứ không nhắm một số phút cụ thể.

### 5.11 Ngôn ngữ [đã chốt]
- Game có hai ngôn ngữ: **tiếng Việt** và **tiếng Anh**. Người chơi chọn trong phần cài đặt; áp dụng cho toàn bộ chữ trong game (menu, giao diện, nội dung Event/Item/Omen, mục tiêu kịch bản Haunt).
- Lời thoại thu âm sẵn trong game (nếu có) **chỉ bằng tiếng Anh**, luôn có **phụ đề tiếng Anh hoặc tiếng Việt** theo lựa chọn của người chơi.
- Voice chat giữa người chơi không có phụ đề **[đề xuất]**.
- Mỗi người chơi chọn ngôn ngữ riêng trên máy mình; trong cùng một ván người này tiếng Việt, người kia tiếng Anh vẫn được **[đề xuất]**. Vì vậy dữ liệu gửi qua mạng chỉ mang mã nội dung, không mang chữ đã dịch **[đề xuất]**.
- Mọi chữ hiển thị phải đi qua hệ thống bản dịch ngay từ màn hình đầu tiên, không viết chữ cứng trong code hay prefab **[đề xuất]**.

## 6. Các phương án đã cân nhắc

| Quyết định | Các lựa chọn | Đã chọn | Lý do |
|---|---|---|---|
| Lượt chơi | Theo lượt vs di chuyển tự do + xúc xắc khi gặp sự kiện | Di chuyển tự do | Chơi nhiều người không phải chờ |
| Góc nhìn | Chéo từ trên xuống / góc thứ ba / góc thứ nhất | **Góc thứ nhất** | Đáng sợ, hỗn loạn vui khi có voice; chấp nhận làm nhiều model hơn |
| Kẻ phản bội | Giữ kẻ phản bội vs chỉ đánh boss chung | Cả hai loại kịch bản | Kẻ phản bội là điểm đặc trưng; kịch bản boss thêm đa dạng và dùng chung AI |
| Lộ mặt kẻ phản bội | Lộ ngay khi Haunt vs giấu đến khi bị phát hiện | **Lộ ngay** | Chủ dự án chọn; luật rõ ràng, dễ cân bằng |
| Cấu trúc ván | Ván ngẫu nhiên độc lập vs theo level | **Ván ngẫu nhiên + mở khóa** | Chơi lại nhiều lần, hợp với tối rảnh của nhóm bạn, ít nội dung phải làm hơn level thiết kế tay |
| Đánh nhau | Xúc xắc / thời gian thực / kết hợp | **Kết hợp**: xúc xắc cho sự kiện, đánh nhau thời gian thực | Tung xúc xắc lúc không ai rượt; bị rượt thì người chơi tự điều khiển |
| Kết nối | Unity Relay+Lobby vs mạng Steam | **Relay + Lobby** | Dùng được ngay khi đang làm, không cần app Steam; đổi sau nếu phát hành trên Steam |
| Voice | Vivox vs tự làm voice qua Netcode | **Vivox** | Có sẵn kênh 3D theo vị trí; có gói miễn phí (5000 PCU/tháng theo trang hỗ trợ Unity, cần kiểm tra lại) |
| Căn nhà | Prefab phòng ghép vs sinh hình học bằng thuật toán | **Phòng ghép** | Giống ô phòng của board game; dàn dựng được không khí từng phòng và gắn sự kiện |

## 7. Để người làm tự quyết
Con số chỉ số, thiết kế và xác suất xúc xắc, công thức haunt roll, kích thước lưới phòng/cửa, phiên bản Unity và render pipeline, cách điều khiển, bố cục giao diện, cách làm AI quái, định dạng lưu tiến trình, chi tiết phong cách hình ảnh trong khuôn khổ "nhà ma ám".

Phong cách hình ảnh đã chốt ở [Nhà ma chi tiết](2026-12-21-haunted-art-fidelity-design.md): Victoria gothic chung, sang trọng một thời nay bị bỏ hoang, có khu cũ nhẹ và khu cũ nặng.

Ánh sáng và độ bừa bộn chốt ở [Nhà tối, đèn pin](2026-12-22-dark-house-flashlight-design.md): nhà gần như tối hẳn, chỉ còn 5 điểm sáng chập chờn, mỗi người soi đường bằng đèn pin; nhà bừa bộn như nhà hoang; boss và Shade đi xuyên đồ.

## 8. Bản chơi thử đầu tiên [đề xuất]
- 3–5 người vào bằng mã phòng qua Relay + Lobby; voice gần và bộ đàm qua Vivox.
- Khoảng 10–15 phòng trên 2 tầng.
- Một ít sự kiện (một số có xúc xắc), vật phẩm có bộ đàm, 3–4 Omen.
- 2 kịch bản Haunt: một có kẻ phản bội lộ mặt, một cả nhóm đánh boss.
- Mở khóa: chưa có trong bản chơi thử đầu tiên.
- Đủ hai ngôn ngữ Việt/Anh cho mọi chữ có trong bản chơi thử.
- Thứ tự làm: mạng và voice trước, chạy trên phòng dựng tạm bằng khối hộp (Relay/Lobby, voice gần của Vivox, bộ đàm); sau đó đến phòng, sự kiện, xúc xắc; rồi đến Haunt. Model Blender làm song song, xong cái nào thay khối hộp cái đó.
- Đội làm: chủ dự án và Claude (AI) **[đã chốt]**. Claude viết code và script Blender; chủ dự án chạy Unity/Blender, chơi thử và quyết định.
