Role: implementer
Commit: df8f0cd
Verdict: #1785: test disputed; #1636: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The skeptic's handover describes a narrow change. I treated it as a claim and checked it against the failing tests and the code.

## thoenissen/Reihitsu#1785

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationBraceLineBreakRewriter.cs` | `IsBracedTypeDeclaration` accepts `ExtensionBlockDeclarationSyntax`, so `NormalizeTypeBraces` (the existing `BracePlacer` path) places its braces and the first token behind `{`. Updated the class `<summary>` and the method `<summary>` (FC-031). | FMT-BREAK-002, FMT-BREAK-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | Removed the `declaration is not ExtensionBlockDeclarationSyntax` guard and its comment sentence. The RH5404-004 semicolon-trivia guard and the unsupported-syntax guard stay, and the remaining comment describes them. | RH5404-003, RH5404-004 |

### Policy owners
- `rg -n "ClassDeclarationSyntax or StructDeclarationSyntax" src` found two places:
  - `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration`: changed.
  - `FieldDeclarationSplitTransform` line 52: not involved, because an extension block holds no fields.
- `rg -n "ExtensionBlockDeclarationSyntax" src/Reihitsu.Formatter/Pipeline/LineBreaks` found `MemberLineStartRewriter` and `LineBreakListRewriter`. Both already override `VisitExtensionBlockDeclaration` and are unchanged.
- No private copy of brace placement was added. The change reuses `BracePlacer` through `NormalizeTypeBraces`.

### Deleted special cases
_N/A._ No shape is declared unsupported.

### Disputed tests or scope
- **`RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt`, the `CRLF` row** (`tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`, lines 624–655).
  - What the test does: its source `static class X { extension(int value) { … } }` holds no line break, so `ConvertEndOfLine(source, "\r\n")` leaves it unchanged, and the LF and CRLF rows pass the same input. The test then asserts that the fix writes `\r\n`.
  - What the spec says: FMT-PIPE-007 says the formatter "fall[s] back to `Environment.NewLine` when the input contains no line break at all". On this Linux host that is `\n`, and the fix writes `\n` (actual: `"static class X\n{\n    extension(int value)\n    {\n…"`). The test asserts the platform's fallback, not the input's line ending, so it would pass on Windows and fails on Linux.
  - The LF row passes, and the output matches the expected text apart from the line endings.
  - Remedy belongs to the test implementer. I did not change the test.

### Architecture findings
_None new._ The skeptic's finding, the separate kind lists, was decided narrowly (decision 7). This change follows that decision.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1636

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs` | `GetConstraintClauseAdapter` adapts `ExtensionBlockDeclarationSyntax`, so `EnsureGenericConstraintsOnNewLines` puts each `where` of a block on its own line. The class summary already says "every clause of a declaration that FMT-BREAK-023 covers" and needs no change. | FMT-BREAK-023 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs` | New `OnExtensionBlockDeclaration` handler, registered for `SyntaxKind.ExtensionBlockDeclaration`. It calls the shared `AnalyzeConstraintClauses`. `RecordStructDeclaration` stays unregistered (thoenissen/Reihitsu#1844). | RH5110-001, RH5110-003, RH5110-005 |

The RH5110 code fix is unchanged. It already reaches the block through `clause.Parent` and `FormatMemberOnLinesOfItsOwnAsync`.

### Policy owners
- `rg -n "GetConstraintClauseAdapter" src`: the one owner, in `GenericConstraintLineBreakRewriter`.
- `rg -n "AnalyzeConstraintClauses\(" src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs`: every handler, the new one included, calls the shared method.
- No other component decides which declarations own constraint clauses for the line-break phase. FMT-INDENT-017 is applied by the indentation phase, which is unchanged.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None new_ (see #1785).

### Follow-up candidates
_None._

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 23 insertions(+), 9 deletions(-). No new type and no new public member.

### Tests run
All runs are Debug builds. `scripts/build.sh --configuration Debug` gave 0 warnings and 0 errors. `scripts/format.sh` on the 4 changed files formatted 0 of 4.

```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.ExtensionBlockLayoutTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterNodeBraceTests.ExtensionBlockTargetGetsItsBracesPlaced"
```
Passed! Failed: 0, Passed: 27, Total: 27.

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
```
Failed! Failed: 1, Passed: 177, Total: 178. The one failure is `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt (CRLF)`, which is disputed above.

Full projects:
- formatter: Passed! Failed: 0, Passed: 7978.
- analyzer: Failed! Failed: 1, Passed: 13200, Total: 13201. The failure is the same disputed CRLF row.
- architecture: Passed! Failed: 0, Passed: 282.
- core: Passed! Failed: 0, Passed: 1001.
- cli: Passed! Failed: 0, Passed: 482, Skipped: 1, Total: 483.
