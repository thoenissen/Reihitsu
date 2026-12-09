# Lead — rh7103-instance-operators

- Issue: thoenissen/Reihitsu#2072 — RH7103: decide whether a C# 14 instance operator without `static` counts as an instance member. Labels: enhancement, analyzer, `agent-filed` (goals are proposals). Milestone 1.8.0. No comments, so no maintainer clarifications.
- Branch: `claude/dreamy-cori-cj0obd` (session-designated). Draft PR: thoenissen/Reihitsu#2188.
- Slug: `rh7103-instance-operators`.
- Intake check (main 2e9d7af): `scripts/apply-fix.sh RH7103` over the issue's input (class with `public void operator +=(int x)` followed by `public static C operator +(C a, int x)`) gives `no-diagnostic` under LF and CRLF. The goal does not hold yet; the run goes on.
- Lane: behavior-change — the issue asks to change requirement RH7103-002 (which operators count as static), a change to what the analyzer reports; a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- The issue itself poses the output question (A: keep every operator static; B: an operator without `static` counts as instance, recommended by the issue). It is asked in the batch before the test implementer.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): maintainer chose 1B and 2B1, as recommended — an operator or conversion operator counts as an instance member exactly when it has no `static` modifier, so a static operator after an instance operator of the same group is reported and moved by the existing fix, for every case listed under question 1; the CS0558 input of question 2 is reported too.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | The extra inputs 02-skeptic.md lists (record/record struct/union containers, `++` on both sides, abstract/virtual/override/sealed/readonly/extern instance operators, interface default-body instance operator, conversion operator without `static` (CS0558), `#if`-placed `static`, explicit `++` implementations and explicit vs public, `++` in an extension block) | Covered by the answered pattern of 1B/2B1: `static` alone decides; each is reported/not reported as that rule gives, with the existing fix and its directive withholding | The answer's reason gives exactly one output for each | Decided by the maintainer's answer 1B/2B1 (answered pattern) | (tests) |
| 2 | Skeptic | Change doc header omits RH7103-008 | Spec author adds it, and sets `Status: Accepted` in the same follow-up | Header must list every changed requirement | Change-doc text is internal | (spec author) |
| 3 | Skeptic | RH7110-005 `Why:` cites CS0558 where C# 14 instance operators get CS9308 | Follow-up candidate, not taken in: another rule's spec, text-only | Outside the components the run changes | Spec text is internal | — |
| 4 | Skeptic | Core unit test of `IsStatic` for operators | Left to the test implementer's coverage judgment; analyzer tests carry the requirements | Optional | Tests are internal | — |
| 6 | Implementer | Two operator tests (`StaticExplicitOperatorImplementationAfterAnInstanceOneIsReported`, `StaticExplicitDecrementImplementationAfterAnInstanceExplicitIncrementImplementationIsReported`) miss the expected diagnostic on the interface's static abstract operator | Test is wrong; fresh test implementer adds the missing markup | RH7103-002's interface example marks that operator as reported | Decided by the spec (RH7103-002) and answer 1B | (test fix) |
| 7 | Auditor | Non-blocking hint: `IsStatic` summary gives only the C# 14 reason | Not acted on; the summary is correct | No finding; a comment-only polish costs a round | Comment text is internal | — |
| 8 | Validator | `LongExpressionCostTests.ConditionalChainInFalseBranchOnOneLineGrowsLinearly` failed on a timing ratio (17.2 vs bound 16; LF 16.0) and stopped test.sh before Core/Cli/Architecture/Tooling/Playground | Not caused by the PR: no Formatter source references `OrderingDeclarationUtilities`, the only production change; a wall-clock ratio on a shared 4-core sandbox. Re-run a fresh validator for the full default set | The diff cannot reach the formatter | Test timing is internal | — |
| 5 | Lead | Continue or fresh spec author for the header/status follow-up | Fresh: context growth 69k, cache cold | Table in lead.md section 4 | Internal | — |

## Follow-up candidates

- RH7110-005 `Why:` in `sdd/specs/analyzer/RH7110.md` (line ~199) names CS0558 as the error that makes operators public; for C# 14 instance operators the compiler reports CS9308 (02-skeptic.md).

## Worklist / next step

- 01 spec author: verdict shape question (b448023). Output questions 1 (A/B) and 2 (B1/B2, only under B) asked to the maintainer as the run's first batch.
- Answers received (1B, 2B1). 01 spec author full draft: change doc written (0ad2a61), `sdd/changes/2026-12/rh7103-instance-operators.md` (Draft). Lane check confirmed behavior-change.
- 02 skeptic: proceed (f2a0c46).
- 03 spec author: header + Accepted (d39566d). No output question open before tests.
- 04 test implementer: tests written (f351702); 26+4 failing as expected.
- 05 implementer: test disputed (44e9441); IsStatic change in OrderingDeclarationUtilities.
- 06 test implementer: two markups fixed (886cb83); RH7103 filter 250/250.
- 07 cleaner: clean (d7c757d).
- 08 spec checker: consistent (d8efb00). main merged-up check: up to date; Release build green.
- 09 auditor: pass, no findings (1deb292). Audited SHA: 1deb292.
- 11 issue manager: created #2191 (RH7110-004 Why wording; lead file had named -005 wrongly) (35d1950).
- 10 validator: FAIL on formatter timing test only (e945f0f), decision 8.
- Next: fresh validator (12) full run; then note + delete sdd/work, trigger commit, PR body.
- Previously: skeptic (02) running; then accept change doc (status-only follow-up to spec author if needed), test implementer.
