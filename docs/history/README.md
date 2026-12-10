# Lịch sử thay đổi và logic code

Thư mục này giúp nhớ lại đã làm gì, vì sao làm và logic hoạt động thế nào. Tài liệu hỗ trợ đọc hiểu code; mỗi lần AI sửa, người dùng vẫn cần mở bản ghi và đối chiếu code/diff trước khi đưa thay đổi lên repository.

## Cách sử dụng

1. Trước khi sửa, đọc các bản ghi liên quan rồi mở code hiện tại để xác minh.
2. Sau khi sửa, tạo bản ghi theo `TEMPLATE.md`, đặt tên `YYYY-MM-DD-mo-ta-ngan.md`. Nếu cùng ngày có nhiều lần sửa, thêm hậu tố phân biệt.
3. Ghi cụ thể logic trước/sau, mục đích, file liên quan và kết quả kiểm tra; bổ sung liên kết vào danh sách dưới đây.
4. Khi đọc lại, lần theo các file được dẫn, xem diff và kiểm tra các tình huống được ghi. Điểm chưa hiểu hoặc chưa xác minh phải để rõ trong bản ghi.
5. Trước khi commit/push, đọc lại code và bản ghi. AI chỉ đánh dấu phần AI đã kiểm tra; người dùng tự xác nhận phần mình đã đọc.

Không sửa bản ghi cũ để làm mất lịch sử. Khi logic thay đổi, thêm bản ghi mới và dẫn lại bản ghi trước. Không chép cấu hình chứa bí mật vào đây.

## Danh sách bản ghi

- [2026-12-10 — Tích hợp code chuẩn bị bảo vệ ĐATN](2026-12-10-tich-hop-code-bao-ve.md)

- [2026-12-09 — Giới hạn mật khẩu 8–20 ký tự](2026-12-09-gioi-han-mat-khau.md)

- [2026-12-07 — Làm lại trang đăng nhập](2026-12-07-lam-lai-trang-dang-nhap.md)

- [2026-12-07 — Nhiệm vụ mới và hoạt động học gần đây trong quản trị](2026-12-07-hoat-dong-hoc-gan-day-quan-tri.md)

- [2026-12-07 — Theo dõi đầy đủ nhiệm vụ và phiên học trong trang quản trị](2026-12-07-theo-doi-hoc-tap-day-du.md)

- [2026-12-01 — Phát tiếng chuông khi hiện popup nhắc hạn](2026-12-01-tieng-chuong-nhac-han.md)

- [2026-12-01 — Chỉ hiện popup theo mốc nhắc đã đặt](2026-12-01-popup-theo-moc-nhac.md)

- [2026-12-01 — Làm gọn giao diện gợi ý lịch tự học](2026-12-01-lam-gon-goi-y-lich-tu-hoc.md)

- [2026-12-01 — Sửa bố cục bộ lọc phiên tự học](2026-12-01-sua-bo-cuc-phien-tu-hoc.md)

- [2026-12-01 — Ổn định mở từng thứ và hiển thị đủ giờ rảnh](2026-12-01-on-dinh-mo-khung-gio.md)

- [2026-12-01 — Cảnh báo khung giờ rảnh chồng nhau](2026-12-01-canh-bao-gio-ranh-trung.md)

- [2026-12-01 — Thu gọn giao diện giờ rảnh theo tuần](2026-12-01-thu-gon-gio-ranh.md)

- [2026-12-01 — Lịch nhắc theo phút và popup nhắc hạn](2026-12-01-lich-nhac-va-popup.md)

- [2026-11-21 — Khôi phục API local và rút gọn trang Theo dõi học tập](2026-11-21-khoi-phuc-api-va-rut-gon-admin.md)
- [2026-11-19 — Tích hợp admin vào bản đang chạy](2026-11-19-tich-hop-admin-vao-ban-dang-chay.md)
- [2026-11-18 — Admin theo dõi học tập sinh viên](2026-11-18-admin-theo-doi-hoc-tap-sinh-vien.md)
- [2026-11-18 — Admin quản lý tài khoản sinh viên](2026-11-18-admin-quan-ly-tai-khoan-sinh-vien.md)

