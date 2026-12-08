Role: spec author
Commit: 4f07a72f
Verdict: spec written

This round writes the batch-5 answer (07 Q1, A) into the specs, as `00-lead.md` (*Maintainer answers*, batch 5) records it. A later line laid out from a token that a join moves follows that token and keeps the offset it is written with; batch 4's line is the offset-0 case. My prompt carried no intended fix or hoped-for verdict beyond the requested edits.

## Changed requirements

- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — **changed**.
  - The bullet *A line aligned with a token a join moves* is replaced by *A line laid out from a token a join moves*. Its undecided sentence is gone.
  - A *joined token* is defined as before.
  - A later line *hangs from* the token the indentation phase lays it out from, its anchor (FMT-INDENT-030). That covers:
    - the token's column: FMT-INDENT-012 and FMT-INDENT-029;
    - a column measured from the token: FMT-INDENT-018 for an operator line, FMT-INDENT-028 for a lambda block, and the lines inside that block from its brace.
  - A later line that hangs from a joined token, or from a token on a line this bullet places, MUST move by as many columns as that token. It keeps its written offset to the token, also an offset the phase would not give. Its code stays.
  - A raw string that starts on such a line moves with that line.
  - *The later lines of a part*: "other than a line the next bullet places".
  - *A part that cannot keep its lines*: a line counts when it moves by the shift or by the joined-token bullet. Only a line that keeps its column and a blank line do not count. See *Internal choices*.
  - `Why:`: the last sentence is rewritten for the offset rule.
  - New example: case (2) of 07 Q1, the lambda under `"a"`.
- SHARED-FIX-013 — **clarified**. The exception now reads "a later line laid out from a token that a join moves, which keeps its offset to that token (FMT-PIPE-035)".
- RH5101-003 — **changed**. The exception is reworded the same way. Two new examples: case (1), `+"x"` four columns right of `"b"`, and case (3), `"b"` one column off `"a"`.
- RH5404-003 — **changed**. The exception is added to the "moves as one piece" sentence. New example: case (4), `string _x⏎= "a"⏎+"b"`.
- RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5308-004, RH5403-003, RH5417-003 — **clarified**. The same exception clause is added to each "moves as one piece" sentence.
  - `Uses` gains FMT-PIPE-035 in RH5305, RH5308, RH5403 and RH5417.
  - RH5306 and RH5307 are left alone: their parts never hold a join (batch 3).
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, which stays `Accepted`:
  - New entry under *Answers of the maintainer*. The batch-4 entry notes that it is the offset-0 case.
  - The *What* bullet on parts that span lines is restated.
  - Change 4 gains a third block: the four batch-5 inputs, `main`'s output, and the new output.
  - *Cases decided by an answered pattern* gains two bullets (see *Internal choices*).
  - *Alternatives considered* gains readings B and C as rejected.

No rule page changed: the normal case of what is reported, and how to fix it, is unchanged.

## Examples for the tests

- FMT-PIPE-035: the new lambda example (layout-only mode).
- RH5101-003: the two new examples (operator line; one column off).
- RH5404-003: the new example (`string _x⏎        = "a"⏎            +"b";` → `+"b"` in column 18).

## Examples checked

Fixtures are in `/tmp/s09`: `in`/`out` for RH5101 and FMT-PIPE-035, `in404`/`out404` for RH5404.
- `scripts/compile-fixture.sh /tmp/s09`: all 8 files compile.
- `apply-fix.sh --diagnostics-only RH5101` on the inputs gives exactly the marked spans, two per file. RH5404 gives `C` at (1,7)-(1,8). On every output, both rules give `no-diagnostic`.
- `apply-fix.sh RH5101|RH5404 --max-iterations 1` on the current tree, which does not have the change yet:
  - every fixture is `fixed (1 action)`;
  - the output is `main`'s "before" from 07, under LF and CRLF;
  - every line the change does not touch (`Outer(Inner("a",`, the `"c"` and `() => 2` lines, the braces of `C`) matches the examples.
  - The new columns are not built yet, so they were checked by hand against the rule: +11 for the RH5101 cases and +6 for RH5404.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._

## Internal choices

These are two cases that I decided by an answered pattern. The lead confirms them or asks.
- **The left-of-construct measure (answer M) now counts lines placed by the joined-token bullet**, at the column they would get. Before, a line aligned with a joined token did not count. That was harmless at offset 0, because such a line never lands left of its construct's line. With offsets, a line written left of its token could land there, and M's reason (laying it out as on `main`) applies. Alternative: keep excluding such lines, which keeps the part even when a line lands left of its statement. The implementer works in parallel and needs to know this.
- **A raw string literal that starts on a line the joined-token bullet places moves with that line**, by the token's move and not by the part's shift. This is answer 1A's "a raw string moves with its first line". Alternative: the part's shift. Both keep the string's value, but the shift could separate the closing quotes from the line the string starts on.
- **Wording**: the clause added to the rule specs is one sentence for all eight rules. The alternative, pointing only to SHARED-FIX-013, would leave seven sentences that were literally wrong.

## Follow-up candidates

_None new._
