Role: spec author
Commit: e685686
Verdict: spec written

Repair round 1, audit 1 finding #1 (15-auditor.md), lead's decision 16. The prompt asked for a stated change and carried no suspected cause or hoped-for verdict beyond the lead's recorded decision; the reach written here is decision 16 as recorded in 00-lead.md.

## Changed requirements

- FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line — clarified: the slice exception applies where the brace or parenthesis is the first token of the slice's pattern — the pattern itself, or reached from it through the left operands of `and`/`or` patterns only. A `not`, the right operand of `and`/`or`, a parenthesized pattern, or a subpattern between it and the `..` puts it out of reach: it starts its own line (`.. not⏎{`, `.. null or⏎{`). *Why* adds that one condition decides the exception for FMT-BREAK-022 and FMT-BREAK-072's join alike, so the phase never starts the brace on its own line and joins it back (the FMT-PIPE-027 break of finding #1). The `case` sentence now opens with "The `case` exception follows…" because the inserted text made "It follows" ambiguous.
- FMT-BREAK-072 — A spread element's or a slice pattern's `..` joins what follows — clarified: the condition *Whatever pattern follows* states the same reach with both sides. Added example: `.. {…} or null` joined, and `.. not⏎{` keeping the brace below `not`.
- Change doc `sdd/changes/2026-12/token-alone-joins.md` — under Decisions, *A spread element's and a slice pattern's `..` joins what follows* records that these cells follow answer 12B's pattern (lead's decision 16). The count is now "Five cases follow an answered pattern". *Checked and kept* (the FMT-BREAK-022 case-exception line) now states how far the slice exception reaches, against how far the `case` rule reaches.

No rule page changes (formatter only). No new requirement ID, `Uses` row, or code owner.

## Examples for the tests

FMT-BREAK-072, the new example. Inputs and outputs the tests must assert with `AssertRuleResult`, so the per-phase check pins FMT-PIPE-027:

1. **`or`, behind `is`** — the spec example's `a`. Input `var a = o is [1, ..⏎{⏎Length: 2⏎} or null];` gives `.. {` / `Length: 2` / `}` / `or null` (columns as in the spec example). Run by the auditor: `/tmp/aud/s1/a.orig` → `a.cs`.
2. **`not` boundary** — the spec example's `b`. Input `var b = o is [1, .. not⏎{⏎Length: 2⏎}];` gives `.. not` / `{` / `Length: 2` / `}`, with the brace on its own line under the `n` of `not`. Run by the auditor: `/tmp/aud/s1/a.orig` → `a.cs` (cell `c` there).
3. **`and not null`** — output `.. {⏎Length: 2⏎}⏎and not null`, the same columns as cell 1 (`/tmp/aud/s8/e.cs`, cell `a`, LF and CRLF). That output is from the auditor's run. The input is not saved: write it as cell 1 with `and not null` in place of `or null`. The output for that input is derived.
4. **`or` with a property pattern as right operand** — output `.. {⏎Length: 2⏎}⏎or⏎{⏎Length: 3⏎}`: `or` under the first `}`, and the second `{` on its own line under `or` (`/tmp/aud/s8/e.cs`, cell `c`). The output is the auditor's; the input is derived, as in cell 3. It pins the other side: the right operand's brace is not the first token.
5. **`case` label's list pattern** — `case [⏎1,⏎.. {⏎Length: 2⏎}⏎or null⏎]:` (`/tmp/aud/s6/b.cs`, output stable over a second pass; the input is not saved and is derived).
6. **Switch-expression arm** — `[⏎1,⏎.. {⏎Length: 2⏎}⏎or null⏎] => 1,` (`/tmp/aud/s8/e.cs`, cell under `return o switch`; the input is derived).
7. **Parenthesized pattern as left operand** — `..(⏎not null⏎)⏎and not []` (`/tmp/aud/s1/a.cs` cell `b`, input in `a.orig`). The auditor found it passing today, and it is worth pinning next to the others.

Today each output above is the formatter's output over two passes. Cells 1, 3, 4, 5, and 6 fail the phase-alone check (finding #1). After the implementer's fix the expected output stays as shown (decision 16). Test 1 and 2 against the spec example's exact text. For 3 to 7, take the columns from the auditor's fixture files named above.

## Examples checked

- FMT-BREAK-072, new example: I ran nothing, as the prompt says. The input and output of cells `a` and `b` are copied from the auditor's run on the current code (`/tmp/aud/s1/a.orig` → `/tmp/aud/s1/a.cs`, cells `a` and `c`, stable over two passes). `scripts/compile-fixture.sh` was not run. The example has the same shape as the existing FMT-BREAK-072 examples (`int[] o`, `Length` on an `int[]`-typed slice is valid C#), but treat it as parsed only until the test implementer compiles it.

## Output questions

_None._ The visible output of these cells is decided as the answered pattern of 12B (lead's decision 16).

## Internal choices

- I kept the spec example to the two cells the auditor ran with saved inputs (`or null`, `not`). The `and`, right-operand, `case`, and switch-arm cells are listed above for the tests rather than written into the spec as derived outputs. The alternative was a four-cell example with derived inputs.
- I stated the reach in both requirements: the normative sentence of FMT-BREAK-022 and the condition of FMT-BREAK-072. The alternative was FMT-BREAK-022 alone, with FMT-BREAK-072 referencing it. I chose both because FMT-BREAK-072's condition already restated the exception and would otherwise read as "whatever its first token is" without a reach.

## Follow-up candidates

_None._
