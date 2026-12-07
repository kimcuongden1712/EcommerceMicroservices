# Kiểm soát Change Request

**Trạng thái:** Dự thảo sửa đổi baseline; chờ `APPROVE CR CR-MFE-BASE-001` để có hiệu lực. **Owner:** Người quyết định Product/Architecture.

Các quy tắc bên dưới hiện chỉ là dự thảo để review. Trước khi CR-MFE-BASE-001 được duyệt, quy tắc baseline Approved hiện tại vẫn có hiệu lực.

## Mục đích và điều kiện áp dụng

Sau khi baseline được phê duyệt, mọi thay đổi được đề xuất liên quan hành vi nghiệp vụ, ngữ nghĩa/quyền sở hữu dữ liệu, đường dẫn/contract/ngữ nghĩa API, bảo mật/xác thực, kiến trúc/công nghệ, ngưỡng hoặc mục tiêu hiệu năng, phạm vi phase, Definition of Done hoặc Acceptance Criteria đều phải có Change Request (CR) trước khi triển khai.

Việc triển khai thường lệ không thay đổi hành vi, contract hoặc phạm vi phase đã duyệt thì không cần CR. Bug fix làm thay đổi hành vi quan sát được từ bên ngoài hoặc bảo đảm dữ liệu/API/bảo mật thì cần CR. Format, refactor không đổi hành vi/contract, sửa test đơn thuần có thể thực hiện trong phạm vi hiện tại; ghi lại risk hoặc ảnh hưởng migration đáng kể nếu có.

Nếu source code, runtime evidence hoặc dependency mâu thuẫn baseline, ghi discrepancy và ảnh hưởng. Không diễn giải discrepancy thành quyền tự đổi. Tạo CR cho phương án xử lý và dừng phần việc bị ảnh hưởng cho đến khi được duyệt. Có thể tiếp tục điều tra chỉ đọc đã được cho phép nếu không dựa trên hành vi đang tranh chấp.

## Trường bắt buộc của CR

Mỗi CR là bản ghi có thể review và version, có đủ mọi trường dưới đây. Chỉ dùng `None` khi thực sự không ảnh hưởng; nếu bằng chứng chưa đủ, ghi `Unknown — cần đánh giá`. Không bỏ trống trường hoặc trình bày giả định như sự thật đã xác minh.

| Trường | Nội dung bắt buộc |
|---|---|
| ID / Title | ID duy nhất ổn định và tên ngắn gọn, hướng hành động. |
| Status | Một trạng thái vòng đời tại mục bên dưới. |
| Reason | Vấn đề/cơ hội, bằng chứng và vì sao baseline hiện tại chưa đủ. Liên kết discrepancy ID nếu có. |
| Requirements / modules affected | Requirement, ADR, API, entity/ngữ nghĩa dữ liệu, ranh giới bảo mật, phase/task/AC, application/service/package bị ảnh hưởng. Khi hữu ích, nêu contract không bị ảnh hưởng. |
| Proposed change | Hành vi hiện tại và hành vi đề xuất; ranh giới chính xác và nội dung loại trừ. Nêu migration, compatibility, rollout/rollback khi áp dụng. |
| Impact assessment | Đánh giá rõ Data, Security, Performance, API/Architecture, Scope/Acceptance, Operations/Observability và Accessibility. Mỗi mục ghi tác động, None hoặc Unknown kèm bằng chứng/việc cần đánh giá. |
| Effort | Ước lượng person-hour/day hoặc XS/S/M/L, giả định, role/dependency và độ bất định. Ghi riêng effort thực tế nếu theo dõi. |
| Test impact | Test cần thêm/sửa/chạy, môi trường/fixture, test compatibility/migration và kiểm tra chưa thể chạy. |
| Risks | Xác suất/tác động, giảm thiểu, residual risk và owner. |
| Decision | Proposed / Approved / Rejected / Deferred; ghi lý do cùng ngày/owner ra quyết định. Chỉ approval command tường minh mới chuyển sang Approved. |
| Approval command | Chính xác `APPROVE CR <id>` do người dùng gửi và ngày gửi. Vẫn Pending trước khi nhận; im lặng, approval trước đây hoặc duyệt gói khác không được tính. |
| Implementation / verification | Artifact thay đổi, actual effort nếu biết, test result, việc còn lại và link bằng chứng; bắt buộc cập nhật khi trạng thái tiến triển. |

Reviewer có thể yêu cầu làm rõ hoặc tách CR khi gộp các quyết định độc lập. Không tách/đổi số CR đã duyệt theo cách đổi ý nghĩa đã phê duyệt; scope mới cần CR mới liên kết với CR trước.

## Mẫu CR có thể sao chép

