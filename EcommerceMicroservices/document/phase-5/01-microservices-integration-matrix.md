# Phase 5 – Gate A: Microservices Integration Matrix

## English

### 1. Executive summary

Gate A inspected the checked-out solution, source projects, tests, service documentation, and deployment descriptors. The deployment inventory names nine microservice workloads. Source code is available and was inspected for one: `Product.API`. The other eight are `Source unavailable` in this checkout. No additional service can be classified as an object-storage candidate from source evidence, so there are **0 Phase 5 candidates**, **0 services classified as having no storage requirement**, **8 unavailable services**, and **0 blocked services**. `Product.API` is `Deferred` in this matrix because it is already the Phase 4 reference integration, not a Phase 5 adoption target.

The compose files and solution folder entries are inventory clues only. They do not establish the missing services' file workflows, metadata, permissions, or storage requirements. No image-only service was used as a substitute for source.

### 2. Repository baseline and discovery scope

- Branch: `master`
- Commit: `bed85008cec15d6df7cb9a9c37ab642015018cb6`
- Initial Git state: no staged or tracked unstaged changes; one untracked caller-provided file, `document/infrastructure/garage/06-phase-5–shared-library-adoption-by-other-microservices-Prompt.md`.
- The solution contains six BuildingBlocks projects, `Product.API`, `WebHealthStatus`, and three test projects. `src/Services` contains only `Product.API`; the other compose build contexts do not resolve to source/project files in this checkout.
- `src/Infrastructure/Garage` contains infrastructure configuration/scripts, not a business microservice.
- `apigw.ocelot` is a gateway entry and `webstatus` is a health UI, so neither is counted among the nine microservice workloads. `WebHealthStatus` source was present; its source is a health dashboard and yielded no object-storage requirement.

