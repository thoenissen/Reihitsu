# Run rh8203-partial-types — lead

- Issue: thoenissen/Reihitsu#2606
- Branch: `claude/issue-2606-rh8203-partial-types`; PR: thoenissen/Reihitsu#2630 (draft)
- Base: `fdd8624`

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH8203` over the issue's three inputs (parts in one file, LF and CRLF) on `fdd8624`:

| Case | Input | Reported on `main` |
|---|---|---|
| 1 | `<inheritdoc/>` on the part without the base list, base list on the other part | the element |
| 1, generated | the same, the part with the base list marked `[GeneratedCode]` | the element |
| 2 | `<summary>` on the hand-written part, `<inheritdoc/>` on a `[GeneratedCode]` part | the name of the hand-written part, and the element in the generated part |
| 3 | `<summary>` on the first part, `<inheritdoc/>` on the second | the name of the first part and the element |

The issue names only the report on the hand-written part for case 2; the runner also lists the one on the element in the `[GeneratedCode]` part. The goal does not hold yet; the run goes on. Parts in separate files were not run.

## Lane

`behavior-change`. RH8203-001 states that a part of a partial type is not covered, RH8203-004 the same, and SHARED-DOC-026 names RH8001 to RH8010, RH8035, RH8036, and RH8108 but not RH8203, so no requirement decides the outputs; the issue names an output question.

Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Maintainer clarifications

None in this session's chat. The issue's text about a maintainer's choice is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

Question 1, first batch — part by part (A, recommended) or once per type (B): the maintainer chose **A, part by part**, and named no row that departs from it. So column *After, A* holds for every row below. The standing offer was not accepted: later output questions are asked.

Rows of the question as posted, with their source (plain numbers: `01-spec-author.md`; N: `02-skeptic.md`): 1=1, 2=2, 3=3, 4=4, 5=5, 6=6 and 7, 7=8, 8=9, 9=N1, 10=N2, 11=N3, 12=N4, 13=N10, 14=10, 15=11, 16=12, 17=13, 18=14, 19=15, 20=16, 21=17, 22=18, 23=N5, 24=N6, 25=N7, 26=19 and N8, 27=N9. Row 20 of `01-spec-author.md` (union) was left out: SHARED-DOC-019 decides it. The standing offer was made with the question.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape question | Is question 1 already resolved by SHARED-DOC-026, SHARED-DOC-025, and SHARED-DIAG-004, as `02-skeptic.md` reads them? | No; it is asked, with option A recommended | RH8203-001 and RH8203-004 say that they do not cover the parts of a partial type, so the specs have two readings with different output, and the issue names it as an output question | It is in question, so it is asked | – |
| 2 | Shape question | Are declarations inside a `[GeneratedCode]` part of a partial type (row 19 of `01-spec-author.md`, N8 and N9 of `02-skeptic.md`) part of this run? | Yes, for every declaration kind of N8, with N9 as the boundary | The same missing check in the same rule | SHARED-DIAG-001 demands "not reported" | – |
| 3 | Shape question | Is `documentation/rules/RH8203.md` changed? | Not under option A; under option B it needs a sentence | `02-skeptic.md`, *Internal choices* | Under A every statement of the page holds | – |

## Follow-up candidates

- RH8201 and RH8202 report inside a part of a partial type that is marked `[GeneratedCode]`, against SHARED-DIAG-001 (`01-spec-author.md`). Other rules and the corpus `thoenissen/Scruffy` not checked. Undecided.

## State

- Last step finished: spec author's shape question, skeptic's table check.
- Next: the spec author's full draft under answer 1A, then the skeptic's full pass.
- Audited SHA: none.
- Open worklist: none.
