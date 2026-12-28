Role: spec author
Commit: b514598
Verdict: change doc written

Repair round 1, finding 1 of `26-spec-checker.md` as row 19 of *Decisions taken* decides it. The prompt carried the lead's decision to record; it carried no hoped-for verdict.

## Changed requirements
_None._ SHARED-DIAG-001 already demands the output. RH8031-001, RH8032-001, RH8033-001, RH8101-001, RH8108, RH8306-001, and SHARED-DOC-026 state nothing about a report in a marked part that contradicts it, so no spec was amended.

Change doc: the bullet *Generated parts*, entry 7 (new title, one row more in its first table, a second example with its table, the closing paragraph), the decision on marked parts (new title), and the rejected alternative.

## Examples for the tests
Entry 7 of the change doc, for SHARED-DIAG-001. Its first input is unchanged.

## For the implementer: RH8031 still reports on the keyword
Read in the code at b514598, not run. `RH8031ExtensionDeclarationsMustBeDocumentedAnalyzer` reports the `extension` keyword before it reaches the check for a marked part (`ExtensionDocumentation.IsDocumented == false`). In a marked part it therefore still reports:

- `/// <Include file='docs.xml' path='doc/markup/*'/>` on `extension(string value)`: a report this run adds (entry 2), which the change doc already denied for a marked part;
- `extension(long value)` without documentation: a report of `main`.

Row 19 says that all ten rules report nothing there, so the change doc says it for RH8031 too, and RH8031 needs the condition of row 19 as well, although the row lists only RH8032, RH8033, RH8101, RH8108, and RH8306 as open. Its tests are the last two rows of the second table of entry 7.

## Examples checked
- Entry 7, second example, and the new RH8032 row of the first: neither compiled nor run, because this part of the round may not build. *Before* is taken from reading the analyzers, from entries 1, 2, and 4, and from the observation in `26-spec-checker.md` (`Casing`, `Generic`, `Joined`). *After* needs the code of row 19, which is not written yet. A test has to compile the example and check *Before* on `main`.
- `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, and `scripts/test.sh --project architecture` were not run. No requirement ID, `Uses` row, or code owner changed.

## Output questions
_None._

## Internal choices
- RH8031 on the keyword is included, as described above. Alternative: exclude it, which keeps a report this run adds in generated code and contradicts row 19.
- The change doc says that other rules are outside the change, and not what they report in a marked part, which is the known deviation in the register.

## Follow-up candidates
_None._
