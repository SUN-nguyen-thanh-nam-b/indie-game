# Thiết kế: Haunt đợt 2 — thể lực, hồn ma giúp người sống, `echo_in_the_wire`, `false_frequency`

Ngày: 2026-12-25. Dựa trên:
- issue #83 (thể lực), #84 (hồn ma giúp người sống);
- [`echo_in_the_wire.md`](../../../design/narrative/haunts/echo_in_the_wire.md), [`false_frequency.md`](../../../design/narrative/haunts/false_frequency.md), mục "Quyết định đã chốt" của mỗi file thắng phần trên của chính file đó;
- khung kịch bản chung của đợt 1 (`docs/superpowers/specs/2026-12-24-haunt-wave-1-design.md`).

Ký hiệu:
- **[đã chốt]** = chủ dự án chọn.
- **[đề xuất]** = Claude quyết, sửa được. Mỗi mục có lý do và cái giá nếu sai.
- **[để người làm]** = người làm tự quyết.

## 1. Ý định

- `echo_in_the_wire` có Boss đi 3 m/s, bằng người đi bộ. Người chơi chạy mãi không mệt thì Boss vô hại. Cần **thể lực**.
- `false_frequency` cần hồn ma góp tay kéo cần gạt. Hiện hồn ma chỉ xem và nói với nhau. Cần **hồn ma giúp người sống**.
- Hai tính năng này dùng chung cho mọi kịch bản. Làm trước, rồi làm 2 kịch bản trên khung đợt 1.

## 2. Mục tiêu / ngoài phạm vi / điều phải tránh

**Mục tiêu**
- Thể lực cho mọi người sống, mọi lúc, cả trước Haunt.
- Hồn ma nghe kênh bộ đàm và ra được tín hiệu "hiện hình".
- `echo_in_the_wire` và `false_frequency` chơi trọn được với 3–5 người, cả host lẫn client.

