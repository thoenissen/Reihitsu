Role: test implementer
Commit: 8573dfa878d9beb780b3e91e00e0c3dca2bea4ff
Verdict: reproduced

Issue: thoenissen/Reihitsu#1341, repair round 2, finding 2 of `16-auditor.md` (FC-046). Both parts reproduce through the RH8401 code fix. Six new test cases: five red, one green. No existing assertion changed; no output changes. The suggested change in `16-auditor.md` is the auditor's; no expected value comes from it.

## Tests

`DeepNestingTests` and `CodeFixCostTests` stand for the classes with the prefix `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashes` in `tests/Reihitsu.Analyzer.Test/Documentation/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeepNestingTests.VerifyFixIsOfferedInADocumentWithADeepExpression`, "Operator chain behind a conditional group" (the auditor's input) | FC-046 | `CodeFixRegistrationProcess` | red |
| the same, "Operator chain behind a #pragma" | FC-046 | the same | red |
| the same, "Call chain behind a #pragma" | FC-046 | the same | red |
| the same, "Operator chain without a directive" | FC-046, the holding side of the condition | the same | green |
| `DeepNestingTests.VerifyConditionalDirectiveInADeepExpressionWithholdsTheFixOfACommentWithXml` (the directive at the deep end must be found, not skipped) | RH8401-009 | the same | red |
| `CodeFixCostTests.OfferingTheFixOfEveryRemarkGrowsLinearlyWithTheNumberOfRemarksAndDirectives` (LF, CRLF) | FC-046 | `LinearCostVerifier` | red |

### How the red run looks

- **Stack overflow.** It cannot be caught, so the registration runs in a child process, as `CliDeepNestingEndToEndTests` does for the CLI. The child is `Reihitsu.Analyzer.Test.dll` itself, started through the entry point `Base/CodeFixRegistrationProcess.Main`; the project therefore sets `GenerateProgramFile` to `false`, which replaces the empty entry point the test SDK generates. The child registers on a thread with a stack of 1 MB, at 10,000 levels. The test host survives: each red case fails alone in about 0.7 s, and all 72 other cases of the run pass. The message is `Registering the fix must not end its process: Stack overflow.` with the first ten lines of the trace (`Repeated 2323 times`, `CSharpSyntaxNode.GetFirstDirective`, called from `RegisterCodeFixesCoreAsync`), expected exit code 0, actual 134.
- **Cost.** 250 and 2,000 remarks, each method in a `#region`, one registration per diagnostic: ratio 57 to 59 against a bound of 20 (linear is 8). The test stops at the first line ending in about 8 s; green it takes about 2 s for both.

Harness check, in a disposable worktree, now deleted: with a trial change all cases were green, and the cost ratio was 8.0 to 8.7 (wall clock) in three Release runs. A trial that only removed the recursion, and still searched per diagnostic, kept the cost test red (ratio 54). Each cost run parses a new document, so an answer kept per tree does not hide the cost of the first registration.

The cost class is in the `Cost` category, is serial, and is registered in `CostTestCategoryTests`. The deep-nesting class measures no time, so it runs in parallel in the default run.

## Not covered, and why

- Deep parentheses, brackets, and braces: the parser reports CS8078 first (`failure-classes.md`, *Cost on the analyzer path*).
- CRLF for the deep chains: depth, not trivia, decides; the cost test runs both line endings.
- Many directives in front of a conditional one at the end: the walk is the same full walk as with no conditional directive, through the same single call.
- Which fixes are offered or withheld: pinned by the 71 tests of `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests`, all green.
- Applying the fix and the analyzer: unchanged; the analyzer has its own cost test, green.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8401"`: 4 failed, 72 passed
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8401"`: 1 failed, 1 passed
- `scripts/test.sh --project architecture`: 368 passed

## Follow-up candidates

_None._
