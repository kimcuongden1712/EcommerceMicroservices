# PHASE-01 — Nền tảng Product và Catalog

## 1. Context
Triển khai phase EcommerceMicroservices này theo kiến trúc Microfrontend staged đã chấp nhận. Prompt này không tự chứng minh phase đã được duyệt.

## 2. Source of Truth
Đọc document/frontend/microfrontend/README-vn.md, sổ quyết định kiến trúc, technical-design liên quan, roadmap, prompt này, rồi source/contract của service sở hữu. Baseline Approved có ưu tiên hơn đề xuất. Bằng chứng source phát hiện discrepancy nhưng không tự sửa baseline.

## 3. Objective
Tạo nền Shop/Admin tối thiểu và catalog Product public chạy qua Ocelot, Ocelot tới Product.API. Source gateway thiếu; người dùng đã duyệt đưa gateway vào phase này.

## 4. Preconditions
**Đầu vào phase:** Baseline, source/contract và môi trường riêng của phase nêu bên dưới, cùng artifact/bằng chứng đã nghiệm thu từ phase trước.
Có source Product.API và contract v1. ADR-MFE-016 duyệt public route Product hiện có qua Ocelot; ADR-MFE-009 Deferred và ADR-MFE-015 Rejected không phải gate đầu vào. Không giả định Identity production đã sẵn sàng.
- Đã ghi nhận APPROVE MFE BASELINE.
- Phase trước (nếu có) đã được nghiệm thu tường minh.
- Quyết định bắt buộc đã Approved và dependency bắt buộc Available. Nếu không, báo bằng chứng và dừng phần việc phụ thuộc.

## 5. Repository Assessment
Trước khi sửa, kiểm tra git status, chỉ dẫn áp dụng, source/contract chính xác, test, topology build/deploy và dependency. Giữ nguyên thay đổi sẵn có của người dùng. Compose entry và tên image không phải source contract. Báo discrepancy và dừng phần bị ảnh hưởng để chờ duyệt.

## 6. Scope

Các đặc tả dưới đây là nội dung chuẩn của task Phase 01. Roadmap chỉ tóm tắt và liên kết tới prompt này. Mọi thay đổi trạng thái phải cập nhật đồng thời trong prompt tiếng Anh.

### TASK-P01-01 — Tạo frontend workspace và nền tảng shell

**Goal:** Tạo Nx workspace React/TypeScript có thể chạy, gồm Shop và Admin shell riêng cùng ranh giới shared package được kiểm soát.

**Definition of Ready (DoR):**
- Baseline đã được chấp nhận bằng APPROVE MFE BASELINE và Phase 01 đã được yêu cầu bắt đầu tường minh.
- Repository assessment xác nhận chưa có frontend workspace hoặc package manifest cần tích hợp; đã kiểm tra Node/npm tương thích với Nx release được chọn.
- ADR-MFE-001 đến ADR-MFE-004 vẫn Approved.

**Scope:**
- Tạo Nx workspace trong frontend/, dùng React, TypeScript và Webpack 5 Module Federation, cấu hình build-time composition cho giai đoạn đầu.
- Tạo shop-shell và admin-shell chạy độc lập, có route root, layout, runtime configuration và loading/error boundary riêng.
- Thiết lập ranh giới shared package ui, design-tokens, auth, api-client, contracts, observability, feature-flags; thêm rule ngăn import internal path giữa feature.
- Pin tool version tương thích và commit npm lockfile; ghi lệnh install, serve, test và build dùng tại local.

**Dependencies:** Baseline và ADR-MFE-001–004 đã Approved; Node/npm khả dụng; hoàn tất repository assessment. Không có task trước.

**Acceptance Criteria / Definition of Done — AC-P01-T01:** Cài sạch bằng npm từ lockfile thành công; từng shell serve và production-build độc lập; dependency-boundary check đạt; không shell nào chứa Product/business API behavior; tài liệu có lệnh setup và xác minh.

**Task Status:** Done

**Bằng chứng:** [Xác minh và discrepancy Phase 01](../implementation-roadmap/02-phase-01-evidence-vn.md); AC-P01-T01 đạt ngày 2026-11-29.

