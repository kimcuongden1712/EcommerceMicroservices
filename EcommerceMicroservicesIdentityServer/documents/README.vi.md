# Lộ trình học Rebuild Identity Server

[en](README.en.md)

Snapshot: 2026-12-01. Commit source gốc: `c568123cb5e0c73906c2c1c8e041f4134a484c5b`.

Phạm vi: rebuild tedu-microserivces.idp vào EcommerceMicroservicesIdentityServer. Solution thương mại bên cạnh là bối cảnh tích hợp, không phải yêu cầu rebuild catalog/frontend/storage. Giữ công việc target hiện có. Mọi task bắt đầu open kể cả đã có scaffold; hoàn thành phải qua review.

- [Architecture](architecture/overview.vi.md)
- [Source inventory](architecture/source-inventory.vi.md)
- [Master roadmap](tracking/master-roadmap.vi.md)
- [Workflow](tracking/workflow.vi.md)
- [T01](phases/phase-1/T01.vi.md)

## Bảo trì song ngữ

Mọi file Markdown trong documents/ phải có bản .en.md/.vi.md cùng thư mục. Không ngôn ngữ nào phụ thuộc bản còn lại. Cập nhật ngay cả hai file, hai dòng task board, phụ thuộc, tiêu chí hoàn thành và ghi chú review trong cùng lần thay đổi. Giữ nguyên mã, token trạng thái, đường dẫn, lệnh, định danh giao thức. Kiểm tra tương đương ý nghĩa, không so số từ. Nếu gián đoạn, báo và sửa phần chưa đồng bộ trước khi làm tiếp. Đây là quy trình bảo trì của agent, không phải dịch vụ đồng bộ nền đã cài đặt.

Đây là đặc tả và gợi ý tư duy, không phải lời giải hoàn chỉnh. Việc tạo lộ trình chưa kiểm chứng build ứng dụng, migration database hay tính năng runtime.
