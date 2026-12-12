Role: spec author
Commit: 30b67ba
Verdict: spec written

Repair round 1. This round carries out `00-lead.md` *Decisions taken* rows 11 and 15. Rows 12 and 13 need no spec text: no shape is declared, and the FMT-PIPE-035 member of the class is not a follow-up. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing visible changes beyond those two rows, and the change doc keeps `Status: Accepted`. Its amendments add no visible output change: the refused class gives `main`'s output, and the whitespace rule describes today's output.

Files:
- `sdd/specs/formatter/pipeline.md` (FMT-PIPE-037, plus `FMT-CLEAN-004` added to the `Uses` row)
- `sdd/changes/2026-12/kept-part-leading-comments.md`

## Changed requirements

- FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part — changed (still added by this run):
  - **New bullet, *A `///` comment whose lines start in different columns* (row 11, audit finding #1).** Take two lines above a part that follow each other with no other line between them, where each holds a `///` comment. If their `///` markers start in different columns, none of the lines above that part stay with it. The phases lay them out, as in the land-left case, and the part keeps its code.
    - The condition is stated on the marker columns of consecutive lines, not on the trivia. So it holds whether documentation comments are parsed or not (FC-040), and the four audit cells (a) to (d) are all refused in both modes.
    - Two `///` comments with another line between them (a `//` line or a blank line) are not compared.
    - A `///` comment whose markers all start in one column stays under *Columns*.
    - *Why* gives the cause: a parsed `///` comment that spans lines is one structured trivia, and the indentation phase aligns its later markers under the first. The class is rare.
    - New example: cell (a), with columns 12/10/14, giving the phases' layout. A prose note covers the other side of the condition: all markers in column 12 move by −6 to column 6, and the column-0 variant (b) is refused too.
  - ***Text* bullet (row 15).** The kept text ends with the last comment, documentation comment, directive, or disabled text on the line. Whitespace inside that text stays (FMT-CLEAN-004). The whitespace trivia behind it at the end of the line is removed, as FMT-CLEAN-001 removes it behind a part's own lines. *Why* gained one sentence on this. I measured that a part's own lines behave the same way (below), so nothing needed to be reported.

## Change doc amendments

- *What*: a new bullet for the `///` refusal.
- *What stays*: the trailing-whitespace bullet.
- *Unchanged*: the example of cell (a), with before and after equal.
- *Decisions*: "A `///` comment whose lines start in different columns is laid out as before".
- *Alternatives considered*: two rejected alternatives. One places each `///` line by its own marker. The other withholds the fix.

## Examples for the tests

- FMT-PIPE-037: the new `///` example is cell (a). The prose note covers the aligned side and cell (b). The test implementer covers cells (a) to (d) in both documentation modes, as row 11 says. In every refused cell the expected output is `main`'s phases output.
- FMT-PIPE-037 *Text*: a line above a part with `/* c */` followed by spaces, and one with `// c` followed by spaces. Expected: the spaces behind `/* c */` are removed and the spaces of `// c` stay. This is already today's output on the head, so the test is a guard and does not fail first.

## Examples checked

- Cell (a) and cell (b) (`/tmp/sa2181doc/a.cs`, `b.cs`): `scripts/apply-fix.sh RH5404` on a throwaway worktree of `origin/main` (dc12bb4, now removed), parsed mode, LF and CRLF. Both give `/// <summary>`, `/// x`, `/// </summary>` in column 4 and `int _b;` in column 4, which is the example's output. On the head, the auditor measured 6, 6, 6 for (a), so the head does not match yet; the implementer builds this.
- `scripts/compile-fixture.sh /tmp/sa2181ex` (input and output of the new example): 2 of 2 compile.
- Trailing whitespace, `scripts/apply-fix.sh RH5404 /tmp/sa2181ws` and `/tmp/sa2181doc/ws.cs`, on the head and on `main` alike, LF and CRLF:
  - The spaces behind `/* c */` above a part are removed. The spaces at the end of `// c` / `// d` stay, and so do those at the end of `/// <summary>x</summary>`, `///`, and `#region R`.
  - Inside a part's own lines (`void M()   `, `{   `, `int x; /* e */   `, `// f   `), the whitespace trivia is removed and the text of `// f   ` stays. So the lines above follow the part's own lines.
- `scripts/test.sh --project architecture`: 295 passed, 0 failed.

## Output questions

_None._ Both amendments give today's or `main`'s output. Row 11 follows the answered pattern of batch 2 Q2.

## Internal choices

- I stated the refusal on consecutive `///` lines (marker columns read from the text) rather than on "one documentation comment trivia". The alternative, a parsed-mode check only, would give different outputs per documentation mode for cells (a) to (d) (FC-040).
- A `///` line behind a `/* */` comment on its line counts with its marker's column. The alternative was to compare only lines that start with `///`. The marker column is the one the phases align.
- I did not touch SHARED-FIX-013. Its tab guard still withholds for a tab in front of a moving line above a part that the new refusal hands to the phases. That is conservative over-withholding for a rare class, as the auditor's hint already accepted, and no output changes beyond the rows. The alternative was to narrow the guard to parts whose lines above actually stay.
- I did not change the rule page: this is a corner case and an exception.

## Follow-up candidates

_None._ Row 13 drops the FMT-PIPE-035 member of the same class.
