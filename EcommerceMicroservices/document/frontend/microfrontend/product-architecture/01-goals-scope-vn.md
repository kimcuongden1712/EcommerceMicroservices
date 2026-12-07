# Product & Architecture — Mục tiêu và phạm vi

**Trạng thái tài liệu:** Hướng kiến trúc đã duyệt; phạm vi release vẫn theo PRD và phase gate.
**Phiên bản baseline:** 0.1

## Mục tiêu

Cung cấp frontend có thể phát triển độc lập cho các khả năng EcommerceMicroservices hiện có qua ranh giới experience ổn định, có version. Giữ business rule, authorization và quyền sở hữu dữ liệu của service. Bắt đầu bằng Product vertical slice kiểm chứng được, sau đó chỉ thêm experience khi có bằng chứng backend dependency.

## Trong phạm vi

- Hai ứng dụng web responsive Shop và Admin với shell, route và ranh giới bảo mật riêng.
- Module React/TypeScript tổ chức theo hành trình người mua và khả năng vận hành.
- Nx monorepo và Webpack 5 Module Federation, áp dụng runtime remote theo giai đoạn.
- Ocelot public edge định tuyến tới microservices. Phase 01 bao gồm xây gateway vì source được tham chiếu hiện chưa có.
- Tích hợp frontend catalog Product trước; quản trị Product đặc quyền phụ thuộc xác minh Identity.
- Nền tảng UI, quy ước API client, authentication adapter, xử lý lỗi, observability và test theo phase.
- Trải nghiệm tiếng Anh cho thị trường Mỹ theo PRD hiện tại.

## Ngoài phạm vi

- Thay đổi quyền sở hữu backend service, database schema, ngữ nghĩa RabbitMQ event hoặc Product API v1.
- Triển khai business service còn thiếu trong phase frontend.
- Browser truy cập trực tiếp database service, endpoint nội bộ hoặc RabbitMQ.
- Khả năng ngoài PRD như guest checkout, giao quốc tế, wishlist, review, social login, CMS, dashboard phân tích hoặc Flutter.
- CORS upload production trước khi chốt origin frontend thực và duyệt chính sách Garage.

## Tiêu chí thành công

- Mỗi phase được nghiệm thu phải chứng minh vertical slice qua gateway và service contract đã duyệt.
- Backend service thực thi quyền Buyer/Admin; ẩn/hiện giao diện không phải ranh giới phân quyền.
- Remote hoặc backend lỗi có trạng thái sử dụng được và telemetry truy vết được.
- Không gọi phase là sẵn sàng production khi service, Identity flow, origin hoặc kiểm soát vận hành bắt buộc chưa xác minh.
- Cặp baseline Anh/Việt có stable ID khớp nhau và được review đồng thời.