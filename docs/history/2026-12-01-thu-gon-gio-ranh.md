# 2026-12-01 — Thu gọn giao diện giờ rảnh theo tuần

## Yêu cầu và mục đích

- Danh sách giờ rảnh khó đọc khi nhiều thứ cùng mở và giờ bị lặp ở cả tóm tắt lẫn chi tiết. Xem [luồng ngoại lệ hiện hành](2026-11-14-cai-tien-lap-ke-hoach.md).

## Code và logic thay đổi

- Repo frontend `Study_Planner_FE`. `src/hoc-tap/LichView.tsx` gộp các giờ giống nhau trong tóm tắt, chỉ mở một thứ mỗi lần và ghi rõ ngày bắt đầu, ngày kết thúc của từng mẫu trong chi tiết. Các khung có cùng giờ và khác khoảng áp dụng vẫn có các dòng riêng.
- Dùng ngày hiện tại theo múi giờ tài khoản để đưa mẫu đã hết hiệu lực hoặc đã tắt vào mục gập. Mẫu hết hiệu lực vẫn sửa được lịch lặp và xóa được. Ẩn thao tác điều chỉnh riêng một ngày khi ngày kết thúc mẫu đã qua.
- `src/hoc-tap/planning-design.css` ẩn tóm tắt giờ khi xem chi tiết và căn bộ đếm theo thứ. Dữ liệu và quy tắc lập lịch giữ nguyên.

## Kiểm chứng

- Kiểm thử trình duyệt với dữ liệu giả lập đạt. Có kiểm tra giờ trùng dùng cùng tóm tắt nhưng vẫn có hai dòng chi tiết, chỉ mở một thứ, mục hết hiệu lực gập mặc định và luồng lưu hoặc bỏ điều chỉnh một ngày. Đã xem ảnh chụp giao diện từ lượt kiểm thử.
- Build frontend đạt. Vite vẫn cảnh báo kích thước chunk.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu code và kết quả kiểm thử.
- [ ] Người dùng đã đọc và xác nhận.
