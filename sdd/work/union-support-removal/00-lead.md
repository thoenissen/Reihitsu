# Lead — union-support-removal

- Issue: thoenissen/Reihitsu#2037 — `agent-filed` (goals are proposals). No comments, so no maintainer clarifications.
- Slug: `union-support-removal`
- Branch: `claude/festive-bell-8fi915` (designated by the session). Draft PR: thoenissen/Reihitsu#2095.
- Lane: **tests**. Reason: the issue removes a test helper (`tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs`) and its users, and revisits `CompilerDiagnostics.None` settings in RH8030 and RH8108 analyzer tests — only test paths (`tests/**`) are expected to change; no production, no spec added, no visible output. The issue's own `Lane: tests` line agrees.
- Roles run: skeptic → test implementer → cleaner → spec checker → validator.
- Roles skipped: spec author (the run adds no spec), implementer and auditor (not in the tests lane).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | The issue limits the `CompilerDiagnostics.None` review to RH8030 and RH8108, but the same setting sits beside the helper in 57 methods across 8 files (RH8030, RH8035, RH8036, RH8108, RH8109, RH8110, RH8111, RH8203) | Cover all 57 sites in this run (adjacent cleanup, `findings.md` *Scope*) | Same cause, same files the helper removal touches anyway, test-only, a few lines each | Test code only; no analyzer, fix, or rule page changes | — |
| 2 | skeptic | The issue's premise that these `None` settings rest on the missing union types is false (01-skeptic.md) | Restate the goal: remove `None` where the test is green with compiler diagnostics checked; for CS0260/CS0101 tests (deliberately invalid code) expect those compiler errors explicitly with location; for CS1569 tests (Roslyn's documentation writer failing on union `<param>`/`<paramref>`) keep `None` with a comment naming CS1569 as a Roslyn defect, one statement per file | `agent-filed` goal; the skeptic's measured results | Test expectations of compiler diagnostics only | — |
| 3 | skeptic | Should `CompiledAssemblyReference` go with the helper? | No, keep it: seven RH41xx test classes use it | 01-skeptic.md | Test infrastructure only | — |
| 4 | test implementer | Decision 2 asked for one statement of the CS1569 reason per file; the test implementer put it once in a shared test helper (`Base/UnionParameterDocumentationCompilerFailure.cs`) used by all 31 sites | Accept the shared helper | One statement of the reason instead of eight copies (FC-016) | Test code only | cc72153 |

## Follow-up candidates

None yet.

## Worklist / next step

- Claimed (claim commit pushed, draft PR #2095 open), `scripts/prepare.sh` green.
- Skeptic done: proceed narrower (01-skeptic.md, commit 1edb0b3). No output questions, no architecture findings, no follow-up candidates.
- Test implementer done: tests written (02-test-implementer.md, commit cc72153). No follow-up candidates.
- Cleaner done: clean (03-cleaner.md, commit 4f095ac).
- Spec checker done: consistent, no findings (04-spec-checker.md, commit a7f5fa1).
- Next: validator (05-validator.md).
