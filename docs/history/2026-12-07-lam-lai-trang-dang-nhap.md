# 2026-12-07 — Làm lại trang đăng nhập

## Yêu cầu và mục đích

- Làm lại trang đăng nhập theo yêu cầu quản lý tài khoản trong phiếu đăng ký đề tài. Bảng 3.4 của báo cáo bổ sung các bước của UC02 và đích đến theo vai trò.
- Phiếu quy định chức năng, không mô tả bố cục. Giao diện được thực hiện bằng React và dùng logo hiện có. Phần xử lý tiếp tục theo [đặc tả tài khoản](../modules/01-tai-khoan-va-ho-so.md#đăng-nhập-và-sử-dụng-phiên) và [bản ghi lỗi theo trường](2026-11-15-thong-bao-loi-dang-nhap-ro-rang.md).

## Code và logic thay đổi

- Frontend trên nhánh `feat/trang-dang-nhap` trong checkout riêng. `src/pages/Auth/AuthPage.tsx` thêm lớp dành cho route đăng nhập, viết rõ nhãn email hoặc mã sinh viên, gắn biểu mẫu với tiêu đề cho trình đọc màn hình và hiển thị trạng thái đang đăng nhập khi chờ phản hồi. `src/pages/Auth/LoginPage.css` định dạng biểu mẫu, trạng thái lỗi và vòng focus, với bố cục co giãn theo màn hình.
- Trước đây hai route dùng chung nền và khung biểu mẫu. CSS mới chỉ áp dụng khi route đăng nhập gắn lớp `auth-login-page`; route đăng ký vẫn dùng bố cục hiện có.
- Luồng đăng nhập tiếp tục qua `loginErrors`, `AuthProvider.login` và `loginAccount`: dữ liệu lỗi hiện theo trường; dữ liệu hợp lệ gửi `POST /api/v1/auth/login`. Giao diện xác minh hồ sơ qua `GET /api/v1/users/me`, lưu JWT và hạn phiên vào `sessionStorage`, rồi điều hướng sinh viên tới `/today` và quản trị viên tới `/admin/overview`. Mật khẩu được giữ nguyên khi gửi xác thực.

## Kiểm chứng

- Build frontend đạt. Vite cảnh báo gói JavaScript vượt 500 kB sau thu gọn. Bộ kiểm thử frontend đạt 197/197.
- Kiểm thử Chrome chuyên biệt cho đăng nhập đạt các trường hợp dữ liệu sai, lỗi theo trường từ API, nút hiện mật khẩu và gửi bằng Enter.
- Kiểm tra bản build ở chiều rộng 1280 px và 320 px đạt. Ca trình duyệt dùng API giả lập xác nhận có gọi xác minh hồ sơ, chỉ lưu token và hạn phiên, và điều hướng đúng cho cả hai vai trò. Kiểm tra trên màn hình 320 px xác nhận lỗi nhập liệu hiển thị và liên kết đăng ký mở đúng trang.
- Hai lần chạy bộ Chrome tổng hợp đều dừng ở phép kiểm tra chiều rộng thanh bên của trang Môn học. Phép kiểm tra đọc 54 px trong khi giá trị mong đợi là 215 px.

## Việc tiếp theo

- Phần xác thực được kiểm tra với API giả lập. Chưa đăng nhập bằng tài khoản thật trong lượt này.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và ghi kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan. Chỉ người dùng xác nhận mục này.
