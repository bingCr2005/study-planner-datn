# 2026-12-01 — Làm gọn giao diện gợi ý lịch tự học

## Yêu cầu và mục đích

- Thiết lập có nhiều khối xếp dọc. Danh sách vấn đề dài chiếm phần lớn màn xem gợi ý và làm thao tác lưu khó tìm. Luồng ba bước tham chiếu [bản ghi giao diện trước](2026-11-18-bo-tri-lap-ke-hoach-va-xac-nhan-lich.md).

## Code và logic thay đổi

- Frontend `Study_Planner_FE/src/hoc-tap/LapLichView.tsx` đưa ngày và cách xếp phiên vào cùng cột trên màn rộng. Danh sách chọn nhiệm vụ ở cột bên cạnh, có thời lượng dự kiến và hạn hiệu lực nếu có. Giờ rảnh, lịch lớp và cấu hình học có lối truy cập trực tiếp. Trên điện thoại, các phần xếp dọc theo thứ tự nhập.
- Khi mở kết quả, giao diện đưa tiêu điểm về tiêu đề kết quả. Thời lượng đang chọn, giữ lại và còn chưa xếp hiển thị trước danh sách. Chi tiết cách tính vẫn mở được. Quy tắc chọn phiên, xem lại phiên thay thế, áp dụng và thử lại dùng luồng hiện có.
- Nhóm việc cần kiểm tra theo lý do. Mỗi nhóm hiện tối đa năm dòng ban đầu rồi cho xem thêm. Giữ nút dẫn tới nhiệm vụ, giờ rảnh, cài đặt và phiên tự học trong các tình huống đã hỗ trợ. Màn hình hẹp hiển thị cảnh báo sau danh sách phiên.

## Kiểm chứng

- Build và kiểm tra diff đạt. Vite còn cảnh báo kích thước chunk.
- Kịch bản Chromium với 409 yêu cầu giả lập đạt từ thiết lập, chọn nhiệm vụ đến xác nhận áp dụng, giữ bản nhập, thông báo theo nhóm và xem thêm. Kiểm tra ảnh trên máy tính và điện thoại 390 px. Kiểm tra riêng màn không có phiên đề xuất.
- Đã khởi động lại API và frontend local. Xác nhận route Gợi ý lịch và module frontend mới tải thành công. Các lượt thử áp dụng lịch dùng dữ liệu giả lập.

## Đọc lại trước khi đưa code lên

- [x] AI đã xác minh giao diện và kết quả kiểm thử.
- [ ] Người dùng đã đọc và xác nhận.
