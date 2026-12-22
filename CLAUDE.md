# CLAUDE.md — indie-game

Game co-op kinh dị góc nhìn thứ nhất cho 3–5 người, trong một ngôi nhà ma sinh ngẫu nhiên gồm 15 khu trên 2 tầng. Dự án dùng framework Claude Code Game Studios (49 agent trong `.claude/`); cấu hình nằm ở `project.yaml`.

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
- Kịch bản Haunt: `design/narrative/haunts/`, mỗi kịch bản một file

## Ràng buộc nội dung

- Không dùng nội dung, tên hay luật riêng của Betrayal at House on the Hill. Không bắt chước hình ảnh riêng của Invokyr.
- Không có máu me ghê rợn. Đồ vật trong nhà không có món nào ra đời sau khoảng năm 1900.
- Mọi chữ trên UI phải đi qua bảng Localization "UI" (`tools/unity/localization/ui-strings.tsv`), có đủ tiếng Việt và tiếng Anh.
- Mọi asset phải ghi nguồn và giấy phép (CC0 hoặc tự làm) trong `docs/art-credits.md`.
- Mỗi file code dưới 200 dòng.

## Technology Stack

- **Engine**: Unity 6000.7.1f1 (URP 17.7)
- **Language**: C#
- **Build System**: Unity Build Pipeline, chạy qua Unity CLI (xem mục Unity)
- **Asset Pipeline**: Unity Asset Import Pipeline; model đồ đạc dựng bằng Blender (`tools/blender/`)
- **Version Control**: Git, làm việc thẳng trên `main`

## Engine Version Reference

<!-- ENGINE-REFERENCE-IMPORT: the line under this comment is engine-specific.
     /setup-engine and /project-settings (engine.name) rewrite it. -->
@docs/engine-reference/unity/VERSION.md

## Claude Code Game Studios

- Cấu trúc thư mục: @.claude/docs/directory-structure.md
- Riêng dự án này để code ở `Assets/Game/Scripts` và test ở `Assets/Game/Tests`; hai đường dẫn này đã được ghi đè trong `project.yaml`.
- Quy tắc phối hợp agent: @.claude/docs/coordination-rules.md
- Chuẩn code: @.claude/docs/coding-standards.md
- `project.yaml` là nơi lưu cấu hình chính. `.claude/docs/technical-preferences.md` chỉ là bản dự phòng cũ.

### Cách làm việc với người dùng

Người dùng là người quyết, agent không tự chạy một mình. Mỗi việc đi theo trình tự: Hỏi → Phương án → Quyết định → Bản nháp → Duyệt.

- Agent phải hỏi "Tôi ghi vào [đường dẫn] được không?" trước khi dùng Write hoặc Edit. Không cần hỏi với `production/session-state/active.md`, với bộ nhớ của agent, và với file mới mà subagent tạo ở đúng đường dẫn skill điều phối đã chỉ định (xem `.claude/rules/agent-memory.md`).
- Cho người dùng xem bản nháp hoặc bản tóm tắt trước khi xin duyệt. Thay đổi trên nhiều file thì xin duyệt cả bộ một lần.
- Không commit khi người dùng chưa bảo.
- Câu hỏi bị bỏ qua không được tính là câu trả lời: không làm gì cả, hỏi lại bằng chữ rồi chờ.
- Nếu Claude Code được mở ở thư mục khác thì phải cảnh báo trước, vì hook, luật cấm và chế độ hỏi trước chỉ được nạp khi Claude Code khởi động tại thư mục này.

Chi tiết xem `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md`. Lần đầu dùng thì chạy `/start` hoặc `/help`.

### Quản lý context

- `production/session-state/active.md` là điểm lưu của phiên. Đọc file này đầu tiên sau khi context bị nén, sau khi crash hoặc sau `/clear`.
- Script trong `.claude/scripts/` chỉ đưa ra quan sát, không đưa ra phán quyết.
- Khi cần tra thêm thì đọc `.claude/docs/context-management.md`.
