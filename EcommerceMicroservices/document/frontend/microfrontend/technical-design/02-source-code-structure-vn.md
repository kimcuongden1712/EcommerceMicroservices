# Cấu trúc source code

## Workspace

Dùng Nx workspace ở frontend/. Mỗi application, remote và shared package có thể build/test độc lập. Pin package version và output generator trong Phase 01 sau khi kiểm tra tương thích.

    frontend/
      apps/
        shop-shell/
        admin-shell/
      remotes/
        catalog/
        account/
        basket/
        checkout/
        orders/
        catalog-admin/
        inventory-admin/
        order-operations/
      packages/
        ui/
        design-tokens/
        auth/
        api-client/
        contracts/
        observability/
        feature-flags/

## Gateway project

Gateway nằm ngoài Nx workspace tại src/ApiGateways/OcelotApiGw/, đúng path Compose đang tham chiếu. Source hiện chưa có; kiểm tra source chuẩn trước khi bổ sung. Không tạo project BFF/ExperienceApis trong phạm vi hiện hành. BFF Deferred theo ADR-MFE-009.
## Ứng dụng Shell

Mỗi shell có bootstrap, route, layout, global style, runtime config, error/loading boundary và test cấp ứng dụng. Shop định tuyến trang product công khai và hành trình Buyer. Admin định tuyến tác vụ vận hành và yêu cầu session đã xác thực, được cấp quyền. Shell chỉ dùng public package entry point và remote interface đã khai báo.

## Feature module

Tổ chức theo khả năng người dùng nhìn thấy:

    src/
      routes/
      pages/
      components/
      api/
      model/
      state/
      hooks/
      tests/
      index.ts

Thư mục api chứa service API adapter qua Ocelot và DTO mapping thuộc feature, không gọi origin service nội bộ; đọc nhiều public service vẫn phải qua Ocelot. Model chứa type và validation cục bộ. State thuộc feature sở hữu trừ session/navigation do shell sở hữu. index.ts xuất module interface được hỗ trợ. Tránh import internal path của feature khác.

## Shared package

- ui: presentation component tái sử dụng, hỗ trợ accessibility; không gọi API domain.
- design-tokens: màu, typography, spacing và responsive token.
- auth: interface session và tích hợp shell; không chứa provider secret.
- api-client: fetch cùng origin, correlation, cancellation, ProblemDetails và retry policy.
- contracts: frontend contract type và event name có version dùng chung giữa module frontend.
- observability: adapter ghi nhận lỗi frontend, hiệu năng và trace context.
- feature-flags: truy cập flag có type với mặc định an toàn.

Không đưa backend entity, database model hoặc internal service DTO vào shared frontend package. Không chia sẻ state bằng cách truy cập store của MFE khác. Dùng event surface nhỏ có type cho thông báo UI liên module.