- [2026-10-13: Trạng thái ban đầu và quy trình lưu lịch sử](2026-10-13-trang-thai-ban-dau.md)
- [2026-10-13: Thiết kế ERD và quy tắc nghiệp vụ](2026-10-13-thiet-ke-erd.md)
- [2026-10-13: Đánh giá hiện trạng và kế hoạch phát triển](2026-10-13-danh-gia-va-ke-hoach.md)
- [Mẫu cho mỗi lần sửa](TEMPLATE.md)
- [2026-10-13: Đồng bộ .NET 10 và SDK 10.0.400](2026-10-13-nang-cap-dotnet-10.md)
- [2026-10-13: Đặc tả nghiệp vụ theo module](2026-10-13-dac-ta-nghiep-vu-module.md)
- [2026-10-13: Ghi chú kiến trúc backend](2026-10-13-ghi-chu-kien-truc-backend.md)
- [2026-10-13: Kế hoạch chi tiết và thiết kế API/Swagger](2026-10-13-ke-hoach-chi-tiet-api-swagger.md)
- [2026-10-13: Đặc tả nghiệp vụ bản đầu và phạm vi gợi ý](2026-10-13-dac-ta-nghiep-vu-ban-dau.md)

- [2026-11-04: API học kỳ/môn học, quyền sở hữu và xóa giữ nhiệm vụ](2026-11-04-api-hoc-ky-mon-hoc.md)
- [2026-11-06: Giải quyết conflict khi gộp main vào nhánh học kỳ/môn học](2026-11-06-giai-quyet-conflict-hoc-ky-mon-hoc.md)
- [2026-11-06 — Tích hợp FE nhiệm vụ và thời khóa biểu, chọn dữ liệu theo tên](2026-11-06-tich-hop-fe-nhiem-vu-va-thoi-khoa-bieu.md)
- [2026-11-06 — Chuyển đầy đủ chức năng frontend-preview và sửa bộ lọc ẩn việc cá nhân](2026-11-06-chuyen-day-du-frontend-preview-va-sua-bo-loc.md)
- [2026-11-06 — Chuyển menu học tập sang hàng dọc](2026-11-06-menu-hoc-tap-hang-doc.md)
- [2026-11-06 — Đồng bộ CSS và bảng chi tiết theo frontend-preview](2026-11-06-dong-bo-css-voi-frontend-preview.md)
- [2026-11-06 — Thanh kéo chia chi tiết và đầy đủ mục menu nhiệm vụ](2026-11-06-thanh-keo-va-menu-nhiem-vu-day-du.md)
- [2026-11-06 — Kịch bản demo nhiệm vụ và thời khóa biểu](2026-11-06-kich-ban-demo-nhiem-vu-va-thoi-khoa-bieu.md)
- [2026-11-06 — Hộp xác nhận và giải thích giao diện học tập](2026-11-06-hop-xac-nhan-va-giai-thich-giao-dien.md)
- [2026-11-06 — Thu gọn bộ lọc học tập](2026-11-06-thu-gon-bo-loc-hoc-tap.md)
- [2026-11-06 — Lựa chọn phạm vi buổi học rõ ràng](2026-11-06-lua-chon-pham-vi-buoi-hoc.md)
- [2026-11-09 — Chia thư mục học tập theo chức năng](2026-11-09-chia-thu-muc-hoc-tap.md)
- [2026-11-09 — Đồng bộ và thông báo nhiệm vụ](2026-11-09-dong-bo-va-thong-bao-nhiem-vu.md)
- [2026-11-09 — Hiệu ứng xoay của nút đồng bộ](2026-11-09-hieu-ung-nut-dong-bo.md)
- [2026-11-09 — Chỉnh chiều xoay của nút đồng bộ](2026-11-09-chinh-chieu-xoay-dong-bo.md)
- [2026-11-09 — Hiển thị nhiệm vụ đã hoàn thành](2026-11-09-hien-thi-nhiem-vu-da-hoan-thanh.md)
- [2026-11-09 — Đưa hạn hoàn thành lên đầu chi tiết](2026-11-09-dua-han-len-dau-chi-tiet.md)
- [2026-11-10 — Menu thao tác ngay trên dòng nhiệm vụ](2026-11-10-menu-thao-tac-nhiem-vu.md)
- [2026-11-10 — Thêm bước nhỏ ngay trong chi tiết](2026-11-10-them-buoc-nho-tai-cho.md)
- [2026-11-10 — Đổi tên và thêm bước ngay trên danh sách](2026-11-10-doi-ten-va-them-buoc-tren-danh-sach.md)
- [2026-11-10 — Ghi chú trong chi tiết và sửa tên bằng một lần bấm](2026-11-10-ghi-chu-va-sua-ten-mot-lan-bam.md)
- [2026-11-10 — Rút gọn hạn nhiệm vụ](2026-11-10-rut-gon-han-nhiem-vu.md)
- [2026-11-10 — Làm gọn menu và icon nhiệm vụ cha](2026-11-10-lam-gon-menu-va-icon-nhiem-vu-cha.md)
- [2026-11-10 — Sửa cú pháp JSX của nhãn hạn](2026-11-10-sua-cu-phap-nhan-han.md)
- [2026-11-10 — Sửa bố cục nhiệm vụ khi cửa sổ hẹp](2026-11-10-sua-bo-cuc-nhiem-vu-khi-cua-so-hep.md)
- [2026-11-10 — Sửa vùng cuộn dư cuối màn nhiệm vụ](2026-11-10-sua-khoang-trong-cuoi-man-nhiem-vu.md)
- [2026-11-10 — Hiển thị tooltip ngày giờ nhiệm vụ](2026-11-10-sua-tooltip-ngay-gio-nhiem-vu.md)
- [2026-11-10 — Thanh trượt tiến độ bằng chuột phải](2026-11-10-thanh-truot-tien-do-chuot-phai.md)
- [2026-11-10 — Làm mới danh sách nhiệm vụ trong nền](2026-11-10-lam-moi-danh-sach-trong-nen.md)
- [2026-11-10 — Lọc và nhóm nhiệm vụ đã hoàn thành theo ngày](2026-11-10-loc-nhiem-vu-da-hoan-thanh.md)
- [2026-11-10 — Thùng rác nhiệm vụ và căn icon sidebar](2026-11-10-thung-rac-nhiem-vu.md)
- [2026-11-10 — Căn toast học tập và hoàn tác khi tick nhiệm vụ](2026-11-10-toast-va-hoan-tac-hoan-thanh.md)
- [2026-11-10 — Nối luồng tự học, bấm giờ và cập nhật tiến độ](2026-11-10-luong-tu-hoc-va-bam-gio.md)
- [2026-11-10 — Thêm bước từ menu ngay dưới nhiệm vụ cha](2026-11-10-them-buoc-tu-menu-ngay-tren-danh-sach.md)
- [2026-11-10 — Thu gọn phân trang nhiệm vụ](2026-11-10-thu-gon-phan-trang-nhiem-vu.md)
- [2026-11-10 — Tách checklist và tiến độ nhiệm vụ con](2026-11-10-tach-checklist-va-tien-do-nhiem-vu-con.md)
- [2026-11-10 — Rút gọn chữ trên toast và biểu mẫu nhiệm vụ](2026-11-10-rut-gon-chu-toast-va-bieu-mau-nhiem-vu.md)
- [2026-11-10 — Làm gọn giao diện danh sách và chi tiết nhiệm vụ](2026-11-10-lam-gon-giao-dien-nhiem-vu.md)
- [2026-11-10 — Chuyển mô tả và checklist trong chi tiết nhiệm vụ](2026-11-10-chuyen-mo-ta-va-checklist.md)
- [2026-11-10 — Hộp thông báo nhắc hạn](2026-11-10-thong-bao-nhac-han.md)
- [2026-11-11 — Cải tiến chế độ xem thời khóa biểu](2026-11-11-cai-tien-thoi-khoa-bieu.md)
- [2026-11-11 — Đưa hoạt động nhiệm vụ vào menu chi tiết](2026-11-11-lam-gon-hoat-dong-nhiem-vu.md)
- [2026-11-11 — Căn thẳng thanh điều khiển thời khóa biểu](2026-11-11-can-thang-thanh-dieu-khien-lich.md)
- [2026-11-11 — Làm gọn bốn màn lập lịch học](2026-11-11-lam-gon-man-lap-lich-hoc.md)
- [2026-11-11 — Bỏ lời mô tả ở mục Chưa phân loại](2026-11-11-bo-mo-ta-chua-phan-loai.md)
- [2026-11-11 — Thiết kế thẻ riêng cho Bảng trạng thái](2026-11-11-thiet-ke-bang-trang-thai.md)
- [2026-11-11 — Kịch bản kiểm thử tự học từ tạo việc đến hoàn thành](2026-11-11-kiem-thu-luong-tu-hoc-dau-cuoi.md)
- [2026-11-12 — Giải quyết conflict mục lục lịch sử của PR 12](2026-11-12-giai-quyet-conflict-lich-su-pr-12.md)
- [2026-11-12 — Bắt đầu phiên ngay và cập nhật tiến độ sau khi học](2026-11-12-bat-dau-phien-ngay-va-tien-do-sau-hoc.md)
- [2026-11-12 — Màn đồng hồ Tập trung riêng theo ảnh tham khảo](2026-11-12-man-dong-ho-tap-trung-rieng.md)
- [2026-11-12 — Xem nhiệm vụ và thống kê tập trung cơ bản](2026-11-12-xem-nhiem-vu-va-thong-ke-tap-trung.md)
- [2026-11-12 — Sửa nhiệm vụ ngay tại trang Tập trung](2026-11-12-sua-nhiem-vu-tai-trang-tap-trung.md)
- [2026-11-13 — Tổng hợp tiến độ nhiệm vụ từ con lên cha](2026-11-13-tong-hop-tien-do-nhiem-vu.md)
- [2026-11-14 — Đối chiếu luồng lập kế hoạch tự học](2026-11-14-doi-chieu-luong-lap-ke-hoach.md)
- [2026-11-14 — Cải tiến lập kế hoạch theo năm mức ưu tiên](2026-11-14-cai-tien-lap-ke-hoach.md)
- [2026-11-14 — Đổi tên khoảng thời gian học](2026-11-14-doi-ten-khoang-thoi-gian-hoc.md)
- [2026-11-14 — Gộp thiết lập nhắc hạn vào hộp thông báo](2026-11-14-gop-thiet-lap-vao-thong-bao.md)
- [2026-11-14 — Áp dụng migration vào database Development](2026-11-14-ap-dung-migration-database.md)
- [2026-11-12 - Quan ly quy tac uu tien](2026-11-12-quan-ly-quy-tac-uu-tien.md)

