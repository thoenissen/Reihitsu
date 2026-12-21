Role: spec author
Commit: 4ea6be9
Verdict: spec written

Repair round 1, decision 21 (spec checker 18, finding 1). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond naming decision 21; I worked from `00-lead.md` decisions 20-21, `18-spec-checker.md`, `14-spec-author.md`, and the code's reading (`SyntaxTokenPositionUtilities.HasCommentInFrontOfLabelAnchor`: previous token's trailing trivia plus the anchor's leading trivia).

## Changed requirements
- RH5403-003 — The fix lays out the statement — clarified: the refusal names a comment "in the gap directly in front of the anchor — no token between the comment and the anchor — and ends on the anchor's line"; "whatever stands in front of it" now reads "in front of the comment"; the offered side gains `/* x */ c++; L: if (a) { c++; }` (braces under `L`), with a new before/after example.
- RH3208-003 — The block of a labeled local function is laid out from the first label on its line — clarified the same way; offered side gains `/* x */ c++; L: int F() => 1;` (block laid out from `L`), in the paragraph only.
- FMT-PIPE-041 — clarified: its two cross-reference sentences say "directly in front of".
- Change doc `sdd/changes/2026-12/embedded-statement-lines.md`, section *The RH3208 and RH5403 fixes are withheld ...*: the class sentence says "in the gap directly in front of the anchor, with no token between them", and the offered side names `/* x */ c++; L: if`. Status stays `Accepted`; no visible output change added (decision 20/21: the case keeps today's fix, braces under `L` per decision 5).

No requirement ID, `Uses` row, or code owner added or removed; rule pages unchanged (corner-case refusal wording).

## Examples for the tests
- RH5403-003: the new example "a comment with a token between it and the anchor does not withhold the fix" (`/* x */ c++; L: if (a) { c++; }` → braces at column 21, under `L`).
- RH3208-003: `/* x */ c++; L: int F() => 1;` → block under `L` (column 21), blank line before `return F();` (fixture below).

## Examples checked
- RH5403-003 new example: `scripts/apply-fix.sh RH5403 /tmp/fx/r5403` — fixed under LF and CRLF, diff matches the example; `scripts/compile-fixture.sh` — compiles; `scripts/format.sh` on the output moves `L:` to its own line with the braces under it (converges, SHARED-FIX-007).
- RH3208-003 `class C { int N(int c) { goto L; /* x */ c++; L: int F() => 1; return F(); } }`: `scripts/apply-fix.sh RH3208` — fixed under LF and CRLF, braces under `L` (col 21), `return 1;` at 25, blank line before `return F();`; compiles; formatting the output converges the same way.

## Output questions
_None._

## Internal choices
- Added the offered-side example to RH5403-003 as a code block (seed for the test), but to RH3208-003 only in the paragraph, to keep the RH3208 spec's example set small; alternative: a block in both.
- Touched FMT-PIPE-041 only by adding "directly" to its two paraphrases of the class, not its structure.

## Follow-up candidates
_None._
