Role: test implementer
Commit: 9bb40394 (tests; specs as of 80406ead, production code unchanged)
Verdict: tests written

Answer 21 and decisions 30 and 31. The expected values come from FMT-UNSUP-027, FMT-UNSUP-001 to -007, SHARED-USING-009, SHARED-HEADER-006, SHARED-FIX-010, and visible output changes 15 and 16 of the change doc.

**Check that the expectations hold together.** After the values were written, the tests ran on a disposable copy outside the repository, now removed, with the shape added to the precheck, the using guard reading the text, and the special cases the change doc deletes switched off. All tests below pass there. So do the existing classes run on it, with the listed removals applied: RH7201 to RH7207, RH5050 to RH5053, RH3202, RH3201, RH5020, RH8303, RH5103, RH5119, RH5404, RH5412, RH5501, RH5513, RH5601, RH5602, and in the formatter project `BlankLine`, `UsingDirective`, `Precheck`, `DirectiveLineEnd`, `FinalLineBreak`. No test that is also on `main` needs another value.

## Tests

`AssertUnsupportedFor`, `AssertSupported`, and `AssertRuleResult` run LF and CRLF; the last two include a second pass that must not be refused.

### New: `UnsupportedSkippedTextTests` (formatter, 41 cases, 33 fail)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleSkippedTextIsUnsupported` (4) | FMT-UNSUP-027, FMT-UNSUP-001 | `AssertUnsupportedFor`, start position | all fail |
| `SpecExampleTextOfADirectiveACommentOrADisabledBranchIsSupported` | FMT-UNSUP-027; FC-003 | `AssertSupported`, `AssertRuleResult` | passes |
| `EveryTokenCanOwnTheText` (9: attribute list, extern alias, namespace head, opening brace, closing brace, top-level statement, switch section, accessor, comma in an expression) | FMT-UNSUP-027; FC-016, FC-027 | `AssertUnsupportedFor` | all fail |
| `WhatStandsNextToTheTextDoesNotMatter` (9: code, `//`, `/* */`, `///`, `/** */` in front of and behind the text, `#warning`, the `#if` group of visible output change 15) | FMT-UNSUP-027; FC-001 | same | all fail |
| `FirstSkippedTokenIsReported` (2) | FMT-UNSUP-027 | same | all fail |
| `TextBehindAMalformedReferenceAndADirectiveWithUnknownWordsIsReported` (2, `///` and `/** */`) | FMT-UNSUP-027; FC-039 | same | all fail |
| `MalformedReferenceIsSupportedInEveryDocumentationMode` (2, modes `Parse` and `Diagnose`) | FMT-UNSUP-027; FC-003 | `AssertSupported` | pass |
| `TextWithoutADirectiveIsUnsupportedWhereTheCompilerReportsNoError` | FMT-UNSUP-027, FMT-UNSUP-002 | both modes | fails |
| `TextInAConditionalBranchCountsOnlyWhereTheBranchIsCompiled` | FMT-UNSUP-027 | with and without the symbol | fails |
| `SpecExampleSyntaxErrorLeavesTheDocumentUnreportedAndTheNodeRefused` | FMT-UNSUP-027, FMT-UNSUP-002, FMT-UNSUP-007 | `FormatSyntaxTree`, `FormatNode`, `FindUnsupportedSyntax` | fails |
| `ShapeThatStartsFirstInTheTextIsReported` | FMT-UNSUP-027, FMT-UNSUP-001 | `AssertUnsupportedFor` | fails |
| `OutputNextToADirectiveWithUnknownWordsIsNotUnsupported` (3) | FMT-UNSUP-005; FC-038 | `AssertSupported` | pass |
| `SpecExampleEveryEntryPointRefusesTheWholeInput` | FMT-UNSUP-027, FMT-UNSUP-002, FMT-UNSUP-007 | all entry points, both query forms | fails |
| `SpecExampleTargetIsRefusedOnlyWhereOneOfItsTokensOwnsTheText` | FMT-UNSUP-027, FMT-UNSUP-003, FMT-UNSUP-007; FC-041 | `FormatNodeInDocumentAsync`, query | fails |
| `TargetWithTheTextInItsLeadingTriviaIsRefused` | FMT-UNSUP-027, FMT-UNSUP-003; FC-041 | `FormatNode` | fails |
| `FieldSplitBesideAMemberWithTheTextOnItsOwnLinesIsNotRefused` | FMT-UNSUP-027, FMT-PIPE-039 | `FormatNodeInDocumentWithContextAsync`, query | passes |

`FormatterTestsBase` gained the constant `SkippedTextReason`, next to those of the other shapes.

