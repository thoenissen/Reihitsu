Role: spec author
Commit: 7278df65 (production code as audited at da4470c)
Verdict: change doc written

Repair round 2, findings 1 to 3 of `10-auditor.md`, on the answers to the second batch. Where this file differs from `01-spec-author.md` and `03-spec-author.md`, this one holds. The change doc stays `Accepted`: every visible output change it lists has an answer. No intended fix or hoped-for verdict beyond the maintainer's answers was in the prompt.

## Changed requirements

- FMT-CLEAN-007 — A file ending in a directive keeps its final line break — changed: the text for a file of directives only stays as drafted, now recorded as maintainer decision 4 instead of an author decision; one example pair is new (finding 1).
- FMT-CLEAN-011 — No whitespace at the end of a directive line — changed: the condition that kept whitespace inside a token's own text is gone; the main statement now says that such whitespace is removed too. Its example pair and `Why:` follow (finding 2, maintainer decision 5).
- FMT-CLEAN-004, FMT-TAB-002, FMT-TAB-003, SHARED-FIX-003 — changed: the exception for the end of a directive's line now also covers the text of a token or of a literal that is not closed.
- RH5602-001 — clarified: the `Why:` no longer names a class that formatted code still reports; what is reported does not change. With nothing kept, SHARED-DIAG-010 needs no exception (finding 2).
- SHARED-DIAG-003 — changed: names RH5602 as an exception for the whitespace at the end of a directive's line, inside a `//` comment or a literal that is not closed (finding 3).
- Change doc: visible output change 4 and maintainer decisions 4 and 5 are new; the author decisions on token text and on files of directives only are gone; SHARED-DIAG-003 and FMT-TAB-003 are in the affected requirements.

FMT-PIPE-002 and FMT-PIPE-037 cite FMT-CLEAN-011 without the old exception and need no edit.

## Examples for the tests

FMT-CLEAN-007 (new pair), FMT-CLEAN-011 (token-text pair). Existing tests whose expectations change:

- `DirectiveLineEndWhitespaceTests.WhitespaceInsideTheTextOfADirectivesTokenStaysAndTheMessageBehindAShebangLosesIt`: `#:package x` and `#pragma foo "a` lose the whitespace; name and summary say the opposite now.
- `DirectiveLineEndWhitespaceTests.WhitespaceInsideAStringThatIsNotClosedStays` (three rows): the whitespace goes; name and summary as well.
- `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration`: `#:x` and `#pragma foo "a` above the member lose the whitespace; the summary as well. The two `#pragma warning` lines around the declaration stay as written.

Expectations that stay: `BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved` and `FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective` (now decided), and `VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed`. `VerifyFormatterRemovesWhitespaceAtTheEndOfDirectiveLines` (RH5602 formatter test) holds no token-text line; adding one proves that the formatter and the rule now agree.

More members where the audited formatter keeps the whitespace, each seen with three spaces and with a tab: `#pragma foo` followed by `"`, `"a\`, `'a`, `@"a`, `$"a`, `"""a`, or `"a" "b`; `#pragma warning disable "a`; `#pragma checksum "a`. In an inactive branch, `#:package x`, `#:package x "a`, and `#:`. The CLI skips a file with an inactive `#line 5 "a`, `#r "a`, `#load "a`, or `#if "a`, because the compiler reports an error there.

## Examples checked

- FMT-CLEAN-007, all blocks: `scripts/compile-fixture.sh`: compile. `scripts/format.sh`: each input gives its output, and a second run on every example changes nothing. Today's output is the example's.
- FMT-CLEAN-011, token-text pair, and the change doc's section 4: compile. `scripts/format.sh` on the code of da4470c keeps the whitespace in the token text, as expected before the change is built; the unchanged parts match, apart from the line break at the end of the file, which the blocks do not show.
- The change doc's decision 4: compiles, and `scripts/format.sh` gives the output shown.
- RH5602-001: `scripts/apply-fix.sh RH5602` on seven fixtures with token text (strings and a character literal that are not closed, `#:package x`) under LF and CRLF: 14 of 14 `fixed`.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

_None._

## Internal choices

- **SHARED-DIAG-003's exception covers a literal that is not closed as well as a comment**, although finding 3 names only the comment: RH5602 reports both. Alternative: the comment alone; rejected, the shared requirement would still forbid the other report.
- **FMT-CLEAN-007 gets an example pair**, so the answer has a seed. Alternative: the sentence alone.

## Follow-up candidates

_None._
