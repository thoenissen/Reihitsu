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
| 4 | Skeptic, full pass | The change doc | Accepted, once the amendment of row 5 is written | `04-skeptic.md`: proceed, no open output question | Answer 1A or SHARED-DIAG-001 decides every entry | – |
| 5 | Skeptic, full pass | Name the union exception of SHARED-DOC-019 in the part paragraph of RH8203-001? | Yes | RH8203-004 already states it; the two would read differently | No output changes | – |
| 6 | Skeptic, full pass | Internal choices of `03-spec-author.md` | Taken as the spec author made them | `04-skeptic.md` raises nothing against them | Each only places the same verdict | – |
| 7 | Skeptic, full pass | Ask the coordinator for numbers? | No | The draft adds no rule ID and no requirement ID | Numbers are not in question | – |

## Follow-up candidates

- `register` — rules report inside a part of a partial type that is marked `[GeneratedCode]`, against SHARED-DIAG-001; seen for RH8201, RH8202, and RH1003, other rules not run (`01-spec-author.md`, `04-skeptic.md`). Damages no user code; no corpus hit in `src/` or `thoenissen/Scruffy`; the maintainer did not ask for it, so it passes no condition of the follow-up filter.

## State

- Last step finished: spec draft (`03-spec-author.md`), skeptic's full pass (`04-skeptic.md`: proceed).
- Next: spec author writes the amendment of decision 5 and sets `Status: Accepted`; then the test implementer.
- Audited SHA: none.
- Open worklist: none.
