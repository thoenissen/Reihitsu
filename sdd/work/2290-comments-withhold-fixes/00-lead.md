# Run 2290-comments-withhold-fixes

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2290 (`agent-filed`: its goals are proposals; the general rule it reports is described there as the maintainer's decision, its scope as not decided) |
| Branch | `claude/charming-thompson-teot3b` |
| Pull request | #2487 (draft) |
| Lane | behavior-change — a new general condition for offering code fixes, with a change doc |
| Roles | all of the lane, none skipped |

## Intake check

Run on `main` at c0c1e29 with `scripts/apply-fix.sh`, LF and CRLF alike. The goal does not hold yet.

| Input | Rule | Result on `main` |
|---|---|---|
| `a++; /* note */ if (a > 0) { }` | RH5002 | fix offered: `a++; /* note */`, blank line, `if (a > 0) { }` |
| `a++; a += 2; // sum` | RH5103 | fix offered: `a++;` / `a += 2; // sum` |
| both lines, and `int _count; // number of items` | RH5104 | fix offered for each; every comment moves above its line |

RH5103 also leaves `a++; /* note */ if (a > 0) { }` reported without a fix today.

## Context

- The sibling rule for tabs (thoenissen/Reihitsu#2291) is on `main`: `sdd/changes/2026-12/tabs-withhold-fixes.md`, SHARED-FIX-015 and SHARED-FIX-016.
- The triage comment on the issue is agent text. It says the run asks the scope question (A: only the lines the fix changes; B: the whole document).

## Maintainer answers

Batch 1 (shape questions 1 to 7 of `01-spec-author.md`, same numbers and labels): the maintainer took every recommendation, so 1A, 2A, 3A, 4A, 5A, 6A, 7A. This also confirms the general rule the issue reports.

| # | Answer |
|---|---|
| 1A | A comment withholds only the fixes that change its line |
| 2A | Every kind of fix is withheld, renames and fixes within a line included |
| 3A | A line that is only moved or re-indented does not count as changed |
| 4A | Every comment RH5104 reports counts, also one RH5104 has no fix for; no other comment counts |
| 5A | The same holds where RH5104 is turned off |
| 6A | Complete list of fixes that stay offered: RH5104, RH5601, RH6025, RH8401, RH3201 |
| 7A | Only comments in the file of the diagnostic count, on every line the fix changes there |

Batch 2, asked with the numbers 8 to 13, no answer yet:

- 8 — RH5104, comment behind the last line of a wrapped statement or member (`03-skeptic.md`, question 1, options A and B). Added by the lead: C (recommended), as A and also behind the last line of a base list or a switch arm, above the type declaration or the arm. Formatter accepts C's result for both.
- 9 — RH5104, a member with an attribute or documentation comment above it: A (recommended) above them, B as today.
- 10 — RH5604 and RH5603 (`02-spec-author.md`, question 1).
- 11 — confirmation of the change doc's entry 8.
- 12 — `general-notes.md` text (`03-skeptic.md`, question 2) and the examples of RH5409 to RH5411.
- 13 — escalation 10: a comment on a line with code declared unsupported (`03-skeptic.md`, *Refuse option* b); recommended: no.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | How the changed lines are found | Compare the document with the fix's result, after a cheap check that the document holds a reported comment | A prediction in every provider would drift from the fix | 1A and 3A decide every output | |
| 2 | skeptic | Two equal lines, or a comment holding blank lines | A line is judged by what happens to that line; a line that holds only comment text is unchanged as long as the comment is | The draft's wording is ambiguous there | 1A and 3A decide both cells | |
| 3 | skeptic | A fix that changes no text (RH4001 renames the file) | A test, no new wording | "Changes a line" already gives "offered" | No line changes | |
| 4 | skeptic | The goal "delete the comment special cases" | Delete only the cases no input reaches any more; the PR says so | Own-line comments, directives, and comments in multi-line interpolated strings still reach the others | No output changes | |
| 5 | skeptic | Comment inside a multi-line interpolated string, declared unsupported | Not raised: it deletes nothing, so `sdd/policy.md` rules the declaration out | A shape that deletes nothing is not declared | The option does not exist | |

## Follow-up candidates

None yet.

## Next step

Wait for the answers to 8 to 13. Then a fresh spec author amends the draft (answers, decisions 2 and 4, the change doc's sentence that the fix is offered after the RH5104 fix); then the test implementer.
