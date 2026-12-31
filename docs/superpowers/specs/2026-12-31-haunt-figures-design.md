# Thiết kế: hình riêng cho boss và kẻ phản bội ở từng kịch bản

Ngày: 2026-12-31. Nối tiếp [nhân vật người chơi](2026-12-28-player-characters-design.md), dùng lại bộ xương, trang phục và động tác của tài liệu đó. Luật của từng kịch bản nằm ở `design/narrative/haunts/*.md` và không đổi.

Nhãn: **[đã chốt]** là bạn đã chọn hoặc đồng ý. **[Claude đề xuất]** là phần Claude tự điền, bạn có thể đổi.

## 1. Mục đích

Hiện 8 kịch bản có boss dùng chung một hình khối hộp, kẻ phản bội là chính người chơi bị phủ đen, còn Ada và cặp song sinh là Shade thu nhỏ hoặc boss thu nhỏ. Bạn muốn mỗi kịch bản có boss riêng, và kẻ phản bội biến thành hình khác hợp với cốt truyện.

Người chơi được gì: nhìn là biết đang ở câu chuyện nào, biết mình đang đánh cái gì, và vẫn nhận ra người bạn ở bên trong kẻ phản bội.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- 18 hình ở mục 5, do bạn chọn từ bốn bộ ý tưởng độc lập **[đã chốt]**.
- Ở 7 kịch bản có kẻ phản bội mà không có boss, **kẻ phản bội sau khi biến hình chính là boss**, không thêm boss máy **[đã chốt]**.
- Chỉ đổi hình và cách thể hiện. Luật, máu, tốc độ, tầm đánh, vùng trúng đòn và các con số giữ nguyên **[đã chốt]**.
- Mỗi đợt xong là chơi được ngay. Kịch bản chưa tới lượt dùng hình và câu chữ hiện nay.

