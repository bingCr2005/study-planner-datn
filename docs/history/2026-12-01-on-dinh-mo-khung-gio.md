# 2026-12-01 — Ổn định mở từng thứ và hiển thị đủ giờ rảnh

## Yêu cầu và mục đích

- Kiểm tra hiện tượng nháy khi bấm mở một thứ trên màn hình giờ rảnh. Bỏ nhãn cộng số gây khó hiểu khi số dòng lưu và số khoảng giờ khác nhau không bằng nhau. Xem [bản ghi giao diện trước](2026-12-01-thu-gon-gio-ranh.md).

## Code và logic thay đổi

- Frontend `src/hoc-tap/LichView.tsx` chuyển trạng thái mở sang React và đổi nhóm đang mở trong cùng lần cập nhật. Sau khi bố cục đổi, bảo đảm tiêu đề vừa chọn vẫn nằm trong vùng nhìn.
- Tóm tắt hiển thị toàn bộ khoảng giờ khác nhau. Các mẫu có cùng giờ dùng chung một nhãn tóm tắt, còn bộ đếm và phần mở rộng thể hiện tất cả mẫu đã lưu.
- Frontend `src/hoc-tap/planning-design.css` cho nhãn giờ xuống dòng theo chiều rộng màn hình và giữ bộ đếm liền nhau.

## Kiểm chứng

- Kịch bản Chromium bấm chuột một lần vào từng thứ, chuyển qua lại giữa Thứ Hai, Thứ Ba và Thứ Tư. Mỗi lần, nhóm được chọn mở và nhóm trước đóng.
- Dữ liệu thử có năm dòng lưu với bốn khoảng giờ khác nhau. Kiểm tra đủ bốn nhãn giờ, bộ đếm năm và năm dòng chi tiết.
- Build frontend, kiểm tra diff và xác minh Vite local đang phục vụ bản mới đều đạt.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu luồng hiển thị và code.
- [ ] Người dùng đã đọc và xác nhận.
