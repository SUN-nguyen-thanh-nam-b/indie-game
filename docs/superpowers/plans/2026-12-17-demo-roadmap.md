# Lộ trình bản chơi thử

Thiết kế: `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md` (mục 8 là phạm vi bản chơi thử).

Mỗi chặng kết thúc bằng một bản chơi được và kiểm tra được. Kế hoạch chi tiết của một chặng chỉ viết khi bắt đầu chặng đó, dựa trên những gì học được ở chặng trước.

| Chặng | Nội dung | Chơi thử được gì khi xong | Kế hoạch |
|---|---|---|---|
| M1 | Dự án Unity, hai ngôn ngữ, tạo/vào phòng bằng mã, đi lại góc nhìn thứ nhất trong phòng khối hộp, voice gần, bộ đàm | 2–5 người vào chung phòng, đi lại, nói chuyện gần và qua bộ đàm, mất bộ đàm thì chỉ nói gần được | `2026-12-17-m1-network-voice-foundation.md` |
| M2 | Căn nhà ghép ngẫu nhiên: lưới phòng, cửa, host đặt phòng, 2 tầng, phòng khối hộp | Mở cửa ra phòng mới, mọi người thấy cùng một căn nhà | `2026-12-18-m2-random-house.md` |
| M3 | Chỉ số và số âm, xúc xắc, Event/Item/Omen, sự kiện làm mất bộ đàm, bộ đàm dự phòng | Khám phá có sự kiện, tung xúc xắc, nhặt Omen | `2026-12-18-m3-dice-events-items-omens.md` |
| M4 | Haunt roll, chọn kịch bản, kẻ phản bội lộ mặt, đánh nhau thời gian thực, AI quái, hồn ma và kênh hồn ma, 2 kịch bản | Một ván trọn vẹn từ khám phá đến hết Haunt | `2026-12-18-m4-haunt-combat-ghosts.md` |
| Chỗ chứa | Item/Omen trong ngăn kéo, tủ, rương theo từng phòng; túi 3 ô, Item chỉ cộng chỉ số khi cầm; Omen áp chỉ số khi mở; bảng đổi đồ | Lục lọi phòng tìm đồ, chọn mang món nào | `2026-12-21-containers-inventory.md` |
| M5a | Model Blender thay khối hộp (phòng, đồ đạc, đồ vật, nhân vật, quái), texture CC0, ánh sáng, sương mù | Bản chơi thử có hình ảnh | `2026-12-21-m5a-art-models.md` |
| M7 | Nhà kiểu Victoria chật: mỗi khu 16 m chia 3–7 phòng con, tường trong, đồ xếp theo phòng con | Đi qua các phòng con hẹp, tối, nhiều đồ | `2026-12-21-cramped-victorian-house.md` (xong, #44–#52) |
| M8 | Nhà ma chi tiết: shader HauntedLit, giấy dán tường damask tự vẽ, 54 model Poly Haven CC0 và đồ tự dựng chi tiết, vải mô phỏng, mạng nhện, rêu mốc, dây leo, bề mặt mục; ≥ 70 món mỗi khu, 131 loại đồ | Căn nhà ma cũ nát, đủ chi tiết cho bản PC | `2026-12-21-haunted-art-fidelity.md` (xong, #53–#69) |
| M9 | Nhà tối: tắt đèn khu, chỉ còn 5 điểm sáng chập chờn; mỗi người có đèn pin (F bật/tắt, đồng bộ qua mạng); boss thu hitbox lọt cửa, boss và Shade đi xuyên đồ; 16 loại đồ bừa bộn tự dựng (đất, cát, than, bao tải, đổ nát, đồ đổ ngã); ≥ 80 món mỗi khu, ≥ 140 loại đồ | Đi trong nhà tối bằng đèn pin, nhà bừa bộn như nhà hoang | `2026-12-22-dark-house-flashlight.md` (xong, #70–#75) |
| M10 | Đánh nhau bằng xúc xắc ngầm, đòn tâm linh: mỗi đòn là một lần đọ xúc xắc ngầm (Might với Might, Sanity với Sanity), trúng thì trừ theo chênh lệch tối đa 2 vào chỉ số cao hơn trong cặp, hiện "-N" hoặc "Trượt"; HUD nhấp nháy chỉ số vừa giảm; Item `planchette` cho đòn tâm linh chuột phải (luồng tím bám theo, xuyên tường sau khi trúng, chờ 8 giây); kịch bản có thể cho boss đánh tâm linh | Đánh nhau có trúng có trượt, đòn tâm linh lấy từ Item | `2026-12-23-dice-combat-psychic.md` (xong, #78–#82) |
| M11 | Kịch bản Haunt đợt 1: khung kịch bản chung (`IHauntScenario`), hồi sinh có chờ (màn đen, đếm giây, giữ túi đồ và bộ đàm), thông báo theo khu, kẻ phản bội nhìn xuyên tường; 3 kịch bản mới `the_last_seance`, `nannys_lullaby`, `count_in_the_dark` | 5 kịch bản Haunt chơi được, mỗi kịch bản có câu kết riêng | `2026-12-24-haunt-wave-1.md` (xong, #85–#91) |
| M12 | Kịch bản Haunt đợt 2: thể lực khi chạy (thanh thể lực, kiệt sức), hồn ma nghe bộ đàm và hiện hình (F); 2 kịch bản mới `echo_in_the_wire` (Boss nghe tiếng bộ đàm, dịch chuyển tới người bấm) và `false_frequency` (cần gạt đồng, kẻ phản bội làm kẹt, giữ G gọi hồn vào cần) | 7 kịch bản Haunt chơi được; người chết vẫn góp sức | `2026-12-24-haunt-wave-1.md` phần 2, spec `2026-12-25-haunt-wave-2-design.md` (xong, #83, #84, #92, #93) |
| M13 | Kịch bản Haunt đợt 3: 10 kịch bản còn lại đã chốt ngày 2026-12-25. Đã xong cả 10: `portrait_gaze`, `shepherd_of_shades`, `caught_in_the_beam`, `wexley_twins`, `the_masters_keeper`, `last_way_out`, `the_lamplighter`, `the_unwitting_heir`, `the_sleepwalker`, `hush_house` | 17 kịch bản Haunt chơi được | `2026-12-25-portrait-gaze.md`, `2026-12-25-haunt-wave-3.md` (xong) |
| M5b | Âm thanh (thư viện CC0 + âm tự tạo bằng code), tiếng rè bộ đàm, lời thoại tiếng Anh tạm bằng giọng máy đọc (TTS) kèm phụ đề Việt/Anh | Bản chơi thử có âm thanh | chưa viết; kiểm giấy phép công cụ TTS trước khi gửi bản build |
| M6 | Đóng gói bản Windows, chơi thử với nhóm bạn, sửa lỗi | Bản chơi thử gửi được cho bạn bè | chưa viết |
