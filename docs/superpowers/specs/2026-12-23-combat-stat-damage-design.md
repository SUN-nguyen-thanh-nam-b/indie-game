# Thiết kế: đánh nhau bằng xúc xắc ngầm, trừ chỉ số theo cặp, đòn tâm linh

Ngày: 2026-12-23. Thay đổi [bản thiết kế chính](2026-12-17-haunted-house-coop-design.md), mục 5.2 (chỉ số), 5.3 (xúc xắc) và 5.5 (đánh nhau).

Ký hiệu: **[đã chốt]** = chủ dự án chọn. **[đề xuất]** = Claude quyết, sửa được. **[để người làm]** = người làm tự quyết.

## 1. Ý định

**Hiện nay:**
- Mọi đòn đều trúng.
- Đòn nào cũng chỉ trừ Might, và người có Might 4 chết sau 3 đòn.

Đánh nhau vì vậy đơn điệu, không có may rủi, và kẻ phản bội đơn độc quá yếu trước một nhóm.

**Chủ dự án muốn:**
- **Mỗi đòn đánh là một lần đọ xúc xắc ngầm**, giống cơ chế đọ xúc xắc của board game gốc: bên đánh đọ với bên bị đánh, bên nào cao hơn thì thắng.
  - Chỉ lấy cơ chế; không lấy nội dung.
  - Người chơi không thấy xúc xắc, chỉ thấy **số điểm bị trừ** hoặc chữ **Miss**, để trận đánh giữ nhịp nhanh.
- **Hai loại đòn:**
  - Đòn vật lý trừ Might hoặc Speed.
  - Đòn tâm linh trừ Sanity hoặc Knowledge.
- **Đòn tâm linh là một luồng hiệu ứng bắn ra.** Chỉ có được khi cầm đồ vật mang đòn tâm linh, hoặc khi là boss tâm linh.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Mọi đòn đánh (người chơi, Shade, boss) đều đọ xúc xắc ngầm. Trúng thì trừ theo chênh lệch (tối đa 2); trượt thì hiện "Miss".
- Điểm bị trừ rơi vào chỉ số đang cao hơn trong cặp.
- Đòn tâm linh bắn ra:
  - tường chặn lúc bắn;
  - trúng thì bám theo người bị bắn, xuyên qua tường;
  - trượt thì chệch hướng.
- Có ít nhất một Item mang đòn tâm linh. Boss có thể mang nhãn tâm linh theo kịch bản.

**Ngoài phạm vi**
- Hiện kết quả xúc xắc khi đánh nhau.
- Ảo giác khi Sanity thấp (5.2, chưa làm): làm sau, issue #77.
- Né bằng phím, đỡ đòn, thể lực. "Né" ở đây chính là kết quả Miss của xúc xắc.
- Cho người bị đánh tự chọn chỉ số bị trừ.
- Shade và boss có bộ 4 chỉ số.
- Âm thanh của đòn đánh: chưa có hệ thống âm thanh, làm sau trong M5b, issue #76.
- Chuyển kịch bản đang có sang tâm linh.

**Điều phải tránh**
- Màn hình hay câu hỏi bật lên giữa trận đánh.
- Trận đánh bị chậm vì chờ xúc xắc.
- Đòn đánh trúng người cùng phe, hoặc trúng khi Haunt chưa bắt đầu.
- Đòn tâm linh bắn xuyên tường.

## 3. Luật

### 3.1 Đọ xúc xắc khi đánh [đã chốt]
- Mỗi đòn đánh được host xử lý như sau:
  1. Bên đánh tung **số xúc xắc bằng chỉ số đánh** của mình.
  2. Bên bị đánh tung **số xúc xắc bằng chính chỉ số đó** của họ.
  3. So hai tổng điểm.
- Dùng xúc xắc sẵn có của game (`Dice`, mặt 0, 0, 1, 1, 2, 3).
- **Bên đánh cao hơn: trúng.** Sát thương bằng **chênh lệch giữa hai tổng, tối đa 2** [đã chốt: C].
- **Bằng nhau hoặc thấp hơn: trượt (Miss).** Không trừ gì [đề xuất: hòa thì phần lợi nghiêng về bên bị đánh].
- Chỉ số dùng để tung:

| Đòn | Bên đánh tung | Bên bị đánh tung |
|---|---|---|
| Vật lý | Might | Might |
| Tâm linh | Sanity | Sanity [đề xuất] |

- Chỉ số tính số xúc xắc là chỉ số **có cộng** thưởng của Item, giống cách game đang tính khi tung xúc xắc lúc khám phá và tính sát thương. Tối thiểu 1 viên.
- Quái không có chỉ số, nên mỗi loại quái có một **số xúc xắc cố định**, dùng cả khi đánh lẫn khi bị đánh [đề xuất]:
  - Shade 3 viên.
  - Boss 5 viên.
  - Đặt thành hằng số cạnh `MonsterStats`.
