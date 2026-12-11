Role: spec author
Commit: 73b9487
Verdict: spec written

Repair round 1, finding #1 of `08-auditor.md` (decision 9 of `00-lead.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict. I did not take the auditor's suggested wording as given; I re-derived the boundary from the trivia. Bug-fix lane, clarification only: no change doc, because withholding the fix for a rare class puts no visible output in question. I left the rule page `documentation/rules/RH3103.md` alone, because a withheld fix in a corner case is no change for the user in the normal case.

## Changed requirements

- RH3103-005 — A comment the fix cannot place withholds the fix — clarified. The boundary is now stated by its cause.
  - **The rule.** A comment that starts behind the closing `>` and before the next token, on the line the type ends on, withholds the fix. This holds whichever of the two tokens owns that comment as trivia, and whether the next token is on the same line or a later one.
  - **Why the old wording missed cases.** The old wording named only the trailing trivia of `>`. Roslyn ends trailing trivia in front of a documentation comment (`/** */`, `///`), so in `Parse`/`Diagnose` mode such a comment is leading trivia of the next token. The new text says so, and states that the result does not depend on the documentation mode.
  - **The other side of "on the line the type ends on"** (FC-002) is now written down with an example. A comment that starts on a later line, after the type's line has ended, is not behind the type. The fix is offered and that line is kept (SHARED-FIX-006).
  - **The "inside the angle brackets" side** is unchanged (RH3103-004).
  - **Examples.** The withheld block gains `_c` (`/** c */`, name on the same line), `_d` (`/** c */`, name on the next line), and `_e` (`/// c`, name on the next line). A new before/after block covers a `/* c */` line of its own between the type and the name.
  - **Header.** `Uses` gains SHARED-FIX-006, which the requirement now references.

## Examples for the tests

- **RH3103-005 withheld block, rows `_c`, `_d`, `_e`.** These are the auditor's cells a–c. Each is reported, with no code fix offered, under LF and CRLF. One more row covers `DocumentationMode.None` through `VerifyNoCodeFixIsOffered(source, documentationMode)`: the spec says the outcome does not depend on the mode. Cell d (`#pragma` and `// off depth` between a same-line `/** c */` and the name) is withheld by the same rule. The test implementer can add it as a row that shows the directive is never reached.
- **RH3103-005 kept block** (comment on its own line). This is already pinned by `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten` ("Off-depth ... comment line" rows). Tag that test with RH3103-005 if it does not already carry the tag.
- Note on `_e`: `/// c` in front of a declarator name raises CS1587, a warning, not an error. If the verifier reports compiler warnings, the expected state has to list it.

## Examples checked

- **Withheld block, `_c`/`_d`/`_e`** (fixture `/tmp/sa2194/w`):
  - `scripts/apply-fix.sh RH3103`: parses, and three diagnostics are reported. On HEAD the fix is still offered and moves the comments: `private int?` / `/** c */ _a;` at column 0, the comment on its own line for `_b`/`_c`, and `[line-ending-drift]` under CRLF. This is the defect the repair removes; it is not built yet.
  - `scripts/compile-fixture.sh`: compiles.
- **Kept block** (fixture `/tmp/sa2194/k`):
  - `scripts/apply-fix.sh RH3103`: `private int?` / `        /* c */` / `        _a;` under LF and CRLF, no drift. This matches the example and is unchanged by the run.
  - `scripts/compile-fixture.sh`: compiles.
- Existing `_a`/`_b` rows (`/* c */`): unchanged, as checked in `03-spec-author.md`.
- `scripts/test.sh --project architecture`: 282 passed, after adding the `Uses` entry.

## Output questions

_None._

## Internal choices

- I stated the boundary as "starts on the line the type ends on, whichever token holds it". The alternatives were naming the trivia lists (`>` trailing plus next-token leading up to the first line break) or listing the comment kinds. The chosen wording follows the cause and covers both documentation modes. The trivia lists appear only as explanation.
- I kept the clarification inside RH3103-005, with no new ID, for the same reason as in `03-spec-author.md`.

## Follow-up candidates

_None._
