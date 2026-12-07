# Master Roadmap / Task Board

26 open; 1 in-progress; 0 agent review; 1 done. Có scaffold không đồng nghĩa hoàn thành. Mọi phụ thuộc phải done trước khi bắt đầu; phụ thuộc task cụ thể quyết định thứ tự hơn số phase.

- Phase 1: Nền tảng
- Phase 2: Domain và Database
- Phase 3: Hạ tầng Persistence
- Phase 4: Identity và OAuth
- Phase 5: Tính năng và luồng Browser
- Phase 6: Ghép nối và tích hợp

| Task ID | Tên Task | Phase | Phụ thuộc | Status |
|---|---|---|---|---|
| [T01](../phases/phase-1/T01.vi.md) | Solution và ranh giới Project | 1 | None | done |
| [T02](../phases/phase-1/T02.vi.md) | Baseline SDK, package và quy ước tên | 1 | T01 | in-progress |
| [T03](../phases/phase-1/T03.vi.md) | Cấu hình và môi trường local | 1 | T02 | open |
| [T04](../phases/phase-2/T04.vi.md) | Domain Primitive và hợp đồng Result | 2 | T02 | open |
| [T05](../phases/phase-2/T05.vi.md) | User, Permission và mô hình truyền dữ liệu | 2 | T04 | open |
| [T06](../phases/phase-2/T06.vi.md) | Identity Context và ánh xạ Schema | 2 | T03, T05 | open |
| [T07](../phases/phase-2/T07.vi.md) | Migration Identity | 2 | T06 | open |
| [T08](../phases/phase-3/T08.vi.md) | Repository và Unit of Work | 3 | T06 | open |
| [T09](../phases/phase-3/T09.vi.md) | Stored Procedure và TVP Permission | 3 | T07 | open |
| [T10](../phases/phase-3/T10.vi.md) | ASP.NET Identity và UserStore tùy chỉnh | 3 | T07, T08 | open |
| [T11](../phases/phase-3/T11.vi.md) | Permission Repository và Mapping | 3 | T08, T09, T10 | open |
| [T12](../phases/phase-4/T12.vi.md) | OAuth Resource và Client | 4 | T03, T10 | open |
| [T13](../phases/phase-4/T13.vi.md) | Persisted Store và Migration Duende | 4 | T07, T12 | open |
| [T14](../phases/phase-4/T14.vi.md) | Seed Configuration và User | 4 | T11, T13 | open |
| [T15](../phases/phase-4/T15.vi.md) | Profile Claim và User hoạt động | 4 | T11, T14 | open |
| [T16](../phases/phase-4/T16.vi.md) | Xác thực Local API Bearer | 4 | T15 | open |
| [T17](../phases/phase-5/T17.vi.md) | Razor Shell và Local Login | 5 | T14, T16 | open |
| [T18](../phases/phase-5/T18.vi.md) | Logout, Redirect và trang lỗi | 5 | T17 | open |
| [T19](../phases/phase-5/T19.vi.md) | Consent và quản lý Grant | 5 | T17, T18 | open |
| [T20](../phases/phase-5/T20.vi.md) | Endpoint Account được bảo vệ | 5 | T16 | open |
| [T21](../phases/phase-5/T21.vi.md) | Endpoint Permission được bảo vệ | 5 | T11, T16 | open |
| [T22](../phases/phase-5/T22.vi.md) | Dịch vụ truyền SMTP | 5 | T03 | open |
| [T23](../phases/phase-5/T23.vi.md) | Ranh giới tính năng Template nâng cao | 5 | T19 | open |
| [T24](../phases/phase-6/T24.vi.md) | Composition Root và pipeline lỗi | 6 | T18, T20, T21, T22, T23 | open |
| [T25](../phases/phase-6/T25.vi.md) | Swagger, Health và Observability | 6 | T24 | open |
| [T26](../phases/phase-6/T26.vi.md) | Đóng gói Container và lưu trạng thái | 6 | T25 | open |
| [T27](../phases/phase-6/T27.vi.md) | Hợp đồng tích hợp Gateway và Product | 6 | T15, T25, T26 | open |
| [T28](../phases/phase-6/T28.vi.md) | Hồi quy và thuyết minh Rebuild | 6 | T01, T02, T03, T04, T05, T06, T07, T08, T09, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27 | open |

Bắt đầu với T01. Các nhánh độc lập đã đủ điều kiện có thể học theo thứ tự tùy chọn. T28 phụ thuộc mọi task trước.

2026-12-07: [Rà soát test Identity trong phạm vi](identity-test-audit-2026-12-07.vi.md): 28/28 test pass; giữ nguyên trạng thái và tổng số task trên roadmap. Kết quả này không chấp nhận T14 hoặc bắt đầu task chưa đủ dependency.
