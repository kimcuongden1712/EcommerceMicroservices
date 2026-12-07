# Lộ trình triển khai

**Quy tắc gate:** Chỉ bắt đầu phase sau khi phase trước đạt Acceptance Criteria và người dùng gửi APPROVE MFE PHASE <id>. Backend dependency thiếu là blocker, không phải quyền tự tạo contract thay thế.

**Bằng chứng Phase 01 hiện tại:** [Kết quả task, blocker Product thật và đề xuất sửa](02-phase-01-evidence-vn.md). TASK-P01-01 Done; TASK-P01-02 Done; TASK-P01-03 Done. Phase 01 Review; chờ người dùng nghiệm thu.

| Phase | Vertical slice và kết quả kiểm chứng được | Dependency / điều kiện đầu vào |
|---|---|---|
| [PHASE-01 Product platform](../agent-prompts/phase-01-product-platform-vn.md) | Nx workspace, nền tảng Shop/Admin shell, shared package, Ocelot gateway; Catalog MFE public gọi Product.API qua toàn bộ chain. | Product.API source/contracts; baseline đã được chấp nhận; ADR-MFE-016 Approved. Source gateway thiếu nhưng người dùng đã duyệt bổ sung vào phase này. |
| [PHASE-02 Account và Product Admin](../agent-prompts/phase-02-account-vn.md) | Slice tài khoản/hồ sơ; quản trị catalog và luồng ảnh Product đã xác thực nếu service hỗ trợ. | Đã xác minh runtime/contract Identity và Customer; ADR-MFE-010 đã xác minh/duyệt trước code auth; origin chính xác cùng Garage CORS được duyệt cho browser upload. |
| [PHASE-03 Basket](../agent-prompts/phase-03-basket-vn.md) | Buyer đã xác thực đọc/sửa basket; availability có hành vi unknown/error đã định nghĩa. | Source/contract Basket, Inventory; Product SKU contract. |
| [PHASE-04 Checkout](../agent-prompts/phase-04-checkout-vn.md) | Server quote, xác nhận address/shipping/tax, khởi tạo đơn idempotent, giữ tồn và hành trình thanh toán. | Contract Ordering/Saga, Inventory, Customer, Payment/Shipping và checkout rule đã duyệt. |
| [PHASE-05 Orders](../agent-prompts/phase-05-orders-vn.md) | Buyer xem lịch sử/chi tiết đơn và tracking, có authorization cùng hành vi read/retry an toàn. | Contract Ordering/Shipping; mapping trạng thái Payment. |
| [PHASE-06 Admin operations](../agent-prompts/phase-06-admin-operations-vn.md) | Điều chỉnh Inventory và xử lý đơn/shipping/refund với role gate và audit visibility. | Contract Inventory, Ordering, Payment, Shipping; Identity permissions và quyết định vận hành. |
| [PHASE-07 Runtime independence](../agent-prompts/phase-07-runtime-independence-vn.md) | Deploy remote đã chọn độc lập, chứng minh version pin, fallback, rollback, telemetry và kiểm tra tương thích. | Các slice trước đã nghiệm thu; manifest/release design và CI environment đã duyệt. |

## Sổ Task và nghiệm thu

- PHASE-01 — TASK-P01-01: Tạo frontend workspace và nền tảng shell; TASK-P01-02: Triển khai Ocelot gateway và định tuyến Product API; TASK-P01-03: Hoàn thành vertical slice Product catalog public. AC-P01-01: catalog/detail/media Published chạy qua edge chain đã duyệt; xác minh lỗi và bảo vệ internal route. Đặc tả task và trạng thái đầy đủ nằm trong prompt Phase 01 được liên kết.
- PHASE-02 — TASK-P02-01: Identity session; TASK-P02-02: hồ sơ/địa chỉ Customer; TASK-P02-03: Product Admin và luồng ảnh. AC-P02-01: người dùng đã xác minh và Admin có quyền hoàn tất hành trình; request thiếu quyền bị từ chối.
- PHASE-03 — TASK-P03-01: Basket operation; TASK-P03-02: kiểm tra Product/Inventory; TASK-P03-03: xác minh lỗi/retry. AC-P03-01: Buyer chỉ sửa basket mình và lỗi Inventory không tạo cam kết tồn sai.
- PHASE-04 — TASK-P04-01: server quote/review; TASK-P04-02: checkout idempotent/bàn giao payment; TASK-P04-03: xác minh retry/phục hồi. AC-P04-01: một checkout logic dùng tổng tiền và trạng thái tồn/payment chuẩn.
- PHASE-05 — TASK-P05-01: lịch sử/chi tiết đơn; TASK-P05-02: snapshot/status/tracking; TASK-P05-03: xác minh ownership/lỗi. AC-P05-01: Buyer chỉ thấy đơn và trạng thái do server sở hữu.
- PHASE-06 — TASK-P06-01: quản trị Inventory; TASK-P06-02: Order operations; TASK-P06-03: test role/audit/phục hồi. AC-P06-01: thao tác được phép audit được và retry không lặp hiệu ứng.
- PHASE-07 — TASK-P07-01: remote có version; TASK-P07-02: manifest/fallback/rollback; TASK-P07-03: xác minh release độc lập. AC-P07-01: remote được chọn deploy độc lập, shell vẫn hoạt động khi remote lỗi.

Đặc tả và trạng thái task được duy trì trong prompt phase tương ứng. Chỉ dùng Not Start, In-progress, Review, Done; cập nhật đồng thời hai bản ngôn ngữ.

## Quy trình vào/ra phase

Trước khi code, kiểm tra đúng input phase và source hiện tại. Xác nhận precondition, lập kế hoạch và đánh dấu dependency Available, Pending hoặc Blocked kèm bằng chứng. Dừng khi discrepancy chạm baseline/API/scope. Trong phase phải có vertical slice chạy được và test. Khi kết thúc báo cáo file đổi, test, hành vi quan sát được, kiểm tra bỏ qua và dependency tồn đọng; chờ phê duyệt phase rõ ràng.

## Tiêu chí nghiệm thu chung

Ngoài tiêu chí riêng, kiểm tra hành trình mobile/bàn phím, trạng thái lỗi/loading, quyết định nghiệp vụ do server sở hữu, authorization tại service sở hữu, truyền correlation và không lộ secret. Test external/runtime không khả dụng ghi SKIPPED hoặc BLOCKED, không ghi PASS. Cập nhật cặp tài liệu Anh/Việt với identifier khớp nhau.
