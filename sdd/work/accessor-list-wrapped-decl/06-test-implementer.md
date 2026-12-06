Role: test implementer
Commit: 313f14a
Verdict: tests written

The prompt carried no intended fix, suspected cause, or verdict. I worked from `00-lead.md`, `02-`, `04-`, `05-spec-author.md`, `03-skeptic.md`, the accepted change doc `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, and FMT-BREAK-024 in `sdd/specs/formatter/line-breaks.md`. Every expected value comes from the spec example, the requirement's text, the change doc's *After*, or, for parts of the output the change does not touch (columns of the declaration's own lines, the disabled branch, the initializer's line), from today's output on `main` code. I measured that output with `scripts/format.sh` on a compiling fixture. No expected value comes from patched code.

Every new test that asserts a changed output fails on 313f14a. I checked each failure mechanically: after I collapse the expanded list in the actual output to `{ … }`, the actual output equals the expected output byte for byte. The one exception is the binary-initializer test, where the remaining difference is the `+` column. It follows the moved `1` (FMT-INDENT-018: column 26 instead of 8). The two code-fix tests and the RH5408 parity test fail in the same way, with only the expanded list as the difference. `scripts/test.sh --project architecture`: 282 passed.

## Tests

`AssertRuleResult` checks LF and CRLF, the second pass, and per-phase stability, so every formatter row below covers FC-010 too.

New file: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/WrappedDeclarationAccessorListLayoutTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WrappedDeclarationAccessorListLayoutTests.SpecificationExampleOfDeclarationsThatStayOverSeveralLines` | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListOnTheNameLineBehindAnEndOfLineCommentStays` (`//` cell, list written on the line) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ExpandedListWithInitializerBehindAnEndOfLineCommentJoinsTheNameLine` (change-doc member `Q`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…PartlyWrappedListBehindAnEndOfLineCommentJoinsTheNameLine` (`V { get;⏎set; }`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…OneLineListBelowTheNameBehindAnEndOfLineCommentJoinsTheNameLine` (`W⏎{ get; set; }`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListWithAccessorModifierBehindADelimitedCommentStaysOnTheNameLine` (`/* */` on the line, `private set`) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ExpandedListBehindADocumentationStyleDelimitedCommentJoinsTheNameLine` (`/** */`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListBehindADelimitedCommentSpanningLinesStaysOnTheCommentsLastLine` | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ExpandedListOfTheActiveNameBetweenConditionalDirectivesJoinsTheNameLine` (`#if X`/`#else`, the disabled copy kept) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ExpandedListBehindDisabledTextJoinsTheNameLine` (`#if false`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListBehindAPragmaDirectiveStaysOnTheNameLine` | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ListBehindACommentInsideATypeArgumentListStaysOnTheNameLine` (`>` column unchanged) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListBehindACommentInsideATupleTypeStaysOnTheNameLine` (`int)` column unchanged) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListBehindAnEndOfLineCommentKeepsAWrappedBinaryInitializerAlignedToItsLeftOperand` (`+` under `1`, column 26) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListFollowedByACommentAndAnInitializerOnTheNextLineStaysOnTheNameLine` (`Q { get; set; } // t⏎        = 5;`) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ListOfAPartialPropertyBehindAnEndOfLineCommentStaysOnTheNameLine` (FC-024) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ExpandedInitOnlyListOfARecordPropertyBehindAnEndOfLineCommentJoinsTheNameLine` | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListOfAnIndexerWithAWrappedBinaryDefaultValueStaysOnTheClosingBracketLine` | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListOfAnIndexerBehindACommentInFrontOfTheOpeningBracketStaysOnTheParameterListLine` (`this /* c */⏎[byte a]`) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ListOfAnIndexerBehindAVerbatimStringSpanningLinesStaysOnTheLiteralsLastLine` (FC-022) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ListOfAnIndexerBehindARawStringSpanningLinesStaysOnTheClosingQuotesLine` (FC-022) | FMT-BREAK-024 | `AssertRuleResult` (unchanged) | fail |
| `…ExpandedListOfAnExplicitInterfaceIndexerWithOneParameterPerLineJoinsTheClosingBracketLine` (FC-024) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ExpandedListOfAnAbstractIndexerWithOneParameterPerLineJoinsTheClosingBracketLine` | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `…ListWithAnAttributedAccessorBehindAnEndOfLineCommentIsLaidOut` (other side: attribute) | FMT-BREAK-024 | `AssertRuleResult` | pass |
| `…ListWithAnInteriorCommentBehindAnEndOfLineCommentIsLaidOut` (other side: comment in the list) | FMT-BREAK-025 | `AssertRuleResult` | pass |
| `…ListBehindADelimitedCommentInFrontOfTheOpeningBraceIsLaidOut` (`int Q /* q */ { get; set; }`, not decided: characterization) | — (characterization; no tag, per 04-spec-author) | `AssertRuleResult` | pass |
| `…ListBehindADelimitedCommentInFrontOfTheOpeningBraceOfAWrappedDeclarationIsLaidOut` (`Z1 /* gap */`, characterization) | — (characterization) | `AssertRuleResult` | pass |
| `…ListBehindADirectiveInFrontOfTheOpeningBraceOfAWrappedDeclarationIsLaidOut` (`#if`/`#endif` on own lines in front of `{`, characterization) | — (characterization) | `AssertRuleResult` (unchanged) | pass |
| `…FormatNodeJoinsTheExpandedListOfAPropertyBehindAnEndOfLineComment` (FC-028, LF and CRLF) | FMT-BREAK-024 | `ReihitsuFormatter.FormatNode` | fail |
| `…FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly` (FC-028, FC-030, LF and CRLF) | FMT-BREAK-024 | `ReihitsuFormatter.FormatNodeInDocumentAsync` | fail |
| `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListKeepsTheListOnTheClosingBracketLine` (**updated**, renamed from `AutoIndexerWithMultiLineParameterListIsLaidOut`; now asserts the input unchanged) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `AutoPropertyTrailingCommentTests.RefusedJoinSignatureWithTrailingCommentKeepsTheListOnTheNameLine` (**updated**, renamed from `RefusedJoinSignatureWithTrailingCommentRemainsUnchanged`) | FMT-BREAK-024 | `AssertRuleResult` | fail |
| `LineBreakRewriterTests.CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine` (**updated**, renamed from `DoesNotCollapseAutoPropertyWithRefusedJoinSignature`; asserts `string> Prop{get;set;}` exactly, as the phase writes it, instead of the vacuous `DoesNotContain`, per FC-017) | FMT-BREAK-024, FMT-BREAK-031 | `ExecuteLineBreakPhase` | fail |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyCodeFixPutsTheAccessorListOfAPropertyBehindAnEndOfLineCommentOnTheNameLine` (change-doc RH5111 example; LF and CRLF DataRows; one-pass, FC-007) | RH5111-004, FMT-BREAK-024 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyEachCodeFixPutsTheAccessorListsOfPropertiesBehindEndOfLineCommentsOnTheirNameLines` (two diagnostics, one list written on the line and one expanded; Fix All through `Verify` plus one fix after the other, FC-008; LF and CRLF) | RH5111-004, FMT-BREAK-024 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `RH5408SimpleAutoPropertiesShouldBeSingleLinedFormatterTests.VerifyFormatterPutsTheListBehindAWrappedSignatureOnTheNameLineWithoutDiagnostic` (FC-013: neither input nor output reported, LF and CRLF) | FMT-BREAK-024, RH5408-002 | `FormatterTestsBase<RH5408>.VerifyFormatter(source, fixedSource)` | fail |

