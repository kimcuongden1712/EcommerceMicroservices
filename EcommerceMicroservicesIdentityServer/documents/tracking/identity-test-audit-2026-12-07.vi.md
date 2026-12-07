# Rà soát test seed Identity và claims — 2026-12-07

[English](identity-test-audit-2026-12-07.en.md)

## Phạm vi và mốc đối chiếu

Người dùng cho phép viết test và bỏ qua No-Full-Code Rule cho yêu cầu này. Toàn bộ thư mục đích đang untracked trong Git của workspace, nên không có diff trước/sau đáng tin cậy để tách lần sửa gần nhất. Phạm vi dựa trên các tab SeedUserData.cs, TestUsers.cs và dependency trực tiếp. Không sửa hoặc chạy test commerce/gateway. Identity Server chưa có project test; dùng phong cách xUnit v3/Moq từ Product.API.Tests bên cạnh.

Các file đích đã đọc: Persistence/SeedUserData.cs, Persistence/IdentitySeed.cs, Program.cs, Common/PermissionHelper.cs, Pages/TestUsers.cs, Extensions/EcommerceUserStore.cs, Extensions/IdentityProfileService.cs, Extensions/ServiceExtensions.cs, Extensions/HostingExtensions.cs, identity context, ánh xạ entity, constants và repository interfaces trong Infrastructure. Đường dẫn thiếu tên project thuộc src/EcommerceMicroservices.IDP; các file infrastructure thuộc src/EcommerceMicroservices.IDP.Infrastructure.

Luồng ảnh hưởng: migration khi khởi động -> seed administrator -> role/claims -> danh mục quyền -> tra role ID -> profile claims. Không sửa source endpoint. Endpoint account/permission và cấp token sử dụng gián tiếp dữ liệu identity/quyền này; chưa kiểm tra HTTP/OIDC thực tế.

## Đối chiếu nguồn và điều chỉnh

Đã đọc nguồn tại D:/2.Git/tedu-microserivces.idp/src/TeduMicroservices.IDP: Persistence/SeedUserData.cs, Common/PermissionHelper.cs, Extensions/TeduUserStore.cs, Extensions/IdentityProfileService.cs và Pages/TestUsers.cs. Thư mục tham chiếu tương đối trong workspace theo tài liệu không tồn tại; chỉ đọc nguồn bên ngoài này. Seed hiện nhận IServiceProvider và tạo application scope thay vì tạo root provider khác. Tra role vẫn trả ID. Callback profile thêm tham số CancellationToken cho Duende 8; implementation hiện chưa dùng token này. TestUsers hiện có hai user mẫu và address JSON có kiểu, nhưng AddTestUsers vẫn bị comment. Đây là dữ liệu template, chưa chứng minh luồng đăng nhập đang hoạt động.

Đích net10.0/Duende 8.0.11 đã biên dịch và chạy bằng SDK 10.0.404. Kết quả xác minh tương thích cho những nhánh được test, chưa chứng minh toàn bộ tương thích production/OIDC với nguồn net8/Duende 7.

## File mới và phạm vi test

Trong test/EcommerceMicroservices.IDP.Tests:

- PermissionHelperTests.cs: định dạng quyền gồm null/rỗng (hành vi join hiện tại), tám quyền duy nhất và collection độc lập.
- TestUsersTests.cs: subject GUID khác nhau, claim Boolean/JSON có kiểu, hai user và collection template độc lập.
- SeedUserDataTests.cs: IdentityResult thất bại ở create/role/claims, dừng bước tiếp theo và thiếu đăng ký dependency.
- SeedUserDataIntegrationTests.cs: chạy lặp giữ nguyên user ID/password hash, claims chính xác, quan hệ role/quyền; giữ profile đã sửa; seed lại khi chưa có quyền; lỗi validation password; lỗi database/query; từ chối quyền trùng bằng unique index; quyền thuộc role khác.
- EcommerceUserStoreIntegrationTests.cs: role ID, không có role, tách membership của user khác và cancellation.
- IdentityProfileServiceTests.cs: factory claims, thông tin identity, chuỗi role ID, JSON quyền, collection rỗng, thiếu user, lỗi repository và trạng thái active/inactive.
- IdentityDatabaseFixture.cs: database SQLite trong bộ nhớ riêng từng test với Identity manager, EF store, index và quan hệ thật.