### New or changed elsewhere

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CliSkippedTextEndToEndTests.SkippedTextIsReportedAsUnsupported` (2: write mode, `--check`) | FMT-UNSUP-027 | `Program.Main` | both fail |
| `....SyntaxErrorAndWordsOfADirectiveAreNotReportedAsUnsupported` (2) | FMT-UNSUP-027; FC-003 | same | pass |
| `RH3202...VerifyFixIsWithheldOnlyForTheMethodThatHoldsSkippedText` (LF, CRLF; replaces `VerifyFixLeavesGapWithSkippedTextInFrontOfSwitchSectionAsWritten`) | SHARED-FIX-010, FMT-UNSUP-027 | `Verify`, Fix All included | both fail |
| `UsingDirectiveOrderingSafetySkippedTextTests.SkippedTextWithoutADirectiveIsUnsafe` (5) | SHARED-USING-009; FC-001, FC-026 | direct call, LF and CRLF | all fail |
| `....SkippedTextOutsideTheBlockOrInsideADocumentationCommentIsSafe` (4) | SHARED-USING-009; FC-003 | same | pass |
| RH7207 `...SkippedTextTests.SpecExampleBlockWithSkippedTextWithoutADirectiveIsReportedWithoutCodeFix` (4: `)` alone, `)` below a malformed `cref`; LF, CRLF) | RH7207-001, RH7207-004, SHARED-USING-009; FC-009 | `VerifyNoCodeFixIsOffered` | all fail: a fix is offered |
| `....BlockInOrderWithSkippedTextWithoutADirectiveIsNotReported` (2) | RH7207-001, SHARED-USING-009; FC-013 | `Verify` | both fail: reported |
| `....SpecExampleBlockBehindSkippedTextAtTheStartOfTheFileIsReportedAndFixed` (LF, CRLF) | RH7207-001, RH7207-004, SHARED-USING-009; FC-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `....BlockWithAMalformedReferenceInADocumentationCommentIsReportedAndFixed` (2) | RH7207-001, RH7207-004, SHARED-USING-009; FC-003 | same | pass |
| `HeaderElementBlankLineTestsBase.SpecExampleSkippedTextInAnotherGapChangesNothing` (once per rule RH5050 to RH5053) | SHARED-HEADER-006, SHARED-HEADER-004 | `VerifyFix` | pass |

Failing now: 33 formatter, 8 analyzer, 5 core, 2 CLI. Nothing else fails in the classes of *Commands*. `Reihitsu.ArchitectureTests` passes (375).

The three `DirectiveWithSkippedText...` tests of `UsingDirectiveOrderingSafetyTests` moved unchanged into the new core class, so the old file is that of `main` again.

## Removed, and why nothing is lost

Only tests of this run; none is on `main`.

- **`SkippedTextBlankLineTests`** (whole file): 143 cases that format a document with skipped text and expect output. The shapes the matrix needs — each header element, a member, a switch section, each kind of comment and directive next to the text — are rows of `EveryTokenCanOwnTheText` and `WhatStandsNextToTheTextDoesNotMatter`. The rest repeat one refusal, which looks at the text alone. Its four tests without skipped text (unknown directive, comment above one, malformed reference, disabled text) are the parts of the other-side example of FMT-UNSUP-027.
- **`UsingDirectiveSkippedTextTests`** (whole file, 45 cases): the same. The shape that moved a directive out of its `#if` group is a row of `WhatStandsNextToTheTextDoesNotMatter`. The using phase no longer sees such a block; what the guard answers for the fixes is pinned in the core and RH7207 classes. The block above a directive without skipped text, which is reordered, is pinned by `SpecExampleBlockAboveTheSameDirectiveWithoutSkippedTextIsReportedAndFixed`.
- **RH7207 `FormatterKeepsAReportedBlockWithADirectiveNextToSkippedText`**: a refused input is not one the formatter keeps.
- **RH5020 `SpecExampleCommentBelowSkippedTextIsReported` and RH8303 `SpecExampleDocumentationBelowSkippedTextIsReported`**: they pinned the exception of SHARED-DIAG-010 that decision 31 removes. The two rules do not change against `main`, and no requirement singles the shape out any more.

## Not covered, and why

- **The new shapes of decision 30 for RH7201 to RH7206, each rule on its own.** All seven fixes reach one call: `rg "CanOrganizeScopeUsings|CanSafelyReorder" src` gives `UsingDirectiveOrderingCodeFixProviderBase` (RH7201 to RH7206) and `RH7207...CodeFixProvider`, both of which ask `UsingDirectiveCodeFixUtilities.CanOrganizeScopeUsings`, which asks `UsingDirectiveOrderingSafety.CanSafelyReorder`. That each rule is wired to it is pinned by `BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix`, one per rule, unchanged.
- **RH5050 to RH5053 silent next to skipped text:** pinned by `SkippedTextWithoutASyntaxErrorSilencesTheRule`, `SyntaxError...`, and the tests of RH5050, RH5052, and RH5053, unchanged and passing.
- **Skipped text directly between two members of a type:** the compiler always reports CS1519 there (run), so the document is skipped for the syntax error.
- **Throw sites of `SyntaxNotSupportedException`:** the only one is the precheck's (`rg "SyntaxNotSupportedException\(" src`), and every refused test above reaches it.
- **`--suppress-unsupported`, `--dry-run`, the summary, and the Playground:** the same for every shape; pinned by `CliUnsupportedSyntaxEndToEndTests` and the Playground tests.
- **Every other fix that formats its result:** each asks `FindUnsupportedSyntax` (SHARED-FIX-010), pinned per rule by the existing tests; RH3202 shows the new shape once.
- **FC-040** is retired; **FC-042** has no test, since a deleted guard that stayed would change no output. The remaining classes need a rewrite of tokens, names, or literals, which this change does not hold.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedText"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720|FullyQualifiedName~SkippedText|FullyQualifiedName~RH505"
scripts/test.sh --project core --filter "FullyQualifiedName~UsingDirectiveOrderingSafety"
scripts/test.sh --project cli --filter "FullyQualifiedName~SkippedText"
scripts/test.sh --project architecture
```

Every new class is below the limit of RH2111 (`apply-fix.sh --diagnostics-only RH2111`). The RH3202 analyzer test class is far above it, as it is on `main`; the test there replaces a longer one of this run. The Release build shows no warning.

## Follow-up candidates

_None._
