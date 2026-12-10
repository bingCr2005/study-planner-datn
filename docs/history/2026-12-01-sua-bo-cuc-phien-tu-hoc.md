# 2026-12-01 — Sửa bố cục bộ lọc phiên tự học

## Yêu cầu và mục đích

- Thanh lọc trạng thái và các nút chọn ngày chen vào cùng một hàng khiến nút đặt phiên bị đẩy xuống, nhất là ở cửa sổ hẹp.

## Code và logic thay đổi

- Trong frontend `Study_Planner_FE/src/hoc-tap/LichView.tsx`, đưa bộ lọc trạng thái xuống dòng riêng dưới thanh điều hướng. Trạng thái nhóm trống nằm bên dưới bộ lọc và chỉ hiển thị sau khi tải thành công.
- Các bộ lọc vẫn dùng query hiện tại. Phiên hết giờ và chưa có kết quả vẫn cần sinh viên mở phiên để xác nhận.

## Kiểm chứng

- Browser kiểm tra vị trí bộ lọc, vị trí thông báo trống, bộ lọc giữ nguyên sau khi tải lại và các thao tác phiên tự học. Lượt chạy lại đạt toàn bộ, gồm chỉnh thời gian tập trung.
- Build frontend, kiểm tra diff và tải module qua Vite local đều đạt.

## Đọc lại trước khi đưa code lên

- [x] AI đã đọc lại bố cục và luồng lọc.
- [ ] Người dùng đã đọc và xác nhận.
