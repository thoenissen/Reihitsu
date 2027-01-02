# Run: label-colon-space-before

- Issue: thoenissen/Reihitsu#2615
- Branch: `claude/issue-2615-label-colon-space-before`; draft PR: #2629
- Lane: behavior-change — the run requests new formatter output for a gap FMT-SPACE-042 leaves undecided, so it needs a change doc
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when there are candidates. Skipped: none
- Done: spec author's shape question (`01-spec-author.md`), skeptic's table check (`02-skeptic.md`)
- Done: first batch answered
- Next step: full draft by the spec author (`03-spec-author.md`), then a fresh skeptic for the full check (`04-skeptic.md`), then the number for the new FMT-SPACE requirement from the coordinator
- Numbers: the coordinator assigned FMT-SPACE-047; no open run holds another FMT-SPACE number. Tell the coordinator when the run does not use it
- Done: skeptic's full check (`04-skeptic.md`), verdict proceed
- Running: spec author amendment (`05-spec-author.md`) for decisions 2 to 4; then the test implementer (`06-test-implementer.md`)

## Intake check

The goal does not hold on `main` (fdd8624). `scripts/format.sh` on a file with `K :M(x);`, `case 3 :`, `case 4 : break;`, `case > 5 when x < 9 :`, and `default :` keeps the space in front of every colon: `K : M(x);`, `case 3 :`, `case 4 :`, `case > 5 when x < 9 :`, `default :`.

## Maintainer answers

The maintainer answered the first batch with the recommendation. The answer covers the questions of that message; the standing offer is **not** accepted.

1. **Space in front of a label's colon: option A.** No space in front of any label's colon (`case`, `case` with a pattern or `when`, `default`, the label of a `goto`). A comment in front of the colon is treated as in front of a named argument's colon: no space between the comment and the colon, one space in front of the comment. Rows as asked, with their outputs under A:
   - `case 3 :` gives `case 3:`; `case string s :` gives `case string s:`; `case > 5 when x < 9 :` gives `case > 5 when x < 9:`; `default :` gives `default:`; `K :M(x);` gives `K: M(x);`
   - `J : I :;` gives `J: I: ;`; `case 3 : ;` gives `case 3: ;`; `H :` with its statement on the next line gives `H:`, the statement stays on its line
   - `G /* c */ : M(x);` gives `G /* c */: M(x);`; `F/* c */: M(x);` gives `F /* c */: M(x);`; `case 10 /** e */ :` gives `case 10 /** e */:`; `case 9 /* c */ /* d */ :` gives `case 9 /* c */ /* d */:`; `F /* c *//* d */ : M(x);` gives `F /* c *//* d */: M(x);`
   - `K /* c */ :/* d */M(x);` gives `K /* c */: /* d */ M(x);`; `G :/* c */M(x);` gives `G: /* c */ M(x);`
   - unchanged from `main`: a colon on a line of its own, also with a comment in front of it on that line; a comment on several lines in front of the colon (file refused as unsupported syntax); colons that end no label (`x > 0 ? 1 : 2`, `$"{x :N2}"`)
   - `case Z > 0 ? 2 : 3 :` gives `case Z > 0 ? 2 : 3:`
   - RH6025 reports on `case 1 /* c */:` stay as on `main` (not reported)
   - a code fix that lays out new code (RH3202 as the example) writes `L: M();`; one that keeps the statements as written (RH5417 as the example) keeps `L :M(x);`

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape question | Which of the skeptic's table changes to take | All: option C (keep `main`), the missing rows with RH6025's two rows merged, `case int? [] :` dropped, `case Z > 0 ? 2 : 3 :` added | They complete the question | The output itself is asked | - |
| 2 | Skeptic | Does FMT-SPACE-047's line-break condition point to FMT-SPACE-046? | Yes | A comment that touches the label still gets its space there | FMT-SPACE-046 is unchanged and already decides the output | - |
| 3 | Skeptic | Does the change doc name the hand-aligned comment behind the colon, which moves one column with it? | Yes, one sentence under *Code that moves with the colon* | The change doc lists every visible change | The unchanged FMT-SPACE-001 decides the output | - |
| 4 | Skeptic | Accept the change doc | Accepted | It matches the maintainer's answer, and the skeptic found no breaking input | Every listed change is answered or follows from an unchanged requirement | - |

## Follow-up candidates

- An analyzer rule that reports the space in front of a label's colon (`04-skeptic.md`) — `register`: damages no code, no corpus hit, not asked for by the maintainer.
