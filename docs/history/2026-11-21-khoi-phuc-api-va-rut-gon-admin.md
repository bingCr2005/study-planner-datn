# 2026-11-21 — Khôi phục API local và rút gọn trang Theo dõi học tập

## Yêu cầu và mục đích

- Xử lý 404 khi trang Theo dõi học tập gọi `summary` và `tasks`. Gỡ mô tả dưới tiêu đề, ghi chú thống kê kèm giờ cập nhật và các đoạn giải thích dài tương tự trên trang.
- Đối chiếu với [bản tích hợp admin](2026-11-19-tich-hop-admin-vao-ban-dang-chay.md) và [tài liệu module](../modules/10-admin-theo-doi-hoc-tap.md). Hai route đã có trên nhánh tích hợp, còn checkout backend `main` tại thời điểm xử lý chưa có controller tương ứng.

## Code và logic thay đổi

- Chuyển checkout backend sang `feat/tich-hop-quan-tri-sinh-vien`, build và khởi động lại API local tại cổng 5059. Vite tiếp tục chuyển `/api` tới cổng này. [TheoDoiHocTapController](../../backend/StudyPlanner.Api/Controllers/Administration/TheoDoiHocTapController.cs) nhận hai GET theo bộ lọc và yêu cầu quyền Admin. Phần khôi phục chạy lại code có sẵn.
- Repo frontend `Study_Planner_FE`, nhánh `fix/rut-gon-noi-dung-admin`, sửa `src/admin/AdminLearningPage.tsx`. Tiêu đề chung và tiêu đề theo sinh viên dùng chung khối JSX, nên gỡ mô tả ở đó áp dụng cho cả hai. Khối thống kê bỏ đoạn thuyết minh và giờ cập nhật. Khối thời gian học bỏ đoạn giải thích dài và rút gọn thông báo khoảng ngày sai.
- Trang vẫn nhận `kiemTraLuc` từ API để đánh dấu hạn quá hạn. Múi giờ cạnh bộ chọn ngày vẫn cho biết cách diễn giải khoảng ngày. Bộ lọc, phân trang và kiểm tra quyền dùng các luồng hiện có.

## Kiểm chứng

- Gọi hai URL với tham số trong báo cáo lỗi. Trước khi khởi động lại, cổng 5059 và proxy 5173 đều trả 404. Sau khi khởi động lại, cả hai trả 401 với yêu cầu chưa đăng nhập. Xác nhận Vite phục vụ module frontend đã gỡ nội dung.
- Build backend đạt 0 lỗi và 0 cảnh báo. Bộ kiểm thử HTTP/PostgreSQL tạm đạt 116 kiểm tra, gồm xác thực, phân quyền và dữ liệu tổng hợp. Chưa thử với tài khoản và cơ sở dữ liệu thật.
- Frontend build đạt, Vite cảnh báo chunk trên 500 kB. `node tests/browser-auth.mjs --admin-learning` đạt với dữ liệu giả lập. Đã đọc diff giao diện và chạy `git diff --check`.

## Việc tiếp theo

- Người dùng tự nghiệm thu lại bằng phiên Admin của mình. Chưa commit, push hoặc triển khai.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và ghi đúng kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan. Chỉ người dùng xác nhận mục này.