```markdown
# CR-MFE-<scope>-<NNN> — <Tên hướng hành động>

**Revision:** 1  **Status:** Proposed  **Ngày yêu cầu:** YYYY-MM-DD
**Requestor:** <tên/vai trò>  **Decision owner:** <tên/vai trò hoặc Pending>

## Lý do và bằng chứng
<Vấn đề/cơ hội, source/runtime evidence, discrepancy ID, vì sao baseline chưa đủ>

## Requirements / modules affected
- Requirement / ADR / API / ngữ nghĩa dữ liệu:
- Ứng dụng / service / package / phase / task / AC:
- Requirement hoặc contract xác nhận không bị ảnh hưởng:

## Thay đổi đề xuất và ranh giới
- Hành vi hiện tại:
- Hành vi đề xuất:
- Trong phạm vi:
- Ngoài phạm vi:
- Compatibility, migration, rollout và rollback:

## Đánh giá ảnh hưởng
| Nhóm | Impact / None / Unknown | Bằng chứng, giảm thiểu hoặc việc cần đánh giá |
|---|---|---|
| Data | | |
| Security | | |
| Performance | | |
| API / architecture | | |
| Scope / DoD / acceptance | | |
| Operations / observability | | |
| Accessibility | | |

## Effort
<person-hour/day hoặc XS/S/M/L, giả định, role, dependency và độ bất định>

## Test impact
<Test cần thêm/sửa/chạy, môi trường/fixture, kiểm tra chưa thể chạy>

## Risks
<Xác suất/tác động, giảm thiểu, residual risk và owner>

## Decision
**Decision:** Proposed | Approved | Rejected | Deferred
**Lý do / ngày / decision owner:**
**Lệnh người dùng bắt buộc:** APPROVE CR <id-này>
**Lệnh nhận được nguyên văn / ngày:** Pending

## Triển khai và xác minh
<Chỉ cập nhật sau quyết định: file/artifact, actual effort nếu biết, test/kết quả, skip, residual risk>
```

## ID và vòng đời

Dùng `CR-MFE-<scope>-<three-digit-sequence>` trong đó scope là `BASE` cho thay đổi baseline nhiều phase hoặc `P01`…`P99` cho thay đổi riêng phase (ví dụ: `CR-MFE-P01-001`). Sequence duy nhất, không tái sử dụng. Sửa nội dung CR giữ nguyên ID và tăng revision/ngày; scope mới tạo CR mới.

Các trạng thái vòng đời:

- `Proposed`: đủ nội dung để review; chưa được phép triển khai thay đổi.
- `In Review`: đang làm rõ/đánh giá impact; vẫn chưa được phép triển khai.
- `Approved`: đã nhận chính xác lệnh `APPROVE CR <id>` cho revision/scope của bản ghi.
- `Rejected`: decision owner từ chối; không triển khai.
- `Deferred`: chủ động hoãn; không triển khai.
- `Implementing`: đang làm trong scope đã duyệt.
- `Implemented`: đã code/configure/document theo CR; có thể còn bước xác minh.
- `Verified`: các kiểm tra bắt buộc đạt và có bằng chứng; đủ điều kiện đóng/review phase.
- `Closed`: triển khai/xác minh đã được chấp nhận hoặc request được kết luận chính thức; giữ lại lịch sử.

Chỉ người dùng mới phê duyệt CR triển khai bằng chính xác lệnh `APPROVE CR <id>`. Lưu nguyên văn lệnh đó cùng ngày trong hồ sơ. Phê duyệt chỉ áp dụng revision và scope đã ghi; mở rộng scope/contract/security/acceptance cần CR mới hoặc revision mới cùng phê duyệt rõ ràng.

## Quy trình và gate

1. Đánh giá repository, ghi baseline bị ảnh hưởng và bằng chứng trước khi đề xuất phương án.
2. Tạo CR đầy đủ impact/test/risk/effort. Baseline hiện tại vẫn có hiệu lực khi CR ở Proposed/In Review.
3. Trình bày CR cụ thể để người dùng quyết định rõ ràng. Không hỏi approval chung chung khi có thể mô tả chính xác thay đổi.
4. Sau lệnh `APPROVE CR <id>`, chỉ triển khai scope đã duyệt, đồng bộ tài liệu Anh/Việt bị ảnh hưởng trong cùng thay đổi và chạy test đã liệt kê.
5. Đặt Implemented; chỉ chuyển Verified khi có bằng chứng đạt. Ghi chính xác test bị skip, lỗi và residual risk.
6. Nếu phát hiện discrepancy mới hoặc cần việc ngoài scope, dừng phần bị ảnh hưởng và tạo CR liên kết. Không âm thầm nới approval cũ.
7. Nghiệm thu phase là gate độc lập. CR đã duyệt không nghiệm thu phase, không duyệt CR khác và không cho phép bắt đầu phase sau.

## Sổ CR

