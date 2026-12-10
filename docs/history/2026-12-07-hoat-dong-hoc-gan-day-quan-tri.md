# 2026-12-07 — Nhiệm vụ mới và hoạt động học gần đây trong quản trị

## Yêu cầu và mục đích

- Hiển thị nhiệm vụ mới tạo và lượt học gần đây theo thứ tự thời gian. Bổ sung bộ chọn số nhiệm vụ mỗi trang ở chân bảng theo giao diện quản lý tài khoản.
- Tiếp nối [bản ghi sửa trang theo dõi](2026-12-07-theo-doi-hoc-tap-day-du.md) và [tài liệu module](../modules/10-admin-theo-doi-hoc-tap.md).

## Code và logic thay đổi

- [TheoDoiHocTapService](../../backend/StudyPlanner.Infrastructure/Administration/TheoDoiHocTapService.cs) trả ngày tạo của nhiệm vụ, phân trang theo ngày tạo và mã giảm dần. `focus-summary` tổng hợp các lượt tập trung đã lưu và khoảng thực học của phiên đã kết thúc còn thiếu liên kết tới bộ đếm giờ. Lấy 10 hoạt động theo thời điểm kết thúc, mới nhất trước.
- `Study_Planner_FE/src/admin/AdminLearningPage.tsx` hiển thị cột ngày tạo và danh sách hoạt động thực học gần đây trên đầu tab Kế hoạch & thời gian học. Khoảng mặc định của tab là bảy ngày gồm hôm nay, tính theo múi giờ sinh viên.
- Chân bảng Nhiệm vụ có lựa chọn 10, 20 hoặc 50 dòng. Khi đổi số dòng hoặc đổi điều kiện lọc, giao diện về trang đầu. API dùng tham số phân trang `KichThuocTrang` có sẵn.

## Kiểm chứng

- Bổ sung các ca kiểm tra thứ tự nhiệm vụ, hoạt động thực học gần đây và đổi số dòng trên trình duyệt.
- PostgreSQL tạm đạt 128 kiểm tra, gồm đoạn thực học 32 giây không có bản ghi đồng hồ. Kiểm tra frontend, build và ca Chrome `--admin-learning` đạt. Vite cảnh báo kích thước bundle.
- Đã khởi động lại API local và frontend. Swagger công bố `ganDay` và `ngayTao`, frontend trả HTTP 200. Tab quản trị đang mở báo hết hạn đăng nhập, nên chưa đối chiếu được bản ghi cụ thể của sinh viên.
- Kiểm tra dùng dữ liệu giả lập và cơ sở dữ liệu tạm. Không đổi cấu trúc cơ sở dữ liệu.

## Việc tiếp theo

- Đối chiếu với dữ liệu sinh viên trên bản chạy local khi cần nghiệm thu.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và ghi đúng kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan.
