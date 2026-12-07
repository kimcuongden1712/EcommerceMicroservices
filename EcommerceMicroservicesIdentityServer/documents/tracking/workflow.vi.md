# Quy trình Task và Review

`open -> in-progress -> agent review -> done`

1. Chỉ bắt đầu khi user chọn và mọi phụ thuộc đã done. Đặt in-progress ở hai đặc tả/hai board; hướng dẫn mục tiêu/hợp đồng/tư duy từng bước, người học tự triển khai.
2. Khi được nhờ review, đặt agent review ở hai ngôn ngữ/board. Đọc file người học hiện tại và đúng Reference Files gốc; so hành vi/hợp đồng, không đòi giống từng chữ. Tôn trọng đổi framework/tên đã ghi nhận.
3. Kiểm từng DoD bằng lệnh/test/request quan sát được. Ghi bằng chứng và blocker, không bịa pass. Review hồi quy lân cận.
4. Điền Agent Review Notes song ngữ: ngày/file review/so source/phát hiện kèm mức độ và file-dòng/điểm /10 có lý do/bằng chứng DoD/khác biệt phiên bản/việc còn lại/kết luận. Chấm: hợp đồng 3; đúng và trường hợp lỗi 3; ranh giới 2; bằng chứng-giải thích 2. Điểm cao không thay thế tiêu chí fail.
5. Chỉ done khi review pass, mọi DoD có bằng chứng tái tạo được. Cần sửa thì ghi kết luận, trả in-progress; review lại khi gửi lại. Kiểm chứng bị chặn/chưa chạy ngăn done.
6. Mở lại done phải ghi lý do, review ảnh hưởng phụ thuộc. Cập nhật tổng board và hai ngôn ngữ. Ghi chú review ban đầu để trống.

## Two-way sync

Mọi file Markdown trong documents/ phải có bản .en.md/.vi.md cùng thư mục. Không ngôn ngữ nào phụ thuộc bản còn lại. Cập nhật ngay cả hai file, hai dòng task board, phụ thuộc, tiêu chí hoàn thành và ghi chú review trong cùng lần thay đổi. Giữ nguyên mã, token trạng thái, đường dẫn, lệnh, định danh giao thức. Kiểm tra tương đương ý nghĩa, không so số từ. Nếu gián đoạn, báo và sửa phần chưa đồng bộ trước khi làm tiếp. Đây là quy trình bảo trì của agent, không phải dịch vụ đồng bộ nền đã cài đặt.
