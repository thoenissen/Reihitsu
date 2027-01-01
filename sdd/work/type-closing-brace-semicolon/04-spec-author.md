Role: spec author
Commit: e641c9a
Verdict: change doc written

Answer 6 and decision 1 are carried out. The change doc `sdd/changes/2027-01/type-closing-brace-semicolon.md` is `Accepted`. The rule number is unchanged (`RH3108`, provisional).

## Changed requirements

Against `main`; RH3108-001, -002, -004, and -007 are as in `02-spec-author.md`.

- RH3108-003 — A semicolon that another build can read differently is not reported — added; now names the extension block below a conditional directive, with an example on each side
- RH3108-005 — The fix removes the semicolon — added; now states that a semicolon alone on its line goes with its whole line, and refers to RH3108-006 where something stands behind it
- RH3108-006 — What stands behind the semicolon on its line stays on that line — added; new title, two positions of the semicolon (answers 5A and 6B)
- FMT-STRUCT-031 — changed: *Another build* keeps the semicolon of an extension block with a conditional directive in the leading trivia of its first token; the false sentence of its Why is replaced; three new example blocks
- RH5404-004, RH5110-003 — clarified: a semicolon behind a gap of whitespace stays where FMT-STRUCT-031 (*Another build*) keeps it
- RH3102 — non-goal, wording only (unchanged since `02-spec-author.md`)

## Examples for the tests

RH3108-001, -002, -003, -005, -006, -007, and the three new blocks of FMT-STRUCT-031 (the kept semicolon of `S`, the removed ones of `T`). Decision 3 adds one test for `class C { int _x; };`, which RH5404 reports as well (RH3108-001). The change doc names one changed result of the RH5404 fix: an extension block on one line below a conditional directive keeps its semicolon.

## Examples checked

- All 30 `csharp` blocks of RH3108 and the change doc, marks stripped: `scripts/compile-fixture.sh` — all compile. The three new FMT-STRUCT-031 blocks compile too, with and without `X`.
- The blocks with the extension block, with `X` defined: compile with the semicolon; the change doc's "before" block gives CS1002, as it says.
- RH3108-005, -006, -007 and the change doc: a script that removes the semicolon as RH3108-005 and -006 state gives every "after" block exactly. The rule does not exist, so no diagnostic or fix of it was run.
- FMT-STRUCT-031, `scripts/format.sh` twice, the second run stable: the `T` example gives its output; the `S` example differs from today's output only in the semicolon the change keeps. The final line break, which no block can show, is removed (existing behavior).
- RH5404 on an extension block on one line below `#if X … #endif`: `scripts/apply-fix.sh RH5404` removes the semicolon today. On an enum with a conditional directive inside, it keeps the semicolon today, so the fix already follows *Another build*.
- The claim about `record` and `union` in the Why of FMT-STRUCT-031: 112 fixtures, seven record and union forms behind 16 expression beginnings such as `new`, `is`, `=>`, and `with`. None compiles; the only form without a syntax error is the pattern `is record R { }` (and `union`), which gives CS8525. `record R(int p) { … };` inside a method compiles as a local function, and there the semicolon is an empty statement.

`scripts/test.sh --project architecture`: 372 pass, 3 fail, the same three as in `02-spec-author.md`, each only because the rule and its tests do not exist yet.

## Output questions

_None._

## Internal choices

- Blank lines between the closing brace and a semicolon that starts its line with something behind it stay (RH3108-006). Answer 6 shows no blank line; the unchanged SHARED-FIX-006 forbids a fix to change them. Where the semicolon is alone on its line they go, as before. Lead: record as decided by SHARED-FIX-006.
- `}⏎;   ⏎` (whitespace behind a semicolon alone on its line): the whitespace goes with the line, as answer 6 says. Behind a semicolon on the brace's line it stays as written.
- The FMT-STRUCT-031 condition reads the leading trivia of the block's first token, also when that is an attribute list, and every conditional directive, without reading disabled text. Alternative: only a block that starts with `extension`; it saves rare semicolons for one more condition.
- The formatter change is listed under `Visible output changes`, with the decision that the policy for rare shapes settles it, not a maintainer answer.

## Architecture findings

_None._ The new condition belongs in the one owner of the boundary, which the formatter and the rule share.

## Follow-up candidates

_None._
