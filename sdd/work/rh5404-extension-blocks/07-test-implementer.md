Role: test implementer
Commit: (this commit; the parent is fbe47d2)
Verdict: tests written

Repair round for the disputed test in `06-implementer.md`. The prompt asked only for the test correction. It suggested two possible corrections; I picked one and judged it against the spec and the role file.

## Claim checked

The claim holds. The input `class {|RH5404:C|} { int _x; }; // note` is one line, so `VerifyCodeFixWithEndOfLine` (`tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs:122`) gives the fix the same bytes for both rows. `LineEndingUtilities.DetectEndOfLine` (`src/Reihitsu.Core/LineEndingUtilities.cs:58`) returns `Environment.NewLine` when the node has no line break trivia or token, which is `\n` on Linux. So the CRLF row asked for a line ending the document never had.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyCommentBehindTheSemicolonOfAClassIsFixed` (LF, CRLF), changed: the input and expected output now start with `namespace N;` and a blank line. The class stays top-level and on one line, with `;` and `// note` behind it. The document now has a line break, so the CRLF row checks that the fix keeps the document's line ending (FC-017). | RH5404-003, RH5404-004, RH5404-006 | `VerifyCodeFixWithEndOfLine` | passes |

The requirement tags and the spec example's behavior are unchanged: the class is reported, the fix lays it out, removes `;`, and keeps `// note` behind `}`.

## Not covered, and why
- I did not drop the CRLF row. Once the document has a line break, the row checks something real.
- I scanned every `endOfLine`-parameterized test in the file for a one-line input. The only other one is `VerifyDocumentationCommentInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix`. It asserts a diagnostic and no fix, so there is no output line ending to preserve. I left it unchanged.
- I could not watch the CRLF row fail against a fix that ignores the document's line ending, because that would mean changing production code. The two assertions that would catch it are `Verify` and the exact `Assert.AreEqual` on `ApplyCodeFixAsync` inside `VerifyCodeFixWithEndOfLine`, which compares line endings too.

## Commands
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404"`: Passed 162, Failed 0.
- `scripts/format.sh tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`: formatted 0 of 1 file(s).

## Follow-up candidates
_None._
