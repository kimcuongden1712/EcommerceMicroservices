# Master Roadmap / Task Board

26 open; 1 in-progress; 0 agent review; 1 done. Scaffold presence never grants completion. Every dependency must be done before starting; explicit task edges are authoritative over phase order.

- Phase 1: Foundation
- Phase 2: Domain and database
- Phase 3: Persistence infrastructure
- Phase 4: Identity and OAuth
- Phase 5: Features and browser flows
- Phase 6: Composition and integration

| Task ID | Name | Phase | Depends on | Status |
|---|---|---|---|---|
| [T01](../phases/phase-1/T01.en.md) | Solution and project boundaries | 1 | None | done |
| [T02](../phases/phase-1/T02.en.md) | SDK, packages and naming baseline | 1 | T01 | in-progress |
| [T03](../phases/phase-1/T03.en.md) | Configuration and local environment | 1 | T02 | open |
| [T04](../phases/phase-2/T04.en.md) | Domain primitives and result contracts | 2 | T02 | open |
| [T05](../phases/phase-2/T05.en.md) | User, Permission and transport models | 2 | T04 | open |
| [T06](../phases/phase-2/T06.en.md) | Identity context and schema mapping | 2 | T03, T05 | open |
| [T07](../phases/phase-2/T07.en.md) | Identity migrations | 2 | T06 | open |
| [T08](../phases/phase-3/T08.en.md) | Repository and Unit of Work | 3 | T06 | open |
| [T09](../phases/phase-3/T09.en.md) | Permission stored procedures and TVP | 3 | T07 | open |
| [T10](../phases/phase-3/T10.en.md) | ASP.NET Identity and custom UserStore | 3 | T07, T08 | open |
| [T11](../phases/phase-3/T11.en.md) | Permission repository and mapping | 3 | T08, T09, T10 | open |
| [T12](../phases/phase-4/T12.en.md) | OAuth resources and clients | 4 | T03, T10 | open |
| [T13](../phases/phase-4/T13.en.md) | Duende persisted stores and migrations | 4 | T07, T12 | open |
| [T14](../phases/phase-4/T14.en.md) | Configuration and user seeding | 4 | T11, T13 | open |
| [T15](../phases/phase-4/T15.en.md) | Profile claims and active user | 4 | T11, T14 | open |
| [T16](../phases/phase-4/T16.en.md) | Local API Bearer authentication | 4 | T15 | open |
| [T17](../phases/phase-5/T17.en.md) | Razor shell and local login | 5 | T14, T16 | open |
| [T18](../phases/phase-5/T18.en.md) | Logout, redirects and error pages | 5 | T17 | open |
| [T19](../phases/phase-5/T19.en.md) | Consent and grant management | 5 | T17, T18 | open |
| [T20](../phases/phase-5/T20.en.md) | Protected Account endpoint | 5 | T16 | open |
| [T21](../phases/phase-5/T21.en.md) | Protected Permission endpoints | 5 | T11, T16 | open |
| [T22](../phases/phase-5/T22.en.md) | SMTP transport service | 5 | T03 | open |
| [T23](../phases/phase-5/T23.en.md) | Advanced template feature boundaries | 5 | T19 | open |
| [T24](../phases/phase-6/T24.en.md) | Composition root and error pipeline | 6 | T18, T20, T21, T22, T23 | open |
| [T25](../phases/phase-6/T25.en.md) | Swagger, health and observability | 6 | T24 | open |
| [T26](../phases/phase-6/T26.en.md) | Container packaging and persistent state | 6 | T25 | open |
| [T27](../phases/phase-6/T27.en.md) | Gateway and Product integration contract | 6 | T15, T25, T26 | open |
| [T28](../phases/phase-6/T28.en.md) | Regression and rebuild walkthrough | 6 | T01, T02, T03, T04, T05, T06, T07, T08, T09, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27 | open |

Start with T01. Independent ready branches may be studied in either order. T28 depends on all prior tasks.

2026-12-07: [Scoped identity test audit](identity-test-audit-2026-12-07.en.md): 28/28 tests pass; roadmap statuses and totals are unchanged. This does not accept T14 or start tasks with unmet dependencies.
