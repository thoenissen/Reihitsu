# Run: type-orderby-joins — merge of `origin/main` after publishing

Issues thoenissen/Reihitsu#2105 and thoenissen/Reihitsu#2106; pull request thoenissen/Reihitsu#2402; lane behavior-change. The audited and validated state is 44d49cb; every check that finished on its final commit 35aba5e was green.

`origin/main` at cbf45cd conflicts with the branch in `sdd/formatter-architecture.md`, `sdd/specs/analyzer/RH5403.md`, and `sdd/specs/formatter/pipeline.md`. It also took the requirement IDs FMT-BREAK-073 and FMT-BREAK-074 for other requirements.

## Decisions taken

| # | Question | Decision | Why |
|---|---|---|---|
| 18 | The IDs both sides added | The branch's requirements get the next free IDs; `main`'s keep theirs | `main`'s are shipped, the branch's are not yet |
| 19 | Who renames them | One agent, as one mechanical substitution over documents, test attributes, and comments, on the branch before the merge | before the merge, every occurrence on the branch is the branch's own; no code or assertion changes |
| 20 | Checks after the merge | Spec checker on the renamed and merged text, Release build and focused tests of both sides locally, the full test run in CI; no second audit | the only shared code file differs in a comment, and the two changes lay out different constructs |

## State

Next: rename and merge (`01`), spec checker (`02`), push.
