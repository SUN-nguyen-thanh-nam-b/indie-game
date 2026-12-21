---
name: start-unity-editor
description: Dùng khi cần mở, khởi động hoặc khởi động lại Unity Editor của dự án indie-game, hoặc khi lệnh `unity command ...` không kết nối được Editor (Editor đã tắt, bị crash, bị treo). Từ khóa - "khởi động unity", "khởi động lại engine", "mở editor", "restart unity cli", "editor không phản hồi".
---

# Khởi động Unity Editor

Chạy script, đọc kết quả, báo lại cho người dùng. Không tự gõ chuỗi lệnh `unity open` / `unity close` dài: bash 3.2 trên máy này hay từ chối lệnh phức tạp, và script đã xử lý chờ biên dịch, scene chưa lưu, Editor treo.

## Lệnh

| Việc | Lệnh (chạy từ bất kỳ thư mục nào) |
|---|---|
| Mở Editor nếu chưa chạy; đang chạy thì chỉ kiểm tra | `bash .claude/skills/start-unity-editor/scripts/start-unity-editor.sh` |
| Tắt rồi mở lại Editor | `bash .claude/skills/start-unity-editor/scripts/start-unity-editor.sh --restart` |

Đường dẫn tương đối tính từ thư mục gốc dự án. Đặt `timeout` của lệnh Bash ≥ 600000 ms: mở Editor và biên dịch có thể mất vài phút.

## Đọc kết quả

| Mã thoát | Ý nghĩa | Việc tiếp theo |
|---|---|---|
| 0 | Editor sẵn sàng nhận lệnh | Báo: PID, số lỗi/cảnh báo console (`counts`), `compilationFailed`, trạng thái MCP `unity-editor-mcp`, và các file trong `git status` |
| 2 | `BLOCKED_UNSAVED`: có scene hoặc Prefab chưa lưu, Editor **chưa** bị tắt | Hỏi người dùng lưu hay bỏ. Lưu: `unity close <thư mục dự án> --save`; bỏ: `unity close <thư mục dự án> --discard`; rồi chạy lại script (không cần `--restart`) |
| 3 | `BLOCKED_HUNG`: Editor không trả lời và không tự đóng | Báo PID, hỏi người dùng trước khi `kill` |
| 4 | `NOT_READY`: Editor mở nhưng sau 6 phút vẫn không nhận lệnh | Xem `~/Library/Logs/Unity/Editor.log`; thường là hộp thoại đang chờ (Safe Mode khi code lỗi biên dịch, nâng cấp package, đăng nhập) — báo người dùng xem cửa sổ Editor |

- `compilationFailed: true` hoặc `counts` có `error` > 0: Editor vẫn chạy nhưng code đang lỗi — báo người dùng, đừng tự sửa nếu họ không yêu cầu.
- Không bao giờ tự thêm `--discard` hay `kill`: cả hai có thể làm mất việc đang dở của người dùng.
- File trong `git status` mà phiên này không tạo: chỉ liệt kê, không commit, không xóa.

## Lỗi hay gặp

| Triệu chứng | Nguyên nhân |
|---|---|
| `unity command` báo không tìm thấy Editor | Editor đã tắt hoặc crash → chạy script không có `--restart` |
| `unity test` từ chối chạy | `unity test` cần Editor **đóng**; khi Editor mở dùng `unity command test run` |
| Script chờ lâu ở bước mở | Lần mở đầu sau khi đổi package/nền tảng build phải import lại — bình thường, chờ |
