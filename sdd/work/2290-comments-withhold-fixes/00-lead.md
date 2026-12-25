# 2290-comments-withhold-fixes: CI repair

Issue #2290, lane behavior-change, branch `claude/charming-thompson-teot3b`, PR #2487 (published). The run's record is `squad/notes/2026-12-25-2290-comments-withhold-fixes.md`. The answers are in `sdd/changes/2026-12/comments-withhold-fixes.md`.

## State

- Audited: 87f0aa3; validated: da50e12. CI of 099ca5f: everything green except `sonarcloud`.
- Repair round 3 of 3.

## Worklist

1. The SonarCloud quality gate fails on `new_reliability_rating` (3, allowed 1) because of one new issue, the only one of the pull request: `csharpsquid:S2583`, `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs`, line 315 (`actions.Count == 0`, in `GetDiagnosticsWithoutCommentLineChangeAsync`): "Change this condition so that it does not always evaluate to 'True'. Some code paths are unreachable." with line 316 as the unreachable part. The condition is reachable both ways at run time: the list is filled by the callback passed to `CodeFixContext`, and tests cover both. Behavior stays as it is.

## Decisions taken

| # | Raised by | Question | Decision | Because | Affects |
|---|---|---|---|---|---|
| 33 | CI | Restructure or suppress a false positive | Restructure without a behavior change, no suppression | The gate counts it either way until the code changes; the repository suppresses no such finding in the providers | One method |

## Next step

Implementer (`01`), cleaner (`02`), auditor and validator (`03`, `04`), then delete this folder, trigger commit, push.
