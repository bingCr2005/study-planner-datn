# 2026-12-01 — Phát tiếng chuông khi hiện popup nhắc hạn

## Yêu cầu và mục đích

- Gắn một tiếng chuông nhỏ có sẵn vào popup nhắc hạn. Tiếp tục trên nhánh `feat/lich-nhac-va-popup` vì thuộc cùng chức năng.
- Trước thay đổi, popup có biểu tượng chuông và thông tin hạn. Xem [quy tắc hiện popup](2026-12-01-popup-theo-moc-nhac.md).

## Code và logic thay đổi

- Frontend thêm `howler` và kiểu TypeScript `@types/howler`. `src/components/TaskReminderPopup.tsx` tạo một trình phát khi popup được gắn vào giao diện và giải phóng khi rời giao diện. Khi một mốc vào vị trí đang hiện, Howler phát tiếng chuông một lần với âm lượng 25%.
- Mỗi lần phát dùng khóa gồm mã thông báo và thời điểm phát. Bộ nhớ của tab và `sessionStorage` giữ khóa đã phát để tránh reo lại khi cập nhật danh sách hay tải lại cùng tab. Tiến trình phát được bắt đầu sau khi React hoàn tất lượt hiệu ứng hiện tại, kể cả khi kiểm tra vòng đời bằng Strict Mode.
- `src/assets/task-reminder-bell.mp3` được đóng gói trong frontend, khoảng 13 KB. Dùng bản MP3 của tiếng chuông thu bởi 5ro4, theo giấy phép CC0. [Bản thu gốc](https://freesound.org/people/5ro4/sounds/611113/) · [Bản MP3](https://slapalert.com/sounds/ding) · [Howler.js](https://howlerjs.com/)
- Popup nhận đúng các mốc tùy chỉnh đã được backend lọc. Thông báo chỉ nằm trong hộp chuông không kích hoạt âm thanh. Trình duyệt có thể yêu cầu tương tác với trang trước khi cho phát âm thanh.

## Kiểm chứng

- Đã đối chiếu diff của popup, ca kiểm tra âm thanh trong `tests/browser-notifications.mjs` và các gói npm.
- Build frontend đạt, Vite đưa MP3 vào `dist/assets` và báo cảnh báo kích thước chunk JS.
- `node tests/browser-auth.mjs --notifications` đạt trên Chromium. Dùng thao tác bàn phím thật để kích hoạt quyền phát âm thanh, rồi kiểm tra Web Audio nhận một mẫu chuông cho từng popup, không nhận mẫu khi chỉ có thông báo trong hộp chuông và không reo lại sau khi đóng rồi tải trang khác. Lượt đầu dùng thao tác bấm giả lập qua JavaScript nên Chromium chưa cho phát.
- `npm test` đạt 198/198. `git diff --check` đạt ở cả hai repo. Chưa thử loa hoặc trình duyệt trên thiết bị người dùng.

## Việc tiếp theo

- Nạp bản frontend mới khi cập nhật môi trường đang chạy.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và ghi đúng kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan. Chỉ người dùng xác nhận mục này.

Commit/PR liên quan chưa tạo.
