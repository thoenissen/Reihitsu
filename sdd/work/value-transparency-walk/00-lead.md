# Lead — value-transparency-walk

- Issue: thoenissen/Reihitsu#2029 (`agent-filed`: goals are proposals)
- Slug: value-transparency-walk
- Branch: claude/sharp-clarke-0y97fz
- PR: thoenissen/Reihitsu#2068 (draft claim)
- Lane: bug-fix. Reason: the issue gives SHARED-DIAG-005 one owner in production code (a shared walk replacing three private copies of RH1001, RH1002/`EqualityComparerArgumentUtilities`, RH2006/RH2007 `DebugMessageTextAnalysisUtilities`); production paths, no change doc expected. Differences between the copies that no spec decides are output questions; an accidental difference is fixed against SHARED-DIAG-005 with a regression test first.
- Roles run: skeptic (premise check), test implementer (reproduction / characterization of the copies' differences), implementer, cleaner, spec checker, auditor, validator. Spec author: only for a clarification (skipped unless a role needs a spec change). Issue manager: only if follow-up candidates exist.
- Maintainer clarifications: none (issue has no comments).

## Maintainer answers

- Output question 1 (nested all-throw conditional/`switch` as a branch of a conditional/`switch`): **B** — it is a value the rule cannot judge. RH2006/RH2007 stop reporting such input; RH1001/RH1002 stay as today. Matches SHARED-DEBUG-003 as written; no spec change needed.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Issue names three walks; RH1001/RH1002 already share helpers since 8a916e7 | Goal becomes: the Debug walk (`DebugMessageTextAnalysisUtilities`) uses the existing SHARED-DIAG-005 owner | Premise partly stale (01-skeptic.md) | Refactor; outputs only change via output question 1 | |
| 2 | skeptic | Shared walk should also visit casts and follow constant conditions? | No: drop both from the shared walk; they stay rule-specific to the comparer rules (SHARED-EQUAL-002, RH1001-003) | Not part of SHARED-DIAG-005; would change Debug outputs no spec decides / against SHARED-DEBUG-003 | Dropping keeps today's outputs | |
| 3 | skeptic | Where the shared owner lives | One new static class in `Reihitsu.Analyzer.Core` holding the SHARED-DIAG-005 helpers | Name states the principle; issue's own fix, not escalation 9 | Internal structure | |
| 4 | skeptic | One walk over syntax and IOperation vs shared decisions | Share the decisions (`DoValueBranchesSatisfy` etc.), each rule enumerates its own branches | Bridging syntax and operations would add parameters for every rule | Internal structure | |
| 5 | skeptic | RH2001 onto the shared helpers? | No | Its spec departs from SHARED-DIAG-005 on purpose | Unchanged | |
| 6 | skeptic | Share constant-condition selection between RH1001 and RH1002 | Leave as is unless free; never into the Debug path | Optional cleanup, both agree | Unchanged | |
| 7 | auditor | Owner-list finding 2 is labelled "new mechanism" | Repair in this run (repair round 1) | The missing owner entry exists only because this PR adds the type | Spec text only | |

## Follow-up candidates

(none yet)

## State

- Last step finished: skeptic (01-skeptic.md, verdict proceed narrower; architecture finding = the run itself).
- Output question 1 answered (B).
- Test implementer done (02, reproduced: 7 failing RH2006/RH2007 tests).
- Implementer done (03, tests pass; new ValueTransparencyUtilities in Analyzer.Core; net -87 lines).
- Cleaner done (04, clean).
- Spec checker done (05, consistent). main 2cd52bd, branch up to date, build green.
- Auditor done (06, findings: 2 low). Audited SHA 45eeef2.
- Repair round 1 worklist: (1) test implementer drops `[Requirement("RH1001-003")]` from the two RH1001 tests that answer B decides; (2) spec author lists `ValueTransparencyUtilities` as code owner of sdd/specs/shared/diagnostics.md and its row in sdd/specs/README.md.
- Repairs done: 07-test-implementer (tags dropped, 24f0d77), 08-spec-author (owner listed, 3b03631).
- Cleaner (09, clean) and spec checker (10, consistent) done after repair.
- Repair audit (11) pass. Audited SHA 263811bf770c4f9a6dd638aef031f04a0562455e.
- Next: validator.
