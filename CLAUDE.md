# CLAUDE.md — indie-game

## Ngôn ngữ

- **Mọi tài liệu viết bằng tiếng Việt**: thiết kế, kế hoạch, báo cáo, README, ghi chú, nội dung issue/PR.
- **Luôn trả lời trong chat bằng tiếng Việt**, không có ngoại lệ: kể cả khi đang chạy skill viết bằng tiếng Anh, sau khi context bị nén, hay khi báo cáo kết quả task. Chỉ tên code, lệnh, đường dẫn giữ nguyên tiếng Anh.
- Code (tên biến, hàm, class, file) giữ tiếng Anh theo quy ước của Unity/C#.
- Thuật ngữ game giữ nguyên khi đã quen dùng: Haunt, Omen, Event, Item, Might, Speed, Sanity, Knowledge, host, prefab.

## Unity

- Editor: Unity 6000.7.1f1 (6.7 LTS), dự án nằm ở gốc repo. Unity Cloud project: org `Maybee293`, id `cc666ae5-84e3-4d08-a641-d961ee86fbc9`.
- Package chính: Netcode for GameObjects 3.3.0, Multiplayer Services 2.5.1, Vivox 16.13.0, Localization 2.0.0, Test Framework 1.9.0.
- Điều khiển Editor qua Unity CLI (`unity`) hoặc MCP server `unity-editor-mcp` (cấu hình local của Claude Code cho thư mục này).
- Chạy EditMode test:
  - Editor đang mở: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly`
  - Editor đã đóng: `unity test . --mode EditMode -o .test-results/editmode.xml`
- Kiểm tra lỗi biên dịch khi Editor đang mở: `unity recompile .`
- Thử nhiều người chơi trên một máy: Editor làm host (Play Mode), bản build macOS Development làm client:
  - Build: `unity command build run --output-path Builds/mac/IndieGame.app --options '["Development"]' --confirm`, rồi chờ `unity command build status`
  - Chạy client với profile đăng nhập riêng: `open -n Builds/mac/IndieGame.app --args -authProfile p2`
  - Điều khiển client: `unity command --runtime IndieGame script eval --code '...'` (Pipeline runtime đã bật cho bản Development)
  - Thử voice khi máy không có micro: phát file WAV mono 16-bit 48 kHz vào kênh bằng `VivoxService.Instance.StartAudioInjection(path)`, rồi đọc `SpeechDetected` của người kia trong `VivoxService.Instance.ActiveChannels`. Người ngoài tầm nghe sẽ biến khỏi danh sách

## Tài liệu chính

- Thiết kế game: `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md`
