# Topology runtime

## Ứng dụng browser
Shop và Admin có shell, route, layout và ranh giới phát hành riêng. Shell sở hữu điều hướng, loading/error boundary và telemetry; domain API sở hữu dữ liệu và business rule.

## Đường request
Static asset: Browser → static host/CDN → JavaScript Shop hoặc Admin.
Application API: Browser MFE → Ocelot API Gateway → microservice sở hữu.
Phase 01: Browser → Ocelot → Product.API, dùng public route /api/v1 và media route hiện có.

Ocelot định tuyến edge, allowlist route, giới hạn request và truyền correlation. Ocelot không tổng hợp screen DTO, giữ session BFF, tính giá hoặc điều phối checkout. Microservice kiểm tra quyền resource và validation nghiệp vụ. Không công khai internal API, database, broker hoặc secret.
Không triển khai BFF theo ADR-MFE-009. Chỉ xem xét lại khi có nhu cầu thực tế, phân tích chi phí/lợi ích và phê duyệt riêng.

Dùng API path cùng origin qua development/public edge. Nếu browser cần cross-origin, gateway origin phải chính xác và được duyệt. Product.API không cần browser CORS cho gateway call server-to-server. CORS upload trực tiếp Garage vẫn riêng.

## Hành vi lỗi và media
API adapter của feature map service response thành view model cục bộ. Lệnh availability Inventory tương lai đi qua gateway route đã xác minh; không giả định contract service chưa có. Hiển thị availability chưa xác định khi Inventory Deferred. Ordering sở hữu điều phối checkout và tổng tiền chuẩn.
Media public dùng gateway path allowlist tới Product.API. Upload được cấp quyền ở phase sau dùng presigned URL của Product cho browser → Garage raw PUT; không lộ credential Garage.

## Triển khai
Bắt đầu với build-time frontend composition và Shop/Admin shell chạy riêng. Chỉ đưa runtime remote có version vào sau nghiệm thu Phase 07. Lỗi module phải để shell còn dùng được với trạng thái lỗi/retry.
