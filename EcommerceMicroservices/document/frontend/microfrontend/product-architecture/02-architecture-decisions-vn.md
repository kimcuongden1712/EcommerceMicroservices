# Sổ quyết định kiến trúc

**Trạng thái tài liệu:** Đã ghi quyết định Approved; quyết định Proposed và Deferred cần được duyệt riêng trước khi triển khai.

| ID | Quyết định | Trạng thái | Bằng chứng / ràng buộc |
|---|---|---|---|
| ADR-MFE-001 | Dùng React và TypeScript cho Shop và Admin. | Approved | Người dùng tường minh đồng ý kiến trúc đã chọn. |
| ADR-MFE-002 | Dùng Nx và Webpack 5 Module Federation; bắt đầu bằng build-time composition rồi thêm runtime remote sau. | Approved | Người dùng tường minh đồng ý staged independence. |
| ADR-MFE-003 | Duy trì ứng dụng Shop Shell và Admin Shell riêng. | Approved | Người dùng đồng ý; UI đặc quyền không nằm trong bundle Shop. |
| ADR-MFE-004 | Ranh giới Shop: Catalog, Account, Basket, Checkout, Orders. Ranh giới Admin: Catalog Admin, Inventory Admin, Order Operations. | Approved | Kiến trúc và roadmap đã được chấp nhận. |
| ADR-MFE-005 | Browser gọi microservices qua Ocelot API Gateway, không có BFF trong topology hiện hành. Không công khai API nội bộ. | Approved | Quyết định người dùng ngày 2026-11-29 thay thế luồng Ocelot → BFF trước đây. |
| ADR-MFE-006 | Tạo platform tích hợp trước; tách module ổn định thành remote deploy độc lập sau. | Approved | Người dùng chọn staged independence. |
| ADR-MFE-007 | Triển khai Product trước và đưa công việc Ocelot còn thiếu vào Phase 01. | Approved | Người dùng tường minh chọn thêm gateway vào phase đầu. |
| ADR-MFE-008 | Domain service là nguồn chuẩn của business rule, dữ liệu và authorization. | Approved | PRD và contract Product.API hiện có. |
| ADR-MFE-009 | Hoãn triển khai BFF. Chỉ xem xét lại khi có nhu cầu thực tế, phân tích chi phí/lợi ích và phê duyệt riêng; runtime/path BFF cũ không còn trong scope. | Deferred | Người dùng yêu cầu chưa dùng BFF ngày 2026-11-29 để giảm độ phức tạp. |
| ADR-MFE-010 | Giữ định hướng OIDC Authorization Code + PKCE; thiết kế client authentication, token lifecycle và logout cần được xác minh/duyệt trước Phase 02. Không giả định session BFF tồn tại. | Deferred | Phương án session BFF trước đây được thay thế sau quyết định bỏ BFF ngày 2026-11-29. Phase 01 chỉ đọc catalog anonymous. |
| ADR-MFE-011 | Triển khai Product vertical slice qua Ocelot tới Product.API, giữ nguyên Product API v1. | Approved | Người dùng duyệt luồng không BFF ngày 2026-11-29. |
| ADR-MFE-012 | Contract cho dependency frontend Customer, Basket, Inventory, Ordering, Payment, Shipping. | Deferred | Source/contract các service chưa có trong checkout. |
| ADR-MFE-013 | Origin production và CORS upload trực tiếp lên Garage. | Deferred | Chưa xác định origin; Product CORS mặc định rỗng và Garage CORS riêng. |
| ADR-MFE-014 | Remote manifest, artifact registry, canary và mục tiêu rollback. | Proposed | Chốt và kiểm chứng ở Phase 07 trước khi tách runtime. |
| ADR-MFE-015 | Đề xuất experience route /experience/v1/... trước đây không được triển khai. Dùng route service hiện có qua gateway theo ADR-MFE-016. | Rejected | Đề xuất BFF/experience API cũ được thay thế theo quyết định người dùng ngày 2026-11-29. |
| ADR-MFE-016 | Ocelot công khai allowlist GET /api/v1/categories, /api/v1/products, /api/v1/products/{slug}, /api/v1/media/{assetKey} tới Product.API với cùng path/contract. Admin route chỉ được đưa vào phase sau khi có thiết kế xác thực đã duyệt. | Approved | Quyết định người dùng ngày 2026-11-29; không tự công khai /internal hoặc wildcard proxy service. |

## Kiểm soát thay đổi

Không triển khai quyết định Proposed như đã Approved. Discrepancy source không tự đổi quyết định: ghi path, hành vi quan sát được và ảnh hưởng, dừng phần việc liên quan, chờ phê duyệt. Sau khi baseline được duyệt, thay đổi hành vi nghiệp vụ, ngữ nghĩa dữ liệu, API, bảo mật, kiến trúc, mục tiêu hiệu năng, phạm vi phase, DoD hoặc acceptance criteria đều cần Change Request và đúng lệnh người dùng `APPROVE CR <id>` trước khi triển khai. Tuân thủ [Kiểm soát Change Request](03-change-control-vn.md). Gate nghiệm thu phase vẫn độc lập.
