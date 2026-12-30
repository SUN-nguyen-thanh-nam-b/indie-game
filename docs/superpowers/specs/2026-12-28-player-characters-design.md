# Thiết kế: nhân vật người chơi, trang phục tháo rời, động tác

Ngày: 2026-12-28. Bổ sung cho [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md) (mục 5.2 Nhân vật và chỉ số), theo quy trình của [độ chi tiết hình ảnh](2026-12-21-haunted-art-fidelity-design.md).

Nhãn: **[đã chốt]** là bạn đã chọn hoặc đồng ý. **[Claude đề xuất]** là phần Claude tự điền, bạn có thể đổi.

## 1. Mục đích

Hiện mọi người chơi dùng chung một hình người khối hộp 11 xương, chỉ biết đứng và đi. Bạn muốn:
- nhân vật trông như người thật, cùng chất với ảnh tham khảo bạn gửi, nhưng là **nhân vật mới của riêng game**. Ảnh không đưa vào repo vì là hình của người khác; chất cần đạt là: tỉ lệ người thật, mặt và da hơi mịn, vải có vân, mỗi người khác nhau về tóc và màu áo;
- có bộ động tác đi kèm;
- **sau này thay được quần áo, giày và phụ kiện.**

Nhìn vào là biết ai là ai cũng giúp chơi nhóm tốt hơn: nhà tối, mọi người nhận ra nhau qua màu áo dưới đèn pin.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- 6 nhân vật chọn được, 3 nữ và 3 nam, đều là người lớn **[đã chốt]**.
- Trang phục chủ đề **thám hiểm mùa đông**: áo khoác, áo len, khăn, mũ, ủng **[đã chốt]**.
- Mỗi món đồ là một mảnh rời trong một ô. Đổi món ở một ô thì các ô khác vẫn mặc món cũ, cùng lắm tự đổi sang biến thể vừa với món mới (mục 4.2) **[đã chốt]**.
- Đủ động tác ở mục 4.4, mọi người trong phòng đều thấy.
- Model đèn pin và bộ đàm trên tay **[đã chốt]**.

