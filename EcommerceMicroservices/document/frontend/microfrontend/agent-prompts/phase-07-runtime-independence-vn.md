# PHASE-07 — Độc lập runtime MFE

## 1. Context
Triển khai phase EcommerceMicroservices này theo kiến trúc Microfrontend staged đã chấp nhận. Prompt này không tự chứng minh phase đã được duyệt.

## 2. Source of Truth
Đọc document/frontend/microfrontend/README-vn.md, sổ quyết định kiến trúc, technical-design liên quan, roadmap, prompt này, rồi source/contract của service sở hữu. Baseline Approved có ưu tiên hơn đề xuất. Bằng chứng source phát hiện discrepancy nhưng không tự sửa baseline.

## 3. Objective
Bật remote ổn định deploy độc lập, chứng minh tương thích, integrity, fallback và rollback.

## 4. Preconditions
**Đầu vào phase:** Baseline, source/contract và môi trường riêng của phase nêu bên dưới, cùng artifact/bằng chứng đã nghiệm thu từ phase trước.
Các Phase 01-06 áp dụng đã nghiệm thu. ADR-MFE-014 và registry/manifest/release policy đã Approved. CI/CD, CDN, rollback environment khả dụng.
- Đã ghi nhận APPROVE MFE BASELINE.
- Phase trước (nếu có) đã được nghiệm thu tường minh.
- Quyết định bắt buộc đã Approved và dependency bắt buộc Available. Nếu không, báo bằng chứng và dừng phần việc phụ thuộc.

## 5. Repository Assessment
Trước khi sửa, kiểm tra git status, chỉ dẫn áp dụng, source/contract chính xác, test, topology build/deploy và dependency. Giữ nguyên thay đổi sẵn có của người dùng. Compose entry và tên image không phải source contract. Báo discrepancy và dừng phần bị ảnh hưởng để chờ duyệt.

## 6. Scope
**Tasks:** TASK-P07-01, TASK-P07-02, TASK-P07-03
Chọn remote theo bằng chứng, publish version bất biến, pin trong shell manifest, thêm kiểm tra tương thích/integrity, canary/rollback và telemetry.

## 7. Out of Scope
Không big-bang migration, URL mutable chưa pin, React singleton không tương thích, bỏ stable fallback hoặc tách module chưa nghiệm thu.
- Phase sau hoặc service, schema, API/event, PRD feature không liên quan.
- Bỏ qua gateway, browser gọi internal API, đổi quyết định Approved, bật origin chưa duyệt hoặc deploy production.
- Tự nghĩ hành vi service chưa có source hoặc ghi test chưa chạy là PASS.

## 8. Implementation Instructions
Chuyển từng remote. Giữ build-time path đến khi runtime đạt. Xác minh rollback khôi phục artifact cũ theo design Approved.
- Hoàn thành một vertical slice đầu-cuối trước khi mở rộng.
- Tuân thủ quyết định Approved và service contract đã xác minh. Business rule và authorization resource thuộc API sở hữu.
- Dùng service API route cùng origin qua Ocelot và DTO mapping có type; giữ ranh giới module rõ.
- Dừng và lập discrepancy/change request nếu cần API, công nghệ hoặc phase boundary khác.

## 9. Testing Requirements
Test remote thiếu/chậm/sai, shell không tương thích, integrity mismatch, canary, rollback, cache, telemetry và E2E journey đã chọn.
- Chạy unit/component, contract, integration, browser và security test phù hợp.
- Kiểm tra loading, empty, validation, authorization, lỗi dependency và retry khi áp dụng.
- Test không khả dụng ghi SKIPPED hoặc BLOCKED kèm lý do, không ghi PASS.

## 10. Documentation Requirements
Cập nhật tài liệu tiếng Anh và cặp -vn trong cùng thay đổi. Giữ ADR/PHASE-07/TASK/AC identifier. Ghi route, dependency, config, test, bằng chứng và quyết định mở đã quan sát. Không sửa baseline nếu chưa duyệt.

## 11. Definition of Done
**Đầu ra phase:** Vertical slice chạy được và bằng chứng kiểm chứng theo scope/AC của phase, cùng tài liệu đã đồng bộ.
- Có vertical slice chạy được, khớp contract và phạm vi đã Approved.
- Test bắt buộc đạt; test bỏ qua/bị chặn ghi rõ.
- Không âm thầm chấp nhận discrepancy; hai bản ngôn ngữ đồng bộ.
- Thay đổi review được, không thêm sửa đổi ngoài phạm vi.

## 12. Acceptance Criteria
AC-P07-01: Remote được chọn deploy/rollback độc lập, remote bị từ chối không chạy, shell vẫn hoạt động khi remote lỗi và telemetry phân biệt sự cố.

## 13. Final Report
Báo trạng thái phase, bằng chứng source/discrepancy, file đổi, lệnh/kết quả test, hành vi đã chứng minh, test bỏ qua/bị chặn, rủi ro, giả định và gate tiếp theo. Phân biệt sự thật đã xác minh với giả định.

## 14. Human Approval Gate
Dừng sau phase này. Không bắt đầu phase tiếp, deploy hoặc publish. Đưa kết quả cụ thể ra review và chờ đúng lệnh APPROVE MFE PHASE PHASE-07. Im lặng hoặc duyệt gói khác không thỏa gate này.