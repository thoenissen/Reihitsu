# Lead — rh5107-fix-through-formatter (after publishing)

- Issue thoenissen/Reihitsu#1758; PR thoenissen/Reihitsu#2255 (published, ready for review); branch `claude/stoic-albattani-zmphp4`. Lane: behavior change. The run's record is `squad/notes/2026-12-12-rh5107-fix-through-formatter.md`. Audited SHA: 014a765. Repair rounds used: 1 of 3.

## Merge conflict with main

`origin/main` moved after publishing (ab9b83a, 4432451, 3859046). 4432451 "Make the linear-cost timing assertions of LongExpressionCostTests robust under load" conflicts with this PR's three new tests in `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`. Both sides changed the same test class: main changed the shared timing assertion, the PR added tests that use it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 18 | after publish | Merge main with a conflict in a test file both sides change | Merge; the test implementer (owner of the file) resolves keeping both sides; cleaner; rely on CI, with no second audit and no local validator run | Main changed a shared test helper, not production code or spec; the PR's tests only call it | Test-only | |

## State

- Next: test implementer merges `origin/main` and resolves (01), then cleaner (02); delete this folder; push without `[skip ci]` on the last commit.
