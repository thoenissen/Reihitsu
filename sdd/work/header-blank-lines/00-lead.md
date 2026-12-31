# Run header-blank-lines

- Issue: thoenissen/Reihitsu#2543 (`agent-filed`; its goals are proposals)
- Branch: `claude/issue-2543-header-blank-lines`; draft PR: 2562
- Lane: behavior-change — requested new formatter output and new analyzer rules
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped
- Prerequisites named in the issue's comment (2541, 2542, 2362) are closed and merged into the base `27e63c0`.

## Intake check

`scripts/format.sh` on the issue's inputs at `27e63c0`: the goal does not hold yet. No blank line is written behind a file attribute list or behind an extern alias directive; one is written behind the last using directive. Every "Before" output of the issue is confirmed. No rule reports the gaps.

## State

- Last step finished: skeptic (`03-skeptic.md`), verdict `output question`
- Next step: wait for the maintainer's answers to the second batch: 10 to 13 (`02-spec-author.md`; 11 with the inputs 4 and 5 of `03-skeptic.md`), 14 to 17 (`03-skeptic.md`), 18 (the code-fix titles of the change doc's section 8), and 19 (escalation 9: one shared owner in `Reihitsu.Core` for the places of the blank lines in a header gap, A; B: gaps with a preprocessor directive are not reported). Then the spec author amends the draft with the answers and the skeptic's internal choices, and the test implementer follows
- Audited SHA: none
- Open worklist: none

## Maintainer answers

Output questions 1 to 9 of `01-spec-author.md`, asked in one batch. The maintainer answered all of them "as recommended", so option A holds for each; the inputs and outputs are in that handover.

1. File attribute lists stay together; an author's blank line between two of them is kept.
2. The blank line behind the last file attribute list is written whatever follows it.
3. Extern alias directives are a block of their own, followed by a blank line, in a namespace too.
4. The RH5501 and RH5503 fixes stay unchanged.
5. Four new rules, RH5050 to RH5053, with the spans and messages of the table; each a warning, enabled by default, with a code fix and Fix All. This also answers escalation 5 (new rules).
6. The new rules report next to RH5020, RH8303, and RH5031.
7. A gap with a preprocessor directive is reported wherever the formatter writes a blank line, and the fix writes what the formatter writes.
8. Code on the element's line is not reported by the new rules.
9. A conditional group in the new gaps stays with the block above it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Internal choices of `01-spec-author.md`: one requirement per gap, FMT-BLANK-026 extended, one shared spec for the new rules | Accepted as proposed | Each gap has its own reason; shared behavior is stated once | Spec wording and ownership only | `784a31c` |
| 2 | Spec author | Continue the first spec author or spawn a fresh one for the full draft | Fresh | Context growth 120 thousand tokens with a cold cache | Process only | – |
| 3 | Skeptic | Internal choices of `03-skeptic.md`: state the exemption by the gap as written, state the region clause by its cause (with 14A), insert the line breaks in the fix without calling the formatter | Accepted as proposed; routed to the spec author with the answers of the second batch | Each boundary is then stated by its cause, and a file with a syntax error elsewhere still gets the fix | Spec wording and implementation route; the outputs are questions 14 and 15 | with the amendment |

## Follow-up candidates

None yet.
