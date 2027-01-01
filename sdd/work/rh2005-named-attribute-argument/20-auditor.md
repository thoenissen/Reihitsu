Role: auditor
Commit: f7f20a2d6353f391d7a0d0ade6488392af378001
Verdict: pass

## Scope

Repair delta: f7f20a2 against cbf0fc3, the head of the second audit (15-auditor.md). `origin/main` is 909710e (confirmed with `git ls-remote`) and is the merge base. Outside `sdd/work/`, the delta is one file, `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs`, 39 added lines and none removed, as 16-test-implementer.md describes; no production code, spec, or rule page differs from cbf0fc3. The scope did not grow. `scripts/lane-check.sh bug-fix`: confirmed. The prompt carried no intended fix, cause, or hoped-for verdict.

Method: static tracing. No test was run again: the mutation runs of 16-test-implementer.md stand in `timing.log` (401 passed and 6 failed; 405 passed and 2 failed), and the trace below gives the same counts.

### Earlier findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in 15-auditor.md; the production code is byte-identical since then |
| 2 | closed | The open member, a group between two active modifiers of which the second is no accessibility modifier, is pinned by the input of the finding itself and by four further rows, LF and CRLF. The assertion table names which wrong boundary fails which test |

## Findings

_N/A — no finding._

## Guard scope

_N/A — no predicate, guard, or exemption differs from cbf0fc3; the table in 15-auditor.md stands._

## Policy ownership

_N/A — no policy changed; the table in 15-auditor.md stands._

## Assertion adequacy

`VerifyNoCodeFixIsOffered` asserts the marked diagnostic, fails when none is reported, and fails on any registered action.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoFixIsOfferedForADeclarationBetweenTwoModifiers` (LF, CRLF) | A group wholly between the first and the last active modifier withholds the fix (RH2005-008) | With the lower boundary at the end of the last modifier, the group in front of `static` leaves the span, and no other guard withholds: `public` is the first modifier (RH2005-005 does not apply), and the excluded `B` is not among the names looked for. An action is registered | `VerifyNoCodeFixIsOffered` | adequate |
| `...AnywhereInsideTheDeclaration`, `public` / group / `static volatile` (LF, CRLF) | The same without any reference, in either build | As above | the same helper, without and with `NEVER` | adequate |
| `...AnywhereInsideTheDeclaration`, `static` / group / `volatile public` (LF, CRLF) | The span starts behind the **first** modifier, not behind `public` | With the boundary at the end of `public` or of the last modifier, the group leaves the span; it is not next to `public`, so RH2005-005 does not withhold either | as above | adequate |

Both builds of every new declaration are valid C#. The boundary's members are now all pinned: in front of the first modifier (fix stays), between two modifiers with `public` first, with `public` last and next to the group, with `public` last and not next to it, and behind the last modifier.

## Failure classes dismissed

- FC-001, FC-002, FC-004 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-046: no production code changed since cbf0fc3, where 07-auditor.md and 15-auditor.md dismissed or closed them.
- FC-003, FC-017: assertion table; both sides of the lower boundary are pinned.
- FC-031: the new summary describes its test, and the summary of the extended test covers its new rows. No `TODO`, no tracker number.
- FC-032: the cleaner's Release build and its RH2005 and RH2001 run (857 passed) are on 088d774, behind the last compiled change 3ce4b57.
- FC-033, FC-034: line breaks are converted after the declaration is inserted, and the first new test holds the finding's input itself.
- FC-035: every new expected value, no fix, is what RH2005-008 states for a directive behind the first modifier.
- FC-037: not a text-only change.
- Matrices: *Picking the last element*, here the first of two and of three modifiers, is covered by the new rows; the others do not apply to a test-only delta.

Check 9: no edit outside the scope. Check 10: the new expected values are the refusal of a rare class that 00-lead.md, row 10, decides, which is no output question. Check 11: no production code.

## Architecture findings

_None._

## Hints

- Unchanged from 15-auditor.md: the pull request's `Review notes` have to name the refused class of RH2005-008, a writable public field whose initializer, type, or modifiers alone depend on the build.

## Follow-up candidates

_None._ The candidates of the earlier audits are filed as thoenissen/Reihitsu#2585 and thoenissen/Reihitsu#2586, and the two issues hold every form those handovers name.