Đã thêm project test vào EcommerceMicroservicesIdentityServer.slnx và chọn Microsoft.Testing.Platform trong global.json, đáp ứng runner xUnit v3 hiện có trên .NET 10. Không sửa source ứng dụng hoặc nguồn tham chiếu.

Điều chỉnh riêng fixture SQLite: ánh xạ IdentityRoleClaim.Id thành INTEGER trong subclass test vì production khai báo khóa số tự sinh này là varchar(50), SQLite không hỗ trợ AUTOINCREMENT cho kiểu đó. Fixture gọi cấu hình model production trước, giữ nguyên key/index/quan hệ. Sử dụng EnsureCreated, không dùng migration production. Fixture không dùng credential, signing key, cấu hình ứng dụng hoặc database bên ngoài.

## Bằng chứng xác minh đã chạy

- dotnet build --no-restore -v minimal ban đầu: pass với output cache; lần build tăng dần đó báo 0 lỗi, 0 cảnh báo.
- Restore trong sandbox thất bại với NuGet.ConfigurationDefaults / path1. Chạy ngoài sandbox đã restore project test mới thành công. Không sửa cấu hình máy hoặc Git global.
- Lần chạy suite thực tế đầu tiên: 19 pass, 7 fail do ánh xạ SQLite AUTOINCREMENT; điều chỉnh fixture nêu trên đã xử lý lỗi này.
- Lệnh cuối, chạy tại thư mục đích: dotnet test --solution EcommerceMicroservicesIdentityServer.slnx --no-restore --verbosity minimal.
- Kết quả cuối: tổng 28, pass 28, fail 0, skip 0; exit code 0; thời gian được báo 4s 924ms. Cả bốn project được build trong lệnh này. Lần biên dịch đầy đủ trước đó có cảnh báo nullability sẵn có trong ứng dụng; test pass không có nghĩa source hết cảnh báo.
- Mọi Markdown trong documents đều có cặp .en.md/.vi.md; hai báo cáo và ghi chú trên hai board được cập nhật cùng nhau.

## Phát hiện, việc cần sửa và kết luận

Các phát hiện dựa trên đọc code; suite pass chưa chứng minh phục hồi từ mọi trạng thái khởi động thất bại dở dang.

| Mức độ | File:line | Phát hiện / việc cần làm |
|---|---|---|
| High | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:29 | User đã tồn tại bị bỏ qua sửa role và claims. Lỗi sau CreateAsync có thể khiến tài khoản thiếu dữ liệu mãi khi chạy lại. Cần định nghĩa reconciliation và thêm test phục hồi trước khi chấp nhận T14. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:68 | Seed-if-empty bỏ qua quyền còn thiếu khi administrator đã có bất kỳ quyền nào. Cần định nghĩa đối soát danh mục và test danh mục chưa đầy đủ. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:55 | AddClaimsAsync bị chặn đồng bộ bằng Result; đổi sang await và xác minh exception bất đồng bộ từ dependency khi sửa behavior production. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:17 | Credential administrator cố định trong source. T14 yêu cầu credential local riêng tư; chuyển sang cấu hình riêng tường minh trước khi chấp nhận task. Không chép giá trị credential vào báo cáo hoặc test. |

Điểm rà soát source trong phạm vi: 7/10 — contracts 3/3 (giữ contract nguồn, giải thích điều chỉnh phiên bản), correctness/negative cases 1/3 (thiếu phục hồi seed dở dang), boundaries 2/2 (bảo toàn nguồn tham chiếu và source bên cạnh), evidence/explanation 1/2 (test tự động pass; chưa chạy migration SQL Server, stored procedure và HTTP/OIDC). Điểm số không thay thế DoD chưa đạt.

Kết luận: phần bảo trì test tự động pass; chưa chấp nhận T14 done. Board hiện chỉ có T01 done và T02 in-progress, nên dependency chưa cho phép chính thức bắt đầu/review T10/T14/T15. Lần rà soát này không bắt đầu, mở lại hoặc hoàn tất task roadmap nào; giữ nguyên phần review ban đầu của task. Bằng chứng cần bổ sung gồm migration SQL Server trước seed và khởi động hai lần, đọc quyền qua stored procedure đúng, phục hồi lỗi dở dang và authentication/claims đầu cuối.
