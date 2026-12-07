# PHASE-01 — Bằng chứng triển khai

**Ngày:** 2026-11-29 (Asia/Bangkok). **Phase:** Review; chờ người dùng nghiệm thu. Baseline 0.1 Approved. Chưa bắt đầu Phase 02.

| Task | Trạng thái | Bằng chứng nghiệm thu |
|---|---|---|
| TASK-P01-01 | Done | AC-P01-T01: Nx, Shop/Admin riêng, bảy shared package, lockfile pin phiên bản và boundary. |
| TASK-P01-02 | Done | AC-P01-T02: categories/list/detail/media Product thật qua Ocelot; giữ query/status/ProblemDetails/header; chặn internal/Admin. |
| TASK-P01-03 | Done | AC-P01-T03: Catalog category/search/color/size/price/sort/phân trang, detail, variant, media thật, loading/empty/error/retry và mobile/bàn phím. |

AC-P01-01 đã kiểm chứng local; chờ nghiệm thu phase. Inventory vẫn Deferred: UI hiển thị Availability unknown. Admin chưa có thao tác được bảo vệ. Không thêm BFF, deploy runtime remote hoặc production.

## File đã triển khai

- frontend/apps/: Shop/Admin chạy độc lập. Shop ghép Catalog khi build qua public entry point; nghiệp vụ Product thuộc feature.
- frontend/remotes/catalog/src/: routes, pages, components, api, model, state, hooks, tests, index.ts. Adapter map DTO/giá service local thành view model; URL media phải khớp GUID cùng origin. Có cancellation, correlation, adapter performance giới hạn dữ liệu.
- frontend/packages/: ui, design-tokens, auth, api-client, contracts, observability, feature-flags. Auth anonymous; flag/telemetry chỉ là nền tảng.
- src/ApiGateways/OcelotApiGw/: .NET 10/Ocelot 25.0.3, lock dependency, bốn GET mapping, correlation, liveness/readiness, Dockerfile, solution entry. Không forward wildcard/internal/Admin.
- src/docker-compose.frontend.yml: chỉ gateway local, cổng 6020. src/docker-compose.sample-media.yml: bật provision fixture Development tường minh. Không đổi dependency full Compose hoặc Garage CORS.
- CI kiểm tra nền tảng và contract gateway giả lập; test Catalog đầy đủ cần môi trường Product/MySQL/Garage đã provision. Chưa chạy CI từ xa.

[Hướng dẫn tiếng Anh](../../../../frontend/README.md), [tiếng Việt](../../../../frontend/README-vn.md). Node 22.22.0/npm 10.9.4; Nx 24.1.0, React 19.3.1, TypeScript 5.9.3, Webpack 5.113.0. Đã cấu hình React singleton trong Module Federation; remotes/exposes để trống đến Phase 07.

## CR-MFE-P01-001 — Đã duyệt và triển khai

Người dùng gửi lệnh lịch sử nguyên văn `APPROVE CR-MFE-P01-001` ngày 2026-11-29, trước khi chuẩn hóa cú pháp lệnh CR. Hồ sơ đầy đủ, đánh giá impact và lệnh lịch sử được lưu trong [Kiểm soát Change Request](../product-architecture/03-change-control-vn.md). Đã hoàn thành sửa dependency Product có giới hạn và fixture local; không đồng nghĩa nghiệm thu phase hoặc đổi contract API.

### DISC-MFE-P01-001 — Đã giải quyết

Trước sửa listing Product trả 500 vì MySQL EF không dịch được ordering sau projection constructor record. ProductRepository.GetProductsAsync hiện dùng projection anonymous SQL, đếm product đã filter, sort/page tại server rồi materialize record. Giữ public path, DTO, filter và ý nghĩa phân trang. Regression MySQL thật kiểm tra ba sort, phân trang xác định, category/search/SKU/color/size/price và kết quả rỗng.

### DISC-MFE-P01-002 — Đã giải quyết