Evidence: [solution inventory](../../EcommerceMicroservices.slnx), [service deployment entries](../../src/docker-compose.yml#L42), [Product.API project](../../src/Services/Product.API/Product.API.csproj), and [WebHealthStatus project](../../src/WebApps/WebHealthStatus/WebHealthStatus.csproj).

### 3. Integration matrix

| Microservice | Source available | Existing storage usage | Actual business requirement | Metadata owner | Access control | Integration candidate | Status | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Product.API | Yes | Uses shared `IObjectStorage` with the S3 adapter for private staging/media objects; also uses short-lived local temp files while validating/streaming. | Product image upload, validation, gallery management, public delivery, and cleanup are implemented. | Product.API owns image/upload metadata in `ProductContext` (`ProductDb`). | Admin upload/status/gallery routes require catalog permissions and scope uploads to the product; anonymous media delivery only resolves assets referenced by Published products and active categories. | No; it already uses the shared libraries as the Phase 4 reference. | Deferred | [Program.cs](../../src/Services/Product.API/Program.cs#L17), [ProductContext.cs](../../src/Services/Product.API/Persistence/ProductContext.cs#L14), [ProductImageUploads.cs](../../src/Services/Product.API/Entities/ProductImageUploads.cs#L6), [admin controller](../../src/Services/Product.API/Controllers/V1/ProductImageAdminController.cs#L23), [delivery query](../../src/Services/Product.API/Repositories/ProductImageRepository.cs#L77), [temporary processing files](../../src/Services/Product.API/Services/V1/ProductImageUploadProcessingService.cs#L85). |
| Customer.API | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L48); `src/Services/Customer.API/` and its project/build context are absent. |
| Basket.API | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L54); `src/Services/Basket.API/` and its project/build context are absent. |
| Ordering.API | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L60); `src/Services/Ordering/Ordering.API/` and its project/build context are absent. |
| Inventory.Product.API | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L66); `src/Services/Inventory/Inventory.Product.API/` and its project/build context are absent. |
| Inventory.Grpc | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L72); `src/Services/Inventory/Inventory.Grpc/` and its project/build context are absent. |
| Hangfire.API | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L84); `src/Services/Hangfire.API/` and its project/build context are absent. |
| Saga.Orchestrator | No | Unknown; source not available. | Unknown; deployment metadata is not evidence of a file workflow. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L90); `src/Saga.Orchestrator/Saga.Orchestrator/` and its project/build context are absent. |
| Identity.API | No | Unknown; source not available. | Unknown; an image reference does not establish a storage requirement. | Unknown. | Unknown. | Undetermined until source is available. | Source unavailable | [Compose image entry](../../src/docker-compose.yml#L96); no Identity.API source project is present in the solution or `src`. |

The statuses used above are exactly: `Not discovered`, `Source unavailable`, `No storage requirement identified`, `Candidate`, `Blocked`, and `Deferred`. “Undetermined” in the candidate column means there is not enough source evidence to assess candidacy; it is not a status.

### 4. Candidate analysis

There are no Phase 5 candidates to analyze. The only source-backed storage workflow found is in `Product.API`, which already references `ObjectStorage.Abstractions` and `ObjectStorage.S3` and was used as the reference implementation in the preceding phase. It is therefore not a new adoption candidate. For the eight unavailable services, the actual use case, current behavior, metadata model, access rules, configuration needs, bucket/key requirements, tests, risks, and decisions cannot be derived safely from this checkout. No integration design has been started.

### 5. Non-candidate analysis

- `Customer.API`, `Basket.API`, `Ordering.API`, `Inventory.Product.API`, `Inventory.Grpc`, `Hangfire.API`, `Saga.Orchestrator`, and `Identity.API`: **Source unavailable**. Their names and deployment entries are not evidence of object-storage requirements. They cannot be labeled as having no requirement without reviewing their source.
- `Product.API`: **Deferred** for Phase 5 because it is already integrated and serves only as the reference pattern here.
- `WebHealthStatus`: not a microservice workload in the discovery count. Its available source implements a health UI; no object-storage requirement was identified.
- `apigw.ocelot`: a gateway deployment entry, excluded from the microservice count; its source is also absent. No business-owned object-storage requirement can be established for it.

### 6. Product.API reference readiness

**Implemented in source:**

- `Program.cs` registers the shared S3 adapter via `AddS3ObjectStorage` and the Product image services. The Product.API project references both shared storage projects and does not declare a direct AWS SDK package.
- `IObjectStorage` exposes generic asynchronous upload, download, metadata, exists, delete, copy, and presigned URL operations with cancellation tokens. `ObjectStorage.S3` owns the S3 client and configuration validation.
- Product.API owns upload sessions, image metadata, image validation/processing, gallery membership, delivery decisions, and cleanup. Its `ProductContext` includes `ProductImages` and `ProductImageUploads`. The upload flow creates a product-scoped session and a presigned staging upload; the worker checks and decodes actual bytes, writes verified content to the media bucket, and coordinates cleanup. Delivery reads from storage only after a repository query finds an eligible published asset.
- The storage adapter is configured under `ObjectStorage:S3`; Product media options hold the existing staging/media bucket settings. Defaults in source are not proof that buckets exist in any environment.

**Automated test evidence:**

- `dotnet test --solution .\EcommerceMicroservices.slnx --verbosity minimal` completed successfully: **491 total, 490 passed, 0 failed, 1 skipped**.
- Product.API tests cover upload session transaction behavior, processing and invalid image rejection, retries/cleanup, delivery validation, permissions/CORS, and related database behavior. Repository tests use mocks, SQLite, or in-memory stores; the MySQL translation/migration checks do not establish a live MySQL deployment.
- Shared storage tests cover abstraction contracts, adapter behavior, presigning, error mapping, cancellation, and DI/configuration.

**Garage/runtime verification:**

- The Garage S3 integration test is opt-in and was **skipped** because the dedicated `OBJECT_STORAGE_TEST_*` settings were not present. The test requires an isolated test bucket and explicitly rejects Product buckets.
- No live Garage request, production configuration, bucket, credential, or browser upload was verified or changed in this Gate A run. Source and mocked tests are not runtime evidence.

**CORS behavior:**

- Product.API reads `PRODUCT_API_CORS_ALLOWED_ORIGINS` as an override, otherwise `ProductApiCors:AllowedOrigins`. With no configured origins, the registered browser CORS policy adds no cross-origin permissions. With origins configured, it validates exact HTTP(S) origins and permits only the implemented methods/headers and exposed `ETag`.
- The CORS middleware is in the Product.API request pipeline. Product.API CORS is distinct from Garage staging-bucket CORS; the latter has a separate local script and was not applied or runtime-verified.

**Readiness conclusion:** Product.API is a source- and test-backed reference for services that later prove to need object storage. Its relevant tests passed, but Garage runtime and browser E2E remain unverified. No source-level blocker to reusing the generic library was found. The immediate Phase 5 blocker is the absence of source for the other eight services.

### 7. Recommended implementation order

No implementation order can be responsibly assigned because no new candidate has source evidence of an object-storage requirement. First restore or identify the intended repository branch/commit containing the source for the eight unavailable services, then repeat Gate A for those services. If that discovery yields candidates and Gate A is approved, design one candidate at a time in Gate B. Do not infer priority or workflow from service names or container images.

### 8. Approval checklist and open decisions

There are no candidates to approve for Gate B. Before further discovery can produce a service-specific design, the user needs to decide:

1. Which branch/commit or source package is authoritative for the eight unavailable services, or whether they are intentionally out of scope for this checkout.
2. Whether to resume Gate A after that source is available. Each service must still be assessed independently from its code and tests.

No bucket names or credentials are proposed for a future service. No infrastructure or business API decision is requested or implied by this discovery.

---

## Tiếng Việt

### 1. Tóm tắt

Gate A đã rà soát solution đang checkout, các project source, test, tài liệu service và deployment descriptor. Deployment inventory nêu chín workload microservice. Chỉ có một service có source để kiểm tra: `Product.API`; tám service còn lại có trạng thái `Source unavailable` trong checkout này. Chưa có service nào khác đủ bằng chứng source để trở thành candidate về object storage, nên hiện có **0 candidate Phase 5**, **0 service được phân loại không có nhu cầu lưu trữ**, **8 service chưa có source**, và **0 service bị chặn**. `Product.API` có trạng thái `Deferred` vì đã là reference integration của Phase 4, không phải mục tiêu adoption mới của Phase 5.

Compose và các thư mục solution chỉ giúp lập danh mục; chúng không chứng minh workflow file, metadata, quyền truy cập hoặc nhu cầu lưu trữ của các service thiếu source. Không dùng image thay cho source.

### 2. Baseline và phạm vi khám phá

- Branch: `master`
- Commit: `bed85008cec15d6df7cb9a9c37ab642015018cb6`
- Git ban đầu: không có thay đổi staged hay unstaged trên file tracked; có một file do caller cung cấp chưa được track: `document/infrastructure/garage/06-phase-5–shared-library-adoption-by-other-microservices-Prompt.md`.
- Solution có sáu project BuildingBlocks, `Product.API`, `WebHealthStatus` và ba test project. Trong `src/Services` chỉ có `Product.API`; các build context khác trong compose không có source/project tương ứng ở checkout này.
- `src/Infrastructure/Garage` chứa cấu hình/script hạ tầng, không phải business microservice.
- `apigw.ocelot` là gateway và `webstatus` là health UI nên không tính vào chín workload microservice. Source `WebHealthStatus` có mặt; đây là health dashboard và không tìm thấy nhu cầu object storage.

Bằng chứng: [solution inventory](../../EcommerceMicroservices.slnx), [các entry service trong deployment](../../src/docker-compose.yml#L42), [project Product.API](../../src/Services/Product.API/Product.API.csproj) và [project WebHealthStatus](../../src/WebApps/WebHealthStatus/WebHealthStatus.csproj).

### 3. Ma trận tích hợp

| Microservice | Có source | Storage đang dùng | Nhu cầu nghiệp vụ thực tế | Chủ sở hữu metadata | Kiểm soát truy cập | Candidate tích hợp | Trạng thái | Bằng chứng |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Product.API | Có | Dùng `IObjectStorage` và S3 adapter cho object staging/media private; đồng thời dùng file tạm local trong thời gian ngắn để xác minh/stream. | Đã triển khai upload ảnh product, xác minh, quản lý gallery, delivery và cleanup. | Product.API sở hữu metadata ảnh/upload trong `ProductContext` (`ProductDb`). | Route admin yêu cầu catalog permission và giới hạn upload theo product; route media anonymous chỉ tìm asset của product Published và category active. | Không; đã dùng shared libraries làm reference từ Phase 4. | Deferred | [Program.cs](../../src/Services/Product.API/Program.cs#L17), [ProductContext.cs](../../src/Services/Product.API/Persistence/ProductContext.cs#L14), [ProductImageUploads.cs](../../src/Services/Product.API/Entities/ProductImageUploads.cs#L6), [admin controller](../../src/Services/Product.API/Controllers/V1/ProductImageAdminController.cs#L23), [delivery query](../../src/Services/Product.API/Repositories/ProductImageRepository.cs#L77), [file tạm xử lý ảnh](../../src/Services/Product.API/Services/V1/ProductImageUploadProcessingService.cs#L85). |
| Customer.API | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L48); thiếu `src/Services/Customer.API/` và project/build context tương ứng. |
| Basket.API | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L54); thiếu `src/Services/Basket.API/` và project/build context tương ứng. |
| Ordering.API | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L60); thiếu `src/Services/Ordering/Ordering.API/` và project/build context tương ứng. |
| Inventory.Product.API | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L66); thiếu `src/Services/Inventory/Inventory.Product.API/` và project/build context tương ứng. |
| Inventory.Grpc | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L72); thiếu `src/Services/Inventory/Inventory.Grpc/` và project/build context tương ứng. |
| Hangfire.API | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L84); thiếu `src/Services/Hangfire.API/` và project/build context tương ứng. |
| Saga.Orchestrator | Không | Chưa biết; không có source. | Chưa biết; deployment metadata không chứng minh workflow file. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose entry](../../src/docker-compose.yml#L90); thiếu `src/Saga.Orchestrator/Saga.Orchestrator/` và project/build context tương ứng. |
| Identity.API | Không | Chưa biết; không có source. | Chưa biết; image reference không chứng minh nhu cầu lưu trữ. | Chưa biết. | Chưa biết. | Chưa xác định cho tới khi có source. | Source unavailable | [Compose image entry](../../src/docker-compose.yml#L96); solution và `src` không có project source Identity.API. |

Các giá trị trạng thái dùng ở trên đúng theo danh mục: `Not discovered`, `Source unavailable`, `No storage requirement identified`, `Candidate`, `Blocked`, `Deferred`. “Chưa xác định” trong cột candidate chỉ có nghĩa là thiếu bằng chứng source để đánh giá, không phải trạng thái.

### 4. Phân tích candidate

Không có candidate Phase 5. Workflow storage duy nhất có bằng chứng source nằm ở `Product.API`; service đã tham chiếu `ObjectStorage.Abstractions` và `ObjectStorage.S3` từ phase trước, vì vậy không phải adoption candidate mới. Với tám service thiếu source, không thể xác định an toàn use case, hành vi hiện tại, metadata, quyền truy cập, cấu hình, bucket/key, test, rủi ro hoặc quyết định nghiệp vụ từ checkout này. Chưa bắt đầu thiết kế tích hợp.

### 5. Phân tích service không phải candidate

- `Customer.API`, `Basket.API`, `Ordering.API`, `Inventory.Product.API`, `Inventory.Grpc`, `Hangfire.API`, `Saga.Orchestrator`, `Identity.API`: **Source unavailable**. Tên gọi và deployment entry không chứng minh yêu cầu object storage. Không thể kết luận “không có nhu cầu” khi chưa xem source.
- `Product.API`: **Deferred** trong Phase 5 vì đã tích hợp và chỉ đóng vai trò reference.
- `WebHealthStatus`: không nằm trong số workload microservice. Source hiện có triển khai health UI; không thấy nhu cầu object storage.
- `apigw.ocelot`: gateway deployment entry, không nằm trong số microservice; source cũng không có. Không thể xác định business requirement về storage cho gateway.

### 6. Mức sẵn sàng của Product.API reference

**Đã triển khai trong source:**

- `Program.cs` đăng ký S3 adapter dùng chung bằng `AddS3ObjectStorage` và Product image services. Project Product.API tham chiếu hai project storage dùng chung, không khai báo AWS SDK package trực tiếp.
- `IObjectStorage` cung cấp upload, download, metadata, exists, delete, copy và presigned URL dạng async tổng quát, có cancellation token. `ObjectStorage.S3` sở hữu S3 client và kiểm tra cấu hình.
- Product.API sở hữu upload session, metadata ảnh, xác minh/xử lý ảnh, gallery, quyết định delivery và cleanup. `ProductContext` có `ProductImages` và `ProductImageUploads`. Luồng upload tạo session theo product và presigned staging URL; worker kiểm tra và decode bytes thực, ghi nội dung đã xác minh sang media bucket, rồi thực hiện lifecycle cleanup. Delivery chỉ đọc storage sau khi repository truy vấn thấy asset đủ điều kiện published.
- Adapter dùng cấu hình `ObjectStorage:S3`; Product media options giữ cấu hình staging/media bucket hiện có. Giá trị mặc định trong source không chứng minh bucket tồn tại ở bất kỳ environment nào.

**Bằng chứng test tự động:**

- `dotnet test --solution .\EcommerceMicroservices.slnx --verbosity minimal` chạy thành công: **491 tổng, 490 passed, 0 failed, 1 skipped**.
- Test Product.API bao gồm transaction upload session, xử lý ảnh và từ chối ảnh không hợp lệ, retry/cleanup, xác minh delivery, quyền/CORS và một số hành vi DB. Test repository sử dụng mock, SQLite hoặc in-memory; test translation/migration MySQL không chứng minh có MySQL runtime thật.
- Test shared storage kiểm tra abstraction contract, adapter, presigned URL, ánh xạ lỗi, cancellation và DI/cấu hình.

**Kiểm chứng Garage/runtime:**

- Garage S3 integration test là opt-in và đã bị **skip** vì không có cấu hình chuyên biệt `OBJECT_STORAGE_TEST_*`. Test yêu cầu isolated test bucket và từ chối dùng Product buckets.
- Trong lần chạy Gate A này không gửi request tới Garage, không xác minh runtime, production config, bucket, credential hay browser upload; không có thay đổi nào ở các mục đó. Source và mocked test không phải bằng chứng runtime.

**CORS:**

- Product.API đọc `PRODUCT_API_CORS_ALLOWED_ORIGINS` làm override; nếu không có thì dùng `ProductApiCors:AllowedOrigins`. Khi không cấu hình origin, browser CORS policy không cấp quyền cross-origin. Khi có origin, policy kiểm tra HTTP(S) chính xác và chỉ cho phép các method/header đang triển khai cùng header `ETag`.
- Middleware CORS có trong pipeline Product.API. CORS Product.API khác với CORS của staging bucket Garage; Garage dùng script local riêng, chưa được áp dụng hay kiểm chứng runtime.

**Kết luận readiness:** Product.API là reference có source và test cho service nào sau này chứng minh có nhu cầu storage. Test liên quan đã pass, nhưng Garage runtime và browser E2E chưa xác minh. Chưa thấy blocker ở source đối với việc service khác dùng lại thư viện tổng quát. Blocker trực tiếp của Phase 5 là thiếu source của tám service còn lại.

### 7. Thứ tự tích hợp đề xuất

Chưa thể đề xuất thứ tự implementation vì chưa có candidate mới với nhu cầu object storage được chứng minh từ source. Trước tiên cần khôi phục hoặc xác định branch/commit chứa source cho tám service thiếu, rồi thực hiện lại Gate A trên các service đó. Nếu phát hiện candidate và Gate A được duyệt, thiết kế từng candidate riêng ở Gate B. Không suy ra ưu tiên hoặc workflow từ tên service hay container image.

### 8. Checklist phê duyệt và quyết định còn mở

Hiện không có candidate để duyệt Gate B. Trước khi có thể tạo thiết kế riêng cho service, cần quyết định:

1. Branch/commit hoặc source package nào là nguồn chuẩn cho tám service thiếu, hoặc xác nhận chúng chủ ý nằm ngoài checkout/phạm vi hiện tại.
2. Có tiếp tục Gate A sau khi source được cung cấp hay không. Mỗi service vẫn cần đánh giá độc lập từ source và test của nó.

Không đề xuất bucket name hoặc credential cho service tương lai. Báo cáo discovery này không yêu cầu và không hàm ý quyết định hạ tầng hay API nghiệp vụ.
