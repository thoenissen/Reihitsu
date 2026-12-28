# Lead: excluded-string-region-lines

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2521 (`agent-filed`, no maintainer clarification; its one comment is agent text and only orders the runs, its condition is met) |
| Branch | `claude/magical-ramanujan-bxmsy0` |
| Pull request | thoenissen/Reihitsu#2528 (draft claim) |
| Lane | behavior-change: the issue names an output question about formatter output |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped |

## Intake check

Run with `scripts/format.sh` on `main` at 3f38825; the goal does not hold yet.

- The issue's input: `#region   Na me` becomes `#region Na me`, `#endregion` becomes `#endregion // Na me`. Reproduced.
- The same file with `#define NEVER`: the lines stay as written.
- A tab in the region name in the same string: replaced with four spaces, and repeated behind `#endregion`.
- The issue's *Also check*: in the same kind of string, `#pragma warning disable X···`, `#if FOO···`, and `#endif···` lose the three spaces at the end of the line, while the disabled text line `x··` keeps its spaces.

## Maintainer answers

Earlier decision, recorded in the issue and in FMT-TAB-002: tabs in region names are replaced also on lines that are string text in another build; the maintainer called the rewriting of such lines a bug of its own, which is this issue.

First batch (questions 1 to 3 of handover 01): the maintainer agreed and gave a rule of their own: whatever cannot be evaluated should not be touched either. Not yet confirmed: whether the rule stops at files with an opening (1A, 2A, 3A) or covers all uncompiled code. Asked back; nothing is built on it until then.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author (01) | Is declaring the shape unsupported an option (escalation 10)? | No, not asked | It would delete no special case: FMT-PIPE-043's check stays needed for strings without directive lines, and a shape that deletes nothing is not declared (`sdd/policy.md`) | Nothing changes | - |
| 2 | Spec author (01) | Internal choices of handover 01: the condition by cause, the document-wide search for a code fix, `/*` is no opening | As recommended | Same condition as FMT-PIPE-043 | The outputs they lead to are in questions 1 and 2 | - |

## Follow-up candidates

- The fixes of RH7302, RH7306, and RH7310 change region lines inside such a string (handover 01, run): `issue`, damages user code.

## Audited SHA, open worklist, next step

Handover 01: shape question. First batch asked: questions 1, 2, 3 of handover 01, all recommended A. Answered with a rule, which is being confirmed; then the spec author writes the full draft on the answers.