- Bỏ luật cũ "Might từ 6 trở lên gây 2 sát thương", và bỏ `MonsterStats.Damage` khỏi việc tính sát thương. Kết quả đọ xúc xắc thay cho cả hai.
- Người sống đánh trúng quái thì trừ thẳng vào thanh máu của quái.

### 3.2 Điểm bị trừ rơi vào đâu [đã chốt: hướng A]
- Đòn vật lý trừ trong cặp **Might / Speed**. Đòn tâm linh trừ trong cặp **Sanity / Knowledge**.
- Trừ **từng điểm một**. Mỗi điểm trừ vào chỉ số **đang cao hơn** trong cặp tại lúc đó; bằng nhau thì trừ Might (cặp vật lý) hoặc Sanity (cặp tâm linh) trước [đề xuất].
  - Ví dụ Might 4, Speed 4, trúng 2 điểm: còn 3 / 3.
- "Cao hơn" so trên **chỉ số gốc**, không cộng thưởng của Item [đề xuất]. Lý do: chết được tính trên chỉ số gốc (`HauntDeath`).
- **Khi nào chết: giữ nguyên.** Bất kỳ chỉ số nào tụt xuống 1 sau một lần bị trừ thì chết. Người 4 / 4 chịu được 5 điểm trừ rồi mới chết.
- Luật áp cho mọi người chơi bị trúng đòn, cả người sống lẫn kẻ phản bội. Không áp cho Event lúc khám phá.

### 3.3 Đòn vật lý
- Vẫn là cú vung tầm gần như hiện nay:
  - nút Attack;
  - vùng trúng là quả cầu trước mặt;
  - mỗi đòn cách nhau 0,7 giây với người chơi, 1,2 giây với quái.
- Cú vung có kẻ địch trong vùng trúng thì đọ xúc xắc với kẻ địch đó. Vùng trúng trống thì không có gì xảy ra, như cũ.

### 3.4 Đòn tâm linh [đã chốt]
**Ai có đòn này**
- Người chơi (người sống hoặc kẻ phản bội) có đòn tâm linh khi **trong túi có Item mang đòn tâm linh**. Item chỉ có tác dụng khi ở trong túi (5.4).
- Boss mang nhãn **tâm linh** theo kịch bản thì bắn đòn tâm linh thay cho cú vung. Mặc định mọi boss là vật lý.
- Kịch bản muốn có kẻ phản bội tâm linh thì phát cho kẻ phản bội món Item đó khi Haunt bắt đầu [đề xuất].

**Cách bắn**
- Người chơi bắn bằng **một nút riêng**: chuột phải, action mới `PsychicAttack` [đề xuất]. Cú vung tầm gần vẫn dùng được song song.
- Lúc bắn, host chọn mục tiêu:
  - là người chơi phe đối địch còn sống, gần tâm ngắm nhất;
  - trong vòng 12 m [đề xuất];
  - nằm trong một hình nón hẹp quanh tâm ngắm [để người làm: góc nón];
  - **không bị tường hay đồ vật che**, tức có đường nhìn thẳng. Đây là cách "tường chặn" được hiểu: không bắn được người đứng sau tường.
- Không có mục tiêu hợp lệ thì không bắn được. Không tốn lượt chờ [đề xuất].
- Có mục tiêu thì host **đọ xúc xắc ngay lúc bắn**, rồi phóng luồng hiệu ứng:
  - **Trúng:** luồng **bám theo** mục tiêu và **xuyên qua tường** [đã chốt]. Bay nhanh hơn tốc độ chạy tối đa (6 m/s), đề xuất 9 m/s, nên chắc chắn đuổi kịp. Chạm người thì trừ điểm. Nếu mục tiêu chết trước khi luồng tới thì luồng tan.
  - **Trượt:** luồng bay về phía mục tiêu nhưng **chệch hướng** và lướt qua. Gặp tường thì tan, bay hết 12 m thì tan. Chữ "Miss" hiện lúc luồng lướt qua.
- Mỗi lần bắn cách nhau **8 giây** [đề xuất].
- Boss tâm linh bắn theo cùng luật với nút bắn, mỗi lần cách nhau 8 giây. Nó tự chọn người sống gần nhất mà nó nhìn thấy trong 12 m.
- Chỉ dùng được khi Haunt đã bắt đầu (cờ `CanFight`). Hồn ma không dùng được. Đòn tâm linh không trúng Shade hay boss.
- Các con số 12 m, 9 m/s, 8 giây là đề xuất, sẽ chỉnh qua chơi thử. Đặt chúng thành hằng số ở một chỗ.