## Scenarios (bug fix)

_N/A._ This is a behavior change.

## Not covered, and why

- **Test values already pinned** (coverage-first):
  - Event accessor lists: `AutoAccessorListLayoutTests.AutoEventAccessorListRemainsUnchanged`.
  - A `//` comment in front of `{` (`int R // r⏎{ get; set; }`): `AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsLaidOut`.
  - A comment on its own line in front of `{`: `CommentBeforeBraceBlankLineTests`.
  - A declaration the phase joins, with its list (FMT-BREAK-024's first qualifier): every test in `WrappedIndexerAccessorListLayoutTests`, `DeclarationTypeNameJoinTests` (`P { get; set; }` at lines 240/251/286), and `LineBreakRewriterTests.CollapsesAutoPropertyWithJoinableWrappedSignature`.
  - The two existing examples of FMT-BREAK-024 (`int P⏎{ get; set; } = 5`, `int Q { get;⏎set; }`): already tagged tests. None changes.
- **Container of a property** (class, struct, record, interface): one call site, no parent check. `rg "_accessorListLayout.Apply" src/Reihitsu.Formatter` gives two call sites: `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration` for every `PropertyDeclarationSyntax`, whatever its parent, and `DeclarationBraceLineBreakRewriter.NormalizeDeclaration` for every `IndexerDeclarationSyntax`. Both call `AccessorListLayout.Apply`. I tested a class, a record, a partial class, an interface, and an abstract class, but not a struct separately. Property and indexer each have tests.
- **Accessor shapes**: `get;`, `get; set;`, `get; init;`, and `get; private set;` each appear in at least one test. All go through the same `CollapseAccessorTokensToSingleLine`.
- **Both sides of a removed token**: does not apply. The change removes no token.
- **Documentation-comment ownership, tokens touching after elastic trivia, picking the last element**: do not apply. No declaration, modifier, or attribute list moves, no fix builds nodes with `SyntaxFactory`, and no element is picked by position.
- **FC-038 to FC-043** (unsupported shapes): do not apply. This run declares nothing unsupported (change doc, *Decisions*). The planned declaration of a comment between type and name is a follow-up. When it lands, it will turn several tests here into refusals. That is expected and belongs to that change.
- **FC-018, FC-036** (naming): no rename is involved.
- **FC-023, FC-025, FC-026, FC-029**: no identifier rewrite, no expression body (the list has none), no re-resolution of repeated tokens, and no key/value layout.
- **FC-031, FC-015** (stale comments, shared predicate): for the implementer and the auditor. The skeptic names the comments in `AccessorListLayout` (summary and remarks), in `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`, and in RH5408's `IsEligibleSimpleAutoProperty`. RH5408 must keep its decision: `RH5408…AnalyzerTests.VerifyWrappedSignatureAutoPropertyIsNotFlagged` pins it, and so does the new RH5408 formatter test, which asserts no diagnostic.
- **Column of `= 5` in `…ListFollowedByACommentAndAnInitializerOnTheNextLineStaysOnTheNameLine`**: FMT-BREAK-024 does not decide this column. The test asserts today's column 8, the continuation of the declaration that starts in column 4. If the implementation moves it, that is a finding for the lead, not a value to adjust.
- **FC-032** (results gathered before the change): the change doc's measured fix sweep predates the code change. The validator re-runs it after the implementation.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~AutoPropertyTrailingCommentTests|FullyQualifiedName~LineBreakRewriterTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests|FullyQualifiedName~RH5408SimpleAutoPropertiesShouldBeSingleLined"
```

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
