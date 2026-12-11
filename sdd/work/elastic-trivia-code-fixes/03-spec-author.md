Role: spec author
Commit: cabfae6
Verdict: spec written

Called for decision 6 of `00-lead.md` only. No change doc (bug-fix lane; the run withholds a fix for a rare class, which changes no visible output in question). Rule page `documentation/rules/RH3103.md` left alone: a withheld fix for a corner case is covered by `general-notes.md` (`sdd/policy.md`, *Code-fix coverage*).

## Changed requirements

- RH3103-005 — A comment the fix cannot place withholds the fix — clarified. Added the boundary by its cause: a comment in the trailing trivia of the reported name's closing `>` (between the type and the next token, as in `Nullable<int> /* c */ _n`) is a comment outside the angle brackets and withholds the fix, with the next token on the same line or the next one. The other side of the qualifier: a block comment in front of `>`, inside the brackets (`Nullable<int /* b */>`), is kept as RH3103-004 states. Added a third example block (name on the same line, name on the next line). The `Why:` gains the reason: `T?` offers two places for the comment, and the class is rare, so the fix is withheld (`sdd/policy.md`, *Code-fix coverage*).

## Examples for the tests

- RH3103-005, the new block: `private {|RH3103:Nullable<int>|} /* c */ _a;` and `private {|RH3103:Nullable<int>|} /* c */` / `_b;` — each reported, no code fix offered. One test per field shape, as decision 6 asks (single fix, name on same line and next line).
- The opposite side is already pinned by RH3103-004 (`Nullable</* a */ int /* b */>` → `/* a */ int /* b */?`).

## Examples checked

- RH3103-005 new block: `scripts/apply-fix.sh RH3103 <dir>` — no parse error, two diagnostics as marked; on HEAD the fix is still offered and duplicates the comment (`private int /* c */? /* c */ _a;`, LF and CRLF) — the defect decision 6 removes, not built yet. `scripts/compile-fixture.sh` — compiles.
- RH3103-005 other side (`private Nullable<int /* b */> _a;`): `apply-fix.sh` gives `private int /* b */? _a;` under LF and CRLF, agreeing with RH3103-004 — unchanged by the run.
- `scripts/test.sh --project architecture`: 282 passed (no ID, `Uses` row, or owner changed).

## Output questions

_None._

## Internal choices

- Stated the clarification inside RH3103-005 rather than as a new requirement ID: it names which trivia "a comment outside the angle brackets" covers, the reading decision 6 takes. Alternative: a new RH3103-008; rejected, it would split one rule over two IDs.
- Left the leading trivia of the reported type (a comment in front of `Nullable`) unstated: decision 6 does not cover it, and decision 7 dropped it as a rare class. On HEAD a `//` there already withholds the fix (single-line comment clause); a same-line block comment in front of the type is the previous token's trailing trivia and is not touched by the fix.

## Follow-up candidates

_None._
