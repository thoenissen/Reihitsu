Role: spec author
Commit: bcb1f16
Verdict: spec written

Repair round 1, findings 1 to 3 of 16. Explanations and references only; no output changes, no contradiction found. My session carried background messages of the user to the coordinator; I took nothing from them.

## Changed requirements

All clarified; FMT-UNSUP-026 is new under `Uses` in each of the eight specs.

- SHARED-STMT-004 (finding 1) — "as the formatter does" now holds for a comment on one line only; the refusal is named.
- SHARED-AFTERBRACE-002 (finding 2) — the claim that the formatter gives the same output is gone.
- RH5110-006 (finding 3) — the paragraph on the first side of the condition and the `Why:`: the document is refused where such a comment has code behind it.
- SHARED-STMT-007 — `Why:`, the formatter's column for a list that opens behind the tail of such a comment.
- SHARED-FIX-007 — `Why:`, "formatting the document completes" the brace left behind the tail of a comment.
- SHARED-USING-010 — a first directive behind such a comment is met by the code fixes only.
- RH3208-003, RH5403-003 — `Why:`, whole-document layout behind such a comment; RH3208-003 now uses `M(); /* a */ L: int F() => 1;` as its example of differing columns.
- RH3004-011 — normative: `=>` "on the comment's last line when the closing parenthesis stands there" can no longer happen. It now states that the formatter refuses the lambda and no fix is offered. This is the behavior of the code and of section 5 of the change doc.

The change doc's `Affected requirements` lists all nine as clarified.

## How the class was searched

Over all of `sdd/specs/`, `sdd/formatter-architecture.md`, and `documentation/`, by script:

1. Prose, sentence by sentence: a mention of a comment over several lines, its last or closing line, its tail, `*/`, or SHARED-COMMENT-012, together with "format" or an `FMT-` ID.
2. Every C# block with code behind the `*/` of a comment over several lines (131 places); for each such requirement outside the formatter specs, every sentence that mentions the formatter.
3. Every inline code span that holds the shape on one line with `⏎`, and every "starts/begins inside a comment" phrase.

Limit: a sentence that names neither the formatter nor the comment in these words is found only when its requirement has an example of the shape.

Checked and left:

- FMT-PIPE-017, -036, -041, FMT-INDENT-030, -034: a node-level target that does not hold the comment.
- FMT-USING-005, -013: state the refusal already.
- SHARED-INIT-001, -002, SHARED-COMMENT-011: what the rules check, or a comment on one line.
- RH5303-006, RH5304-005: retired.
- RH3004-008: says only that this requirement does not withhold the fix.
- `formatter-architecture.md` states the current rule; `documentation/` has no member.

## Examples for the tests

_None._ No example block changed.

## Examples checked

- `scripts/format.sh`, refused with FMT-UNSUP-026: a statement and a local function behind `L: /* a⏎b */`, a class behind such a comment, a block that opens behind one, `/* a⏎b */ using System; using System.Linq;`.
- `scripts/format.sh`, `a++; /* c */ if (a > 0) { }`: the `if` moves to its own line. `M(a, 1); /* a */ L: int F() { return 1; }`: the label gets its own line, the block stands at the depth.
- `scripts/apply-fix.sh RH3004`: a parameter, and in a second run the closing parenthesis, behind the `*/`: no fix offered. The same comment on lines of its own: fixed.
- `scripts/apply-fix.sh RH5110`, `/* x⏎y */ int _a = 1⏎+ 2; class C<T> where T : class`: fix offered, class stays on its line; the formatter then refuses the result.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- RH3004-011 changes a normative sentence, not only a `Why:`. Alternative: leave it; rejected, because it asked for a layout the formatter refuses.

## Follow-up candidates

_None._