| ID | Tên | Quyết định | Phê duyệt | Triển khai / xác minh |
|---|---|---|---|---|
| CR-MFE-BASE-001 | Áp dụng quy trình Change Request chính thức sau khi duyệt baseline | Proposed | Chờ chính xác `APPROVE CR CR-MFE-BASE-001` | Đã chuẩn bị tài liệu dự thảo và tham chiếu song ngữ để review; quy tắc chưa có hiệu lực. |
| CR-MFE-P01-001 | Sửa Product listing public và provision media mẫu local hợp lệ | Approved → Verified | Lệnh lịch sử nguyên văn: `APPROVE CR-MFE-P01-001`, 2026-11-29 (được duyệt trước khi chuẩn hóa cú pháp mới) | Đã triển khai trong Phase 01; regression MySQL/Garage/Ocelot thật và browser Catalog nằm trong [bằng chứng Phase 01](../implementation-roadmap/02-phase-01-evidence-vn.md). Chi tiết impact bên dưới. |

### CR-MFE-BASE-001 — Áp dụng quy trình Change Request chính thức

**Revision:** 1. **Status:** Proposed. **Ngày yêu cầu:** 2026-11-29. **Decision owner:** Pending.

**Lý do:** Người dùng yêu cầu tài liệu kiểm soát thay đổi chính thức sau khi duyệt baseline, gồm các trường đánh giá tác động/effort/test/risk/decision và lệnh phê duyệt rõ `APPROVE CR <id>`.

**Requirement/module bị ảnh hưởng:** Governance của baseline Microfrontend đã duyệt; README index/rule, mục change control trong architecture decision, tham chiếu source of truth ở prompt từng phase và tài liệu song ngữ. Khi áp dụng tài liệu, không đổi hành vi Product/API, data, cơ chế bảo mật, quyết định kiến trúc, task phase hoặc acceptance criteria.

**Thay đổi đề xuất:** Áp dụng file này và bản tiếng Anh tương ứng làm quy trình CR bắt buộc cho mọi thay đổi sau baseline về hành vi nghiệp vụ, ngữ nghĩa/quyền sở hữu data, API, bảo mật, kiến trúc, mục tiêu hiệu năng, phạm vi phase, DoD hoặc Acceptance Criteria. Yêu cầu đủ hồ sơ CR và chính xác lệnh `APPROVE CR <id>` trước khi thực hiện scope được yêu cầu. Gate nghiệm thu phase vẫn độc lập. Hiện hai file là draft; README rule và prompt đang có hiệu lực chưa đổi cho đến khi được duyệt.

| Nhóm impact | Đánh giá |
|---|---|
| Data | None. Không đổi data/schema hoặc hành vi domain. |
| Security | Không đổi cơ chế bảo mật kỹ thuật. Governance yêu cầu review impact bảo mật cho CR tương lai. |
| Performance | Không đổi runtime/ngưỡng hiệu năng. CR tương lai cần đánh giá tác động liên quan. |
| API / architecture | Không đổi runtime/API. Chỉ bổ sung quy trình tài liệu/governance. |
| Scope / acceptance | Không đổi phase scope/AC. Áp dụng cách đề xuất/phê duyệt thay đổi sau này. |
| Operations / observability | Chỉ hồ sơ tài liệu/phê duyệt; không thêm service hay telemetry. |
| Accessibility | None. |

**Effort:** S; một file policy song ngữ, cập nhật mục lục/tham chiếu và kiểm tra cấu trúc. Không có effort kỹ thuật ứng dụng.

**Test impact:** Chạy checker cặp tài liệu/identifier/status/link; sau khi duyệt xác nhận prompt phase và reference đã đồng bộ. Không đổi application test.

**Risk:** Low. Rủi ro chính là nhầm với cú pháp cũ dùng để duyệt CR-MFE-P01-001. Giảm thiểu bằng cách giữ nguyên văn lệnh lịch sử và áp dụng cú pháp `APPROVE CR <id>` chuẩn cho các request sau khi quy trình có hiệu lực. Residual risk: tài liệu có thể lệch nhau; checker song ngữ và baseline review giảm thiểu.

**Quyết định / lệnh phê duyệt:** Proposed; chờ đúng lệnh người dùng `APPROVE CR CR-MFE-BASE-001`. Trước khi nhận lệnh này, tài liệu là bản nháp, chưa sửa đổi Approved baseline có hiệu lực.

**Triển khai / xác minh:** Đã chuẩn bị bản Anh/Việt, template, CR register, mục lục và liên kết tham chiếu. Không đổi application file. Chờ structural check cuối và ngày có hiệu lực sau khi phê duyệt.

### CR-MFE-P01-001 — Sửa Product listing và media mẫu local

**Revision:** 1. **Status:** Verified. **Decision owner:** Người dùng. **Ngày quyết định:** 2026-11-29.

