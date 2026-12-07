# Baseline Microfrontend

**Phiên bản:** 0.1
**Trạng thái:** Approved — người dùng gửi APPROVE MFE BASELINE ngày 2026-11-29.
**Plan:** [Plan suggestion](PLAN.md).
**Xác minh gần nhất:** 2026-11-29

Baseline xác định kiến trúc frontend và lộ trình triển khai có gate cho EcommerceMicroservices. Đọc mục lục và tài liệu baseline đã duyệt trước khi lập kế hoạch hoặc thay đổi code frontend.

## Mục lục tài liệu

| Nhóm | Tài liệu | Mục đích |
|---|---|---|
| Tổng quan | [Kế hoạch kiến trúc](PLAN-vn.md) | Sơ đồ Browser → Ocelot → microservices; phạm vi hiện tại không BFF. |
| Product & Architecture | [Mục tiêu và phạm vi](product-architecture/01-goals-scope-vn.md), [Sổ quyết định kiến trúc](product-architecture/02-architecture-decisions-vn.md), [Dự thảo kiểm soát Change Request](product-architecture/03-change-control-vn.md) | Mục tiêu, phạm vi, quyết định và dự thảo quy trình đánh giá/phê duyệt thay đổi. Quy trình mới chờ duyệt CR-MFE-BASE-001. |
| Technical Design | [Topology runtime](technical-design/01-runtime-topology-vn.md), [Cấu trúc source code](technical-design/02-source-code-structure-vn.md), [API và dependency](technical-design/03-api-contracts-and-dependencies-vn.md), [Bảo mật và xác thực](technical-design/04-security-and-authentication-vn.md), [Phát hành và observability](technical-design/05-delivery-and-observability-vn.md) | Luồng runtime, tổ chức code, contract, bảo mật và vận hành. |
| Implementation Roadmap | [Các phase](implementation-roadmap/01-phases-vn.md) | Phase theo thứ tự, dependency, kết quả kiểm chứng và gate. |
| Bằng chứng triển khai | [Kết quả và discrepancy Phase 01](implementation-roadmap/02-phase-01-evidence-vn.md) | Bằng chứng task hoàn tất, discrepancy Product đã giải quyết và CR-MFE-P01-001 đã duyệt. |
| Agent Prompts | [Phase 01](agent-prompts/phase-01-product-platform-vn.md), [Phase 02](agent-prompts/phase-02-account-vn.md), [Phase 03](agent-prompts/phase-03-basket-vn.md), [Phase 04](agent-prompts/phase-04-checkout-vn.md), [Phase 05](agent-prompts/phase-05-orders-vn.md), [Phase 06](agent-prompts/phase-06-admin-operations-vn.md), [Phase 07](agent-prompts/phase-07-runtime-independence-vn.md) | Prompt độc lập với source of truth, phạm vi, test, đầu ra và gate phê duyệt. |

Tài liệu tiếng Anh có cùng tên nhưng không có hậu tố -vn; xem [README tiếng Anh](README.md). Mỗi tài liệu đều có cặp tiếng Việt. Các mã ADR, PHASE, TASK và AC phải khớp giữa hai ngôn ngữ. Cập nhật cả hai file trong cùng một thay đổi. Tiếng Anh là bản triển khai gọn; tiếng Việt là bản tương đương để người dùng đọc.

## Quy tắc baseline

