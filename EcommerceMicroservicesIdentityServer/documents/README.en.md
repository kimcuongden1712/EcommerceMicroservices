# Identity Server rebuild learning roadmap

[vi](README.vi.md)

Snapshot: 2026-12-01. Original commit: `c568123cb5e0c73906c2c1c8e041f4134a484c5b`.

Scope: rebuild tedu-microserivces.idp into EcommerceMicroservicesIdentityServer. The sibling commerce solution is integration context, not a request to rebuild its catalog/frontend/storage. Existing target work is preserved. Every task starts open even when scaffold files exist; completion requires review.

- [Architecture](architecture/overview.en.md)
- [Source inventory](architecture/source-inventory.en.md)
- [Master roadmap](tracking/master-roadmap.en.md)
- [Workflow](tracking/workflow.en.md)
- [T01](phases/phase-1/T01.en.md)

## Bilingual maintenance

Every Markdown file under documents/ must have a same-directory .en.md/.vi.md counterpart. Neither language is subordinate. Immediately update both files, both task-board rows, dependencies, completion checks and review notes in the same change. Preserve IDs, status tokens, paths, commands and protocol identifiers. Check semantic equivalence, not word count. If interrupted, report and repair incomplete synchronization before further task work. This is an agent maintenance protocol, not an installed background sync service.

These are specifications and thinking prompts, never a complete solution. Roadmap generation has not verified application build, database migrations or runtime features.
