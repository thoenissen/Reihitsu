Role: implementer
Commit: 8405355
Verdict: #2117: test disputed (two RH5110 rows, one precheck test; every other test passes); #2118: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md`, `04-spec-author.md`, `05-test-implementer.md` (tests at 990fcc9), the change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, the spec diff, *Code-fix coverage* in `sdd/policy.md`, and `sdd/formatter-architecture.md`. The handed-over tests failed on the unchanged code as `05-test-implementer.md` says.

The change extends the one owner of the joined gaps. `JoinedGapUtilities.GetGap` states five new gaps, and `ContinuationJoinRewriter` joins them. The precheck's existing joined-gap walk (`PrecheckPhase.FindTriviaInJoinedGap`) refuses four of them through `GetJoinedGapReason`. No new type and no parallel path.

## thoenissen/Reihitsu#2117

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New members `TypeDeclarationKeyword`, `NamespaceKeyword`, `UsingDeclarationKeyword`, `RefTypeKeyword`; type summary | FMT-BREAK-066, FMT-UNSUP-017, FMT-UNSUP-024 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | `GetKeywordGapBehind` gains these rows: `namespace` of a `BaseNamespaceDeclarationSyntax`; `using` of a `LocalDeclarationStatementSyntax`; `ref`/`readonly` of a `RefTypeSyntax`; `scoped` of a `ScopedTypeSyntax`; and the type keyword through the new `IsTypeDeclarationKeyword`. That method covers `TypeDeclarationSyntax.Keyword`, a record's `Keyword` and `ClassOrStructKeyword`, and `EnumKeyword`, and excludes `ExtensionBlockDeclarationSyntax`. Summaries updated | FMT-BREAK-066 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | `IsJoinedGap` joins the three keyword gaps unconditionally. It joins `RefTypeKeyword` only when `WouldJoinAcrossUnjoinableTrivia` is false (see *Disputed tests or scope*). Type summary and remarks updated | FMT-BREAK-066 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | New reason constants `TypeDeclarationKeywordCommentReason`, `NamespaceKeywordCommentReason`, `UsingDeclarationKeywordCommentReason` | FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.JoinedGap.cs` | `GetJoinedGapReason` maps the three gaps to their reasons. `RefTypeKeyword` has no reason because FMT-UNSUP-024 refuses it. The summary says so | FMT-UNSUP-017, FMT-UNSUP-024 |

The precheck needs no new code for these cases:
- **A comment behind a using declaration's `using`.** It keeps FMT-UNSUP-004's reason through the existing candidate order. FMT-UNSUP-004 is listed in front of FMT-UNSUP-017, so it wins at the same trivia.
- **A region directive in the new gaps.** It gets the row's reason, because FMT-UNSUP-023 is listed last.

### Tests run

- Formatter focused filter (`DeclarationKeywordJoinTests|PatternDesignationJoinTests|UnsupportedDeclarationKeywordAndDesignationCommentTests|DeclarationTypeNameJoinTests`): 163 total, 162 passed, 1 failed. The failure is `FindUnsupportedSyntaxAnswersForABuiltNode`, which is disputed below.
- Analyzer focused filter (the command in `05-test-implementer.md`): 19 total, 17 passed, 2 failed. Both failures are `RH5110…VerifyFixJoinsTheLineBreakBehindTheClassKeyword` (LF, CRLF), which are disputed below.
- CLI filter `CliDeclarationKeywordAndDesignationCommentEndToEndTests`: 6 passed.

### Disputed tests or scope

1. **`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixJoinsTheLineBreakBehindTheClassKeyword` (LF, CRLF).**
   - The test asserts that the fix turns `class⏎    C<T> where T : class` into `class C<T>⏎    where T : class`.
   - The spec says otherwise. RH5110-003 (*In front of the first clause*) says the code in front of the first clause keeps its code and its lines, "also where formatting the document would … join a line break inside it (FMT-PIPE-038)". The fix calls `FormatAroundPartsAsync(…, keepsLineBreaksInParts: true, …)`, so the header is a part whose line breaks stay. The header's later line `    C<T>` starts right of the declaration's indentation, so *Code that cannot keep its lines* does not apply.
   - The actual result is `class⏎    C<T>⏎    where T : class`. That is RH5110-003's output, and the same as the change doc's own *before* for RH5110.
   - So the change doc's *Code-fix results* entry for RH5110 is wrong as well. RH5110's output does not change with this run.
   - Route to the test implementer: change the expected value to the kept header, or remove the test. The change doc's RH5110 bullet goes to the spec author.
