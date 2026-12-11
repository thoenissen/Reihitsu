Role: test implementer
Commit: 99b09ef
Verdict: tests written

I worked from `00-lead.md`, handovers 01 to 04, the change doc `sdd/changes/2026-12/rh5113-fix-guards.md`, and `sdd/specs/analyzer/RH5113.md`. My prompt carried no intended fix or suspected cause.

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs`, in one class (`BatchCodeFixTestsBase`). On the unchanged code, 26 cases fail (11 tests) and 52 pass. Every failure is in the verifier's code-fix stage: the analyzer reported exactly the marked diagnostics, and the document stayed unchanged because no fix was offered. That is the difference the issue describes. Each helper's fixture checks (parse error present or absent, warning location) passed before the failure.

## Tests

`Helper` names: `VCF-EOL` = `VerifyCodeFixWithEndOfLine`; the other three are new private helpers in the class:
- `VCF-SyntaxError` = `VerifyCodeFixInAFileWithASyntaxError`. It asserts that the file holds a parse error, runs `Verify` with `CompilerDiagnostics.None`, then applies the fix raw N times and compares exactly, line endings included.
- `VNoFix-SyntaxError` = `VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError`. It asserts a parse error inside the reported declaration's span, then `VerifyNoCodeFixIsOffered` with `CompilerDiagnostics.None`.
- `VCF-DocMode` = `VerifyCodeFixInDocumentationMode`. It optionally asserts where a parser warning lies and that the declaration holds no error, runs `Verify` with a documentation-mode transform, then applies the fix raw through `GetCodeFixActionsAsync` in that mode and compares exactly.

Every test runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration` (rewritten from `SpecExampleNoFix…`) | RH5113-005 | VCF-EOL | fail |
| `SpecExampleFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators` (rewritten from `NoFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators`; tags SHARED-FIX-010 and FMT-UNSUP-010 dropped) | RH5113-005 | VCF-EOL | fail |
| `SpecExampleFixIsOfferedForAPropertyWithACommentBehindTheEqualsOfItsInitializer` | RH5113-005 | VCF-EOL | fail |
| `FixIsOfferedForADeclarationWithADocumentationStyleCommentInsideItsVariableDeclaration` (`int /** c */ _a`; Parse, Diagnose, None) | RH5113-005; FC-040 | VCF-DocMode | fail |
| `FixIsOfferedForTheDeclarationWithoutTheComment` (renamed from `SpecExampleFixIsOfferedForTheDeclarationWithoutTheComment`; tag RH5113-004 → RH5113-003, assertion unchanged) | RH5113-003 | VCF-EOL | pass |
| `SpecExampleFixIsOfferedInAFileWithASyntaxErrorOutsideTheDeclaration` (replaces `NoFixIsOfferedInAFileWithASyntaxError`) | RH5113-006 | VCF-SyntaxError | fail |
| `SpecExampleFixIsOfferedForADeclarationBelowAMergeConflictMarker` | RH5113-006 | VCF-SyntaxError | fail |
| `SpecExampleNoFixIsOfferedForADeclarationEndingInAnUnterminatedLiteral` (rows `"abc`, `'a`, `$"abc`, `"""abc`, `$"""abc`) | RH5113-006; FC-022, FC-004 | VNoFix-SyntaxError | pass |
| `NoFixIsOfferedForAPropertyWhoseInitializerEndsInAnUnterminatedLiteral` | RH5113-006; FC-027 (property kind) | VNoFix-SyntaxError | pass |
| `SpecExampleNoFixIsOfferedForADeclarationWhoseGapHoldsTriviaOfAMissingToken` (`M(1` / `] ;`) | RH5113-006; FC-001, FC-004 | VNoFix-SyntaxError | pass |
| `SpecExampleNoFixIsOfferedForADeclarationWhoseGapHoldsASkippedToken` (`) ;`) | RH5113-006; FC-004 | VNoFix-SyntaxError | pass |
| `SpecExampleNoFixIsOfferedForADeclarationWhoseInitializerHasNoValue` (`int _a =`) | RH5113-006; FC-003 | VNoFix-SyntaxError | pass |
| `NoFixIsOfferedForADeclarationWhoseGapHoldsAMergeConflictMarker` | RH5113-006; FC-004 | VNoFix-SyntaxError | pass |
| `FixIsOfferedForEveryDeclarationKindInAFileWithASyntaxErrorOutsideIt` (delegate, event field, property) | RH5113-006; FC-016/FC-027 (*Parents of the handled node*, dispatch kinds) | VCF-SyntaxError (3 raw fixes) | fail |
| `FixIsOfferedForADeclarationWhoseSemicolonSharesItsLineWithABrokenMember` (`;` ⏎ ` void M(`) | RH5113-006, SHARED-FIX-007 | VCF-SyntaxError | fail |
| `FixAllInAFileWithASyntaxErrorFixesOnlyTheDeclarationsWithoutOne` | RH5113-006, SHARED-FIX-002; FC-008 | `Verify` with `MarkupMode.Allow` on the fixed state, 1 incremental and 1 Fix All iteration; then raw single fix, then `TryApplyCodeFixAsync` must return null | fail |
| `FixIsOfferedBelowAMalformedDocumentationCommentInAFileWithASyntaxError` (warning in the leading trivia, Diagnose) | RH5113-006; FC-003 | VCF-DocMode | fail |
| `FixIsOfferedForADeclarationThatHoldsAWarningInAFileWithASyntaxError` (`private /// <summary>A</summar>` ⏎ `int _a`; the warning lies inside the declaration span, Diagnose) | RH5113-006; FC-003 | VCF-DocMode | fail |
| `FixIsOfferedBelowAMalformedDocumentationCommentInAFileWithoutASyntaxError` (skeptic's candidate 8) | RH5113-003 | VCF-DocMode | pass |

Harness check. In a separate, since-removed worktree (`/tmp`), I made a throwaway local patch, never committed. It dropped the `FindUnsupportedSyntax` condition and the `FormatsThroughFormatter` override, and withheld on an error in the declaration with its outer trivia stripped. Under it, all 78 cases passed. That showed the harness mechanics work: the iteration counts, the raw apply path, and the documentation-mode locator. It found one harness defect of mine, which I fixed: the locator first picked the parser's missing `;` of `void M(`. The expected values come from the spec examples, not from that patch.

A second throwaway run without any syntax-error check failed all 22 withheld and Fix All cases. So the withheld tests do catch a guard that is dropped outright.

## Not covered, and why

- *Trivia in a gap* (comment, `/** */`, directive, disabled text in front of `;`): the gap stays unreported, unchanged by this run, and is already pinned by `VerifyNoDiagnosticWhenCommentSitsInSemicolonGap`, `VerifyNoDiagnosticWhenDirectiveSitsInSemicolonGap`, `VerifyNoDiagnosticWhenDisabledTextSitsInSemicolonGap`, and `VerifyNoDiagnosticWhenCommentPrecedesTheSemicolon`.
- One-pass convergence in error-free files and Fix All of several fields: already pinned by `GetFixAllScenario` and `FixAllOfTwoFieldsChainedAcrossLinesBeforeAThirdFieldEqualsTheSingleFixesInOneIteration`. Every new `Verify` call re-analyzes the fixed state.
- The skeptic's further refused shapes (`private /* c */ int _a` behind `int _x;`, `#region` in a lambda body, `event Action /* c */ E`): the dropped guard is a single `FindUnsupportedSyntax` call on the declaration, so every refused shape reaches the same call site. Three spec examples plus the `/** */` case cover it. The shared-line separation is pinned by `VerifyFixSeparatesADeclarationFromAMemberInFrontAcrossAComment`.
- Formatter parity (`RH5113DeclarationSemicolonMustStayOnDeclarationLineFormatterTests`): the formatter output does not change (change doc), so no formatter test changes.
- Matrices that do not apply:
  - *Converted/declared type*, *Picking the last element*, *Tokens that touch*, *Documentation-comment ownership*, *Anchor token*, and *Directive in an ordering move*: the change neither moves, builds, nor picks tokens.
  - *Cost*: the change adds no walk per node beyond one declaration's diagnostics.
- Unsupported-shape classes FC-038 to FC-043: the run declares no shape and deletes a refusal.
- FC-018 and FC-036 (renames), FC-010 to FC-012 (formatter stability): not reachable.
- FC-031 (stale comments): the comment at the registration guard and the `FormatsThroughFormatter` remarks name RH5113-004. That is for the implementer and the auditor; it is not testable.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests"
scripts/test.sh --project architecture
```

Architecture tests: 282 passed on this tree. No RH5113-004 tag remains, and RH5113-005 and RH5113-006 are covered.

## Follow-up candidates

_None._