- [2026-11-12 - Tong quan admin](2026-11-12-tong-quan-admin.md)

- [2026-11-12 — Admin mở Tổng quan sau đăng nhập](2026-11-12-trang-mac-dinh-admin.md)

- [2026-11-12 - Thoat phien khi khoa tai khoan](2026-11-12-thoat-phien-khi-khoa.md)

- [2026-11-12 — Gộp main vào nhánh quy tắc ưu tiên](2026-11-12-gop-main-vao-quy-tac-uu-tien.md)

- [2026-11-13 — Sửa Tiến độ khi học kỳ có nhiệm vụ con đã hoàn thành](2026-11-13-sua-tien-do-hoc-ky-co-nhiem-vu-con.md)

- [2026-11-13 — Admin quản lý dữ liệu nền tảng](2026-11-13-quan-ly-du-lieu-nen-tang.md)

- [2026-11-13 — Cập nhật database để trang Dữ liệu nền tảng hoạt động](2026-11-13-cap-nhat-database-danh-muc-mau.md)

- [2026-11-13 — Gợi ý môn mẫu trong ô thêm môn học](2026-11-13-goi-y-mon-mau-khi-them-mon.md)

- [2026-11-13 — Giải phóng cổng backend cho terminal người dùng](2026-11-13-giai-phong-cong-backend-5059.md)