**Ngoài phạm vi**
- Màn hình thay đồ, mở khoá trang phục, lưu trang phục của người chơi. Đợt này chỉ làm cấu trúc để sau gắn vào **[đã chốt]**.
- Chỉ số riêng cho từng nhân vật: mọi người vẫn bắt đầu như nhau **[đã chốt]**.
- Biểu cảm mặt, khớp miệng theo giọng nói, chuyển động vải và tóc.
- Góc nhìn thứ nhất thấy tay mình. Bạn vẫn chỉ thấy bóng của mình như hiện nay.
- Âm thanh bước chân, tiếng thở (thuộc M5b, #76).
- Hình mới cho Ada và quái. Sau đợt này có thể dùng lại quy trình để làm riêng.

**Điều phải tránh**
- **Giống nhân vật trong ảnh tham khảo hoặc nhân vật của Betrayal.** Không dùng: tóc hồng, tóc búi hai bên, tóc vuông kèm kính, áo len hoa văn lễ hội, áo in chữ. Không đặt tên trùng nhân vật Betrayal.
- **Thân trần.** Model trong game không chứa phần thân bị quần áo che. Ô áo, quần và giày luôn có đồ.
- Tụt FPS (mức ở mục 5).
- Lộ kẻ phản bội hoặc hồn ma theo cách mới. Luật nhìn thấy nhau giữ nguyên.
- Dùng tài nguyên không được phép đăng công khai. Repo đang công khai nên không dùng Mixamo.

## 3. Cách làm

### 3.1 Nguồn model
| Cách | Vì sao chọn / không chọn |
|---|---|
| **1. Thân, mặt, da, tóc từ MPFB (CC0); quần áo tự dựng** | **Được chọn [đã chốt].** Người trông thật, trang phục là của riêng game và đồng bộ. Tốn công ở phần quần áo. |
| 2. Lấy cả quần áo có sẵn từ kho cộng đồng | Nhanh nhất, nhưng các gói đã xem không có áo khoác mùa đông, khăn, mũ len. Nhiều món là CC-BY, dễ lệch phong cách. |
| 3. Tự dựng hết từ đầu | Khuôn mặt và bàn tay khó đạt. |

### 3.2 Bản nháp đã thử (2026-12-28)
Dựng 3 người trong Blender, một người mặc hai bộ khác nhau. Kết quả:
- MPFB 2.0.18 chạy được trên Blender 5.3.1, gọi được hoàn toàn bằng script, có sẵn bộ xương `game_engine` 53 xương.
- Quần áo cắt từ **lưới phụ** của MPFB (`helper-tights`, `helper-skirt`), đẩy phồng ra và thêm nếp. Cách này có sẵn trọng số xương và vừa người.
- Đổi đồ trên cùng một người chạy được. Tư thế bước đi kéo quần áo theo đúng.
- Script và ảnh nháp nằm ở máy của bạn, thư mục `Desktop/indie-game-nhan-vat-nhap`. Chúng chỉ để tham khảo, không phải code của game.
- **Chưa đạt:** gấu áo len lún vào váy, cổ áo len hở, vải trơn, tóc và mặt chưa chỉnh.
- **Chưa thử:** đưa vào Unity, chuyển động tác từ thư viện ngoài sang bộ xương này. Đây là hai rủi ro lớn nhất, nên làm đầu tiên.

### 3.3 Chỗ chọn nhân vật
Bản thiết kế chính ghi chọn ở "phòng chờ", nhưng game **chưa có phòng chờ**: bấm tạo phòng là vào thẳng nhà, người sau nhập mã cũng vào thẳng.

| Cách | Được / mất |
|---|---|
| A. Bảng chọn hiện khi vừa vào nhà | Thấy ngay ai đã chọn gì nên không trùng, nhưng phải thêm luật giành chỗ và khoá chọn. |
| **B. Chọn ở màn hình chính trước khi vào phòng** | **Được chọn [đã chốt].** Dễ làm nhất. Không biết người khác chọn gì, nên **cho phép trùng nhau**. |
| C. Làm phòng chờ riêng | Đúng bản thiết kế chính nhất, nhưng là một phần việc lớn riêng: màn hình mới, nút sẵn sàng, luồng bắt đầu ván. |

## 4. Thiết kế

### 4.1 Sáu nhân vật [Claude đề xuất]
Mỗi người một **màu chủ đạo** ở món đồ lớn nhất, đủ khác nhau dưới đèn pin 4000 K.

| Tên | Người | Màu chủ đạo | Trang phục mặc định |
|---|---|---|---|
| **Linh** | Nữ, 24, người Việt, tóc đuôi ngựa | Vàng nghệ | Áo khoác hai màu vàng và xanh đen, khăn đỏ, mũ len vàng nghệ có quả bông kem **[đã chốt 2026-12-29]**, quần jean, bốt nâu |
| **Marta** | Nữ, 46, người Ba Lan, tóc ngắn | Mận chín sáng `#8F5A9C` | Áo len dệt thừng cổ cao (chỉ Marta có vân này), váy len xám, tất đen, bốt cao |
| **Amara** | Nữ, 31, người Nigeria, tóc tết sát đầu gom sau gáy | Xanh cổ vịt `#33ADA8` | Áo khoác dài tới giữa đùi, rủ như vải thật; khăn xanh cổ vịt sẫm tua kem, quần sẫm, bốt đen |
| **Tomás** | Nam, 35, người Tây Ban Nha, tóc nâu rẽ ngôi, cao 0,97 | Đỏ gạch `#A8452C` | Áo khoác ngắn bo gấu, màu cát chỉ ở cổ và viền túi, không khăn, quần ô liu, bốt nâu |
| **Kofi** | Nam, 28, người Ghana, tóc cắt sát, cao 1,03 | Trắng kem `#E3D8BE` | Áo phao phồng vải mờ, cổ lót lông cao, không khăn, găng tay, quần xám |
| **Henrik** | Nam, 58, người Na Uy, tóc bạc, không râu | Xanh rêu `#7C8C62` | Áo len gân trơn có miếng vá vai và khuỷu, mũ len trơn, quần nhung kẻ nhét trong bốt cao đen |

- **Bảng trên [đã chốt 2026-12-29]** sau khi `art-director`, `technical-artist` và `narrative-director` soát thiết kế. Lý do: ba người nam trùng bóng tới 93%, nhìn trong tối dễ nhầm.
- **Da Amara và Kofi** phải làm sáng ảnh da gốc rồi thử dưới đèn pin ở 1, 3 và 6 m; hai người dùng hai bộ nét mặt khác nhau.
- **Tóc tết và tóc cắt sát** dựng bằng khối đặc, không dùng dải tóc mỏng như Linh.
- **Không dùng chữ "đen" để chỉ kẻ phản bội** trong câu thông báo **[đã chốt 2026-12-29]**.
- **Màu chủ đạo phải thấy được từ ngực trở lên**, cả trước lẫn sau, vì trong tối phần đầu và vai hiện ra trước.
- **Áo và mũ lấy màu của người mặc [đã chốt 2026-12-29 cho áo; Claude áp thêm cho mũ].** Linh mặc áo len của Marta thì áo thành vàng nghệ, nên đổi đồ vẫn nhận ra người. Khăn, quần, giày, găng giữ màu riêng.
- Tên chỉ hiện ở màn hình chính. Các câu thông báo trong trận vẫn không gọi tên người chơi như hiện nay.
- Kiểu tóc lấy theo mẫu CC0 có sẵn; mẫu nào xấu thì người làm được đổi kiểu khác, miễn 6 người dễ phân biệt và không rơi vào danh sách cấm ở mục 2.

### 4.2 Ô trang phục
| Ô | Bắt buộc có đồ | Ví dụ |
|---|---|---|
| Tóc | Không | 10 kiểu CC0 của MPFB |
| Mũ | Không | mũ len có / không quả bông |
| Khăn | Không | khăn quấn |
| Áo | **Có** | áo khoác, áo len |
| Quần / váy | **Có** | jean, nhung kẻ, váy kèm tất |
| Giày | **Có** | bốt thấp, bốt cao |
| Găng tay | Không | găng len |

- **Một bộ xương chung.** Mọi món đều gắn vào cùng tên xương, nên trong Unity thay món là thay một mảnh lưới (mesh) rồi nối lại xương theo tên.
- **Hai dáng chuẩn**, nữ và nam **[đã chốt]**. Mỗi món đồ có 2 cỡ, sinh tự động từ một công thức may. 6 người dùng chung kho đồ. Khác nhau về chiều cao bằng cách phóng cả người trong khoảng ±3%.
- **Món chồng nhau** phải khớp với mọi tổ hợp trong kho:
  - gấu áo luôn trùm ngoài cạp quần và váy;
  - ống quần trùm cổ bốt thấp; bốt cao trùm ngoài tất và ống quần được bóp lại;
  - đội mũ thì tóc dùng bản xẹp dưới mũ;
  - găng tay thay cho da bàn tay.
- **Gấu áo có 4 xương riêng** (`hem_front_l/r`, `hem_back_l/r`, gắn vào hông). Gấu trước chỉ nâng theo chân bước lên, gấu sau theo chân ở sau, nên áo không bị đùi đâm thủng hay kéo lệch. Chân nhấc cao thì vạt trước gập ở nếp bẹn và phủ lên đùi.
- **Váy có xương riêng của món đồ** (12 dải, mỗi dải 4 xương) và được tính như vải khi chơi, vì 4 xương gấu áo không làm vải võng giữa hai chân được. Chỉ váy và áo khoác dài của Amara được mang xương riêng.
- **Mỗi áo có số đo riêng** (`Cut`: độ rộng hông, vai, độ dài gấu, độ thẳng, nếp gấp) để 6 người không cùng một dáng.
- **Thân** chỉ gồm đầu, cổ và bàn tay.
- **Dữ liệu:** một danh mục món đồ (id, ô, lưới nữ, lưới nam, vật liệu, các biến thể như tóc dưới mũ hoặc ống quần trong bốt cao) và một bảng nhân vật (id, dáng, chiều cao, đầu, tóc, bộ đồ mặc định). Thêm món mới chỉ cần thêm vào danh mục.
- Qua mạng chỉ gửi id nhân vật. Trang phục suy ra từ bảng nhân vật. Khi làm màn hình thay đồ mới cần gửi thêm trang phục.

### 4.3 Hình ảnh
- Tỉ lệ người thật, da và mặt hơi mịn. Vải có vân thật: len dệt, nhung kẻ, jean, vải khoác. Dùng vải CC0 có sẵn trong dự án, thiếu thì lấy thêm ở ambientCG hoặc Poly Haven.
- Áo khoác có chi tiết: khoá kéo, túi, đường may, viền gấu.
- **Kẻ phản bội** vẫn hoá đen toàn thân, gồm cả mặt, tóc và đồ cầm tay; mắt vẫn thấy, tóc và mi giữ nguyên hình sợi.
- **Hồn ma** vẫn trắng mờ trong suốt. Không được nhìn xuyên thấy các lớp đồ chồng nhau bên trong.
- **Khử răng cưa** bằng MSAA 4x, để sợi tóc và mép áo không lởm chởm.
- **Loé trắng khi trúng đòn** áp cho mọi mảnh.
- **Bóng của mình:** máy mình vẫn ẩn thân và chỉ đổ bóng, tính cho mọi mảnh và đồ cầm tay. Riêng **đèn pin của chính mình phải bỏ qua thân, tay và đồ cầm của mình**: đèn đặt sát trước mắt, tay giơ lên sẽ che mất luồng sáng.

### 4.4 Động tác
Hai lớp: **cả người** (di chuyển) và **nửa trên** (tay), để vừa đi vừa soi đèn hoặc nói bộ đàm.

| Động tác | Lớp | Khi nào |
|---|---|---|
| Đứng thở | Cả người | Không di chuyển |
| Đi tới, đi lùi, đi ngang trái / phải | Cả người | Theo hướng di chuyển so với hướng nhìn |
| Chạy | Cả người | Nhanh hơn tốc độ đi bộ |
| Ngã xuống | Cả người | Khi chết |
| Trúng đòn | Nửa trên | Cùng lúc loé trắng; cả lưng, cổ và đầu giật về sau |
| Vung tay đánh | Nửa trên | Mỗi lần đánh hợp lệ, kể cả đánh hụt; vai và lưng xoay theo tay |
| Tung đòn tâm linh | Nửa trên | Khi bắn đòn tâm linh **[Claude đề xuất thêm]** |
| Cúi / với tay thao tác | Nửa trên | Mở chỗ chứa, nhặt đồ, gạt cần, bấm E với đồ vật |
| Soi đèn pin | Nửa trên | Đèn pin đang bật: giơ cạnh mắt, tay, đầu và lưng ngẩng cúi theo hướng nhìn **[đã chốt 2026-12-29]** |
| Xoay tại chỗ | Cả người | Đầu và vai quay trước, chân bước theo sau **[đã chốt 2026-12-29]** |
| Chớp mắt, liếc, mấp máy miệng, nhướng mày, gật nghiêng đầu | Mặt, đầu | Luôn luôn; miệng, mày và đầu chỉ khi đang nói **[đã chốt 2026-12-29]** |
| Nói bộ đàm | Nửa trên | Đang phát qua bộ đàm |

- **Nguồn:** thư viện CC0 của Quaternius, bản miễn phí, chuyển sang bộ xương của mình. Thiếu hoặc không hợp thì tự làm trong Blender. Không mua bản trả phí.
- Bước chân khớp tốc độ thật để chân không trượt. Tốc độ đi và chạy của game giữ nguyên.
- **Tay trái cầm đèn pin, tay phải** đánh, nói bộ đàm, thao tác **[Claude đề xuất]**. Chỉ model đèn nằm ở tay trái. Điểm tính trúng sáng **giữ nguyên chỗ cũ** cạnh mắt (máy người khác vẽ ánh sáng từ đầu đèn trên tay), vì nhiều kịch bản (tranh, bóng ma, Ada) tính trúng sáng từ điểm đó.
- **Bộ đàm** đeo sau hông phải (tay phải buông xuống hay vung khi đi đều quét qua cạnh hông), nói thì tay ra hông lấy, đưa lên trước miệng, nói xong trả về hông. Người không có bộ đàm thì không hiện.
- **Chết [Claude đề xuất]:** thân ngã trong khoảng 1 giây rồi tan thành sương lạnh trong 1 giây. Không để lại xác, theo giọng "rùng mình chứ không ghê tởm". Người chết thành hồn ma ngay như hiện nay; cảnh ngã chỉ là hình trên máy người khác. Hồi sinh thì hiện lại bình thường. Người vào giữa ván cũng thành hồn ma nhưng **không** diễn cảnh ngã.
- **Động tác chỉ là hình ảnh.** Không đổi thời gian hồi chiêu, tầm đánh, tốc độ hay luật nào.
- Việc phải thêm: hiện lệnh đánh và lệnh bấm E (chỗ chứa, cửa, cần gạt) chỉ gửi tới host, nên cần báo cho mọi máy biết ai vừa làm gì.

### 4.5 Chọn nhân vật (theo cách B ở 3.3)
- Màn hình chính có một hàng chọn: ảnh chân dung, tên, và hai nút trái / phải để đổi qua lại 6 người. Đi hết thì vòng lại từ đầu.
- **Trùng nhau thoải mái [đã chốt].** Host không phân xử gì.
- Lựa chọn lưu trên máy, lần sau mở game vẫn giữ. Lần đầu chưa chọn thì lấy ngẫu nhiên một người rồi lưu lại, để cả nhóm mới chơi không giống hệt nhau.
- Vào trận là khoá. Muốn đổi thì ra màn hình chính rồi vào lại.
- Người vào sau và người chơi lại đều dùng nhân vật đã lưu.
- Id lạ (bản game khác, dữ liệu lưu hỏng) thì dùng nhân vật đầu tiên.
- Mọi chữ đi qua bảng Localization "UI", có tiếng Việt và tiếng Anh. Tên nhân vật giữ nguyên ở cả hai.

### 4.6 Va chạm và tầm nhìn
Không đổi: khối va chạm cao 1,8 m, bán kính 0,35 m, mắt ở 1,6 m cho mọi nhân vật. Chiều cao chỉ là hình ảnh, nên chọn ai cũng công bằng.

## 5. Ràng buộc kỹ thuật
- **FPS ≥ 60** ở khu nặng nhất, 1920×1080, máy Mac đang build (Apple M4), 5 nhân vật cùng khung hình **[đã chốt]**. Đây là ca nặng hơn chơi thật, vì chơi 5 người thì chỉ thấy 4 người kia. Nhà không có nhân vật nào trong khung vẫn phải giữ mức ≥ 90 của [thiết kế nhà tối](2026-12-22-dark-house-flashlight-design.md).
- **Ngân sách [Claude đề xuất, chốt lại bằng số đo ở giai đoạn 1]:** tối đa 25.000 tam giác mỗi người đủ đồ (thay mức 15.000 của plan M5a), có bản giảm lưới cho khoảng cách xa; texture 1K mỗi món.
- MPFB chỉ là công cụ dựng, mã nguồn GPL, **không đưa vào repo**. Repo chỉ chứa script của mình, model và texture xuất ra. Ghi cách cài và phiên bản để dựng lại được.
- Mọi tài nguyên ghi nguồn và giấy phép ở `docs/art-credits.md`. Chỉ dùng CC0. Thiết kế hình ảnh trước đây chỉ cho lấy từ Poly Haven và ambientCG; riêng nhân vật được thêm hai nguồn CC0 là MPFB và Quaternius.
- File code dưới 200 dòng. Các prefab vẫn do generator trong `tools/unity` sinh ra.
- Các chỗ hiện giả định thân là **một** `Renderer`: `PlayerLife`, `HitFlash`, generator Player, và các test `SurvivorModelTests`, `MonsterModelTests`. Phải chuyển sang nhiều mảnh. `HitFlash` dùng chung với quái nên quái phải chạy như cũ.

## 6. Các giai đoạn
1. **Thử rủi ro:** một người từ MPFB vào Unity, đi bằng động tác của Quaternius, đổi một món đồ lúc đang chạy. Model không vào được Unity hoặc không đổi được đồ thì dừng lại bàn. Chỉ hỏng phần động tác thì không dừng: chuyển sang tự làm động tác trong Blender.
2. **Nhân vật mẫu: Linh.** Hoàn chỉnh trong game: đủ 7 ô, đủ động tác, đèn pin và bộ đàm, kẻ phản bội, hồn ma, ngã. Thêm một bộ đồ thứ hai có găng tay, váy và bốt cao để chứng minh đổi đồ. Đo FPS với 5 bản của Linh. **Dừng để bạn duyệt ảnh và video.**
3. **Năm người còn lại** và kho đồ mặc định của họ. Bạn duyệt ảnh cả nhóm.
4. **Chọn nhân vật ở màn hình chính.**
5. **Kiểm tổng:** cả bộ test, build, 2 bản chơi, FPS, cập nhật tài liệu.

## 7. Kiểm tra
- **Test tự động:**
  - mọi món có đủ 2 cỡ, đúng tên xương, trong ngân sách tam giác;
  - mọi nhân vật có đủ ô bắt buộc; màu chủ đạo và bộ đồ mặc định của 6 người khác nhau;
  - thân không chứa phần bị quần áo che;
  - đổi qua lại 6 người, lưu và đọc lại lựa chọn, id lạ;
  - chọn động tác theo hướng và tốc độ.
- **Ảnh tổ hợp:** chụp mọi cặp áo × quần, quần × giày, mũ × tóc cho cả 2 dáng, để tìm chỗ lún hoặc hở.
- **Hai máy:** mỗi động tác ở mục 4.4 thấy đúng trên máy kia; kẻ phản bội, hồn ma, hồi sinh, bóng của mình; hai máy chọn khác nhau, chọn trùng nhau, và một người vào giữa ván.

## 8. Rủi ro
| Rủi ro | Cách xử lý |
|---|---|
| Động tác ngoài lệch khi chuyển sang bộ xương của mình | Thử ở giai đoạn 1. Không được thì tự làm động tác trong Blender. |
| Đồ lún vào nhau ở tổ hợp lạ | Quy tắc chồng lớp ở 4.2, ảnh tổ hợp ở mục 7. |
| Tóc CC0 trông giả | Chỉnh màu và vật liệu, ưu tiên mũ, đổi kiểu tóc. |
| 5 người nhiều mảnh làm tụt FPS | Đo ở giai đoạn 2. Thiếu thì gộp các mảnh thành một lưới lúc mặc đồ, giảm lưới, hạ texture. |
| Tải thư viện Quaternius cần thao tác trên web | Nhờ bạn tải hộ bản miễn phí nếu script không tải được. |

## 9. Để người làm quyết
- Cách xuất file: mỗi món một FBX hay gộp theo dáng.
- Dùng Humanoid của Unity hay chuyển động tác sẵn trong Blender.
- Cách nối xương, gộp mảnh, tổ chức dữ liệu danh mục.
- Thời gian chuyển động tác và các con số nhỏ của từng động tác.
- Bố cục hàng chọn và cách tạo ảnh chân dung, theo phong cách màn hình chính hiện có.

## 10. Chọn khi làm
- **File:** mỗi món đồ một FBX cho mỗi dáng, có lưới gần và lưới xa. Mỗi người một FBX thân (mặt, cổ, bàn tay). Danh mục là `CharacterCatalog`, dựng bằng `CreateCharacterCatalog.cs`.
- **Động tác** chuyển sẵn sang bộ xương `game_engine` trong Blender, không dùng Humanoid; nam và nữ có clip riêng.
- **Nối xương** theo tên lúc mặc đồ; không gộp mảnh vì FPS vẫn trên 190 với năm người.
- **Gấu áo** gắn vào 4 xương thêm (`HangingHem`); váy là vải tính theo dải (`StrandCloth`).
- **Không phối được:** áo dài và áo len dày với váy; khăn với áo phao và áo khoác ngắn cổ rộng. Luật nằm ở `Outfit.Settled`: món không hợp tự đổi về món thường mặc của người đó. Màn hình thay đồ sau này chỉ hiện món có cỡ của người đó (tóc chỉ có cỡ của chủ nhân, váy chỉ có cỡ nữ).
- **Khớp cổ:** da kéo sâu dưới cổ áo, mọi cổ áo và cổ tay được bịt kín bằng vải, để không ai nhìn xuyên qua áo.
- **Hàng chọn nhân vật** nằm trên nút "Tạo phòng": ảnh chân dung, tên, nút trái và phải. Ảnh chụp từ model trong game.
- **Ngân sách tam giác** (25.000 gần, 12.500 xa) tính cho bộ đồ mặc định kèm đèn pin và bộ đàm.
- **Chạy và bước ngang (2026-12-30):** chạy lướt, hông nhấp nhô khoảng 8 cm; bước ngang kéo chân, không bắt chéo. Hai động tác này sửa từ clip đã có trong game (`quick_steps.py`), vì hôm đó không tải lại được thư viện Quaternius.
- **Thi phép:** tay đưa ra bên cạnh ngực, lòng bàn tay hướng về trước, không che mặt khi nhìn từ phía nào ở đằng trước. Khuỷu còn gập, ngón tay ngả về trước, cổ tay gập dưới 62°: gập từ 70° là gốc ngón cái lòi qua cổ tay áo.
- **Hồi sinh:** người khác chỉ thấy người sống lại khi người đó đã đứng ở chỗ mới, chậm nhất sau 1 giây. Trong lúc chờ, đèn pin của họ tắt, không ai va vào hay đánh trúng họ, quái cũng không chọn họ (`PlayerLife.IsHere`).
- **Váy** chỉ tính chuyển động khi có người nhìn thấy và thêm 0,25 giây sau đó; lúc hiện ra lại thì vải đã rủ sẵn.
- **Xác tan** thành sương thấp trên sàn, có prefab riêng (`DeathMist`), không lẫn với dấu hiệu của hồn ma. Sương có ngay khi xác bắt đầu thủng; mặt trong quần áo hiện màu sương, không đen. Viền tan và mặt trong sáng theo ánh đèn chiếu tới; trong phòng tối chỉ còn làn sương mờ.
- **Tin nhắn mạng** nào cũng ghi rõ ai được gửi; `RpcPermissionTests` bắt tin nhắn mới quên ghi.
