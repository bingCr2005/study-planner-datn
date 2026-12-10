# 2026-12-01 — Chỉ hiện popup theo mốc nhắc đã đặt

## Yêu cầu và mục đích

- Kiểm tra việc kéo tiến độ nhiệm vụ số 7 có cập nhật tổ tiên hay không, đối chiếu công thức của cây trong ảnh 3 và chỉnh popup xuất hiện ngay khi tạo nhiệm vụ hạn Hôm nay.
- Coi phần người dùng muốn giới hạn là popup trong ảnh 2. Hộp chuông tiếp tục phục vụ nhắc mặc định và cảnh báo quá hạn. Tiếp tục trên nhánh `feat/lich-nhac-va-popup` của cả hai repo vì đây là phần hoàn thiện cùng chức năng.
- Bản ghi liên quan gồm [lịch nhắc theo phút](2026-12-01-lich-nhac-va-popup.md), [tổng hợp tiến độ](2026-11-13-tong-hop-tien-do-nhiem-vu.md) và [giới hạn cấp khi tạo mới](2026-11-17-gioi-han-nhiem-vu-nam-cap.md).

## Code và logic thay đổi

- Trước khi sửa, [QuyTacThongBao](../../backend/StudyPlanner.Application/ThongBao/QuyTacThongBao.cs) tự phát nhắc theo số giờ hiệu lực của tài khoản hoặc nhiệm vụ. Mặc định 24 giờ làm nhiệm vụ hạn Hôm nay thường đã vào cửa sổ nhắc ngay lúc tạo. `NhacMoi` lọc theo tiêu đề “Nhiệm vụ sắp đến hạn” nên lấy luôn nhắc mặc định.
- [ThongBaoService.DanhSachAsync](../../backend/StudyPlanner.Infrastructure/ThongBao/ThongBaoService.cs) lấy popup từ thông báo chưa đọc, phát trong cửa sổ hai phút và có liên kết `MaLichNhac`. Đối chiếu số phút với mốc hiện tại và hạn hiệu lực, kể cả hạn kế thừa. Mốc đã xóa, mốc theo hạn cũ, nhiệm vụ cha và nhiệm vụ đã hoàn thành bị loại khỏi popup. Lấy tối đa 10 mốc hợp lệ sau khi lọc. Các thông báo đã phát theo mốc tùy chỉnh vẫn xem được trong chuông sau khi lịch đổi.
- Trong repo `Study_Planner_FE`, `src/components/TaskReminderPopup.tsx` và `src/components/notifications.css` làm mới thẻ nhắc với biểu tượng chuông, tên nhiệm vụ, hạn, nút chính **Xem nhiệm vụ**, nút **Tập trung ngay** và nút đóng có nhãn truy cập. `src/components/NotificationBell.tsx` truyền bộ định dạng hạn theo múi giờ tài khoản. `src/hoc-tap/NhiemVuView.tsx` hướng dẫn cách bật popup bằng mốc nhắc. Đóng popup giữ thông báo chưa đọc trong chuông. Xem nhiệm vụ đánh dấu đã đọc rồi điều hướng đến nhiệm vụ.
- Đối chiếu tiến độ trong [NhiemVuService](../../backend/StudyPlanner.Application/HocTap/NhiemVu/NhiemVuService.cs) và [QuyTacCay.TongHopTienDo](../../backend/StudyPlanner.Application/HocTap/NhiemVu/QuyTacCay.cs). Trong lúc kéo, giao diện xem trước trên nhiệm vụ đang chỉnh. Khi lưu, backend tính từ lá lên gốc. Cha lấy trung bình tiến độ các con trực tiếp, gồm con hoàn thành và làm tròn xuống. Ảnh 1 là chuỗi mỗi cha có một con nên 50% truyền lên toàn bộ chuỗi. Trong ảnh 3, `2.1 = (50 + 100) / 2 = 75%`. Nhiệm vụ `2` lấy trung bình của `2.1` và `2.2`, còn `1` lấy trung bình các con trực tiếp của `1`. Chưa đủ dữ liệu số từ ảnh để xác nhận tỷ lệ của mọi nhánh. Quy tắc hiện tại cho các con cùng cấp trọng số bằng nhau.
- Cập nhật [module 06](../modules/06-thong-bao-nhac-han.md), bổ sung ca hồi quy vào [DatabaseChecks](../../backend/tests/StudyPlanner.NotificationChecks/DatabaseChecks.cs), `tests/browser-notifications.mjs` và `tests/notifications.test.mjs` của frontend.

## Kiểm chứng

- Đã đọc lại diff của luồng lọc API, phần hiển thị, hợp đồng `nhacMoi` và code lưu tiến độ. `git diff --check` đạt ở cả hai repo.
- Build solution backend đạt với 0 lỗi và cảnh báo NU1900 do môi trường không truy cập được chỉ mục kiểm tra lỗ hổng NuGet. Build frontend đạt, Vite cảnh báo chunk trên 500 kB. `npm test` đạt 198/198.
- `StudyPlanner.NotificationChecks` đạt 13 kiểm tra quy tắc và các ca PostgreSQL 18 tạm cùng HTTP/JWT. Đã xác minh nhắc mặc định chỉ có ở chuông, mốc tương lai chưa lên popup, hai mốc được phát riêng, đổi hạn hoặc xóa mốc loại popup cũ, hoàn thành chặn nhắc mới và truy cập song song không phát trùng. PostgreSQL tạm đã dừng.
- Chromium với fixture đạt `node tests/browser-auth.mjs --notifications`. Đã xem ảnh chụp thẻ tại chiều rộng 1.440 px và 320 px, gồm tên dài, hạn theo múi giờ tài khoản, đóng và mở đúng nhiệm vụ. Ca `CORE_PROGRESS_ONLY=1 node tests/browser-hoc-tap.mjs` đạt với 102 request giả lập. `StudyPlanner.CoreChecks` đạt 24 kiểm tra cây, hạn và tiến độ. Lượt CoreChecks này chỉ chạy kiểm tra thuần, luồng HTTP/PostgreSQL của tiến độ không chạy lại vì thay đổi chỉ tác động luồng popup.
- Kiểm chứng dùng dữ liệu giả lập hoặc cơ sở dữ liệu PostgreSQL tạm. Chưa chạy trên tài khoản thật hoặc nạp bản backend này vào tiến trình ứng dụng đang chạy.

## Việc tiếp theo

- Khi cập nhật môi trường đang chạy, nạp bản backend cùng frontend mới để dùng quy tắc popup đã sửa.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và ghi đúng kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan. Chỉ người dùng xác nhận mục này.

Commit/PR liên quan chưa tạo.