- [2026-11-14 — Lưu danh mục mẫu trong JSON, không thêm bảng](2026-11-14-luu-danh-muc-mau-trong-json.md)

- [2026-11-14 — Chuyển JSON danh mục vào thư mục admin](2026-11-14-chuyen-json-vao-thu-muc-admin.md)

- [2026-11-14 — Bỏ mô tả và ghi chú ở trang Dữ liệu nền tảng](2026-11-14-bo-mo-ta-va-ghi-chu-danh-muc.md)

- [2026-11-14 — Bỏ nút Tải lại trên các trang](2026-11-14-bo-nut-tai-lai-tren-cac-trang.md)

- [2026-11-14 — Đổi tên trang thành Danh mục môn học & học kỳ](2026-11-14-doi-ten-danh-muc-mon-hoc-hoc-ky.md)

- [2026-11-14 — Dùng chung logo giữa sinh viên và admin](2026-11-14-dung-chung-logo-sinh-vien-admin.md)

- [2026-11-15 — Kiểm tra dữ liệu đăng nhập ở frontend và backend](2026-11-15-kiem-tra-du-lieu-dang-nhap.md)

- [2026-11-15 — Thông báo lỗi đăng nhập rõ ràng theo trường](2026-11-15-thong-bao-loi-dang-nhap-ro-rang.md)

