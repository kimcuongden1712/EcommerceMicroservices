# API contract và phụ thuộc backend

## Quyền sở hữu contract

Browser gọi public/Admin service contract đã được duyệt qua Ocelot. Domain API sở hữu route, version, DTO và business rule. API adapter frontend map response thành view model cục bộ. Không có BFF hoặc experience contract mới; ADR-MFE-015 cũ là Rejected, ADR-MFE-016 xác định gateway allowlist hiện hành.
## Product v1 hiện có trong checkout

- Public: GET /api/v1/categories, GET /api/v1/products, GET /api/v1/products/{slug}, GET /api/v1/media/{assetKey}.
- Admin: category, product và variant dưới /api/v1/admin; mutation dùng ETag/If-Match và Product permission.
- Media: upload session, trạng thái, gắn gallery và public delivery được mô tả trong Product API contract. Upload trực tiếp dùng URL ngắn hạn trả về.
- Lỗi: application/problem+json cùng status và code; giữ nguyên ETag, Location và correlation.
- Public catalog có thể dùng edge cache. Admin và dữ liệu nội bộ là no-store. Checkout phải resolve Product hiện tại ở server.

### Gateway allowlist — ADR-MFE-016 Approved

Source PublicCategoriesController, PublicProductsController và ProductImageDeliveryController xác nhận route Product ngày 2026-11-29. Ocelot giữ nguyên path/contract:

| Method | Browser-facing route tại Ocelot | Downstream Product.API |
|---|---|---|
| GET | /api/v1/categories | /api/v1/categories |
| GET | /api/v1/products | /api/v1/products |
| GET | /api/v1/products/{slug} | /api/v1/products/{slug} |
| GET | /api/v1/media/{assetKey} | /api/v1/media/{assetKey} |

Giữ query, success DTO, ProblemDetails, status và header của service; không tạo screen DTO tại gateway. Media giữ Content-Type và chính sách Cache-Control từ Product.API, không mặc định cache ảnh lâu hơn service cho phép. Không route wildcard hoặc /internal. Admin route chưa công khai ở Phase 01. Contract/API test và runtime verification vẫn bắt buộc khi triển khai.
## Dependency Deferred

| Khả năng | Service sở hữu | Bằng chứng hiện tại | Trạng thái frontend |
|---|---|---|---|
| Tài khoản và sổ địa chỉ | Identity, Customer | Chỉ có image Identity; thiếu source Customer | Deferred đến khi có source/runtime contract. |
| Giỏ và availability | Basket, Inventory | Chỉ có entry Compose | Deferred; không đoán DTO hoặc route. |
| Checkout và thanh toán | Ordering/Saga, Inventory, Payment | Thiếu source; Payment dự kiến nằm trong Ordering | Deferred; browser không tự tính giá, giữ hàng hoặc khởi tạo thanh toán. |
| Lịch sử đơn và shipping | Ordering, Shipping | Thiếu source; Shipping dự kiến nằm trong Ordering | Deferred đến khi có contract và status model. |
| Quản trị Inventory | Inventory | Thiếu source | Deferred đến khi có contract authorization và audit. |

Khi có source dependency, kiểm tra route, DTO, auth scope, hành vi lỗi, retry/idempotency và test. Ghi discrepancy và chờ duyệt trước khi sửa baseline đã Approved.

## Hành vi browser

Xem ProblemDetails là envelope lỗi ổn định. Hiển thị field error cho validation, conflict cho 409, hướng dẫn refresh/retry cho 412/428 và trace ID cho hỗ trợ. Không retry mù lệnh ghi. Tuân thủ pagination, query chuẩn hóa, product slug và SKU identity. Không xem availability cache là quyết định checkout.