**Lý do và bằng chứng:** Product list trả 500 do MySQL EF không dịch được sort sau projection record constructor. Media seed có dấu / và vi phạm contract delivery một segment GUID-N; object Garage tương ứng cũng chưa có. Xem DISC-MFE-P01-001/002 trong báo cáo Phase 01.

**Requirement/module bị ảnh hưởng:** Hành vi public catalog list/detail/media Product trong Phase 01; `ProductRepository.GetProductsAsync`, Development sample seeding/provision, Catalog API adapter và xác minh Product/Garage thật. Giữ public Product v1 path, DTO, filter/sort hỗ trợ, server-side order/pagination, route/validation media. Không schema, Identity, Admin API, endpoint mới, BFF hoặc nới phase.

**Thay đổi đã duyệt:** Duy trì projection anonymous dịch được sang SQL đến hết count/order/page; chỉ materialize response model hiện tại cho trang đã chọn. Chỉ các sample asset Development đã biết dùng key GUID-N xác định. Thêm tùy chọn Development tường minh, provision fixture PNG idempotent với Ready metadata khớp, không đổi bucket policy/CORS. Cấu hình local Product opt-in để tránh streaming checksum tùy chọn không tương thích Garage.

| Nhóm impact | Đánh giá |
|---|---|
| Data | Không đổi schema hoặc ngữ nghĩa domain. Sửa reference ProductImage/upload Ready mẫu Development tại chỗ; thêm 30 object Garage minh họa. Giữ primary image/volume không liên quan; không xóa object cũ. |
| Security | Không route public/quyền mới; không lộ credential vào client. Provision cần cấu hình Development rõ ràng. Media mẫu public chỉ qua route public Product đã duyệt. Không đổi auth/CORS/policy. |
| Performance | Listing vẫn filter/sort/page phía server; count và page là hai query SQL riêng. Đã chạy sort/page trên MySQL local thật. Không tạo ngưỡng latency mới. |
| API / architecture | Không đổi API path/DTO/validation. Browser → Ocelot → Product giữ nguyên; không BFF hoặc route thay thế. |
| Scope / acceptance | Trong sửa dependency TASK-P01-02 và điều kiện media thật TASK-P01-03; không thêm feature/phase. Nghiệm thu phase độc lập. |
| Operations / observability | Cấu hình Development và storage adapter hiện có; chạy lại bỏ qua object/metadata khớp. Garage local cần checksum `WHEN_REQUIRED`. Không có telemetry backend mới. |
| Accessibility | Không ảnh hưởng contract đáng kể. Kiểm tra control/state bằng browser keyboard/mobile. |

**Effort:** Lúc gửi CR không ghi estimate/time log. Effort triển khai nhìn lại ghi `M` (query/test Product, đường provision fixture, xác minh container local); đây là phân loại định tính, không phải person-hour đã đo.

**Test impact:** Thêm MySQL provider translation cho mọi sort; test sửa reference/provision media idempotent; MySQL thật lọc/phân trang; Garage thật byte/type/length; Ocelot giữ/chặn route; Browser hành trình/error/mobile. Test Garage presigned chung bị skip do thiếu bucket/environment riêng; direct browser upload nằm ngoài scope.

**Risk / giảm thiểu:** Rủi ro ban đầu Medium: đổi projection SQL có thể ảnh hưởng order/count; giảm bằng MySQL thật cho mọi sort/filter/page và contract response giữ nguyên. Rủi ro fixture local Medium: nội dung test có thể ghi đè gallery thật; giảm bằng ID mẫu xác định, chỉ Development opt-in, chỉ sửa reference mẫu đã biết, giữ primary image không liên quan, bỏ qua object khớp và không xóa object cũ. Residual: ảnh sinh tự động chỉ minh họa, không phải ảnh thương mại đã duyệt; UI ghi rõ.

**Quyết định / lệnh phê duyệt lịch sử:** Người dùng đã duyệt scope trên bằng lệnh nguyên văn `APPROVE CR-MFE-P01-001` ngày 2026-11-29, trước khi tài liệu này chuẩn hóa cú pháp `APPROVE CR <id>` cho request mới. Giữ nguyên lệnh lịch sử, không trình bày thành lệnh khác. CR tương lai phải dùng cú pháp chuẩn. Không duyệt thêm scope.

**Triển khai / xác minh:** `ProductRepository.GetProductsAsync` sort/page row dịch được trước khi materialize response. Media mẫu dùng key GUID-N xác định và Development provision tường minh, có thể chạy lại an toàn. Xác minh: 471 Product test đạt; 494 test toàn solution đạt, 1 generic Garage presigned test bị skip; ba nhóm regression stack Product thật đạt; chín browser test đạt. Báo cáo Phase 01 liên kết ghi lệnh và kết quả chi tiết.