### TASK-P01-02 — Triển khai Ocelot gateway và định tuyến Product API

**Goal:** Tạo request chain local từ mỗi shell qua public gateway tới Product.API, chỉ công khai bề mặt Product catalog đã duyệt.

**Definition of Ready (DoR):**
- TASK-P01-01 đã Done và có bằng chứng nghiệm thu.
- ADR-MFE-016 Approved; danh sách public route Product trong technical design đã được đọc và đối chiếu source.
- Đã đối chiếu public route Product.API v1 với controller source/OpenAPI; đã xác nhận lại Ocelot source thiếu tại path Compose tham chiếu.
- Product.API local và dependency phát triển cần thiết có thể chạy hoặc blocker đã được ghi nhận.

**Scope:**
- Bổ sung source Ocelot tại path Compose đang tham chiếu; giữ deployment path hiện tại, tránh sửa Compose ngoài phạm vi.
- Chỉ triển khai mapping GET Storefront đã duyệt cho categories, product listing và product detail; giữ nguyên query, response và ProblemDetails của Product v1.
- Route Product media public qua Ocelot/edge path được allowlist tới Product.API, giữ nguyên header phản hồi media của Product.API.
- Không công khai Admin business operation hoặc tự nghĩ luồng Identity trong task này.
- Bổ sung wiring phát triển local và health/readiness cho gateway chain.

**Dependencies:** TASK-P01-01 Done; ADR-MFE-016 Approved; có source/contract Product.API và đường chạy dependency local.

**Acceptance Criteria / Definition of Done — AC-P01-T02:** Gateway build và chạy trong môi trường phát triển; route category/list/detail đã duyệt trả kết quả và lỗi Product v1 đúng; media public chỉ truy cập qua route được allowlist; browser không truy cập được Product internal route; không công khai Admin business route.

**Task Status:** Done

**Bằng chứng:** CR-MFE-P01-001 đã Approved và sửa xong; ba nhóm regression MySQL/Garage/Ocelot thật đạt. AC-P01-T02 đạt; TASK-P01-03 đủ DoR.

### TASK-P01-03 — Hoàn thành vertical slice Product catalog public

**Goal:** Cho Visitor duyệt Product catalog Published thật và mở trang chi tiết qua Shop shell cùng gateway chain đã duyệt.

**Definition of Ready (DoR):**
- TASK-P01-01 và TASK-P01-02 đã Done, có bằng chứng xác minh.
- ADR-MFE-016 đã Approved và Product API truy cập được qua request chain local.
- Có dữ liệu catalog Published mẫu. Để nghiệm thu ảnh, xác minh object media được tham chiếu thực sự tồn tại và đọc được trong storage cấu hình; metadata seed trong database chưa đủ bằng chứng.
- Không giả định có Inventory integration; giao diện phải thể hiện availability chưa xác định.

**Scope:**
- Xây Catalog module cho điều hướng category, danh sách product có phân trang/filter, product detail, biến thể và Product media.
- Chỉ dùng Ocelot và public media route được duyệt; để DTO mapping trong API adapter của module.
- Tạo loading, empty, validation/API error và retry state; hỗ trợ responsive layout và keyboard navigation.
- Availability hiển thị chưa xác định vì Inventory đang Deferred; không thêm Basket hay checkout behavior.

**Dependencies:** TASK-P01-01 và TASK-P01-02 Done; Product route mapping đã duyệt; Product.API cùng dữ liệu Published/media hợp lệ khả dụng.

**Acceptance Criteria / Definition of Done — AC-P01-T03:** Trên browser, Visitor mở Shop shell, duyệt category/product Published, áp dụng filter catalog được hỗ trợ, mở detail và tải ảnh public qua chain đã duyệt. Trạng thái rỗng, không tìm thấy và dependency lỗi dễ hiểu; kiểm tra mobile/bàn phím đạt; không mô tả sai availability thành tồn đã xác nhận.

**Task Status:** Done

### Vòng đời trạng thái task