- [2026-11-15 — Đồng bộ quy tắc mật khẩu đăng nhập và mật khẩu mới](2026-11-15-dong-bo-quy-tac-mat-khau.md)

- [2026-11-15 — Đồng bộ main BE/FE và giải quyết xung đột PR](2026-11-15-dong-bo-main-be-fe.md)

- [2026-11-15 — Giải quyết conflict phần kiểm tra đăng nhập với main](2026-11-15-giai-quyet-conflict-kiem-tra-dang-nhap.md)

- [2026-11-15 — Dọn bảng cũ và triển khai tệp đính kèm](2026-11-15-don-bang-cu-va-tep-dinh-kem.md)

- [2026-11-16 — Giải quyết xung đột khi gộp tệp đính kèm vào main](2026-11-16-giai-quyet-xung-dot-tep-dinh-kem.md)

- [2026-11-16 — Đổi tên bước giữ tiến độ cũ](2026-11-16-doi-ten-buoc-giu-tien-do.md)

- [2026-11-16 — Bỏ con trỏ dấu hỏi ở nhãn hạn](2026-11-16-bo-con-tro-dau-hoi-nhan-han.md)

- [2026-11-16 — Xem trước ảnh đính kèm nhiệm vụ](2026-11-16-xem-truoc-anh-dinh-kem.md)

- [2026-11-16 — Rút gọn nhắc tiến độ từ các bước nhỏ](2026-11-16-rut-gon-nhac-tien-do.md)

- [2026-11-16 — Làm rõ hoạt động nhiệm vụ và tệp đính kèm](2026-11-16-lam-ro-hoat-dong-nhiem-vu.md)

- [2026-11-16 — Làm rõ hạn nộp trong lịch tuần](2026-11-16-lam-ro-han-trong-lich-tuan.md)

- [2026-11-17 — Mở Đồng hồ từ nhiệm vụ và lọc việc theo hạn](2026-11-17-tap-trung-tu-nhiem-vu.md)

- [2026-11-17 — Gọn hộp chọn nhiệm vụ của Đồng hồ](2026-11-17-gon-hop-chon-nhiem-vu-dong-ho.md)

- [2026-11-17 — Bảng chọn nổi và cây nhiệm vụ trên Đồng hồ](2026-11-17-bang-chon-noi-dong-ho.md)

- [2026-11-17 — Căn giữa nút Bắt đầu và gọn mặt đồng hồ](2026-11-17-can-giua-nut-bat-dau-dong-ho.md)