1. Đọc baseline trước khi lập kế hoạch, code, test hoặc đổi kiến trúc.
2. Mỗi quyết định kiến trúc có đúng một trạng thái: Proposed, Approved, Rejected hoặc Deferred.
3. Không đổi quyết định kiến trúc, API contract hoặc phạm vi phase đã Approved nếu chưa có change request được duyệt.
4. Nếu bằng chứng source/runtime mâu thuẫn baseline, ghi bằng chứng và ảnh hưởng, dừng phần việc liên quan và chờ phê duyệt rõ ràng.
5. Mỗi phase có prompt, đầu vào, đầu ra, Definition of Done, Acceptance Criteria và Human Approval Gate riêng.
6. Chỉ bắt đầu phase sau khi phase trước được review và nghiệm thu tường minh.
7. Danh sách file không phải kết quả phase. Phải chứng minh vertical slice chạy được hoặc báo dependency blocker.
8. Dùng APPROVE MFE BASELINE để duyệt baseline và APPROVE MFE PHASE <id> để nghiệm thu phase. Phê duyệt chỉ áp dụng cho gói đã review.
9. Prompt phase được liên kết là nơi chuẩn lưu đặc tả và trạng thái task; roadmap chỉ tóm tắt. Đồng bộ nội dung và status giữa hai bản Anh/Việt trong cùng một thay đổi.

## Sửa đổi baseline được đề xuất

CR-MFE-BASE-001 đề xuất quy trình kiểm soát chính thức cho mọi thay đổi baseline liên quan nghiệp vụ, data, API, bảo mật, kiến trúc, hiệu năng, phạm vi và acceptance. Có thể review tại [Kiểm soát Change Request](product-architecture/03-change-control-vn.md); chưa có hiệu lực đến khi người dùng gửi `APPROVE CR CR-MFE-BASE-001`.

## Đánh giá ghi nhận trước triển khai

Source Product.API và hợp đồng v1 public, admin, media được tài liệu hóa đều có trong checkout. Compose tham chiếu build context Ocelot nhưng source không có; người dùng đã duyệt thêm công việc gateway vào Phase 01. WebHealthStatus là health UI vận hành, không phải storefront hay admin frontend. Identity được tham chiếu bằng container image bên ngoài. Source project Customer, Basket, Inventory, Ordering và Saga không có trong checkout. Tích hợp frontend với các service này ở trạng thái Deferred đến khi xác minh source contract và runtime behavior.

Môi trường hiện tại có Node v22.22.0 và npm 10.9.4; checkout chưa có package.json, lockfile hoặc file pin Node version. Phase 01 phải kiểm tra tương thích và pin toolchain workspace được chọn. Seed Product.API tạo dữ liệu catalog Published cùng metadata ảnh; chưa xác minh object media tương ứng có trong Garage nên phải kiểm tra trước khi nghiệm thu ảnh qua browser.

Product.API đăng ký CORS với origin allowlist mặc định rỗng. Triển khai gateway cùng origin không cần CORS từ browser tới Product.API. Upload trực tiếp từ browser lên Garage cần origin chính xác được duyệt và cấu hình Garage CORS riêng; không bật wildcard origin.

## Trạng thái triển khai hiện tại

Phase 01 triển khai xong, ở Review. TASK-P01-01, TASK-P01-02 và TASK-P01-03 Done. Người dùng đã duyệt CR-MFE-P01-001; lỗi list/media Product đã giải quyết, hành trình Catalog thật đạt test local. Xem báo cáo bằng chứng hai ngôn ngữ. Chờ APPROVE MFE PHASE PHASE-01; chưa bắt đầu Phase 02.

## Ghi nhận phê duyệt

Người dùng đã đồng ý tường minh React và TypeScript, Nx, Webpack 5 Module Federation, Shop và Admin shell riêng, ranh giới MFE theo hành trình, Ocelot định tuyến tới microservices (người dùng hoãn BFF ngày 2026-11-29), tách runtime theo giai đoạn, ưu tiên Product và đưa gateway vào Phase 01. BFF Deferred, experience route cũ Rejected; backend/auth contract chưa xác minh giữ Deferred trong sổ quyết định. Baseline v0.1 được người dùng duyệt bằng APPROVE MFE BASELINE ngày 2026-11-29 và yêu cầu bắt đầu Phase 01 cùng ngày. Không đồng nghĩa duyệt quyết định Deferred hoặc nghiệm thu Phase 01.
