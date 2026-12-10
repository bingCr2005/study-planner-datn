# 2026-12-09 — Giới hạn mật khẩu 8–20 ký tự

## Yêu cầu và mục đích

- Áp dụng 8–20 ký tự cho mật khẩu đăng nhập và mật khẩu mới ở frontend và backend theo phạm vi người dùng đã xác nhận. Đối chiếu với [quy tắc cũ](2026-11-15-dong-bo-quy-tac-mat-khau.md) và cập nhật [đặc tả tài khoản](../modules/01-tai-khoan-va-ho-so.md).

## Code và logic thay đổi

- Trước đây đăng nhập chỉ kiểm tra bắt buộc và tối đa 128 ký tự. Mật khẩu mới cần 8–128 ký tự. Sau thay đổi, cả hai luồng dùng khoảng 8–20, gồm cả mật khẩu ban đầu khi quản trị viên tạo tài khoản.
- Frontend `Study_Planner_FE` dùng hàm kiểm tra độ dài trong `src/auth/validation.ts` cho biểu mẫu đăng nhập, đăng ký, đổi mật khẩu, API quản lý tài khoản và adapter mock. Các ô nhập và thông báo dùng cùng giới hạn. Xác nhận mật khẩu tiếp tục đối chiếu chuỗi nguyên văn.
- Backend siết DTO [đăng nhập](../../backend/StudyPlanner.Application/Auth/DangNhapRequest.cs), [đăng ký](../../backend/StudyPlanner.Application/Auth/DangKyRequest.cs), [đổi mật khẩu](../../backend/StudyPlanner.Application/Auth/DoiMatKhauRequest.cs) và [tạo tài khoản](../../backend/StudyPlanner.Application/Administration/TaoNguoiDungRequest.cs). Swagger mô tả giới hạn mới. Request ngoài khoảng bị chặn trước khi kiểm tra hash hoặc lưu tài khoản. Các ca kiểm tra dùng biên 7, 8, 20 và 21 ký tự, cùng dữ liệu thử trong khoảng mới cho những luồng tích hợp.
- Người dùng có mật khẩu ngoài khoảng sẽ bị từ chối ở lần đăng nhập tiếp theo. Nếu còn phiên hợp lệ, ô Mật khẩu hiện tại trong luồng đổi mật khẩu vẫn chấp nhận mật khẩu cũ dài tối đa 128 ký tự để xác minh trước khi lưu mật khẩu mới.

## Kiểm chứng

- Backend build cấu hình `LoginValidation` đạt với 0 cảnh báo và 0 lỗi. `--login-validation-only` đạt 366 kiểm tra DTO, Application và HTTP, dùng server thử độc lập.
- Frontend `npm.cmd run build` đạt, Vite báo cảnh báo kích thước chunk.
- Backend build lại sau khi cập nhật dữ liệu thử và 366 kiểm tra xác thực tiếp tục đạt.
- Frontend chạy lại toàn bộ bộ kiểm thử và đạt 199/199.
- Kiểm thử trình duyệt chuyên biệt cho đăng nhập đạt, dùng API fixture.
- Chưa thử với tài khoản hoặc cơ sở dữ liệu thật.

## Việc tiếp theo

- Khởi động lại backend đang chạy bằng bản build mới để API sử dụng quy tắc vừa sửa.

## Đọc lại trước khi đưa code lên

- [x] AI đã đối chiếu bản ghi với code/diff và kết quả kiểm tra.
- [ ] Người dùng đã đọc bản ghi và code/diff liên quan. Chỉ người dùng xác nhận mục này.

Commit/PR liên quan: chưa tạo.
