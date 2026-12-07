# Phát hành và observability

## Build và release

CI kiểm tra formatting, type, unit/component test, ranh giới dependency, production build, dependency audit và tham chiếu cặp baseline. Build Shop và Admin riêng. Publish artifact bất biến và giữ artifact stable trước để rollback. Không bật runtime remote trước khi Phase 07 được nghiệm thu.

Runtime pin version remote trong manifest đã review. Kiểm tra compatibility range và integrity metadata trước khi tải. Nếu remote thiếu hoặc không tương thích, shell vẫn dùng được và hiển thị fallback có kiểm soát. Rollback bằng cách khôi phục manifest/artifact pointer đã biết tốt.

## Hiệu năng và accessibility

Đáp ứng PRD NFR-07: hành trình Shop responsive, dùng được bằng bàn phím, trường có label và lỗi dễ hiểu. Đo route loading, JavaScript transfer, Web Vitals và API duration theo experience. Baseline chưa duyệt ngưỡng hiệu năng số mới; dùng load profile PRD đã review, không diễn giải giả định 100 triệu đồng thời thành chỉ tiêu frontend.

## Observability

Truyền correlation/trace ID từ browser qua Ocelot tới service. Ghi route frontend, shell/remote version, kết quả và thời lượng request nhưng không ghi credential, PII hay dữ liệu thanh toán. Dashboard theo dõi lỗi tải remote, JS error, API error rate/latency, lỗi checkout journey và authorization denial.

## Phục hồi

Health check tách static delivery/shell với gateway và domain dependency. Catalog read có đường retry; kết quả checkout command cần đọc trạng thái chuẩn trước khi retry. Rollback frontend artifact độc lập, đồng thời giữ API compatibility và dữ liệu của service sở hữu.