# Phát triển frontend

Đọc [baseline đã duyệt](../document/frontend/microfrontend/README-vn.md) và prompt phase hiện tại trước khi sửa code. Phase 01 ở Review: Catalog hoạt động qua Ocelot sau sửa lỗi theo CR-MFE-P01-001 đã duyệt; chờ người dùng nghiệm thu phase. Chưa triển khai BFF, luồng đăng nhập hoặc runtime remote.

## Toolchain và lệnh chạy

Node 22.22.0 / npm 10.9.4; phiên bản chính xác nằm trong package.json và package-lock.json. Nx 24 chạy các target Webpack 5 native. Module Federation chia sẻ React singleton; remotes/exposes để trống đến Phase 07. Feature ban đầu được ghép từ public entry point khi build.

Trong frontend/:

```powershell
npm ci
npm run shop       # http://127.0.0.1:4200
npm run admin      # http://127.0.0.1:4201
npx nx build shop-shell
npx nx build admin-shell
npm run check     # format, boundaries, TypeScript, test, build mười project
npm run check:baseline # mã/trạng thái hai ngôn ngữ và link tài liệu local
npx playwright install chromium
npx playwright test
npm audit
npm run test:gateway # downstream giả lập; cần build gateway trước
npm run verify:product # Product thật
npm run test:product # regression MySQL/Garage/Ocelot thật
```

Mỗi shell đọc public/runtime-config.json riêng, chỉ chứa tên ứng dụng và release; tuyệt đối không chứa secret hoặc origin service. File JSON cũng được đưa vào artifact production. Khi phục vụ artifact production phải cấu hình SPA fallback, CSP/security header và /api cùng origin đi qua Ocelot. Deploy production ngoài phạm vi phase này.

Dev server proxy /api đến localhost:6020 (Ocelot), không gọi trực tiếp Product.API. Shop ghép Catalog qua public interface; adapter thuộc feature gọi Product. Shop/Admin có entry point, route/layout, loading, xử lý lỗi cấu hình/retry và skip link bàn phím riêng. Admin chưa có thao tác vận hành trước khi Identity được duyệt.

## Project và ranh giới

apps/ chứa shell; packages/ chứa bảy thư viện chung. Catalog và feature tương lai nằm trong remotes/, có public interface src/index.ts. Kiểm tra boundary bằng AST TypeScript áp dụng cho import, export, dynamic import và require: cấm relative import xuyên project, import nội bộ, shared phụ thuộc feature và import chéo feature. Shared contracts chỉ chứa kiểu giao thức frontend, không chứa entity backend hoặc DTO Product. Nx nhận diện và build độc lập từng project. Ignore NuGet ở root được override rõ ràng cho source package frontend.

API client đọc anonymous cùng origin, hỗ trợ hủy request và correlation ID, giữ ProblemDetails, không tự động retry. Feature sở hữu UX retry. Observability hiện có adapter performance chỉ nhận dữ liệu đã giới hạn; chưa cấu hình hệ thống telemetry bên ngoài. Auth và flags chỉ là nền tảng anonymous/tắt tính năng, chưa triển khai các feature đang Deferred.

## Gateway local

Khi Product.API truy cập được tại localhost:6002, chạy từ root repository:

```powershell
dotnet run --project src/ApiGateways/OcelotApiGw --urls http://127.0.0.1:6020
```

Hoặc khi product.api nối mạng ecommerce_microservices:

```powershell
docker compose -f src/docker-compose.frontend.yml up -d --build
```

Compose tùy chọn chỉ khởi động gateway, không khởi động service còn thiếu hoặc đổi Garage CORS. Product:Origin là cấu hình tin cậy phía gateway (environment Product__Origin), không phải cấu hình client. /health/live kiểm tra gateway sống; /health/ready chỉ probe categories, không chứng minh mọi route Product hoạt động.

Chỉ GET categories, danh sách, chi tiết với một segment và media với một segment được forward. Internal, Admin, Swagger, service khác và mutation trả 404 tại edge. Media giữ contract GUID một segment ban đầu.

Xem [bằng chứng Phase 01](../document/frontend/microfrontend/implementation-roadmap/02-phase-01-evidence-vn.md) về kết quả, discrepancy đã giải quyết và gate nghiệm thu phase.

## Media mẫu Development

Từ src/, dùng environment server đã provision và không in secret:

```powershell
docker compose --env-file Infrastructure/Garage/.env.product-api-local -f docker-compose.yml -f docker-compose.override.yml -f docker-compose.sample-media.yml up -d --build --no-deps product.api
```

Khởi động MySQL/Garage hiện có trước. Override Development tường minh provision 30 object PNG minh họa bằng key GUID-N xác định và metadata khớp; chạy lại bỏ qua object khớp, giữ primary image không liên quan. Đặt AWS_REQUEST_CHECKSUM_CALCULATION=WHEN_REQUIRED để SDK PUT có chữ ký tương thích Garage, không đổi shared adapter hoặc bucket policy. Không dùng với dữ liệu production. UI ghi rõ ảnh mẫu minh họa. Test browser Catalog đầy đủ cần stack local này; CI chỉ chạy nền tảng shell đến khi cấu hình dependency cô lập tương đương. Filter lưu trên URL, page size 12, sort theo Product v1 (newest/priceAsc/priceDesc). Availability chưa xác định; không có thao tác cart/checkout.
