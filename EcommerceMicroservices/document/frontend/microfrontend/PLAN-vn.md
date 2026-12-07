# Kế hoạch kiến trúc Microfrontend

**Cập nhật:** 2026-11-29. Tổng quan theo [mục lục baseline](README-vn.md); quyết định và phase gate chi tiết tại đó vẫn là nguồn chuẩn.

## Kiến trúc
Dùng React + TypeScript, Nx và Webpack 5 Module Federation. Shop/Admin có shell riêng. Bắt đầu build-time composition; deploy runtime remote ổn định độc lập trong Phase 07.
Static asset được static host/CDN phân phối riêng. Application API đi theo:

~~~mermaid
flowchart LR
    Shop["Shop Shell: Catalog, Account, Basket, Checkout, Orders"] --> GW["Ocelot API Gateway"]
    Admin["Admin Shell: Catalog Admin, Inventory Admin, Order Operations"] --> GW
    GW --> Product["Product.API"]
    GW --> Others["Public/Admin service API đã xác minh ở phase sau"]
~~~

BFF Deferred theo ADR-MFE-009. Chỉ xem xét lại khi có nhu cầu thực tế, review chi phí/lợi ích và phê duyệt riêng. Đề xuất experience route cũ Rejected (ADR-MFE-015); ADR-MFE-016 duyệt public path Product hiện có qua Ocelot.

## Trách nhiệm
Shell sở hữu route, layout, platform state, loading/error boundary, feature flag và telemetry. MFE sở hữu feature state và API adapter cục bộ. Shared package cung cấp presentation, design token, auth interface, quy ước API, contract type và observability; không chứa business rule domain dùng chung.
Ocelot định tuyến/giới hạn request, không trở thành lớp tổng hợp màn hình hoặc điều phối checkout. Domain API sở hữu persistence, quyền resource, giá chuẩn và quyết định tồn/đơn. Browser không truy cập internal endpoint, database hoặc RabbitMQ.

## Ưu tiên Product
Phase 01 tạo workspace/shell, Ocelot và slice catalog Product public thật. Giữ GET /api/v1/categories, /api/v1/products, /api/v1/products/{slug}, /api/v1/media/{assetKey}. Giữ DTO, query, lỗi và header service. Không công khai Admin route hoặc wildcard downstream proxy.
Inventory còn pending: availability hiển thị chưa xác định; không thêm Basket/Checkout behavior. Xác minh media object thực, không chỉ seed metadata.

## Bảo mật và tích hợp sau
Phase 01 anonymous. Trước Phase 02 xác minh và duyệt client OIDC Authorization Code + PKCE, hỗ trợ Identity, issuer/audience, redirect/logout và token lifecycle theo ADR-MFE-010. Không giả định cookie session BFF hoặc client secret trong React.
Product.API vẫn thực thi Admin permission; MFA là yêu cầu production. API cùng origin đi qua Ocelot. Chỉ cấu hình origin chính xác khi cần; CORS Garage browser PUT là riêng. Upload ảnh được cấp quyền ở phase sau dùng Product upload session, presigned raw PUT, Ready status và If-Match gắn gallery.

## Lộ trình và kiểm chứng
1. Product platform/catalog: nền Shop/Admin shell chạy được, gateway và hành trình Product public.
2. Account/Product Admin: Identity/Customer đã xác minh, catalog/media có quyền.
3. Basket: contract Basket/Inventory đã xác minh và Buyer ownership.
4. Checkout: server quote, giữ tồn, Ordering idempotent và hosted payment.
5. Orders: lịch sử Buyer, snapshot và tracking.
6. Admin operations: workflow inventory, fulfillment, cancel/refund và audit đã duyệt.
7. Runtime independence: remote có version, compatibility/integrity, fallback và rollback.

Đọc [roadmap](implementation-roadmap/01-phases-vn.md) và prompt độc lập. Mỗi phase cần nghiệm thu và human gate tường minh. Thiếu source/contract vẫn là blocker.
Kiểm chứng component, ranh giới module, bảo toàn contract, browser journey, authorization, điều kiện đọc media, phục hồi timeout, correlation và remote rollback. Không tự tạo performance target hoặc ghi test chưa chạy là PASS.