### 3.5 Item mang đòn tâm linh [đề xuất]
- Item mới `planchette`: "Bàn cầu cơ" / "Planchette". Đây là miếng gỗ hình trái tim của các buổi cầu hồn thời Victoria, hợp với nền truyện vòng Nến Đen năm 1896 của nhà Wexley.
  - Mô tả đề xuất: "Miếng gỗ nhỏ tự trượt về phía người gần nhất." / "The little board slides toward whoever is nearest."
- Cho vào bộ Item cùng các Item khác. Một bộ bài có 1 lá [đề xuất].
- Cần mô hình 3D: tự dựng bằng Blender, rồi ghi nguồn và giấy phép trong `docs/art-credits.md`.

### 3.6 Báo cho người chơi
- **Trúng:** hiện con số bị trừ (ví dụ "-2") nổi lên trên người bị đánh. Chỉ số vừa bị trừ trên HUD của người bị đánh nhấp nháy. Thân nhân vật vẫn chớp sáng khi trúng đòn (`HitFlash`) như cũ.
- **Trượt:** hiện chữ "Miss" nổi lên trên người bị đánh.
  - Chữ đi qua bảng Localization "UI": tiếng Việt "Trượt", tiếng Anh "Miss" [đề xuất].
  - Con số và chữ nổi ai thấy cũng thấy được, miễn nhìn thấy người đó [đề xuất].
- **Luồng tâm linh:** một vệt sáng tím mờ bay đi. Nó phải nhìn rõ trong nhà tối nhưng không làm chói. Hình dáng [để người làm].
- **Thời gian chờ của nút bắn tâm linh:** hiện trên HUD khi trong túi có Item mang đòn tâm linh.
- Người chơi không bao giờ thấy số xúc xắc hay tổng điểm.

### 3.7 Mạng
- Host tung mọi xúc xắc và quyết định trúng hay trượt, giống mọi kết quả xúc xắc khác (5.9).
- Máy người chơi chỉ nhận kết quả để hiển thị: trúng hay trượt, bao nhiêu điểm, đường bay của luồng.
- Dữ liệu gửi qua mạng chỉ mang mã nội dung, không mang chữ đã dịch.

## 4. Các phương án đã cân nhắc

| Câu hỏi | Phương án | Kết quả |
|---|---|---|
| Ai quyết chỉ số bị trừ | **A. Tự trừ chỉ số đang cao hơn** / B. chỉ số đang thấp hơn / C. người bị đánh chọn / D. mỗi kẻ địch một chỉ số | **A** |
| Đòn tâm linh | 1. cùng cú vung / 2. thì thầm xuyên tường / 3. cả hai / **4. luồng bắn ra, tường chặn lúc bắn, trúng thì bám theo xuyên tường** | **4**. Bản đầu đã chọn 2, rồi chủ dự án sửa lại |
| Ai có đòn tâm linh | nhãn theo kịch bản / **Item mang đòn tâm linh** (cộng nhãn cho boss) | **Item**, và boss theo nhãn |
| Có tung xúc xắc khi đánh không | giữ "không xúc xắc" (5.3, 5.5 cũ) / **đọ xúc xắc ngầm** | **Đọ xúc xắc ngầm**. Đảo quyết định đã chốt ở 5.3 và 5.5 |
| Trúng thì trừ bao nhiêu | A. đúng chênh lệch / B. cố định 1 (2 nếu Might ≥ 6) / **C. chênh lệch, tối đa 2** | **C** |

Tỉ lệ trúng và mức trừ trung bình mỗi đòn trúng (tính trên bộ xúc xắc hiện có):

| Số viên (đánh vs bị đánh) | Trúng | Trừ trung bình mỗi đòn trúng |
|---|---|---|
| 6 vs 4 | 70% | 1,85 |
| 5 vs 4 | 58% | 1,79 |
| 4 vs 4 | 43% | 1,72 |
| 4 vs 5 | 30% | 1,67 |
| 2 vs 4 | 14% | 1,49 |

**Hệ quả**
- Người 4 / 4 cần trung bình khoảng 7 cú vung mới chết (hiện nay là 3).
- Đánh boss lâu hơn khoảng gấp đôi.
- Máu của boss (6 mỗi người sống) và số xúc xắc của quái sẽ phải chỉnh lại sau khi chơi thử.

## 5. Phần code bị ảnh hưởng (để người lập kế hoạch tham khảo)
- `IDamageable`: thêm số xúc xắc khi bị đánh. Người chơi dùng Might hoặc Sanity tùy đòn; quái dùng số cố định. Thêm cách nhận đòn có kèm loại đòn.
- `PlayerLife.TakeHitServer`: hiện trừ thẳng Might, cần đổi sang trừ theo mục 3.2.
- `Monster.TakeHitServer`: trừ máu như cũ.
- `PlayerCombat.AttackRpc` và `MonsterBrain`: đọ xúc xắc trước khi gây sát thương.
- `CombatRules`:
  - bỏ `PlayerDamage`;
  - thêm luật thuần trong `Game.Core`: đọ xúc xắc, chia điểm bị trừ theo cặp, chọn mục tiêu cho đòn bắn. Có EditMode test, xúc xắc dùng `System.Random` truyền vào.
