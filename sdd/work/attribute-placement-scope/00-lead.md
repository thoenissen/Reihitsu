# Lead — attribute-placement-scope

- Issue: thoenissen/Reihitsu#1789 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance. Milestone 1.8.0.
- Slug: `attribute-placement-scope`
- Branch: `claude/peaceful-brown-p1evys` (designated by the session). Draft PR: thoenissen/Reihitsu#2166.
- Base at claim: `origin/main` f487f27.

## Issue summary

`TargetAttributePlacementCodeFixProviderBase.HasUnusableEnclosingScope` (with its helper `GetScopeBraces`) keeps a private list of the brace-scope node kinds that `SyntaxIndentationUtilities` also decides (`IsIndentingAncestor` / public `IsIndentingScope`). The issue asks that the fix base ask `SyntaxIndentationUtilities` instead and the private list be deleted. Done when: no private list of scope kinds remains in `HasUnusableEnclosingScope`, and the attribute-placement fixes behave as before, including for a class, struct, record, interface, or union declared with a semicolon whose attribute list does not start the file. No maintainer comments on the issue.

## Intake check

No script runs the issue's input: the goal is the code's structure (a single owner of a decision), with unchanged behavior. No intake check; the skeptic keeps the premise check. The lead's one read on `main` confirms the private list exists (`src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs`, `GetScopeBraces`).

## Lane

`bug-fix` — production paths without a change doc. The issue is an architecture defect (two owners of one decision) with no intended visible change; no spec requirement changes, so no change doc.

Roles: skeptic (premise, reachability, whether both owners really answer the same question, behavior that must stay) → test implementer (tests that pin today's behavior, the semicolon-declared types included; coverage-first) → implementer → cleaner → spec checker → auditor → validator. Spec author: skipped unless a clarification is needed (bug-fix lane runs it only for a clarification).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | The issue prescribes reusing `SyntaxIndentationUtilities.IsIndentingScope`; it answers a different question (false on a missing brace, no initializers/anonymous objects, includes switch sections). What is the goal? | Drop the prescribed solution (`agent-filed`). The goal becomes one owner of the brace-scope kinds and their brace tokens, which lives in `Reihitsu.Core` next to the indentation counting; the fix base reads the braces from it and keeps no private kind list | `01-skeptic.md`, Internal choices 1; Core cannot reference CodeFixes, and `ComputeBaseIndentLevel` counts with the same kinds | Structure only; every withholding and indentation result stays as SHARED-ATTR-008/012 state | fef6735a |
| 2 | Skeptic | Cell 6: a missing brace on the attribute list's own type/enum declaration (not enclosing the list) withholds the separate-line fix today (by reading), while SHARED-ATTR-012 withholds only for braces that enclose the list | Adjacent fix, once a test confirms today's withholding: the guard follows SHARED-ATTR-012 and the fix is offered there | Unchanged requirement SHARED-ATTR-012 (and the rules' fix requirement) demands the fix; a separate non-enclosing membership rule would reintroduce the duplication the issue removes; small, same component, gets a test | Bug fix back to an unchanged requirement (`maintainer.md`: nothing in question) | fef6735a |
| 4 | Implementer | New public Core member `TryGetEnclosingBraces` has no Core unit test of its own | No new test: its behavior is pinned through both callers (analyzer tests for missing braces, semicolon types, depth; Core tests of `ComputeBaseIndentLevel`/`GetChildIndentLevel`), coverage-first | `squad/coverage-first.md` | Internal API, no visible surface | fef6735a |
| 5 | Audit 2 | Optional hint: the boundary tests do not assert that the missing brace starts exactly at the list | Not taken | Non-blocking; the tests failed before and pass after the repair, so they cover the boundary today; a test change after the audit would need a re-audit | Test-only, no output | — |
| 3 | Skeptic | Stale summary of `HasUnusableEnclosingScope` ("checks parity explicitly") | Corrected with the change (comment in a file the run rewrites) | Touched anyway | Comment only | fef6735a |

## Follow-up candidates

(none yet)

## Worklist / next step

- Skeptic: proceed (`01-skeptic.md`, 94c08a05). No output questions, no follow-up candidates, no architecture findings beyond the issue.
- Test implementer: tests written (`02-test-implementer.md`, ba22cd90 tests, 34816084 handover). Cell 6 confirmed: 7 tests (14 runs, LF/CRLF) fail on the head — the fix is withheld on the list's own declaration with a missing brace; decision 2 applies. Cells 3, 5, 7 and the cost test (FC-046 precedent) pass. Lane check after it: confirmed bug-fix. No follow-up candidates.
- Implementer: tests pass (`03-implementer.md`; code fef6735a, handover f4d997a6). One owner `SyntaxIndentationUtilities.TryGetEnclosingBraces`; mirror deleted; 59+/92-, no new type. Lane check confirmed bug-fix.
- Cleaner: clean (5733d43c), Release build 0 warnings.
- Spec checker: consistent (074b6b4f), no findings.
- Audit 1 (head ec1b9de6, main f487f27): block, 1 finding (06-auditor.md, 9c1c2b84) — PR-introduced, SHARED-ATTR-012: a missing opening namespace brace with the list starting exactly at its zero-width position is no longer judged enclosing, so the fix is offered (regression vs main). Two wording hints on the `TryGetEnclosingBraces` summary.
- Repair round 1 (of 3): worklist = finding #1 → test implementer (boundary tests) then implementer (code + summary wording hints); then cleaner, spec checker, auditor (repair only), validator.
- Repair 1 tests: written (07-test-implementer.md; tests 2d3637ce): 4 RH5505 boundary tests, 8 runs fail on head as expected.
- Repair 1 code: tests pass (08-implementer.md; code 3c5bc521).
- Repair 1: cleaner clean (0c141f27), spec checker consistent (be7da92a).
- Audit 2 (repair 1): pass (11-auditor.md, beae86f1). Audited SHA: 938f1a5422d9815811fa357f078c845a6815e137. Repair rounds used: 1.
- Next: validator, then publish (no follow-up candidates → no issue manager).
