# Architecture & Dependency Overview

Source là identity provider phân tầng theo module, không phải mỗi project là một microservice. Domain primitive/entity/EF/repository cùng nằm trong Infrastructure. Host là composition root; Presentation chứa API controller. TeduIdentityContext nằm vật lý trong Infrastructure dù namespace là TeduMicroservices.IDP.Persistence.

```text
Compile-time: A -> B means A references B
IDP Host -> Presentation -> Infrastructure
IDP Host ----------------> Infrastructure (composition; possibly transitive)
Infrastructure -X-> Host / Presentation

Runtime
Browser/API client -> IDP Host -> Controllers -> Repositories -> SQL Server
                          |                         ^
                          v                         |
                    Duende + Identity --------------+
                    ConfigurationDbContext
                    PersistedGrantDbContext
                    Application IdentityDbContext<User>

Gateway/Product -- token validation contract --> IDP
(no compile-time project reference required)
```

## Tech stack

| Component | Reference declarations | Target declarations |
|---|---|---|
| C# / ASP.NET Core | net8.0; MVC; Razor Pages | net10.0; Razor template |
| Duende IdentityServer | 7.0.8 | 8.0.11 |
| EF Core / Identity | 8.0.10; SQL Server | 10.0.15 |
| AutoMapper | 13.0.1 | 17.0.0 |
| Persistence | EF Core + Dapper | Package scaffold |
| Observability | Serilog; Elasticsearch; SQL health; Swagger | Partial extensions |
| Deployment | Docker Compose; SQL Server 2022 image | No Docker files inventoried |

Đây là khai báo quan sát từ file, không phải khẳng định phiên bản mới nhất/tương thích. SDK cài đặt: 10.0.201. global.json source yêu cầu SDK 7.0.0 với latestMajor roll-forward trong khi project target net8.0. T02 phải giải quyết baseline bằng bằng chứng restore/build.

## Pattern và luồng dữ liệu

- Repository + Unit of Work kết hợp đọc/ghi EF và stored procedure Dapper. RepositoryManager cung cấp truy cập quyền.
- Host ghép Dependency Injection; AutoMapper ánh xạ read model quyền.
- ASP.NET Identity quản lý user/cookie/role; Duende quản lý resource/client/grant OAuth/OIDC.
- Custom UserStore trả role ID. ProfileService đi theo user -> role ID -> quyền -> claim.
- Config -> seed configuration -> SQL configuration store. Entity model -> migration -> seed role -> seed user/quyền. Cài procedure là bước riêng.

## Hiện trạng Target và khoảng trống tích hợp

Baseline khi tạo tài liệu (2026-12-01): có Host và Infrastructure mới khai báo package, chưa có Presentation. Review T01 sau đó trong ngày 2026-12-01 xác nhận đủ ba project, tham chiếu không vòng và file domain/persistence trong Infrastructure (chưa đánh giá hoàn tất chức năng). Review lại T01 ngày 2026-12-02 đã build toàn solution thành công với --no-restore (0 error, 4 warning); T01 đã done. Restore mới vẫn lỗi path1 đã ghi nhận, là vấn đề kiểm chứng rõ ràng của T02. Chưa xác nhận runtime hoặc khả năng tái tạo trên môi trường sạch. HostingExtensions dùng in-memory store/TestUsers. ServiceExtensions còn comment phần đăng ký Identity bền vững và chuỗi migration assembly Tedu. Config dùng ecommerce_microservices_*, extension còn tedu_microservices_*, handler template chờ api. Có file chưa phải bằng chứng authentication hoàn tất.

Gateway/Product bên cạnh hiện phát/kiểm JWT đối xứng local; Swagger dùng scope microservices_*. Không khẳng định tự tích hợp Duende. T27 ghi hợp đồng chuyển đổi và bằng chứng chạy; sửa project bên cạnh cần được cho phép phạm vi rõ.

Review ngữ nghĩa role ID, override khóa Identity, serialize nguyên user, sửa role chỉ cần Bearer, thứ tự toán tử điều kiện lỗi, tạo provider lúc seed, secret mẫu/developer key và trang nâng cao chưa cấu hình. Ghi cải tiến có chủ đích thay vì lặp lỗi. Không chép secret/key ký.

## Two-way sync

Mọi file Markdown trong documents/ phải có bản .en.md/.vi.md cùng thư mục. Không ngôn ngữ nào phụ thuộc bản còn lại. Cập nhật ngay cả hai file, hai dòng task board, phụ thuộc, tiêu chí hoàn thành và ghi chú review trong cùng lần thay đổi. Giữ nguyên mã, token trạng thái, đường dẫn, lệnh, định danh giao thức. Kiểm tra tương đương ý nghĩa, không so số từ. Nếu gián đoạn, báo và sửa phần chưa đồng bộ trước khi làm tiếp. Đây là quy trình bảo trì của agent, không phải dịch vụ đồng bộ nền đã cài đặt.