**Ngoài phạm vi**
- Cảnh biến hình dàn dựng cho cả nhóm xem **[đã chốt: để sau]**. Riêng cái bóng của người chăn bóng là ngoại lệ (mục 5.2).
- Âm thanh (#76), hình mới cho Shade thường, kịch bản mới.
- Vải tính theo dải cho kẻ phản bội: váy bà vú và đuôi áo người chăn bóng gắn vào xương gấu áo có sẵn **[Claude đề xuất]**.

**Điều phải tránh**
- **Nhầm.** Không hình nào bị tưởng là Shade (nón đen không chân, mắt sáng), người chơi hay hồn ma (trắng xanh, trong suốt).
- **Nói sai luật.** Hình không được gợi ra luật không có, hoặc lộ điều người chơi chưa được biết (mục 4.6).
- **Máu me, xác chết, trẻ con bị thương.** Rùng mình chứ không ghê tởm.
- Đồ vật sau khoảng năm 1900 trong nhà; chữ trên model; nét của Betrayal hoặc của nhân vật game, phim đã biết. Danh sách nét dễ giống nằm ở mục 5.4.
- Tài nguyên không phải CC0. Mã nguồn MPFB không vào repo.

## 3. Cách làm

### 3.1 Boss di chuyển thế nào
| Cách | Vì sao chọn / không chọn |
|---|---|
| **A. Sáu boss dùng bộ xương người chơi; song sinh và Ada có bộ xương nhỏ riêng; Tiếng Vọng, người hầu và tấm chăn thì lướt** | **Được chọn [đã chốt].** Biết bước, vung tay, giật khi trúng đòn. Dùng lại động tác đã có. |
| B. Giữ kiểu trượt cho tất cả | Rẻ nhất, nhưng hình có chân trông như trượt băng. |
| C. Động tác riêng cho từng boss | Đẹp nhất, tốn công nhất. |

### 3.2 Đưa hình vào game
| Cách | Vì sao chọn / không chọn |
|---|---|
| **Giữ một `Boss.prefab` và một `Shade.prefab`, chỉ thay thân nhìn thấy** | **Được chọn [Claude đề xuất].** Dữ liệu gửi qua mạng đã có sẵn chỗ (`MonsterSkin`). Vùng trúng đòn, tầm đánh và đường đi giữ nguyên nên không phải thử lại. |
| Mỗi boss một prefab mạng | Thêm khoảng 9 prefab phải đăng ký, mỗi cái lại phải thử lại từ đầu. |

Kẻ phản bội: mỗi máy tự suy ra hình từ dữ liệu đã có (kịch bản, ai là kẻ phản bội, số đếm của trận), không gửi thêm giá trị "đang mặc hình gì".

## 4. Quy tắc chung

### 4.1 Ý nối cả bộ
**Căn nhà không để ai đi. Ai ở lại thì nó giữ như giữ đồ quý; thứ gì tới mà không có thân thì nó cho mượn một thân bằng đồ trong nhà.** Mỗi hình có:
- **một chất liệu gia đình** phủ phần lớn thân, xỉn và cũ;
- **một chỗ sáng nhất** nằm đúng ở dấu nhận, để đèn pin bắt vào đó trước;
- **một mảng sáng từ 15 cm trở lên** ở nửa trên. Màu gần đen để dành cho Shade.

### 4.2 Ánh sáng
- **Không hình nào có mắt phát sáng.** Mắt sáng là của Shade.
- **Boss, song sinh, Ada và tấm chăn có ánh sáng rất mờ** ở dấu nhận **[đã chốt]**. Hiện chúng có mắt sáng nên tắt đèn vẫn thấy; bỏ hẳn thì trận khó lên. Mức khởi đầu 0,015 (mắt Shade là 2 tới 4). Mức đạt: tắt đèn, ở 5 m trong phòng tối vẫn nhận ra có thứ ở đó, nhưng chưa rõ là gì.
- **Kẻ phản bội không phát sáng.** Có thì tắt đèn cũng lộ chỗ.
- **Người hầu quay lưng cũng không**, vì trận đó giấu bóng khi không có đèn soi.

### 4.3 Boss
- Cao tối đa 2,15 m kể cả nhấp nhô, ngang tối đa 0,9 m, để lọt cửa 1,2 × 2,2 m.
- **Chỉ đôi chân dùng động tác người chơi. Từ hông trở lên mỗi boss giữ một dáng riêng**, đầu không nhấp nhô, không thở, không vung tay **[đã chốt]**. Chỉ đòn đánh, đòn tâm linh và cú trúng đòn được phá dáng đó. Ngoại lệ: bức chân dung có vài dáng (mục 5.1).
- Boss chết hiện biến mất ngay. Thêm cảnh kết ngắn khoảng 1,5 giây trên từng máy: thân đứng lại rồi tan như người chơi. Cảnh này không được chạy khi rời trận hay tắt game **[Claude đề xuất]**.
- Boss gục rồi dậy (Crane, song sinh): bắt đầu dậy trước 3 giây, đứng xong đúng lúc nó đánh được. Màn hình đã đếm ngược nên không lộ gì mới.

### 4.4 Kẻ phản bội
- **Căn nhà lấy khuôn mặt và để lại đôi tay [đã chốt].** Cả bộ đồ, tóc và mũ được thay. Bàn tay là tay trần của người chơi. Luôn thấy hai chân và giày; gấu áo cao hơn sàn ít nhất 15 cm.
- Che mặt nhưng **đầu vẫn gật nghiêng theo giọng nói** như hiện nay; tắt phần mấp máy miệng.
- **Mảnh áo cũ [đã chốt]:** dải cổ và vai lấy từ áo của chính người đó, đúng màu, đúng vân, giữ kiểu cổ áo, thấy được từ trước và sau, viền chỉ than 1,5 cm. Không trận nào dựa vào mảnh này để tính luật. Ba hình phải dời chỗ:

| Hình | Phía trước | Phía sau |
|---|---|---|
| `count_in_the_dark` | Khăn quấn cằm và miệng | Cổ áo sau gáy |
| `nannys_lullaby` | Yếm giữa hai ống tay áo | Cổ áo sau gáy |
| `midnight_rite` | Cổ và vai để trống; ba dấu sáp ở xương ức, bụng, hông | Cổ và vai |

- **Lúc biến hình:** ánh đèn pin trên mọi máy tối đi 0,5 giây và hình đổi trong lúc đó. Chỉ là hình ảnh, luật vẫn tính đèn đang bật **[Claude đề xuất]**.
- **Lúc ngã:** quần áo cũ trở lại, để người ngã xuống là bạn mình **[Claude đề xuất]**. Sống lại thì mặc lại hình phản bội. Thành hồn ma thì dùng hình hồn ma như hiện nay.
- Kẻ phản bội không thấy thân mình, nên có một câu báo họ đã thành gì (mục 6).
- Chỗ nào model bị thiếu thì dùng hình phủ đen hiện nay, không được để trống.

### 4.5 Trúng đòn
Thân nhạt màu loé **tối**, thân sẫm loé trắng như hiện nay, vì loé trắng trên áo trắng gần như không thấy. Lồng kính không loé.

### 4.6 Hình đổi theo trận
Hình chỉ đổi theo điều màn hình đã báo hoặc ai cũng thấy được. **Ngoại lệ duy nhất, có chủ ý: áo của ông Crane** cho người sống biết ai đã chết **[đã chốt]**. Không thêm câu báo nào cho việc này.

| Hình | Đổi theo | Dữ liệu |
|---|---|---|
| Vị khách | Số nến đã đọc: 0, 1, 2 | Có sẵn |
| Bức thư | Số dấu niêm đã phá: 0, 1, 2 | Có sẵn |
| Người thừa kế | Số lệnh đã xong: 0, 1, 2 | Có sẵn |
| Augustin dưới lồng kính | Đang được che hay không | Mỗi máy đã tự tính cho sợi sáng |
| Vỏ đồng hồ | 5 giây sau mỗi hồi chuông | Có sẵn |
| Bảng ống nói | Có người đang dùng bộ đàm | Có sẵn |
| Song sinh | Gục, dậy, ở cạnh nhau | Gục và dậy có sẵn; ở cạnh nhau thì mỗi máy tự tính từ vị trí hai đứa |
| Ada | Số lần bị chạm: 0, 1, 2 | Có sẵn |
| Người nến | Số đèn đã tắt | **Phải thêm:** cho máy khách đọc số này |
| Chân dung | Tự do, bị soi đứng im, vừa thoát | **Phải thêm:** một giá trị ba mức |
| Ông Crane | Ai đã chết trong trận | **Phải thêm:** phân biệt người chết với người vào muộn |

Mức thứ ba của nến, niêm, lệnh và lần chạm là hết trận nên không làm hình.

## 5. Mười tám hình

Mã màu là màu gốc trước khi chiếu đèn, chỉnh lại sau khi thử **[Claude đề xuất]**. Ý chính và dấu nhận **[đã chốt]**.

### 5.1 Boss và quái

| Kịch bản, hình | Dấu nhận ở 6 m | Hình dáng và chất liệu | Dáng và cách chuyển động |
|---|---|---|---|
| **`walls_hunger`** Kẻ Trong Khe Tường | Vạch trắng dọc bỗng mở rộng như cánh cửa | Cao 2,1 m, vữa vôi lạnh `#C9CCC4` hằn nan gỗ. Mặt cắt hình thấu kính: giữa dày 28 cm, mép 8–10 cm. Vết nứt từ trán xuống bụng, trong tối, không răng. Bụng lép | Ở xa thì nghiêng cạnh về phía **con mồi gần nhất**, bắt đầu xoay ở 5 m, xoay xong ở 3,5 m. Hai tay buông, úp vào trong |
| **`the_last_seance`** Vị Khách Giữa Vòng Tay | Vòng găng trắng quanh một dáng tối | Áo dài kín kiểu cổ nâu sẫm `#3F3833`, thấy giày. Mặt sáp sẫm nhẵn, lõm vết ngón cái, không chảy. Tám găng lụa `#E8E4DA` nắm nhau, bám vào bắp tay | Vòng găng không xoay, không trôi. Mỗi nến đọc xong, một cặp găng buông và đầu ngẩng lên một nấc; nến cháy lại thì nắm lại, cúi xuống |
| **`echo_in_the_wire`** Kẻ Bện Bằng Dây Chuông | Chùm chuông thay đầu, một nắm tay trước miệng | Dây đồng `#B5683A` bện dày 3–5 cm ở vai, tay, đầu; bụng và đùi để rỗng; gỉ xanh dưới 20%, chỉ ở dưới hông. 7–9 chuông vòm úp xuống, xếp thành hình cái đầu | Lướt. Dáng cầm bộ đàm, soi gương với người nó vừa nhảy tới. Bện xong trong 0,6 giây. Chuông đứng im, chỉ rung trong 1 giây lấy đà |
| **`portrait_gaze`** Người Bị Khung Cắt | Đỉnh đầu và vai xén phẳng, mép lộ vải toan | Augustin 1881, râu sẫm, áo gấm nâu đỏ `#7A3426` bằng sơn rạn. Dưới hông là nét phác trên toan `#B8A27C`. Quanh mắt có hai đôi mắt vẽ trước. Sau lưng là toan thô và thanh gỗ | Bị soi: đứng im một dáng ngồi mẫu, tay phải trên ngực. Tự do: chân bước bình thường, từ hông trở lên chuyển phắt giữa 3–4 dáng ngồi mẫu, khoảng mỗi giây một dáng. Vừa thoát, tức 6 giây đèn không có tác dụng: thân trên cử động liền mạch dù đèn đang soi **[Claude đề xuất]** |
| **`last_way_out`** Ông Crane Giữ Áo | Đống áo khổng lồ, đầu nhỏ, tay đeo móc áo | Già, hói, nghiêm. Một khối áo thấy 7–8 lớp mép; lớp ngoài cùng nhạt `#9A8F7D`, không lớp nào trùng màu sáu nhân vật. Móc chìa trống. Cẳng tay trái đeo móc áo, mỗi người chơi lúc trận bắt đầu một móc | Tay trái ngang bụng, tay phải ngửa như mời cởi áo. **Ai chết thì một chiếc áo đúng màu người đó treo rủ trên móc**, cỡ 60%. Gục: quỳ thành đống áo, không thấy đầu; dậy: đầu ngẩng lên sau cùng |
| **`hush_house`** Người Nghe Bọc Nỉ | Hai ống nghe loe ở hai bên đầu | Thân tròn cao 2 m, nỉ xám nâu `#8F8579` thành múi dọc, buộc dây ở cổ và eo. Chân bọc rơm và vải. Mặt gối phẳng. Hai ống nghe đồi mồi ngắn, thấp, hướng ra trước, viền sừng nhạt; không ren tang | Đứng: hai ống nghe quét chậm, mỗi cái một nhịp, không nhắm vào ai. Đi: cả hai chĩa về hướng đi. Hai tay sờ khoảng không phía trước, để thấy đứng sát nó là nguy hiểm |
| **`wexley_twins`** Đôi Hình Giấy Bị Xé | Hình giấy trắng, một tay giơ, cụt ở mép xé | Giấy vẽ trắng lạnh `#E2E5E1` gấp nếp, mặt nét chì, mắt vẽ. Ada váy xoè, mảng màu nước xanh, mất bàn tay phải. Edwin hai ống quần rõ, mảng hổ phách, mất bàn tay trái. Cỡ như hiện nay | Tay rách giơ một dáng cố định, **không chỉ về phía đứa kia**. Suốt lúc được tính là ở cạnh nhau (trong 6–7 m), hai tay rách hướng về nhau; đứng sát thì cổ tay chạm nhau. Không ép hai đứa đứng khớp vị trí **[Claude đề xuất]**. Gục thì gấp phẳng, dậy thì mở nếp. Trúng đòn thì nhàu, không rách |
| **`the_masters_keeper`** Augustin Dưới Lồng Kính | Mặt già đang thở sau kính | Cùng khuôn mặt với bức chân dung, râu bạc, mắt mở. Áo choàng lanh ố `#BFB094`, thêu nâu sơ đồ phòng. Lồng kính thành đứng trên đế gỗ mun | Hai tay hơi dang như bưng vật đầy nước. **Được che: kính nguyên, thở chậm. Không được che: vết nứt rộng ít nhất 3 cm trước kính, thở gấp mờ kính** |
| **`caught_in_the_beam`** Người Hầu Quay Lưng | Nơ tạp dề trắng to giữa một tấm lưng | Áo vải thô xám tro `#85837E`, tạp dề trắng, mũ vải nhỏ. Gấu cách sàn 30 cm, thấy cổ chân đi tất | Lướt tới. **Ai nhìn từ phía nào cũng chỉ thấy lưng.** Là bóng **xuất hiện cuối cùng** của trận, mang hình này từ lúc hiện ra; ẩn hiện, luật và máu như mọi bóng |
| **`the_sleepwalker`** Tấm Chăn Đi Tìm | Mười ngón tay nắm mép trên tấm chăn | Chăn chắp hồng phai, kem, lam, cao 1,8 m, rộng tối đa 0,8 m, dưới hở 20 cm. Ngón tay xám tro dài 14 cm, phía sau không có ai | Ngả về trước, mép trên căng thẳng, không phất phơ. **Đúng một bóng mang chăn**: bóng đầu tiên; nó tan thì bóng xuất hiện kế tiếp mang |
| **`the_sleepwalker`** Ada | Nút vải trắng trên tóc sẫm, tay chìa ra | Trẻ con thật, mắt nhắm, áo ngủ nỉ `#E6DCC6` tới cổ chân, khăn len lam. Không nét nào của quái | Bước đi thật, chậm theo tốc độ hiện nay, đầu nghiêng, chìa tay phải; bị soi thì đứng sững. Mỗi lần bị chạm thêm một mảnh chăn trên vai; ngón tay không bao giờ chạm vào cô bé |

### 5.2 Kẻ phản bội

| Kịch bản, hình | Dấu nhận ở 6 m | Hình dáng và chất liệu | Lưu ý |
|---|---|---|---|
| **`the_masters_keeper`** Cánh Cửa Nỉ Xanh | Ô quả trám đinh đồng, ổ khoá giữa ngực | Áo thẳng như tấm cửa, dài trên gối, nỉ `#3E7D55`, đinh to. Nỉ kín mặt, nổi gò má và sống mũi | Sợi sáng bắt đầu từ ổ khoá |
| **`midnight_rite`** Bức Thư Niêm Phong | Ba dấu sáp đỏ xếp dọc | Vạt giấy ngà `#D8C9A4` gập như phong bì, thon ở gối, ruy băng đen. Nắp giấy che mặt, chừa khe mắt | Phá một dấu thì một vạt bung, lộ màu áo cũ, **nhưng ruy băng vẫn buộc ngang**: chưa ai được cứu. Dấu sáp không phát sáng, giống dấu trên sàn |
| **`nannys_lullaby`** Đứa trẻ đầu tiên | Tạp dề trắng dài, đầu nghiêng | Váy xanh xám `#64788C` tới giữa bắp chân, tạp dề `#ECE8DC`, dây chéo sau lưng, không nơ. Nửa mặt dưới bằng sứ nứt, mỉm cười. Mũ vú em rỗng sau đầu | Hai bàn tay **sứ của con búp bê**, cỡ thật: một tay ngang mắt, hé ngón; tay kia áp **bên đầu**, không che nụ cười, không chạm cổ. Đứng yên thì đung đưa như ru |
| **`count_in_the_dark`** Đoán Xem Ai Nào | Hai bàn tay ngà to bịt mắt từ phía sau | Áo ván gỗ óc chó `#7A4E2D`, vai và gấu loe, eo hẹp, quả lắc đồng sau ô kính. Tay ngà `#DFC998` to gấp 1,6. Không mặt số, không chữ số | Bình thường hé một khe để thấy mắt, kẻo tưởng nó mù. **Chuông đổ thì các ngón xoè rộng trong 5 giây.** Hai tay không rời chỗ |
| **`false_frequency`** Bảng Ống Nói | Chín miệng ống đồng xếp 3 × 3 thay mặt | Áo hầu bàn ngắn xám thiếc `#7C7F83`, viền mận. Tấm gỗ sơn đen, vòng đồng 5,5 cm cách nhau 8,5 cm, đậy nút ngà | **Ai dùng bộ đàm thì cả chín nút cùng bật**, giữ ít nhất 1 giây, không cho biết ai hay phòng nào. Lòng ống nông, thấy đáy đồng, để không thành cụm lỗ đen |
| **`shepherd_of_shades`** Người mất bóng | Người trắng xương duy nhất giữa bầy đen | Áo đuôi tôm bạc phếch `#D9D6CC`, tà tưa tới giữa bắp chân. Da, tóc cùng màu, đục hẳn, không bóng | Hình duy nhất **giữ nguyên khuôn mặt, tóc của người chơi**, miệng vẫn nói. Không đổ bóng. Lúc bị đưa đi, một bản đen của họ đứng lại 2 giây rồi tự bước đi **[đã chốt, làm sau cùng]** |
| **`the_lamplighter`** Người Nến Chảy | Vai dốc hẳn một bên, vệt nhạt chạy dọc | Sáp mận đen lạnh `#3B3640` trùm đầu và mặt, vệt mốc `#BDB5AA` rộng một gang dọc bên dốc. Bấc và đầu giọt đen hẳn. Bấc ngắn, cụp | Dốc bằng khối sáp, không bẻ xương; vai trái cao lên. Tay phải tách khỏi sáp từ khuỷu. Đèn tắt càng nhiều, giọt càng dài, ba nấc |
| **`the_unwitting_heir`** Bộ Lễ Phục May Dở | Áo chia mảng vải mộc và nhung xanh | Vải mộc `#D3C4A1` đầy chỉ lược. Nhung `#2F4372` thêu bạc. Mặt nạ cùng vải mộc, khoét hai mắt, vạch phấn | Xong 0 lệnh: vải mộc trơn. 1: nửa người nhung. 2: ba phần tư, vạt trước phải vẫn mộc. **Sau lưng thêu dần mặt tiền căn nhà.** Không báo cho người thừa kế biết |

### 5.3 Tay đeo và cầm
Đèn pin ở cạnh mắt trái, bộ đàm đưa lên miệng. Mọi thứ trước mặt kẻ phản bội phải nằm trong khoảng 15 cm quanh đường giữa mặt và nhô ra dưới 4 cm.

### 5.4 Tránh giống hình đã biết

| Hình | Dễ giống | Cách tránh |
|---|---|---|
| Kẻ Bện Bằng Dây Chuông, Người Nghe | Siren Head | Chuông vòm úp xuống thành hình đầu; ống nghe ngắn, đầu gối to hơn ống |
| Vị Khách | Slender Man | Không mặt trắng, không sơ mi, cà vạt; dáng cúi |
| Augustin | Thợ lặn BioShock | Lồng kính thành đứng, đế gỗ, không cổ kim loại |
| Kẻ Trong Khe Tường | Demogorgon, Pale Man | Vết nứt không mở như cánh hoa, không răng thịt |
| Vỏ đồng hồ | Cogsworth | Không mặt số, ria, chân đồng hồ |
| Người thừa kế | Sát nhân đeo bao bố | Mặt nạ may khít có ly và phấn, không bao thô, không miệng khâu |
| Người hầu | Ma tóc dài Nhật | Tóc gọn trong mũ, đồng phục phẳng phiu |

## 6. Câu chữ trên màn hình

Câu mới của kịch bản nào chỉ vào game cùng lúc với hình của kịch bản đó. Không câu nào dùng chữ "đen" để chỉ kẻ phản bội. Mỗi câu tối đa 120 ký tự **[Claude đề xuất lời; ý đã chốt]**.

**Câu báo cho cả nhóm**, thay `haunt.traitor_revealed`: "Kẻ phản bội đã lộ diện: …" / "The traitor is revealed: …". **Câu báo cho kẻ phản bội** là dòng mới dưới "Bạn là kẻ phản bội".

| Kịch bản | Cả nhóm thấy | Kẻ phản bội thấy |
|---|---|---|
| `midnight_rite` | người bị gấp vào trong lá thư / the one folded into a letter | Giấy gập quanh người bạn. Ba dấu sáp đóng xuống. / Paper folds around you. Three wax seals press shut. |
| `nannys_lullaby` | người có đôi tay sứ trên mặt / the one with porcelain hands on their face | Đôi tay sứ khép mắt bạn lại. Bạn nghe mình đang hát ru. / Porcelain hands close your eyes. You hear yourself singing. |
| `count_in_the_dark` | người bị đôi tay ngà bịt mắt / the one with ivory hands over their eyes | Có ai bịt mắt bạn từ phía sau. Căn nhà nhìn thay bạn. / Someone covers your eyes from behind. The house sees for you. |
| `false_frequency` | người có chín miệng ống thay cho mặt / the one with nine brass mouths for a face | Mặt bạn giờ là chín miệng ống. Cả nhà nói vào đó. / Your face is nine brass mouths now. The whole house speaks into them. |
| `the_masters_keeper` | người khoác nỉ xanh đinh đồng / the one in green baize and brass studs | Chìa xoay trong ngực bạn. Bạn là cánh cửa của ông chủ. / The key turns in your chest. You are the master's door. |
| `shepherd_of_shades` | người trắng bệch giữa bầy bóng / the one bleached pale among the shades | Cái bóng của bạn đã bỏ đi. Những bóng khác theo sau bạn. / Your shadow has left you. The others follow you now. |
| `the_lamplighter` | người lệch vai phủ sáp nến / the one sagging under candle wax | Sáp nến đen nguội dần trên vai bạn. / Black wax cools on your shoulder. |
| `the_unwitting_heir` | người mặc bộ lễ phục may dở / the one in the half-sewn coat | Không có, cố ý |

**Câu sửa theo hình mới**

| Khoá | Tiếng Việt | English |
|---|---|---|
| `midnight_rite.hero_goal` | Phá ba dấu niêm trong các phòng, hoặc hạ kẻ phản bội. | Break the three seals in the rooms, or bring down the traitor. |
| `the_masters_keeper.traitor_goal` | Đứng chắn cho ông Wexley. Đừng rời xa ông. | Stand between Mr. Wexley and the others. Never stray far from him. |
| `portrait_gaze.win_heroes` | Khung tranh từ nay để trống. Không còn ai đòi được ngắm nữa. | The frame stays empty now. No one in it asks to be looked at. |
| `wexley_twins.hero_goal` | Hạ cả hai hình giấy, và đừng để chúng gặp nhau. | Bring down both paper figures, and keep them apart. |
| `wexley_twins.down` | {0} đang gấp lại, còn {1} giây. | {0} lies folded for {1} s. |
| `wexley_twins.twin_reunited` | Hai hình giấy đã ở cạnh nhau. Chúng mạnh lên. | The two paper figures are side by side. They grow stronger. |
| `wexley_twins.twin_down_ada` | Ada gấp xẹp xuống. Hạ Edwin trước khi Ada mở ra lại. | Ada folds flat. Bring Edwin down before she opens again. |
| `wexley_twins.twin_down_edwin` | Edwin gấp xẹp xuống. Hạ Ada trước khi Edwin mở ra lại. | Edwin folds flat. Bring Ada down before he opens again. |
| `wexley_twins.twin_up_ada` | Ada đã mở ra lại. | Ada has unfolded. |
| `wexley_twins.twin_up_edwin` | Edwin đã mở ra lại. | Edwin has unfolded. |
| `wexley_twins.win_heroes` | Hai hình giấy khép lại. Đâu đó trong nhà, hai đứa trẻ đã ngủ yên. | The paper folds shut. Somewhere in the house, two children sleep at last. |
| `wexley_twins.lose_heroes` | Không còn ai cản đường. Hai hình giấy đi tìm nhau tiếp. | No one is left in the way. The paper figures go on looking for each other. |
| `the_sleepwalker.touches` | Mảnh chăn trên vai Ada: {0}/{1} | Quilt on Ada's shoulders: {0}/{1} |
| `the_sleepwalker.ada_touched` | Thêm một mảnh chăn phủ lên Ada: {0} trên 3. | Another piece of quilt settles on Ada: {0} of 3. |
| `the_sleepwalker.lose_heroes` | Ada được đắp chăn kín và ngủ tiếp. Căn nhà giữ thêm một đứa trẻ. | Ada is tucked in and sleeps on. The house keeps one more child. |

## 7. Ràng buộc kỹ thuật
- **FPS ≥ 60** ở khu nặng nhất, 1920×1080, máy Mac M4: 5 người chơi, một boss và số Shade nhiều nhất của trận cùng khung hình.
- **Ngân sách [Claude đề xuất]:** mỗi hình tối đa 25.000 tam giác nhìn gần, 12.500 nhìn xa, texture 1K, như người chơi.
- Vùng trúng đòn giữ nguyên: boss 2,0 m × 0,45 m, Shade 1,9 × 0,35, kẻ phản bội 1,8 × 0,35, song sinh theo tỉ lệ hiện nay.
- Người vào muộn thấy đúng hình và đúng nấc hiện tại, không xem lại cảnh đổi.
- Tên và nét người chơi không gửi thêm qua mạng. Tin nhắn mạng mới phải ghi rõ ai được gửi.
- Model sinh từ script Blender trong `tools/blender`, prefab và danh mục từ `tools/unity`. File code dưới 200 dòng. Nguồn và giấy phép ghi ở `docs/art-credits.md`.

## 8. Các giai đoạn

Mỗi giai đoạn có plan riêng, trừ 0 và 1 chung một plan. **Cuối mỗi giai đoạn dừng để bạn duyệt ảnh và video.**

| Giai đoạn | Làm gì | Vì sao ở chỗ này |
|---|---|---|
| **0. Thử bằng khối xám** | Đường đưa hình vào game, dùng tạm bộ đồ có sẵn. Rồi thử năm chỗ rủi ro trong nhà thật, dưới đèn của game: lồng kính, thân dẹt xoay, dây bện, hai tay trước mặt khi cầm đèn và bộ đàm, ánh sáng rất mờ | Biết sớm chỗ nào hỏng, trước khi dựng đẹp |
| **1** | `the_unwitting_heir`, `caught_in_the_beam`, `portrait_gaze` | Ba hình rẻ, mỗi hình thử một đường: kẻ phản bội, Shade, boss |
| **2** | `the_masters_keeper` cả hai hình | Dùng lại mặt Augustin |
| **3** | `the_last_seance`, `last_way_out`, `walls_hunger`, `hush_house` | Cùng bộ xương người chơi |
| **4** | `midnight_rite`, `false_frequency`, `the_lamplighter` | Che đầu và đổi nấc |
| **5** | `count_in_the_dark`, `nannys_lullaby`, `shepherd_of_shades` | Hai hình đầu chung đôi tay phụ; cái bóng bỏ đi làm cuối |
| **6** | `echo_in_the_wire`, `wexley_twins`, `the_sleepwalker` | Mỗi hình một kiểu riêng, ít dùng chung |

Tài liệu cập nhật cùng hình: phần "hình" của từng kịch bản trong `design/narrative/haunts/` (thêm file ngắn cho `walls_hunger` và `midnight_rite`; bỏ hai điều đã chốt cũ là Ada dùng chung hình ở hai kịch bản và phân biệt song sinh bằng màu mắt sáng), và câu "kẻ phản bội hoá đen toàn thân" trong tài liệu nhân vật.

## 9. Kiểm tra
- **Nhận ra được:** ảnh ở 1, 3, 6 và 10 m, trước, sau, chéo, đặt cạnh Shade, người chơi và hồn ma. Đưa ảnh 6 m trong 2 giây cho người chưa đọc tài liệu: họ gọi đúng dấu nhận và không nhầm loại. Hỏng hai lần thì dùng cách dự phòng ở mục 10.
- **Sáu người chơi × tám hình phản bội:** mảnh áo cũ thấy được từ trước và sau; Kofi và Henrik là hai ca khó nhất. Thử thêm bằng ảnh mô phỏng mù màu.
- **Test tự động:** mỗi kịch bản có đúng hình; đủ hai dáng nam nữ; kích thước trong mục 4.3; nấc đổi đúng theo số đếm; thiếu model thì về hình cũ; không kẻ phản bội nào phát sáng; đủ câu chữ hai thứ tiếng.
- **Hai máy:** biến hình, đổi nấc, gục và dậy, sống lại, chết, người vào muộn, kết trận.
- **Chơi thử** để ý hai chỗ: kẻ phản bội sáng màu có khó trốn quá không (`shepherd_of_shades`, `false_frequency`), và hình nào gây cười không đúng lúc.

## 10. Rủi ro

| Rủi ro | Cách xử lý |
|---|---|
| Đèn pin loá trên lồng kính che mất mặt | Bỏ phản sáng thật, vẽ vệt sáng ở hai bên. Vẫn hỏng thì chỉ còn đế, viền và hai vệt, không có mặt kính |
| Dây bện biến mất hoặc nhấp nháy ở xa | Bện kín hơn ở vai, tay, đầu; hình đơn giản hơn khi nhìn xa |
| Đánh trúng Kẻ Trong Khe Tường mà trông như trượt | Xoay ngang sớm hơn, thân dày hơn |
| Tay phụ đâm vào đèn pin hoặc bộ đàm | Thử ở giai đoạn 0 với cả hai dáng; thu tay sát mặt |
| Kẻ phản bội sáng màu quá dễ thấy | Hạ độ sáng màu trước, không đụng luật |
| Người Nến lẫn với bầy bóng | Mở rộng vệt nhạt |
| Thiếu động tác quỳ và đứng dậy | Crane dùng một dáng quỳ rồi chuyển dần, không cần clip mới |

## 11. Để người làm quyết
- Cách chia lớp động tác thân dưới và thân trên, cách tổ chức danh mục hình.
- Cấu trúc xương của cặp song sinh, của Ada (dùng chung hay riêng) và số xương của tấm chăn.
- Cách vẽ thở trên kính, vết nứt, rạn sơn, thêu.
- Thời gian chuyển dáng và các con số nhỏ chưa ghi ở trên.
- Cách làm tối ánh đèn lúc biến hình.
