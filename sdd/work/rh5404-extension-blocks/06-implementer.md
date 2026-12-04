Role: implementer
Commit: 04489fe
Verdict: #1446: tests pass; #1959: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The *Decisions taken* in `00-lead.md` (decision 2: RH5404 reads `OpenBraceToken`, no new helper) are lead decisions, not a handover's fix, and I followed them.

## thoenissen/Reihitsu#1446

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5404ElementMustNotBeOnSingleLineAnalyzer.cs` | New private `IsBraceSharingItsLine`: reports when both braces share a line (unchanged RH5404-001 case), or the first token behind `{` (`OpenBraceToken.GetNextToken()`) starts on `{`'s line, or the last token in front of `}` (`CloseBraceToken.GetPreviousToken()`) ends on `}`'s line. An empty body with braces on different lines (`GetNextToken()` is the `}`) is not reported. Comments and directives are trivia, so `GetNextToken`/`GetPreviousToken` skip them, which keeps the formatter output `class P1⏎{ /* c */⏎    int _a;⏎}` unreported (FC-013). | RH5404-005, RH5404-001 |

The code fix is unchanged: it already formats any reported `BaseTypeDeclarationSyntax`.

### Tests run
See *Whole run*. Every #1446 test passes.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None_ beyond the ones `00-lead.md` already lists.

## thoenissen/Reihitsu#1959

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5404ElementMustNotBeOnSingleLineAnalyzer.cs` | The early return `TypeDeclarationSyntax.SemicolonToken.IsKind(SemicolonToken)` is replaced by `OpenBraceToken.IsKind(SyntaxKind.OpenBraceToken) == false`, combined with the existing `IsMissing` checks. A semicolon behind `}` no longer exempts the declaration; `class C;` (no opening brace token) still returns early. | RH5404-006 (lead decision 2) |

### Tests run
See *Whole run*. Every #1959 test passes except the CRLF row below.

### Disputed tests or scope
- **Test:** `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyCommentBehindTheSemicolonOfAClassIsFixed`, data row `CRLF`. The `LF` row passes.
- **What it asserts:** the fix of the one-line document `class C { int _x; }; // note` writes `class C\r\n{\r\n    int _x;\r\n} // note`.
- **What happens:** the fix writes `\n` line breaks. The input has no line break at all, so `VerifyCodeFixWithEndOfLine` writes the same bytes for both rows. Only the expected output differs. The code fix gets its line break from `LineEndingUtilities.DetectEndOfLine`, which falls back to `\n` when the document has none. No fix can tell the two rows apart.
- **What the spec says:** RH5404-003 and RH5404-006 require only the formatter's layout without `;`, and the LF row checks that. FC-017 is about keeping a document's existing line break, and this input has none.
- **Why they disagree:** the CRLF row's input cannot carry its line ending. Other single-declaration RH5404 tests pass under CRLF because their input has more than one line. An example is `VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed`, which wraps the declaration in a class.
- **Owner:** the test implementer. I changed no test.

### Architecture findings
_None._ The finding from `03-skeptic.md` is resolved by lead decision 2. `rg -n "OpenBraceToken.IsKind" src` found these readers of "has a brace body", which now agree:
- `EmptyTypeDeclarationSemicolonAnalysisUtilities.cs:56`
- `OrderingDeclarationUtilities.cs:631`
- `RH2111TypesShouldNotExceedTheLineLimitAnalyzer.cs:64`
- the RH5404 analyzer

### Follow-up candidates
_None._

## Whole run

### Policy owners
- "Has a brace body": `rg -n "OpenBraceToken.IsKind" src` found the three owners listed above. RH5404 uses the same expression and adds no helper.
- "Token on a brace line" for types: `rg -n "GetNextToken|GetPreviousToken" src/Reihitsu.Analyzer/Rules/Layout` found no type-body helper that RH5404 could reuse, so the predicate stays a private method of the analyzer.

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: `1 file changed, 36 insertions(+), 11 deletions(-)`. No new type and no new public member.

### Deleted special cases
_N/A._ The run declares no shape unsupported (maintainer answer Q4).

### Tests run
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404"`: Failed 1, Passed 161, Total 162. The one failure is the disputed CRLF row.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 1, Passed 13692, Total 13693. Same single failure.
- `scripts/build.sh` (Release): 0 warnings, 0 errors.
- `scripts/test.sh --no-build --project selfhosting --filter "Name~RH5404"`: Passed 13, Failed 0. The repository's own source holds no newly reported shape.
- `scripts/test.sh --no-build --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on the analyzer file: `Formatted 0 of 1 file(s).`
- For FC-031, I rewrote the comments of `OnDeclaration` (the early return) and wrote the XML summary of the new method to match the code.
