Role: implementer
Commit: 2e9566c
Verdict: test disputed

Three of the handed-over tests (six data rows) fail for a reason in the test, not in the production code; see *Disputed tests or scope*. Every other test of the run passes. No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#1271

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/InitializerLayoutAnalysisUtilities.cs` | `IsAlignedAt` returns `false` for a token in front of which another token ends on its line (decision 9). `FindFirstComplexElementMisalignment` lost the unreachable recursion (decision 3) and the line conditions that follow from `IsAlignedAt` | SHARED-INIT-001, SHARED-INIT-002 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5301…Analyzer.cs` | Judges an assigned initializer from its opening brace, unless its braces stand on one line; reports no brace diagnostic on an assignment already reported as a misplaced member; marks a misplaced member with the diagnostic property `MisplacedMemberPropertyKey` (decision 10) | RH5301-001, RH5301-002, RH5301-003, RH5301-005 |
| `src/Reihitsu.Analyzer/Base/DiagnosticAnalyzerBase.cs` | `CreateDiagnostic` overload that takes properties | RH5301-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5301…CodeFixProvider.cs` | Formats the reported creation or assignment, or the one around a misplaced member, as the property says; Fix All is `DocumentOrderFixAllProvider` (decision 7) | RH5301-004, SHARED-FIX-002 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5303…Analyzer.cs` | Its own line conditions are gone; the shared check covers them | RH5303-001, RH5303-002 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5304…Analyzer.cs` | Checks the assignments of every object initializer, not only of one behind `new`; its own line conditions are gone | RH5304-001, RH5304-002 |

### Disputed tests or scope

See the shared section below.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

### Changes

The RH5301 analyzer and code fix, as above: the empty, the member, and the index initializer are one syntax kind, so none has a case of its own.

### Follow-up candidates

_None._

## Both issues

### Policy owners

- "First code on its line, in its column": `rg "IsAlignedAt\(" src` finds `InitializerLayoutAnalysisUtilities` as the one owner, used by RH5301, RH5303, and RH5304. `SyntaxTokenPositionUtilities.IsFirstOnLine` decides another question: a token behind the end of a multi-line comment is not first there, and is the first code here.
- The reason of an RH5301 diagnostic: `rg MisplacedMemberPropertyKey src` finds the analyzer, which sets it, and the code fix, which reads it.
- The token in front of a token: `SyntaxTokenNavigationUtilities.GetPreviousToken`, reused because its cost does not grow with the number of siblings.

### Production diff size

 6 files changed, 169 insertions(+), 167 deletions(-). No new type.

### Deleted special cases

_N/A._

### Tests run

All with `--configuration Debug`, except the self-hosting tests.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5301|FullyQualifiedName~RH5303|FullyQualifiedName~RH5304"` before the change: 100 failed, 300 passed, as the test handover says.
- The same filter with `|FullyQualifiedName~RH5111` after the change: 6 failed (the disputed rows), 951 passed, 957 in total.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5301|FullyQualifiedName~RH5303|FullyQualifiedName~RH5304"`: 2 passed. Only RH5301 has cost tests.
- `scripts/test.sh --project architecture`: 375 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed.

### Disputed tests or scope

1. **`RH5303…CodeInFrontTests.ExpressionsOfAComplexElementBehindOtherCodeAreReportedAndFixed` and `.BracesAndTheFirstExpressionOfAComplexElementBehindOtherCodeAreReportedAndFixed` (LF and CRLF).** Both assert that two single fixes are needed (`singleFixCount` 2) for two diagnostics in one `new Dictionary<int, int> { … }`. The run needs one: RH5303-005 says the fix lays out the reported *object creation*, the complex elements in it included, so the first fix corrects both. Failure: `Expected '2' iterations but found '1' iterations`. With the count set to 1 in a trial that was reverted, all 12 rows of the class pass, so the diagnostics and the fixed text are right as written. The number is the only thing to change.
2. **`RH5301…AssignedInitializerTests.TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` (LF and CRLF).** The verifier run in `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` passes: the diagnostics, the single fix, the Fix All, and the fixed text. The helper then applies the fix of the *first* diagnostic in document order to the raw text, and that is the object creation, whose fix is withheld for `/* x */` (SHARED-FIX-010), so it throws `No code fix action was registered for the diagnostic`. No production code can pass it: the withheld diagnostic starts in front of the fixable one. The test needs a check that does not take the first diagnostic.
3. **Scope, for the record:** the `CreateDiagnostic` overload is a new protected member of the base class of all analyzers. RH5301 is its only caller.

### Architecture findings

_None._

### Follow-up candidates

_None._