- [2026-11-17 — Tách bộ chuyển chế độ và rút gọn câu chữ trên Đồng hồ](2026-11-17-sua-bo-chuyen-che-do-dong-ho.md)

- [2026-11-17 — Hiện nhiệm vụ đã hoàn thành trên Bảng trạng thái](2026-11-17-hien-nhiem-vu-da-hoan-thanh-tren-bang.md)

- [2026-11-17 — Làm nhạt nhiệm vụ đã hoàn thành](2026-11-17-lam-nhat-nhiem-vu-da-hoan-thanh.md)

- [2026-11-17 — Tăng mức làm nhạt nhiệm vụ đã xong](2026-11-17-tang-muc-lam-nhat-nhiem-vu.md)

- [2026-11-17 — Đồng nhất thanh bên của Nhiệm vụ và Lập kế hoạch](2026-11-17-dong-nhat-thanh-ben-hoc-tap.md)

- [2026-11-17 — Thu gọn menu để mở rộng Thời khóa biểu](2026-11-17-thu-gon-menu-thoi-khoa-bieu.md)

- [2026-11-17 — Đánh dấu nhiệm vụ và thu gọn hạn trên lịch](2026-11-17-danh-dau-nhiem-vu-tren-lich.md)

- [2026-11-17 — Mở rộng vùng lịch khi cuộn xuống](2026-11-17-mo-rong-vung-lich-khi-cuon.md)

- [2026-11-17 — Chỉnh nhãn đếm hạn thu gọn](2026-11-17-chinh-nhan-dem-han-thu-gon.md)

- [2026-11-17 — Ghim nhiệm vụ lên đầu danh sách](2026-11-17-ghim-nhiem-vu.md)

- [2026-11-17 — Xếp gợi ý Hôm nay theo nhóm độ gấp](2026-11-17-xep-goi-y-theo-nhom-do-gap.md)

- [2026-11-17 — Đối chiếu test case ưu tiên nhiệm vụ](2026-11-17-doi-chieu-test-uu-tien-nhiem-vu.md)

- [2026-11-17 — Giới hạn nhiệm vụ ở 5 cấp](2026-11-17-gioi-han-nhiem-vu-nam-cap.md)

- [2026-11-17 — Đưa đính kèm vào menu nhiệm vụ](2026-11-17-dua-dinh-kem-vao-menu-nhiem-vu.md)

- [2026-11-17 — Sửa áp dụng lịch tự học cho sinh viên](2026-11-17-ap-dung-lich-tu-hoc.md)

- [2026-11-17 — Ổn định thanh cuộn màn Nhiệm vụ](2026-11-17-on-dinh-thanh-cuon-nhiem-vu.md)

- [2026-11-17 — Làm mảnh đường chia chi tiết nhiệm vụ](2026-11-17-lam-manh-duong-chia-chi-tiet.md)

- [2026-11-17 — Chọn chế độ và sửa thời gian thực học](2026-11-17-chon-che-do-va-sua-thoi-gian-hoc.md)

- [2026-11-18 — Nâng cấp Development và nghiệm thu sửa thời gian học](2026-11-18-nghiem-thu-sua-thoi-gian-hoc.md)

- [2026-11-18 — Thu gọn log API trong terminal backend](2026-11-18-thu-gon-log-api.md)

- [2026-11-18 — Phân biệt hủy request và lỗi database](2026-11-18-phan-biet-huy-request-va-loi-database.md)

- [2026-11-18 — Ổn định và làm gọn luồng lập kế hoạch](2026-11-18-hoan-thien-lap-ke-hoach.md)

- [2026-11-18 — Bố trí Lập kế hoạch và làm rõ xác nhận lịch](2026-11-18-bo-tri-lap-ke-hoach-va-xac-nhan-lich.md)

- [2026-11-18 — Đối chiếu luồng lập kế hoạch cho sinh viên](2026-11-18-doi-chieu-luong-lap-ke-hoach-sinh-vien.md)
