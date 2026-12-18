Role: test implementer
Commit: 9d738ed
Verdict: #1552: tests written; #2059: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value comes from the spec diff's examples, the accepted change doc, or the padding method of 02-spec-author.md. For that method I formatted the same member without the attribute, its name padded to the same width, with `scripts/format.sh` on 9d738ed (fixtures under `/tmp/ti/`, outside the repository). The only exception is `SHARED-ATTR-018`'s merge (RH5531 fix), whose expected value is that requirement's text: the lists merge, and the initializer stays as written. No value was taken from a patched build (FC-035).

Every "fails" below was watched failing on 9d738ed for the issue's own difference. A formatter test fails with the accessor list laid out (`{`, `[A]`, `get;`, … on lines of their own) where the list should stay on the declaration's line. An analyzer test fails with an RH5527/RH5528/RH5530/RH5531 diagnostic that should no longer be reported (no `CS` diagnostic in any run). The RH5531 fix test has no diagnostic today. The RH5111 fix test shows the laid-out list. Every "passes" ran green on 9d738ed.

## thoenissen/Reihitsu#1552

### Tests

Formatter tests use `AssertRuleResult(input, expected)`, which checks LF and CRLF, a second pass, and `PhaseStabilityCheck`. Files:
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributedAccessorListInitializerTests.cs` (new), short form `AALI`
- `AutoAccessorListLayoutTests.cs` (same folder)
- `tests/Reihitsu.Formatter.Test/Regression/Structural/AttributeListStructuralFinalOutputTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AALI.InitializerExampleOfTheRequirement` (spec example: `P`, `U`, `V`, `W`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.MergedAccessorAttributeListStaysOnThePropertyLineBehindAMultiLineObjectCreation` (`[A, B]`, change doc `R`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.AttributedAccessorListStaysOnThePropertyLineBehindAMultiLineVerbatimString` (change doc `S`; FC-022) | FMT-BREAK-024 | AssertRuleResult (unchanged input) | fails |
| `AALI.…BehindALambdaBlock` (change doc `T`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…BehindAMultiLineCollectionExpression` (FC-027) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…BehindASwitchExpression` (FC-027) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…BehindAnAnonymousObjectCreation` (FC-027) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…BehindAMultiLineChain` (FC-027) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…BehindARawString` (content moves under the opening quotes; FC-022) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…WhenABlockCommentLineStandsInFrontOfTheEqualsSign` (`G`; the blank line in front of the comment is today's unattributed output; FC-019/FC-021) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…WithABlockCommentInFrontOfTheEqualsSignOnItsLine` (`K`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…WithADelimitedDocumentationCommentInFrontOfTheEqualsSign` (`/** e */`; relocated as without the attribute; FC-040 cell, parsed mode) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.…WithAPragmaDirectiveInFrontOfTheEqualsSign` (`H`; FC-005/FC-020) | FMT-BREAK-024 | AssertRuleResult (unchanged input) | fails |
| `AALI.…WithAConditionalDirectiveInFrontOfTheEqualsSign` (`D`, disabled text; FC-020) | FMT-BREAK-024 | AssertRuleResult (unchanged input) | fails |
| `AALI.…WhenTheEqualsSignIsJoined` (gap with no trivia, joined; FC-003 neighbour) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALI.AccessorListWithAttributedSecondAccessorStaysOnThePropertyLineBehindAMultiLineInitializer` | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.AccessorListWithAttributedInitAccessorStaysOnThePropertyLineBehindAMultiLineInitializer` | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.JoinedPropertyKeepsItsAttributedAccessorListOnItsLineBehindAMultiLineInitializer` (`public⏎X Y …`; wrapped head and multi-line value together) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AALI.AttributedAccessorListWithItsOpeningBraceOnALineOfItsOwnIsLaidOutBehindAMultiLineInitializer` (other side, FC-003) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALI.MultiLineAttributedAccessorListIsLaidOutBehindAMultiLineInitializer` (other side, FC-003) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALI.MultiLineAccessorListSplitsTheMergedAttributeListBehindAMultiLineInitializer` (split side of the merge, FC-003) | FMT-BREAK-032 | AssertRuleResult | passes |
| `AutoAccessorListLayoutTests.AttributedAutoPropertyWithMultiLineInitializerKeepsTheAccessorListOnItsLine` (**rewritten**: was `…IsLaidOut` and asserted the old laid-out output; now gets the new output and the FMT-BREAK-024 tag) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AttributeListStructuralFinalOutputTests.AccessorExampleOfTheRequirement` (**extended** with the spec diff's new member `X T { [A] [B] get; set; } = new X { A = 1 };` → `[A, B]`) | FMT-BREAK-032 | AssertRuleResult | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithInitializerOverTwoLines` (RH5530-001 example `T`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithObjectCreationOverSeveralLines` (change doc `P`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithObjectCreationOverSeveralLinesCrLf` | RH5530-001, SHARED-ATTR-006 | Verify (CRLF) | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForTwoAccessorAttributeListsOfPropertyWithObjectCreationOverSeveralLines` (change doc `T`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithEqualsSignOnTheNextLine` (change doc `V`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithRawStringInitializer` (`R`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithBlockCommentLineInFrontOfTheEqualsSign` (`G`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithBlockCommentInFrontOfTheEqualsSignOnItsLine` (`K`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithDelimitedDocumentationCommentInFrontOfTheEqualsSign` | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithPragmaDirectiveInFrontOfTheEqualsSign` (`H`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyNoDiagnosticForAccessorAttributeOfPropertyWithConditionalDirectiveInFrontOfTheEqualsSign` (`D`) | RH5530-001, SHARED-ATTR-006 | Verify | fails |
| `RH5530…AnalyzerTests.VerifyDiagnosticForAccessorAttributeOfMultiLineAccessorListWithInitializerOverTwoLines` (other side, FC-003) | RH5530-001 | Verify | passes |
| `RH5527…AnalyzerTests.VerifyReturnSpecifierOfAccessorOfPropertyIsJudgedWithoutItsInitializer` (SHARED-ATTR-006 example `U`, `V` not reported; `W` reported as written) | RH5527-001, SHARED-ATTR-006 | Verify | fails |
| `RH5528…AnalyzerTests.VerifyNoDiagnosticForMergedReturnSpecifierListOfPropertyWithInitializerOverTwoLines` (SHARED-ATTR-014 example `Q`) | RH5528-001, SHARED-ATTR-014 | Verify | fails |
| `RH5531…AnalyzerTests.VerifyDiagnosticForFollowingListOfAccessorOfPropertyWithInitializerOverTwoLines` (RH5531-002 example `U`, `V`) | RH5531-002, SHARED-ATTR-014 | Verify | fails |
| `RH5531…AnalyzerTests.VerifyDiagnosticForFollowingListOfAccessorOfPropertyWithInitializerOverTwoLinesCrLf` | RH5531-002, SHARED-ATTR-014 | Verify (CRLF) | fails |
| `RH5531…AnalyzerTests.VerifyNoDiagnosticForMergedListOfAccessorOfPropertyWithObjectCreationOverSeveralLines` (change doc `R`) | RH5531-001, SHARED-ATTR-014 | Verify | fails |
| `RH5531…AnalyzerTests.VerifyCodeFixMergesListsOfAccessorsOfPropertiesWithInitializersOverSeveralLines` (two diagnostics in one document; the harness also checks one-pass convergence and Fix All; FC-007/FC-008) | RH5531-002, RH5531-005, SHARED-ATTR-014 | Verify(source, fixed) | fails |
| `RH5531…AnalyzerTests.VerifyDiagnosticForMergedListOfMultiLineAccessorListWithInitializerOverTwoLines` (other side, FC-003) | RH5531-001, SHARED-ATTR-014 | Verify | passes |
| `RH5530…FormatterTests.VerifyFormatterKeepsAttributedAccessorListOfPropertyWithMultiLineInitializerOnItsLine` (FC-013) | — | VerifyFormatter(source) | fails |
| `RH5531…FormatterTests.VerifyFormatterMergesAccessorAttributeListsOfPropertyWithMultiLineInitializer` (FC-013) | — | VerifyFormatter(source, fixed) | fails |
| `RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests.VerifyFixKeepsAnAttributedAccessorListOnThePropertyLineBehindAMultiLineObjectCreation` (LF and CRLF rows; change doc *Code-fix results*; FC-032) | RH5111-004, FMT-BREAK-024 | VerifyCodeFixWithEndOfLine | fails (both rows) |

`RH5530…`, `RH5531…`, `RH5527…`, `RH5528…` are the existing classes under `tests/Reihitsu.Analyzer.Test/Formatting/` and `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`.

Existing tests whose output the change doc or the spec diff changes. I ran `rg` over every test project, also for laid-out attributed lists followed by `} =` or `} //`, and for attributed lists with an initializer that spans lines:
- `AutoAccessorListLayoutTests.AttributedAutoPropertyWithMultiLineInitializerIsLaidOut`: rewritten (above).
- `AttributeListStructuralFinalOutputTests.AccessorExampleOfTheRequirement`: extended (above).
- No analyzer test pinned a report under an initializer that spans lines. The existing RH5531 `int R { [A] {|#2:[B]|} get; set; } = 1;` and RH5528 `= 1; // c` tests stay as they are.
- `AttributedAutoAccessorsWithTrailingCommentInMultiLineListStartOwnLines` (list written over several lines, `} // trailing`) is the *keeps counts* side and stays.

### Not covered, and why

- **Value one line long**: pinned by `AutoAccessorListLayoutTests.SingleLineAttributedAutoPropertyWithInitializerRemainsUnchanged`.
- **List written over several lines** (`W`): it is part of `InitializerExampleOfTheRequirement`.
- **Core helpers** (`SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists`, `AttributeTargetUtilities.*`): no new Core test. Which helper carries the decision is the implementer's call (decision 8). The tests above reach every consumer through the analyzers, the code fixes, and the formatter. The existing Core tests in `SyntaxNodeUtilitiesTests` and `AttributeTargetUtilitiesTests` have no initializer that spans lines, so they pin nothing the change doc changes.
- **Node-level accessor and accessor-list targets** (`ReihitsuFormatterDetachedRootTests:209/225`, `RootConstruct.OneLineProperty`): `rg` finds no code fix that passes an accessor or an accessor list as its target (03-skeptic.md row 7, *Supported inputs*). The only detached `FormatNode` callers are RH5401 and RH5419, on expression-bodied get-only members, which have no accessor list. RH5111 is the caller that reaches the change, through `FormatNodeInDocumentAsync` (tested).
- **Events**: they have no initializer, and their accessors have bodies (FMT-BREAK-025).
- **`/** */` on a line of its own in front of `=`**: the `/** */` on the line (`E`) is moved onto a line of its own by the documentation-comment phase, so its output reaches that cell.
- **Documentation mode not parsed** (FC-040): every formatter test parses with the default options. The analyzer runs use the verifier's default.
- **RH5530/RH5527 fix not offered** where there is no diagnostic: that follows from the analyzer, and the harness does not run a fix without a diagnostic.
- **FC-046 (cost)**: applies only if the implementation adds a walk. Nothing to size before it exists. Left to the auditor.
- **FC-031 (stale summaries)**: no test can check it. 03-skeptic.md row 8 lists the summaries.
- **Matrices that do not apply**: *Documentation-comment ownership* (no declaration's first token moves); *Tokens that touch* (no `SyntaxFactory` node is built); *Picking the last element*; *Converted type*; *Anchor token*; *Both sides of a removed token* (03-skeptic.md).

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributedAccessorListInitializerTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests.AccessorExampleOfTheRequirement"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5530|FullyQualifiedName~RH5531|FullyQualifiedName~RH5527|FullyQualifiedName~RH5528|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests"
```

### Follow-up candidates

_None._ The blank line in front of a comment line before `=` is already registered by 03-skeptic.md. `AALI.…WhenABlockCommentLineStandsInFrontOfTheEqualsSign` pins it as today's unattributed output, as the change doc's *After* states.

## thoenissen/Reihitsu#2059

### Tests

File: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributedAccessorListJoinedDeclarationTests.cs` (new), short form `AAJD`. Every test uses AssertRuleResult (LF, CRLF, second pass, phase stability).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AAJD.JoinedDeclarationExampleOfTheRequirement` (spec example: wrapped `this`, `[[A]⏎long a]`, comment-kept `short`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.IndexerWithTwoWrappedParameterAttributeListsKeepsItsAttributedAccessorListOnTheJoinedLine` (`ulong`/`char`, FMT-BREAK-027 join) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.IndexerWithWrappedParameterAttributeListAndTrailingCommentKeepsItsAttributedAccessorListOnTheJoinedLine` (`byte`, `// e` stays behind the list; FC-021) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.IndexerWithDefaultValueWrappedBehindTheDotKeepsItsAttributedAccessorListOnTheJoinedLine` (`uint.⏎MaxValue`, FMT-BREAK-019/-061 join) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.IndexerWithDefaultValueWrappedInFrontOfTheDotKeepsItsAttributedAccessorListOnTheJoinedLine` (`sbyte⏎.MaxValue`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.IndexerWithWrappedMemberAccessInAParameterAttributeArgumentKeepsItsAttributedAccessorListOnTheJoinedLine` (`[A(int.⏎MaxValue)]`) | FMT-BREAK-024 | AssertRuleResult | fails |
| `AAJD.DeclarationsJoinedBeforeTheAccessorListLayoutKeepTheirAttributedAccessorListsOnTheJoinedLine` (modifier wrap `P`; two parameters `string`, FMT-BREAK-058) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AAJD.BlockCommentKeepingTheParameterAttributeListWrappedLaysOutTheAttributedAccessorList` (`/* c */`, kept side; FC-019) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AAJD.ConditionalDirectiveKeepingTheParameterAttributeListWrappedLaysOutTheAttributedAccessorList` (`#if`/`#endif`; FC-020) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AAJD.KeptWrapInsideAParameterAttributeArgumentListLaysOutTheAttributedAccessorList` (`[A(1,⏎2)]`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AAJD.LineBreakInsideTheAttributedAccessorListLaysTheListOut` | FMT-BREAK-024 | AssertRuleResult | passes |
| `AAJD.LineBreakInFrontOfTheOpeningBraceLaysTheAttributedAccessorListOut` | FMT-BREAK-024 | AssertRuleResult | passes |
| `RH5530…AnalyzerTests.VerifyDiagnosticForAccessorAttributeOfIndexerWithWrappedParameterAttributeList` (judged as written) | RH5530-001, SHARED-ATTR-006 | Verify | passes |
| `RH5530…AnalyzerTests.VerifyDiagnosticForAccessorAttributeOfPropertyWrittenOverTwoLinesInFrontOfItsAccessorList` (`int⏎W`, judged as written) | RH5530-001, SHARED-ATTR-006 | Verify | passes |
| `RH5531…AnalyzerTests.VerifyDiagnosticForMergedListOfAccessorOfIndexerWithWrappedParameterAttributeList` (judged as written) | RH5531-001, SHARED-ATTR-014 | Verify | passes |

Existing tests whose output changes: none found. `rg` over the formatter and CLI tests for attributed accessor lists behind a wrapped indexer head found only the comment-kept `WrappedDeclarationAccessorListLayoutTests` case (`int this[int a, // a⏎int b] { [System.Obsolete] get; set; }`, laid out). It is the *keeps counts* side, which stays. The `IndexerSignatureJoinedAfterAccessorListLayoutTests` cases have no accessor attribute, so they stay as they are.

### Not covered, and why

- **Other joins made before the layout** (explicit interface dot, qualified type, `global::`, type arguments, array rank, parameter modifier, cast, prefix operator, `nameof` in a default value): 03-skeptic.md lists them as holding today. Per *Size the matrix*, two representatives are tested (modifier, FMT-BREAK-058). They pass today and stay unchanged.
- **More kept wraps** (binary or ternary default, tuple type): they are the same *keeps counts* side as the comment, directive, and attribute-argument cases tested. The rewriter that lays out each default is not one the change touches.
- **`[A] /** d */⏎short a`**: the documentation-comment phase moves the comment first. 03-skeptic.md places that outside the change.
- **Analyzers and code fixes**: no change for this issue (the rules judge code as written). The three as-written tests above pin that side.
- **Node-level targets**: not involved (03-skeptic.md *Surfaces*).
- **FC-012/FC-010** (layout and attribute placement disagree, or a second pass moves `[B]`): every test above asserts the exact one-pass output and a stable second pass under LF and CRLF, through `AssertRuleResult`.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributedAccessorListJoinedDeclarationTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~IndexerWithWrappedParameterAttributeList|FullyQualifiedName~PropertyWrittenOverTwoLinesInFrontOfItsAccessorList"
```

### Follow-up candidates

_None._

## Whole run

- Focused runs on 9d738ed (timing log):
  - Formatter filter above (both issues' formatter tests and the two changed existing tests): 60 run, 35 passed, 25 failed. All 25 are new or changed tests marked "fails".
  - Analyzer filter above (all RH5527/RH5528/RH5530/RH5531 tests and the RH5111 assigned-initializer class): 131 run, 112 passed, 19 failed. A second run of the two CRLF variants: 2 failed. All 21 are new tests marked "fails", and no existing analyzer test failed.
- Formatting: `scripts/format.sh` was run over every changed test file. It changed only the two new formatter test files (final newline).
- No production code touched. No full build or default test run (the validator's job).
