# Bảo mật và xác thực

## Điều kiện xác thực — ADR-MFE-010 Deferred
Kiến trúc không có BFF hoặc session BFF phía server. Phase 01 chỉ công khai catalog anonymous. Admin shell là foundation, chưa có API đặc quyền được công khai.
Giữ định hướng OIDC Authorization Code + PKCE. Trước Phase 02, xác minh Identity hỗ trợ và duyệt public-client registration, issuer/audience, redirect/logout URL, cách lấy/lưu/gia hạn/hết hạn token cùng mô hình validation gateway/API. Không đặt client secret trong React hoặc giả định khả năng refresh token/cookie session.
Không lưu access/refresh token trong localStorage/sessionStorage hoặc log credential. Vòng đời xác thực client cụ thể là điều kiện cho tính năng có quyền, không phải phần triển khai tự nghĩ trong Phase 01.

## Authorization
API sở hữu kiểm tra quyền resource trên mọi request. Ẩn/hiện quyền frontend chỉ là UX. Product Admin dùng permission CatalogAdmin của Product.API và cần luồng danh tính đã xác minh trước tích hợp.
Ocelot chỉ allowlist public GET route Phase 01. Không thêm wildcard service proxy hoặc công khai /internal. Validation tại gateway khi được bổ sung chỉ hỗ trợ, không thay quyền tại service.
MFA Admin vẫn là yêu cầu PRD, phải xác minh với provider trước production.

## Bảo vệ browser
Dùng HTTPS, CSP hạn chế, redirect validation và runtime config không chứa secret. Cơ chế chống CSRF phụ thuộc phương thức auth được duyệt trước Phase 02; không quy định mutation cookie BFF không tồn tại. Cookie Identity provider khác với session BFF ứng dụng.

## CORS và media
Browser cùng origin gọi qua Ocelot. Cross-origin cần origin chính xác được duyệt tại edge browser truy cập. CORS mặc định rỗng của Product.API không chặn request gateway server-to-server. Garage staging cần duyệt CORS exact-origin riêng cho PUT trực tiếp sau này. Không gửi credential Garage tới browser hoặc log presigned query string.

## Xác minh
Phase 01 kiểm tra public route allowlist, từ chối internal/Admin route, CSP/config và che secret. Phase 02 phải kiểm chứng login/logout, token expiry/renewal, ownership, thiếu permission, redirect và kiểm soát CSRF phù hợp trước khi nghiệm thu tính năng đặc quyền.