- Thêm action `PsychicAttack` vào `GameControls`, và component bắn hoặc luồng bay có đồng bộ mạng.
- `CardLibrary`: Item `planchette` mới, cùng hiệu ứng "có đòn tâm linh" mà `ItemBonus` hoặc `PlayerBag` đọc ra.
- `HauntScenario`: thêm nhãn kiểu đánh của boss, mặc định vật lý.
- Thử trong game thật: cần một cách cho người chơi cầm `planchette` ngay và ép boss tâm linh khi chạy bản dev [để người làm: tham số dòng lệnh hoặc công tắc trong Editor]. Cách này không được ảnh hưởng tới bản chơi thường.

## 6. Kiểm tra
- **EditMode test:**
  - Đọ xúc xắc: cao hơn thì trúng; bằng nhau hoặc thấp hơn thì trượt; sát thương bằng chênh lệch, tối đa 2; tối thiểu 1 viên.
  - Chia điểm bị trừ: bằng nhau, lệch nhau, trúng 2 điểm, tụt xuống 1 thì chết, so trên chỉ số gốc.
  - Chọn mục tiêu đòn bắn: chỉ người phe đối địch còn sống, trong 12 m, có đường nhìn; không chọn người sau tường, hồn ma, người cùng phe; đang trong thời gian chờ thì không bắn được; không có Item thì không bắn được.
- **Thử 2 instance:**
  - `midnight_rite`: có cả trúng lẫn Miss, con số hiện trên cả hai máy; người 4 / 4 không chết sau 3 đòn; Speed tụt thì chạy chậm thấy rõ.
  - Cầm `planchette`: không bắn được người sau tường; đòn trúng bám theo khi người kia chạy vào sau tường và vẫn trúng; đòn trượt chệch hướng rồi tan; Sanity hoặc Knowledge bị trừ.
  - Boss tâm linh (ép bằng cách ở mục 5) bắn người sống trong tầm nhìn.
- Sửa thiết kế chính mục 5.3 và 5.5 cho khớp, và ghi lại rằng quyết định cũ đã bị đảo.

## 7. Đã xác minh và quyết thêm (sau lần đọc độc lập)
- **Chết vì Sanity hoặc Knowledge** chạy được ngay. `HauntNetwork.Deaths` gọi `HauntDeath.Kills(before, after)` mỗi khi bộ chỉ số đổi, và hàm này xét cả 4 chỉ số.
- **Speed bị trừ thì máy người chơi tự chạy chậm theo.** Bộ chỉ số là một `NetworkVariable` (`PlayerTraits`), và `FirstPersonController` đọc `Level(Trait.Speed)`.
- **Đếm lại người 4 / 4 chịu được bao nhiêu điểm.** Trừ lần lượt: 3/4, 3/3, 2/3, 2/2, rồi điểm thứ 5 làm Might xuống 1, chết. Nếu là đòn 2 điểm: 3/3, 2/2, rồi đòn thứ 3 làm chết ngay ở điểm đầu tiên.
- **Cân bằng:** dùng các con số ở mục 3 rồi chỉnh qua chơi thử. Không làm mô phỏng tỉ lệ thắng. Làm mạnh kẻ phản bội đơn độc là việc của từng kịch bản (ví dụ `count_in_the_dark` cộng 2 Might khi lộ mặt), không thuộc thiết kế này.
- **Có đòn tâm linh hay không chỉ phụ thuộc vào Item trong túi**, kể cả với kẻ phản bội. Không cần nhãn kịch bản.
- **Mục tiêu chết hoặc thành hồn ma trước khi luồng tới:** luồng tan, không trừ gì, không hoàn lại lượt chờ, không tung lại.
- **Cách làm luồng bay** [đề xuất]: host tự tính đường bay và va chạm. Máy người chơi chỉ vẽ hiệu ứng theo thông báo của host, không dùng `NetworkObject` cho từng luồng.
- **Mô hình 3D của `planchette`** dùng tạm hình khối cho đến khi dựng xong bằng Blender. Phần logic không phải chờ mô hình.

## 8. Để người làm tự quyết
- Góc nón ngắm của đòn bắn.
- Hình dáng luồng tâm linh, kiểu chệch hướng khi trượt, cách con số và chữ nổi lên.
- Cách hiển thị thời gian chờ trên HUD.
- Cách ép Item hoặc boss tâm linh khi chạy bản dev.