**Bằng chứng TASK-P01-03:** Build Catalog production, năm unit test frontend và chín browser test đạt; xem báo cáo bằng chứng Phase 01 hai ngôn ngữ. AC-P01-T03 và AC-P01-01 đã xác minh local; chờ nghiệm thu phase.

Chỉ dùng Not Start, In-progress, Review, Done. Chỉ chuyển task sang Done sau khi đạt acceptance criteria riêng và ghi bằng chứng. Giữ trạng thái tiếng Anh và tiếng Việt đồng bộ.

## 7. Out of Scope
Không triển khai Account, Basket, Checkout, Orders. Không công khai internal route Product. Không tuyên bố Admin production login hoặc Garage upload E2E; không bật CORS chưa duyệt hay deploy production.
- Phase sau hoặc service, schema, API/event, PRD feature không liên quan.
- Bỏ qua gateway, browser gọi internal API, đổi quyết định Approved, bật origin chưa duyệt hoặc deploy production.
- Tự nghĩ hành vi service chưa có source hoặc ghi test chưa chạy là PASS.

## 8. Implementation Instructions
Xác nhận gateway source mà Compose tham chiếu bị thiếu trước khi thêm. Đối chiếu từng Product route với controller/OpenAPI. Giữ browser call cùng origin, không bịa tích hợp Identity.
- Hoàn thành một vertical slice đầu-cuối trước khi mở rộng.
- Tuân thủ quyết định Approved và service contract đã xác minh. Business rule và authorization resource thuộc API sở hữu.
- Dùng service API route cùng origin qua Ocelot và DTO mapping có type; giữ ranh giới module rõ.
- Dừng và lập discrepancy/change request nếu cần API, công nghệ hoặc phase boundary khác.

## 9. Testing Requirements
Test category/list/detail/media, filter/page, 404 và ProblemDetails, route allowlist, gateway contract preservation, không lộ internal route, shell fallback và bàn phím/mobile.
- Chạy unit/component, contract, integration, browser và security test phù hợp.
- Kiểm tra loading, empty, validation, authorization, lỗi dependency và retry khi áp dụng.
- Test không khả dụng ghi SKIPPED hoặc BLOCKED kèm lý do, không ghi PASS.

## 10. Documentation Requirements
Cập nhật tài liệu tiếng Anh và cặp -vn trong cùng thay đổi. Giữ ADR/PHASE-01/TASK/AC identifier. Ghi route, dependency, config, test, bằng chứng và quyết định mở đã quan sát. Không sửa baseline nếu chưa duyệt.

## 11. Definition of Done
**Đầu ra phase:** Vertical slice chạy được và bằng chứng kiểm chứng theo scope/AC của phase, cùng tài liệu đã đồng bộ.
- Có vertical slice chạy được, khớp contract và phạm vi đã Approved.
- Test bắt buộc đạt; test bỏ qua/bị chặn ghi rõ.
- Không âm thầm chấp nhận discrepancy; hai bản ngôn ngữ đồng bộ.
- Thay đổi review được, không thêm sửa đổi ngoài phạm vi.

## 12. Acceptance Criteria
Tiêu chí từng task AC-P01-T01 đến AC-P01-T03 được định nghĩa ở Mục 6. AC-P01-01 cấp phase: Visitor mở Shop, duyệt catalog Published và product detail qua Ocelot, tải media public qua edge route được allowlist. Trạng thái rỗng/lỗi đúng, build/test đạt và Admin vẫn là shell riêng.

## 13. Final Report
Báo trạng thái phase, bằng chứng source/discrepancy, file đổi, lệnh/kết quả test, hành vi đã chứng minh, test bỏ qua/bị chặn, rủi ro, giả định và gate tiếp theo. Phân biệt sự thật đã xác minh với giả định.

## 14. Human Approval Gate
Dừng sau phase này. Không bắt đầu phase tiếp, deploy hoặc publish. Đưa kết quả cụ thể ra review và chờ đúng lệnh APPROVE MFE PHASE PHASE-01. Im lặng hoặc duyệt gói khác không thỏa gate này.
