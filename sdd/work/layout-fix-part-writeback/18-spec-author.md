Role: spec author
Commit: 87542c87
Verdict: spec written

Repair round 2. My prompt held the worklist (decisions 22, 23, 25) and no intended fix, suspected cause, or hoped-for verdict beyond those recorded decisions. Statements were derived from the specs, `17-auditor.md`, and the code at 87542c87.

## Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified:
  - *Joins inside a part* (decision 22): a moved line break is now defined by its cause. Where the line-break phase removes the line break from one gap of a part and writes one into the gap across a single neighbouring token, the line break stays where it is written, whatever the token's kind. FMT-BREAK-017 (binary operator, pattern combinator), FMT-BREAK-012 (comma), and FMT-BREAK-018 (`?` and `:` of a conditional) are given as examples, not as a list. A removal with no write across the next token is a join (`o is⏎string` → `o is string`).
  - *The later lines of a part* (decision 23): this bullet and the next are now stated as the only rules for the column of a later line inside a part. They override the raw-string alignment (FMT-RAW-001, FMT-RAW-007), the column 0 of directives (FMT-INDENT-009), and the column of a token that starts a line in an interpolation hole. A line is classified by the innermost literal or comment it starts inside.
    - Every line inside a raw string moves by the shift: content lines, hole lines, and the closing quotes. This also holds when the closing quotes are not aligned under the opening quotes.
    - A line that keeps its column keeps its leading whitespace as written.
    - New examples: a misaligned raw string with shift 0, an indented `#pragma`, and `$"a{⏎x}b"`.
  - The closing note now says that callers pass no part with a tab in front of a line that moves. A line that keeps its column, as SHARED-FIX-007 classifies it, may still carry a tab.
- SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code — clarified (decision 25). *Withholding* now applies only to a tab in front of a line that moves, and to the first line only where the part starts it.
  - A line that moves is every line of the part that holds text, except a comment line in column 0 and a directive line other than `#region` and `#endregion`. This is the SHARED-FIX-007 classification, which is what `HoldsTabInFrontOfMovingLine`/`KeepsItsColumn` implement.
  - A tab on a blank line or in front of a line that keeps its column withholds nothing. Example: a tab-indented `#pragma` inside an RH5403 statement leaves the fix offered and keeps its tab.
  - The `Why:` sentence is extended to cover this.
- FMT-INDENT-009 — clarified: one sentence saying that a directive line inside a kept part keeps its column (FMT-PIPE-035).
- FMT-RAW-001 — clarified: one sentence saying that raw-string lines inside a kept part are placed by FMT-PIPE-035, not by FMT-RAW-001 or FMT-RAW-007. FMT-PIPE-035 was added to the `Uses` row of `raw-string-alignment.md`.
- `pipeline.md` `Uses` row: FMT-INDENT-009 added.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, *What* bullet "New withholding for a rare class": narrowed to "a line that moves", in line with SHARED-FIX-013. Status stays Accepted. The lead decides whether this needs anything more (see Internal choices).

## Examples for the tests
- FMT-PIPE-035, *Joins inside a part*. A conditional wrapped behind `?`/`:` inside a part is kept as written, not collapsed:
  - RH5403 statement `var r = a ?⏎b :⏎c;`;
  - RH5101 arguments `a ?⏎1 :⏎2` and `a ?⏎1⏎: 2`;
  - RH5404 field `int _x = a ?⏎1 :⏎2;`;
  - RH5308 parenthesized branch `(b ?⏎2 :⏎3)`.
  - Also `o is⏎string` inside a part, which is joined to `o is string`.
- FMT-PIPE-035, *The later lines of a part*:
  - RH5403 statement `var s = """⏎    text⏎    """;` with shift 0: `text` and `"""` keep their columns. The same with shift +6: they move by +6.
  - RH5101 raw interpolated argument moving by +10: all of its lines move by +10.
  - An indented `#pragma` line inside a part keeps its written column.
  - `$"a{⏎x}b"` and `$@"a{⏎      x}b"` as an argument that moves right: `x` keeps its column.
  - On a left shift, a hole line that keeps its column does not make the part "cannot keep its lines" (auditor `/tmp/au1774/hole` a.cs: `x` stays in column 6).
- SHARED-FIX-013, *Withholding*:
  - `\t#pragma warning disable CS0168` inside a moved RH5403 statement: the fix is offered and the line keeps its tab and column.
  - A tab in front of a code line of a multi-line part is still withheld (existing tests).

## Examples checked
Not run. My prompt says not to build and not to run tests, because the test implementer works in the same tree in parallel. So `scripts/apply-fix.sh`, `scripts/format.sh`, and `scripts/compile-fixture.sh` were not run on the new inline examples. The examples are the auditor's measured inputs (`/tmp/au1774/r5403a`, `cond5101`, `cond5404`, `cond5308`, `raw5403`, `rawhole`, `tabdir`, `quote`, `hole`), and their expected outputs follow from the requirement. `scripts/test.sh --project architecture` was not run either, after the `Uses`-row edits (pipeline.md +FMT-INDENT-009, raw-string-alignment.md +FMT-PIPE-035). The spec checker or the lead should run it.

## Output questions
_None._

## Internal choices
- Raw-string interpolation-hole lines inside a part move by the shift together with the literal, including hole lines that FMT-RAW-007 would otherwise align within the hole. The alternative was to apply FMT-RAW-007 inside a part. Moving all of them keeps the part as one piece, keeps their relative columns, and follows answer 1A ("a raw string moves with its first line").
- The withholding clause takes "a line that moves" from SHARED-FIX-007's classification, not from FMT-PIPE-035's wider set of lines that keep their column. So a tab in front of a line inside a verbatim string or multi-line comment still withholds the fix, as the code does today. The alternative, the FMT-PIPE-035 set, would require a code change for a rare class.
- A directive line with a tab inside a part is now offered and keeps its tab: decision 25, together with the directive keeping its column from decision 23 and the "part's code stays as written" principle of answer 1A. Before this, the spec withheld it and the code wrote it to column 0. I recorded it in the change doc's *What* bullet without a new numbered before/after block, because the lead decided it as an internal choice (rare class). If the lead considers it a visible output change needing its own block, it is change 12's counterpart.

## Follow-up candidates
_None._
