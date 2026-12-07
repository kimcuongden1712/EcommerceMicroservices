# Task workflow and review protocol

`open -> in-progress -> agent review -> done`

1. Start only after user selection and all dependencies done. Set in-progress in both specifications and both boards; teach goals, contracts and incremental reasoning while the learner implements.
2. On a review request, set agent review in both languages and boards. Read actual learner files and exact original Reference Files; compare behavior/contracts, not identical text. Respect documented framework/name adaptations.
3. Check every DoD with executed commands/tests/observed requests. Record evidence and blockers, never invented passes. Review adjacent regressions.
4. Fill bilingual Agent Review Notes with date, reviewed files, source comparison, severity/file-line findings, score /10 with reasons, DoD evidence, version deviations, remaining work and verdict. Scoring: contracts 3; correctness/negative cases 3; boundaries 2; evidence/explanation 2. A high score cannot override failed criteria.
5. Mark done only after review passes and every DoD has reproducible passing evidence. If changes are needed, record verdict and return to in-progress; re-review after resubmission. Blocked/unexecuted checks prevent done.
6. Reopen done only with a recorded reason and dependent-impact review. Update board totals and both languages. Initial review notes stay empty.

## Two-way sync

Every Markdown file under documents/ must have a same-directory .en.md/.vi.md counterpart. Neither language is subordinate. Immediately update both files, both task-board rows, dependencies, completion checks and review notes in the same change. Preserve IDs, status tokens, paths, commands and protocol identifiers. Check semantic equivalence, not word count. If interrupted, report and repair incomplete synchronization before further task work. This is an agent maintenance protocol, not an installed background sync service.