2. **`UnsupportedDeclarationKeywordAndDesignationCommentTests.FindUnsupportedSyntaxAnswersForABuiltNode`.**
   - The test throws `NullReferenceException` inside `FindUnsupportedSyntax` at `node.DescendantNodesAndSelf()`, because the node it passes is `null`.
   - The first assert, a class, passes. The second builds its node with `SyntaxFactory.ParseMemberDeclaration("namespace /* c */ N { }")`, which returns `null` for a namespace, so the input is not a namespace node.
   - A namespace node from `SyntaxFactory.ParseCompilationUnit(...).Members[0]` would test what the test means to test. The namespace shape itself is covered and passes in `SpecExampleCommentBehindTheNamespaceKeywordIsUnsupported`, `EveryTriviaBehindANamespaceKeywordIsUnsupported`, and `NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape`.
   - Route to the test implementer.
3. **Scope: the guard on `RefTypeKeyword`.** In `ContinuationJoinRewriter.IsJoinedGap`, `RefTypeKeyword` shares the `StatementSemicolon` arm and is joined only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` is false.
   - Why the guard is needed: FMT-UNSUP-024 refuses the inside of a `ref` or `scoped` type only through the declaration that owns the type (`FindTriviaInsideDeclarationType`). A node-level root inside the type, such as a `RefTypeSyntax` passed to `FormatNode`, holds no owner and is not refused (FMT-UNSUP-003). Both tokens of the gap are still inside that root, so without the guard the join would pull `int` behind a `//` comment (FC-004).
   - It is an existing, cheap syntactic check, and no test pins the case.
   - The alternative is to declare these gaps in FMT-UNSUP-017 too, with no reason of their own. That is a spec decision, so I did not take it.
   - The change doc's *Special cases* names this check only for the declared gaps, and the lead may want the spec author to name this use under *Checked and kept*.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New member `PatternDesignation` | FMT-BREAK-067 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | `GetGapInFrontOf` gains an `IdentifierToken`/`UnderscoreToken` arm. It returns `PatternDesignation` when the token's parent is a `SingleVariableDesignationSyntax` or `DiscardDesignationSyntax` whose parent is a `RecursivePatternSyntax` or `ListPatternSyntax`. Summary updated | FMT-BREAK-067 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | `IsJoinedGap` joins `PatternDesignation` | FMT-BREAK-067 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs`, `PrecheckPhase.JoinedGap.cs` | New `PatternDesignationCommentReason`, mapped in `GetJoinedGapReason` | FMT-UNSUP-017 |

FMT-BREAK-028's `when` placement needed no change. The case-label rule already reads the lines the join leaves.

### Tests run

Every #2118 test in the focused formatter, analyzer (RH5302, RH5306), and CLI filters passes.

### Disputed tests or scope

_None._

### Follow-up candidates

_None._

## Whole run

### Policy owners

- `rg -n "RefTypeSyntax|ScopedTypeSyntax|NamespaceKeyword|UsingKeyword, LocalDeclaration|\.UsingKeyword|ClassOrStructKeyword|\.Designation" src/Reihitsu.Formatter src/Reihitsu.Core`
  - The line-break policy for these gaps has one owner, `JoinedGapUtilities.GetGap` (with `ContinuationJoinRewriter`). It also serves the precheck and `ListElementInteriorJoinRewriter.IsOwnedGap`, which leaves every stated gap to its owner, so the lambda `ref⏎int ()` inside an argument moves from FMT-BREAK-015 to this gap with the same output.
  - The other hits own other decisions: spacing (`PrefixKeywordSpacingRule`, `KeywordSpacingRule`, `DeclaredNameSpacingRule`) and attribute targets (`AttributeTargetUtilities`). None of them is a copy of the join decision.
- `rg -n "FindTriviaInsideDeclarationType|GetDeclaredType"`: FMT-UNSUP-024's owner is unchanged and reused for the `ref` gaps.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 5 files changed, 130 insertions(+), 23 deletions(-). Most of it is XML documentation. There is no new type. There is one new private method, `JoinedGapUtilities.IsTypeDeclarationKeyword`, and there are five new enum members and four new reason constants.

### Deleted special cases

_N/A._ The change doc's *Special cases → Deleted* lists none.

### Tests run (whole projects, Debug)

- `scripts/test.sh --configuration Debug --project formatter`: Failed 1, Passed 9727, Total 9728. The failure is `FindUnsupportedSyntaxAnswersForABuiltNode` (disputed, item 2).
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 2, Passed 16508, Total 16510. The failures are the RH5110 LF and CRLF rows (disputed, item 1).
- `scripts/test.sh --configuration Debug --project cli`: Passed 501, Skipped 1, Total 502.
- `scripts/test.sh --configuration Debug --project core`: Passed 1007.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302.
- `scripts/format.sh` over the five changed files: 0 of 5 changed.

### Architecture findings

_None._
