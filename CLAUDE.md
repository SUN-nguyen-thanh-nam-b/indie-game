# CLAUDE.md — indie-game

## Ngôn ngữ

- **Mọi tài liệu viết bằng tiếng Việt**: thiết kế, kế hoạch, báo cáo, README, ghi chú, nội dung issue/PR.
- Trả lời trong chat bằng tiếng Việt.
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

## Tài liệu chính

- Thiết kế game: `docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md`