Key mẫu legacy có dấu / vi phạm route một segment và validation GUID-N (404). Seed Development hiện dùng key 32-hex xác định, metadata PNG khớp, chỉ sửa reference mẫu đã biết và giữ primary image không liên quan. Không đổi schema, route hoặc validation.

ProductSampleMedia:ProvisionOnStartup chỉ provision khi bật tường minh trong Development qua IObjectStorage: 30 ảnh minh họa PNG 480px, bỏ qua object khớp khi chạy lại. Không xóa object cũ. UI ghi rõ ảnh mẫu minh họa. Credential không vào browser, không đổi bucket/CORS.

Garage từ chối streaming checksum tùy chọn của SDK với Invalid payload signature. Override fixture local đặt AWS_REQUEST_CHECKSUM_CALCULATION=WHEN_REQUIRED để PUT có chữ ký server chạy qua adapter hiện có. Không đổi shared storage code hoặc browser upload. Đã rebuild/restart và kiểm tra startup lặp lại; giữ volume hiện có.

## Xác minh

| Lệnh/kiểm tra | Kết quả | Bằng chứng/giới hạn |
|---|---|---|
| npm ci | PASS | Cài sạch bằng lockfile. |
| npm run check | PASS | Format, boundary 10 project, năm case từ chối import, TypeScript, năm unit test frontend, 10 build. |
| npm run test:gateway | PASS | Bốn nhóm giả lập: query/DTO/status/ProblemDetails/header media, chặn route/method, readiness. |
| npm run test:product | PASS | Ba nhóm MySQL/Garage/Ocelot thật; cả 30 ảnh có byte PNG/content type/length và cache directive khớp. |
| npm run verify:product | PASS | Categories/list/detail/GUID media từ detail trả 200 trực tiếp và qua edge; internal/Admin/Swagger/Basket 404; giữ correlation. |
| npm run test:browser | PASS | Chín Chromium test: hành trình catalog/filter/page/detail/variant/image thật, empty/404/validation, loading/dependency retry, fallback render/ảnh, shell/config retry, mobile/bàn phím. Chỉ tình huống âm mới giả lập lỗi. |
| dotnet test --solution EcommerceMicroservices.slnx --no-restore | PASS; một SKIPPED | Tổng 495: 494 đạt, 1 bỏ qua, 0 lỗi. Product: 471 đạt. Test mới kiểm tra dịch bằng provider MySQL và sửa/provision media legacy idempotent. |
| Test Garage presigned integration chung | SKIPPED | Thiếu OBJECT_STORAGE_TEST_* và bucket test riêng. Test Product đọc/ghi/delivery Garage thật đạt độc lập; browser upload ngoài phạm vi. |
| npm run check:baseline | PASS | ID Anh/Việt, trạng thái task, cặp file/link; không chứng minh chất lượng bản dịch. |
| npm audit | PASS | Không ghi nhận vulnerability tại thời điểm xác minh. |
| Review ảnh chụp | PASS | Đã tạo và xem frontend/test-results/catalog-desktop.png và product-mobile.png; artifact test được ignore. |
| CI từ xa, production, Admin bảo vệ, browser upload Garage trực tiếp | NOT RUN | Ngoài gói local này; không tuyên bố đã chạy. |

Directive cache media giữ public, max-age=0, must-revalidate (thứ tự có thể được chuẩn hóa). URL media mẫu nested cũ vẫn 404 theo thiết kế. Readiness chỉ probe categories, không chứng minh mọi thao tác.

Docker Product/MySQL/Garage/gateway vẫn chạy. Dev server test kết thúc sau test; chạy Shop/Admin theo hướng dẫn. Giữ PRD/thay đổi người dùng không liên quan. Chưa commit, push hoặc deploy.

## Human Approval Gate

TASK-P01-01 đến TASK-P01-03 Done; Phase 01 Review. Review triển khai chạy được rồi gửi APPROVE MFE PHASE PHASE-01 để nghiệm thu. Mục 14 prompt yêu cầu gate chính xác này trước Phase 02; duyệt CR không thay nghiệm thu phase. Identity/backend contract Deferred cần duyệt riêng.
