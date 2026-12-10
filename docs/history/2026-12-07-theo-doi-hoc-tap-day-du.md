# 2026-12-07 — Theo dõi đầy đủ nhiệm vụ và phiên học trong trang quản trị

## Yêu cầu và mục đích

- Admin cần thấy nhiệm vụ cá nhân, kể cả chưa gắn học kỳ hoặc môn, và các phiên liên quan. Đưa phần kế hoạch và thời gian học lên đầu hồ sơ sinh viên.
- Đối chiếu [tài liệu module](../modules/10-admin-theo-doi-hoc-tap.md) và [bản ghi triển khai ban đầu](2026-11-18-admin-theo-doi-hoc-tap-sinh-vien.md).

## Code và logic thay đổi

- [TheoDoiHocTapService](../../backend/StudyPlanner.Infrastructure/Administration/TheoDoiHocTapService.cs) nhận `Loai` ở hai API nhiệm vụ. Trước đây các truy vấn loại nhiệm vụ `Personal` và nhiệm vụ chưa gắn môn/học kỳ. Danh sách, thống kê nhiệm vụ và phiên tự học hiện đọc dữ liệu của sinh viên theo bộ lọc được chọn. Thực học đọc các lượt tập trung hoàn thành trong khoảng ngày, gồm tập trung tự do. Tài khoản quản trị vẫn chỉ đọc dữ liệu của sinh viên. DTO giữ phạm vi trường theo dõi và số liệu tổng hợp.
- `Study_Planner_FE/src/admin/AdminLearningPage.tsx` và `learning.css` đưa **Nhiệm vụ** và **Kế hoạch & thời gian học** vào thanh điều hướng đầu hồ sơ. Khi chuyển tab, các bộ lọc nhiệm vụ được giữ trong URL. Danh sách chung mặc định chỉ xem nhiệm vụ chính, hồ sơ mặc định gồm cả bước nhỏ. Hai tab có nút tải lại.
- Phiên tự học lọc theo lịch dự kiến. Thống kê thực học lọc theo ngày kết thúc và hiển thị đến giây. Khoảng mặc định bao gồm sáu ngày trước và bảy ngày sau hôm nay.
- Thay đổi không cần migration. Các route hiện có và quyền Admin được giữ nguyên.

## Kiểm chứng

- Cập nhật ca kiểm thử sẵn có cho nhiệm vụ cá nhân, phiên tự học, thời gian ghi nhận, phân quyền và chuyển tab. Dữ liệu thử dùng fixture riêng.
- `scripts/test-admin-learning.ps1` đạt 126 kiểm tra HTTP/PostgreSQL riêng. `node --test tests/admin-learning.test.mjs` đạt 4 kiểm tra. `node tests/browser-auth.mjs --admin-learning` đạt trên Chrome headless, gồm chuyển tab, bộ lọc, trạng thái lỗi và bố cục hẹp. `npm run build` đạt, Vite cảnh báo kích thước bundle.
- Chưa đối chiếu bản ghi của sinh viên trên cơ sở dữ liệu thật.

## Việc tiếp theo

- Đối chiếu một phiên tự học cá nhân trên bản chạy local sau khi frontend và API đã nạp bản sửa.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff liên quan.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan.
