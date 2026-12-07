Role: spec author
Commit: 75f798c
Verdict: #2060: spec written (repair round 1, decisions 11 and 12; text only); #2061: nothing to do

The prompt named the worklist (decisions 11 and 12) and the auditor's suggested changes. I re-derived both from the code and the specs. The prompt carried no intended fix or hoped-for verdict beyond the lead's decisions. No visible output is put in question: every statement below is today's output on the branch, checked by running it.

## thoenissen/Reihitsu#2060

Files changed:
- `sdd/specs/analyzer/RH5109.md` (RH5109-003, `Uses`)
- `sdd/specs/analyzer/RH5102.md` (RH5102-003, `Uses`)
- `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-061 scope paragraph only)
- `sdd/changes/2026-12/member-access-join-list-layout.md` (stays `Accepted`)

### Changed requirements
- RH5109-003 — The fix puts every parameter on its own line — clarified. The normative sentence is unchanged. A new `Why:` paragraph states that the fix builds the layout from the parameters' text, not through the formatter, so it makes none of the joins inside a parameter that FMT-BREAK-012 makes before it judges the list. Three are named: FMT-BREAK-015, FMT-BREAK-047, and FMT-BREAK-061. For a reported list whose parameters start on one line once those joins are made, the fix's result and the formatter's differ, and formatting the fix's result keeps one parameter per line. A new example shows `void P(int a = K⏎.V, int b = 0, int c = 0)` and `void Q(int a⏎= 1, int b = 0, int c = 0)` with the fix result, and a sentence gives the formatter's one-line output. `Uses` gains FMT-BREAK-015, FMT-BREAK-047, and FMT-BREAK-061.
- RH5102-003 — The fix lays out the argument list — clarified. The MUST sentence (format as the formatter does) is unchanged. The descriptive clause "which puts every argument on its own line" is replaced by both cases. The formatter judges the list after the joins inside an argument (FMT-BREAK-047, FMT-BREAK-061). Then it gives one argument per line when the list is still multi-line, and one line otherwise: `M(x⏎+= 1, y, y)` → `M(x += 1, y, y)`, `M(e⏎.B, y, y)` → `M(e.B, y, y)`. `Uses` gains FMT-BREAK-047 and FMT-BREAK-061.
- FMT-BREAK-061 — clarified (decision 12). The sentence "an indexer's bracketed parameter list is joined by FMT-BREAK-058 instead" is gone. The text now says the requirement also holds for an indexer list that FMT-BREAK-058 keeps from being joined, which FMT-BREAK-012 lays out like every other parameter list, with `int this[int a = K⏎.V, /* c */ int b = 0]` (one line). A list that FMT-BREAK-058 joins is on one line anyway.

Change doc:
- `Affected requirements` adds RH5102-003 and RH5109-003 (wording).
- New section "Formatter — an indexer's parameter list that FMT-BREAK-058 does not join", with input, Before (`main`: `int this[int a = K.V, /* c */⏎int b = 0] => a;`), and After (one line).
- The code-fix table gains an RH5102 row: `M(e⏎.B, y, y);` goes from `M(e.B,⏎  y,⏎  y);` before to `M(e.B, y, y);` after. Decision 5 covers it under answer 1A. It was missing from the list of visible changes.
- A paragraph says that RH5109's fix result does not change and how it now differs from the formatter.
- New decision "RH5109's fix result stays as on `main`" (decision 11).
- Neither addition is a new output. The indexer row is covered by 2A (decision 12) and the RH5102 row by 1A (decision 5). So the amendment needs no maintainer question (`repairs.md`).

### Examples for the tests
- RH5109-003, the new example (`P`, `Q`): it pins the fix result as it is on `main`. **No test covers it yet**: the RH5109 tests have no join-inside-a-parameter case. Route it to the test implementer if the lead wants it pinned. Today's code passes it, so it is a characterization test.
- RH5102-003, the inline shapes `M(x⏎+= 1, y, y)` and `M(e⏎.B, y, y)`: no RH5102 test covers either today.
- FMT-BREAK-061, the inline indexer shape `int this[int a = K⏎.V, /* c */ int b = 0] => a;`: `MemberAccessInsideListElementTests` has no indexer-with-comment case. It is also the change doc's new section.

### Examples checked
Fixtures are under `/tmp/sa10/`.
- RH5109-003 new example: `scripts/apply-fix.sh RH5109 /tmp/sa10/r5109` reported and fixed under LF and CRLF, and the diff equals the example's output. A `void R(int a = K.⏎V, …)` row gives the same shape. `scripts/format.sh` on the input gives the one-line lists quoted in the example. On the fix result, it gives `void P(int a = K.V,⏎int b = 0,⏎int c = 0)`, which keeps one parameter per line. `compile-fixture.sh`: compiles.
- Same cause, FMT-BREAK-015: `void P(int⏎a, int b, int c)` gives the fix result `int⏎a,⏎int b,⏎int c`, and the formatter gives one line. This is why the `Why:` states the cause ("joins inside a parameter") and not only 047/061.
- RH5102-003 inline shapes: `scripts/apply-fix.sh RH5102 /tmp/sa10/r5102`, LF and CRLF, gives `M(e.B, y, y)` and `M(x += 1, y, y)`. A temporary worktree at `main` 1bdd5c1 (removed) gave `M(e.B,⏎y,⏎y)` and `M(x += 1, y, y)`, which matches the change doc's RH5102 Before and the auditor's note that the clause was already wrong for FMT-BREAK-047. Compiles.
- FMT-BREAK-061 indexer shape and change-doc section: the branch formats it to one line, stable on a second pass, with the same lines from CRLF input. `main` gives `int this[int a = K.V, /* c */⏎             int b = 0] => a;` (the Before). Compiles.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions
_None._

### Internal choices
- RH5109-003 states the divergence by its cause: the fix makes no join inside a parameter. It names FMT-BREAK-015 as well as FMT-BREAK-047 and FMT-BREAK-061, because the FMT-BREAK-015 shape diverges the same way (checked). The alternative was naming only the assignment and member-access joins, as decision 11 words it, but that list would miss a member.
- The divergence is recorded as a fact in `Why:`, with no MUST and no claim that it is intended. The change-doc decision says that whether the fix should lay out through the formatter is a separate question. The lead's follow-up candidate (decision 11) carries it.
- RH5102-003 keeps its single MUST and gains the two cases as description. The alternative was a separate example block, which would need a code block pair. I kept the shapes inline.
- I added the RH5102 row to the change doc's code-fix table. Decision 5 covered it, but the table did not list it.

### Follow-up candidates
_None new._ The RH5109 structural follow-up (decision 11) already stands in `00-lead.md`. Its options could cite the FMT-BREAK-015 shape `void P(int⏎a, int b, int c)` as a third member.

## thoenissen/Reihitsu#2061

Nothing to do. FMT-BREAK-022 states answer B, and the tests are in place (audit: pass).

## Whole run
Architecture tests: 282/282 passed.
