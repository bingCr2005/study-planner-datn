# 2026-12-01 — Cảnh báo khung giờ rảnh chồng nhau

## Yêu cầu và mục đích

- Báo cho sinh viên khi khung giờ mới đã nằm trong hoặc giao với giờ rảnh đã lưu. Xem [giao diện giờ rảnh](2026-12-01-thu-gon-gio-ranh.md).

## Code và logic thay đổi

- `Study_Planner_FE/src/hoc-tap/LichView.tsx` đọc các mẫu giờ rảnh trước khi thêm hoặc sửa mẫu đang bật. So cùng thứ, có ít nhất một ngày lặp thực sự nằm trong cả hai khoảng áp dụng, và giao nhau về giờ. Bỏ qua mẫu đang sửa và mẫu đã tắt. Hai giờ chỉ chạm đầu mút thì không chồng.
- Nếu thêm một mẫu giống hệt mẫu đã bật, hiển thị thứ bị trùng và giữ biểu mẫu. Với trường hợp nằm trong khung khác hoặc giao một phần, hiện hộp xác nhận. Hủy giữ dữ liệu đang nhập. Vẫn lưu dùng luồng lưu và kiểm tra phiên bản hiện có.
- Cảnh báo xem xét mẫu giờ rảnh lặp. Ngoại lệ từng ngày tiếp tục được áp dụng tại bước lập lịch. Backend tiếp tục hợp nhất các khoảng chồng nhau khi gợi ý.

## Kiểm chứng

- Kiểm thử trình duyệt với dữ liệu giả lập xác nhận cảnh báo khi khung mới nằm trong khung cũ, nút Hủy giữ biểu mẫu và không ghi dữ liệu, còn Vẫn lưu cho phép lưu khi chồng một phần. Luồng điều chỉnh một ngày vẫn đạt.
- Build frontend và kiểm tra diff đạt. Vite local đang phục vụ phần cảnh báo mới.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu code và luồng lưu.
- [ ] Người dùng đã đọc và xác nhận.
