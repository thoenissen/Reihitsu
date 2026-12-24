# Lead — partial-member-documentation, merge of `main` after publishing

- Issue: thoenissen/Reihitsu#1711; PR: thoenissen/Reihitsu#2458 (published, CI green on 488090c9)
- Branch: `claude/issue-1711-partial-member-documentation`
- Lane: behavior-change. Audited SHA: 6778bf26
- The maintainer asked in the chat to fix the merge conflicts with `main` (e810b121).

## State

`main` conflicts in RH8101.md, requirement-ids.txt, shared/diagnostics.md, and shared/element-documentation.md, all through thoenissen/Reihitsu#2463. No code conflicts.

## Decisions taken

| # | Question | Decision | Why | Why nothing visible is in question |
|---|---|---|---|---|
| 1 | Both sides added SHARED-DOC-020 | The run's requirement becomes SHARED-DOC-022 everywhere; `main` keeps SHARED-DOC-020 and SHARED-DOC-021 | `main`'s IDs are published, the run's is not | IDs only |

The maintainer's answers of the run are in the change doc `sdd/changes/2026-12/partial-member-part-documentation.md`, section `Decisions`.

## Next step

1. Spec author (`01`): conflicts, the ID in specs and change doc, merge commit.
2. Test implementer (`02`): the ID in the run's test tags and comments.
3. Cleaner (`03`): the ID in the run's production comments, format, Release build.
4. Spec checker (`04`), then the auditor or CI by `squad/lead.md` section 6, then the validator, then publish again.
