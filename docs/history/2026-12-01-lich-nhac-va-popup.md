# 2026-12-01 — Lịch nhắc theo phút và popup nhắc hạn

## Yêu cầu và mục đích

- Người dùng yêu cầu tách lịch nhắc khỏi thông báo, triển khai popup trong website và cập nhật Neon. Tham khảo [luồng thông báo cũ](2026-11-10-thong-bao-nhac-han.md) và [migration dọn lịch nhắc cũ](2026-11-15-don-bang-cu-va-tep-dinh-kem.md).
- Dùng nhánh `feat/lich-nhac-va-popup` ở cả backend và frontend. Giữ các thay đổi Admin và lịch sử đang có trong workspace.

## Code và logic thay đổi

- Trước đây hệ thống tính một mốc nhắc theo giờ và lưu trực tiếp thông báo. Bây giờ sinh viên có thể nhập tối đa năm mốc theo phút trong biểu mẫu. API tạo/sửa nhiệm vụ nhận `mocNhacTruocPhut`. Bỏ trường giữ cấu hình đã lưu, còn mảng rỗng khôi phục cách nhắc theo giờ hiện có.
- [QuyTacLichNhac](../../backend/StudyPlanner.Application/ThongBao/QuyTacLichNhac.cs) tính mốc từ hạn hiệu lực, đồng bộ trong cùng giao dịch và khóa tài khoản của [ThongBaoService](../../backend/StudyPlanner.Infrastructure/ThongBao/ThongBaoService.cs). Hệ thống hủy mốc chưa phát khi đổi hạn hoặc khi nhiệm vụ đã xong. Thông báo đã phát được giữ để đọc lại.
- [Migration](../../backend/StudyPlanner.Infrastructure/Migrations/20261201073810_ThemLichNhacNhiemVu.cs) tạo bảng `lich_nhac`, thêm cấu hình vào `nhiem_vu` và khóa ngoại nullable vào `thong_bao`. Chỉ mục duy nhất bảo đảm mỗi lịch nhắc tạo tối đa một thông báo. Cảnh báo quá hạn có thể lưu cùng các nhắc tùy chỉnh đã phát.
- Frontend nhận danh sách nhắc gần đây độc lập với phân trang hộp chuông. Bấm xem nhiệm vụ đánh dấu đã đọc. Bấm tập trung mở phần chọn Pomodoro hoặc Đếm lên cho đúng nhiệm vụ. Bấm đóng giữ thông báo chưa đọc và ẩn popup đó trong tab. Giao diện đồng bộ theo cơ chế tải thông báo hiện có.

## Kiểm chứng

- Build backend và frontend đạt. Vite còn cảnh báo kích thước chunk. EF xác nhận model khớp snapshot.
- Kiểm thử PostgreSQL tạm đạt các luồng thông báo cũ, hai mốc trên một nhiệm vụ, chống trùng khi truy cập đồng thời, hủy trước khi phát và cảnh báo quá hạn. Kiểm thử trình duyệt xác nhận popup, đóng vẫn chưa đọc và điều hướng đúng nhiệm vụ khi mở.
- Sao lưu Neon thành công. Khôi phục bản sao vào PostgreSQL 18 tạm và so sánh số dòng cùng mã băm nội dung của toàn bộ 17 bảng nghiệp vụ cũ trước và sau migration. Phép so chỉ loại hai cột mới. Migration đã áp dụng lên Neon và đối chiếu đúng lịch sử, 18 bảng nghiệp vụ, 29 khóa ngoại và các chỉ mục thông báo.
- Khởi động lại API local và giữ Vite đang chạy. Website và module popup trả HTTP 200. Route thông báo qua proxy trả HTTP 401 khi thiếu đăng nhập, đúng yêu cầu xác thực. Luồng nghiệp vụ đã thử trên PostgreSQL tạm và trình duyệt giả lập. Chưa tạo nhiệm vụ kiểm thử trong tài khoản thật trên Neon.

## Việc tiếp theo

- Đồng bộ Hình 3.16 với schema đã triển khai khi cập nhật báo cáo.

## Đọc lại trước khi đưa code lên

- [x] AI đã đọc code, migration và kiểm chứng kết quả.
- [ ] Người dùng đã đọc lại và xác nhận.