**Ngoài phạm vi**
- Âm thanh: tiếng thở dốc, tiếng rít của sương, tiếng rè của Boss. Game chưa có âm thanh, chờ M5b (#76).
- Card hoặc Item hồi thể lực.
- Model riêng cho chuông cộng hưởng và cần gạt (dùng hình tạm, xem mục 5 và 6).

**Phải tránh**
- Người sống nghe được hồn ma, dù qua đường nào.
- Người đang chờ sống lại (màn đen của `count_in_the_dark`) làm được việc của hồn ma.
- Làm hỏng 5 kịch bản đang có.

## 3. Thể lực (#83)

| Mục | Luật | Nguồn |
|---|---|---|
| Chạy được bao lâu | `4 + Speed` giây khi đầy (Speed 4 → 8 s). Tối thiểu 1 s | [đề xuất] theo bản phác #83 |
| Cạn | Chỉ cạn khi **đang giữ Shift và đang di chuyển** | [đề xuất]: đứng yên giữ Shift không mất sức |
| Hồi | Thôi chạy 1 s thì bắt đầu hồi. Từ cạn tới đầy mất 5 s, mọi mức Speed | [đề xuất] theo #83 |
| Cạn hẳn | Về 0 thì không chạy được tới khi hồi lại 30% | [đề xuất] theo #83 |
| Đổi Speed giữa chừng | Giữ **tỉ lệ** thể lực, không giữ số giây | [đề xuất]: tránh cảnh mất Speed làm thanh nhảy về 0 |
| Tính ở đâu | Máy người chơi đó (owner), không đồng bộ mạng | [đề xuất]: chuyển động đã do owner điều khiển; chỉ người đó thấy thanh |
| Hồn ma | Không có thể lực, tốc độ bay giữ 4 m/s | [đã chốt] trong #83 |
| Sống lại | Đầy thể lực | [đề xuất] |
| Hiển thị | Thanh mảnh 160 × 4 px giữa đáy màn hình, ẩn khi đầy; đổi màu đỏ nhạt khi đang cạn hẳn | [đề xuất] |
| Thở dốc | Chưa làm, chờ #76 | ngoài phạm vi |

Lý do đổi tỉ lệ thay vì số giây: thanh luôn nói thật "còn bao nhiêu phần". Cái giá nếu sai: một hằng, một test.

## 4. Hồn ma giúp người sống (#84)

**Đã chốt (2026-12-24):**
- Hồn ma nghe cả kênh bộ đàm, chỉ nghe, không nói. Vẫn nghe người sống ở gần như cũ.
- Nói: chỉ trên kênh ma. Người sống không nghe được.
- Tín hiệu "hiện hình": bấm một phím thì chỗ hồn ma đứng loé sương lạnh mờ trong 2 giây; hồi 8 giây. Mọi người đều thấy, kể cả kẻ phản bội.

**Đề xuất:**

| Mục | Quyết định | Lý do | Cái giá nếu sai |
|---|---|---|---|
| Nghe bộ đàm cần bộ đàm? | Không. Hồn ma luôn nghe kênh | Chết là mất bộ đàm (`BecomeGhostServer`), mà luật đã chốt nói "hồn ma nghe cả kênh" | Một điều kiện trong `VoiceRouting` |
| Phím hiện hình | **F** (phím đèn pin). Hồn ma không có đèn nên phím đang rảnh | Không thêm phím mới; F đã quen tay | Thêm action mới, đổi một dòng |
| Đèn pin khi là hồn ma | Bấm F không còn bật/tắt đèn | Tránh sống lại thì đèn đang tắt mà không biết vì sao | — |
| Giới hạn số lần | Không giới hạn, chỉ hồi 8 giây | Kẻ phản bội cũng thấy, nên ra tín hiệu đã có giá | Thêm bộ đếm |
| Ai được hiện hình | Mọi hồn ma, kể cả kẻ phản bội đã chết | Hồn ma là hồn ma; kẻ phản bội chết vẫn lừa được người sống, thêm nghi ngờ | Một điều kiện |
| Người đang chờ sống lại | Không được hiện hình, không nghe bộ đàm (giữ `Silent`) | Màn đen là "không nghe, không nói" (đợt 1) | — |
| Kiểm hồi chiêu ở đâu | Host | Mọi người phải thấy cùng một lần loé | — |
| Hình | Đám sương trắng xanh (particle), cao ngang ngực, rộng khoảng 1 m, kèm đèn điểm xanh nhạt tầm 3 m | Nhà tối; sương không có đèn thì không ai thấy | Chỉnh màu, tầm |
| Xuyên tường? | Không. Chỉ thấy khi nhìn tới | "Chỉ đường" cần người sống đi tìm; kẻ phản bội cũng phải nhìn thấy mới biết | — |
| HUD hồn ma | Dòng hồn ma thêm "F: hiện hình" và số giây còn chờ | Người mới cần biết phím | — |
| Tiếng rít | Chờ #76 | Chưa có âm thanh | — |

Sửa tài liệu: câu về hồn ma trong `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md` mục 5.2 và `design/narrative/haunts-brief.md` (dòng "Hồn ma không dùng đèn pin. Người sống không nghe được hồn ma.") thêm hai luật trên.

## 5. `echo_in_the_wire`

Luật lấy từ mục "Quyết định đã chốt" của file kịch bản [đã chốt], trừ các dòng ghi [đề xuất].

**Boss "Tiếng Vọng"**
- Boss thường (máu 6 mỗi người, 5 xúc xắc, đánh cận chiến vật lý, tầm 1,8 m), nhưng **đi 3 m/s theo đường thẳng**, xuyên tường, vật cản, trần và sàn; không dùng NavMesh.
- Sinh ở khu xa người sống nhất. Không có Shade.

**Ba trạng thái, host kiểm mỗi 0,25 s**

| Trạng thái | Boss làm gì | Chuyển khi |
|---|---|---|
| Đứng chờ | Đứng yên | Có người sống trong 8 m (xuyên tường): Đuổi người đó. Quá 30 s không ai vào: Đi săn người sống gần nhất lúc đó |
| Đi săn | Lướt thẳng tới mục tiêu ở xa 3 m/s | Vào trong 25 m thì thành Đuổi. Mục tiêu chết hoặc rời trận: về Đứng chờ |
| Đuổi | Lướt thẳng tới mục tiêu 3 m/s | Mục tiêu xa quá **25 m** [đề xuất], chết, hoặc rời trận: về Đứng chờ tại chỗ, đếm lại 30 s |
| Có người bấm bộ đàm | Lần dịch chuyển gần nhất cách ≥ 10 s: hiện ra cách người bấm 2 m, đứng gồng 1 s, rồi Đuổi người đó. Chưa đủ 10 s: Đi săn người vừa bấm, không dịch chuyển | — |

- Đi săn tách khỏi Đuổi [đề xuất]: người gần nhất sau 30 s chờ, hay người bấm bộ đàm ở xa, thường đã xa hơn 25 m. Nếu chỉ có Đuổi thì Boss vừa đổi mục tiêu đã bỏ cuộc ngay. Cái giá nếu sai: Boss bám người ở xa lâu hơn ý định.
- Bất kỳ trạng thái nào: có người sống lọt tầm 1,8 m thì Boss đánh (theo hồi đòn của Boss) [đề xuất, giữ luật cũ số 3 của file kịch bản; bảng đã chốt không nhắc tới].
- Hai người bấm trong cùng một tick: người bấm trước theo thời điểm host nhận; trùng nữa thì client id nhỏ hơn [đề xuất].
- Ngưỡng bỏ đuổi 25 m [đề xuất]: chạy hết một thanh thể lực (Speed 4: 8 s × (5 − 3) m/s) bỏ xa thêm 16 m. Với 15 m, một lần chạy là thoát hẳn, Boss vô hại. Với 25 m phải chạy 2 lần, giữa hai lần đi bộ ngang tốc Boss. Cái giá nếu sai: một hằng.
- Chỗ hiện ra: điểm cách người bấm 2 m theo hướng từ người bấm về phía Boss cũ, cùng độ cao chân người bấm [đề xuất]: Boss "lao tới" từ phía nó đang ở, người chơi quay đúng hướng là thấy.
- Đứng gồng 1 s: thay cho tiếng rít (chưa có âm thanh). Trong 1 s đó Boss không đánh.

**Cờ "đang bấm bộ đàm"** [đã chốt cần có]: `PlayerWalkie` thêm `NetworkVariable<bool> IsTransmitting` (owner ghi), bật khi tuyến voice là `ProximityAndRadio`. Host bắt cạnh lên của cờ làm "một lần bấm".

**Chuông cộng hưởng**: như ấn của `midnight_rite` (đứng trong 2 m, thời gian theo Knowledge cao nhất). Hiện bằng prefab ấn có sẵn [đề xuất: chưa có model chuông; cái giá: thay prefab sau].

**Thắng/thua** [đã chốt trong file kịch bản]
- Người sống thắng: vỡ đủ 3 chuông, hoặc Boss hết máu.
- Boss thắng: không còn người sống.
- Cùng tick: người sống cuối chết cùng tick chuông thứ 3 vỡ thì Boss thắng.

**Chữ** (đổi `{count}`/`{remaining}` thành `{0}`/`{1}`): `title`, `hero_goal`, `seal_broken` (báo chuông 1 và 2, như nến đợt 1), `win_heroes`, `lose_heroes`. Bỏ `boss_goal` (không màn hình nào hiện, như đợt 1), `boss_locked`, `boss_waiting` [đã chốt bỏ]. Thêm `hud.bells` (Chuông đã phá: {0}/{1} / Bells broken: {0}/{1}), `hud.bell_progress` (Đang phá chuông: {0}% / Breaking the bell: {0}%).

## 6. `false_frequency`

**Thiết lập** [đã chốt]
- Kẻ phản bội: Knowledge cao nhất lúc Haunt bắt đầu. Hoà: người mở Omen nếu nằm trong nhóm hoà, không thì rút ngẫu nhiên trong nhóm hoà. Không cộng Might. Đứng tại chỗ.
- Shade = số người chơi − 1, sinh ở khu xa người sống nhất.
- 3 cần gạt ở 3 khu khác nhau, xa điểm xuất phát (`HauntRooms.PickObjectives`).
- R = min(3, số người sống phe sống lúc bắt đầu), không đổi giữa trận.

**Cần gạt**

| Hành động | Ai | Luật | Nguồn |
|---|---|---|---|
| Kéo (E, trong 1,5 m) | Người sống phe sống; hồn ma phe sống nếu cần đã gọi hồn | Cần xuống 5 s rồi bật lên. Đang xuống hoặc đang kẹt thì không kéo được | [đã chốt] |
| Gọi hồn (giữ **G** 3 s, trong 1,5 m) | Người sống phe sống | Từ đó hồn ma phe sống kéo được cần này tới hết trận | [đã chốt] luật, [đề xuất] phím |
| Làm kẹt (E, trong 1,5 m) | Kẻ phản bội còn sống | Kẹt 15 s. Mỗi cần chỉ bị kẹt lại sau 30 s tính từ lần kẹt trước. Cần đang xuống thì bật lên ngay rồi kẹt | [đã chốt] 15/30 s; [đề xuất] bật lên |
| Kẻ phản bội chết | — | Mọi cần hết kẹt ngay, không kẹt thêm. Trận chưa kết thúc | [đã chốt] |

- Phím gọi hồn là **G**, giữ 3 s [đề xuất]. Lý do: E đã dùng để kéo; tách "nhấn" và "giữ" trên cùng một phím E làm mọi cửa và tủ phải chờ nhả phím mới mở. Cái giá: một phím mới để nhớ; HUD hiện "Giữ G: gọi hồn" khi đứng cạnh cần chưa gọi hồn.
- Hồn ma của kẻ phản bội không kéo được cần [đề xuất]: kéo cần là việc của phe sống.
- Cần đã gọi hồn toả ánh xanh mờ, ai cũng thấy [đề xuất]: hồn ma cần biết cần nào nhận mình. Cái giá: kẻ phản bội cũng biết; bỏ ánh sáng là một dòng.
- Cần gạt dựng từ khối có sẵn (đế đồng và tay gạt) [đề xuất, chưa có model; tự làm, ghi vào `docs/art-credits.md`].

**Thắng/thua** [đã chốt]
- Người sống thắng khi số cần đang xuống ≥ R, cần do người sống hay hồn ma kéo đều tính.
- Kẻ phản bội thắng khi không còn người sống phe sống.
- Cùng tick: xét cần trước, người sống thắng.

**Chữ**: `title`, `hero_goal` ({0} = R), `traitor_goal`, `lever_down`, `lever_up`, `lever_jammed`, `win_heroes`, `win_traitor`. `lever_jammed` bỏ `{player}` (game chưa có tên người chơi, như đợt 1): "Có người làm kẹt cần ở {0}." / "Someone jammed the lever in {0}." Thêm `hud.levers` (Cần đang xuống: {0}/{1} / Levers down: {0}/{1}), `hud.summon` (Giữ G: gọi hồn vào cần / Hold G: call a ghost to the lever), `hud.summon_progress` (Đang gọi hồn: {0}% / Calling a ghost: {0}%), `hud.lever_ghost` (Cần này đã có hồn / A ghost waits at this lever), `prompt.lever` (Kéo cần / Pull lever), `prompt.lever_jam` (Làm kẹt cần / Jam lever).

## 7. Cách làm

Dựng trên khung đợt 1 (`IHauntScenario`, `ISealSource`, `HauntAnnouncer`, `HauntRooms`). Không đổi khung.

| Task | Nội dung | Phụ thuộc |
|---|---|---|
| 8 | Thể lực | — |
| 9 | Hồn ma nghe bộ đàm, hiện hình | — |
| 10 | `echo_in_the_wire` | 8 (để chỉnh ngưỡng), cờ bộ đàm |
| 11 | `false_frequency` | 9 |

Mỗi task kết thúc bằng kiểm 2 bản chạy như đợt 1.

## 8. Rủi ro

| Rủi ro | Cách giảm |
|---|---|
| Vivox: vào kênh bộ đàm mà chỉ phát lên kênh ma | `SetTransmitAsync(Ghost)` đã chỉ phát kênh ma; kiểm 2 bản chạy: người sống không nghe hồn ma khi hồn ma đang ở kênh bộ đàm |
| Boss xuyên sàn ra ngoài nhà | Kẹp vị trí Boss trong khung nhà; test thuần cho điểm dịch chuyển |
| Số 8/25/30/10 m/s chưa cân | Ghi số vào một chỗ (`EchoBossRules`); chỉnh sau khi chơi thử |
