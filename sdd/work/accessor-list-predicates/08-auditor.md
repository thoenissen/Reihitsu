Role: auditor
Commit: 3a00962badb1a3853c2510c94d2ad0f56f0d28da
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of thoenissen/Reihitsu#2024, lane bug fix.

- Head: `3a00962badb1a3853c2510c94d2ad0f56f0d28da`. The checkout is at the head, and the tree is clean.
- Base: `origin/main` is `e66029077294b23e701eaccc2a891546378ef5d1` (`git ls-remote`), and the head contains it (`merge-base --is-ancestor`).
- The diff matches the handovers:
  - production: 6 files under `src/`;
  - tests: 6 files under `tests/`;
  - the run's `sdd/work/` files.

  No spec, rule page, or change doc is touched.

Counterparts I opened outside the diff:

- `LineBreakBlockRewriter.VisitAccessorList` / `VisitEventDeclaration`, the other callers of `ShouldNormalizeAccessorListBraces`;
- `PropertyLayoutLineBreakRewriter` and `DeclarationBraceLineBreakRewriter`, the only callers of `AccessorListLayout.Apply`, which pass a property or an indexer;
- `AttributeTargetFormattingRewriter.StandsInOneLineProperty`;
- `TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase` and their code-fix bases, which call `IsAttributeListOnInlineAutoPropertyAccessor`;
- the RH5530 analyzer;
- `SyntaxTokenNavigationUtilities.GetPreviousToken`;
- `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, which forwards to `SyntaxTriviaUtilities`;
- `DeclarationModifierUtilities.GetFirstTokenBehindAttributeLists`;
- `GetOnlyMemberExpressionBodyRewriteUtilities`.

Equivalence, traced statically (check 1). Every caller's answer is unchanged.

- **`ShouldNormalizeAccessorListBraces`.** It keeps its guard for a null list or a missing `{`, then returns `!(auto && !interior)`. That has the same truth table as the old `interior → true; else !auto`.
- **`AccessorListLayout.Apply`.** It returns early for a null list or a missing `{`. So `ShouldNormalize… == false` there means exactly M2 (an auto list with nothing inside). This is why the deleted re-checks were redundant:
  - the interior re-check in `CanCollapseAutoAccessorListToSingleLine`;
  - the `IsAutoPropertyAccessorList` re-check in `CollapseAutoAccessorList`;
  - the attribute-list loop in `CollapseAccessorTokensToSingleLine`, which runs only when `HasAttributedAccessor` is false.
- **The RH5408 analyzer and fix.** `IsEligibleSimpleAutoProperty` now has the same conjuncts as the old `IsAutoPropertyAccessorList` check followed by `IsEligibleSimpleAutoProperty`, and as the fix's old `CanApplyCodeFix`. All conjuncts are free of side effects.
- **`GetPreviousToken` on the analyzer side.** The analyzer used Roslyn's `GetPreviousToken()` and now uses `SyntaxTokenNavigationUtilities.GetPreviousToken`. For the token in front of `{`, both return the nearest token with text, and both skip zero-width tokens.
- **`WouldJoinAcrossUnjoinableTrivia` on the formatter side.** The formatter's version forwards to the Core call verbatim.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AutoAccessorListLayoutTests.cs`, `SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` | — (check 10) | – | undecided output | The test pins formatter output that no requirement decides and no maintainer answer covers (details below the table) | Delete this formatter test, or ask the expected value as an output question (details below the table) |
| 2 | low | `src/Reihitsu.Core/SyntaxNodeUtilities.cs`, summaries of `GetSignatureStartToken` and `CanJoinSignatureOntoAccessorList` | FC-031 | – | new mechanism | Both summaries promise the signature start of an event, but the code skips the `event` keyword (details below the table) | Narrow both summaries to property and indexer declarations, the only owners any caller passes. Text only |
| 3 | low | `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakDetectionTests.cs`, `IsAutoPropertyAccessorListReturnsTrueForAutoProperty` and `IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody` | — (naming) | – | PR-introduced | The tests were repointed to `SyntaxNodeUtilities.IsAutoPropertyAccessorList`, a `Reihitsu.Core` member. They still sit in the formatter test project, in a class named for `LineBreakDetection`, which no longer has that member. They are the only direct tests of the Core owner, and a reader looking for them in `tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs` will not find them | Move both tests, assertions unchanged, into `tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs` |

**Finding #1.** The input is:

```csharp
public int Value { [System.Obsolete /* c */] get; set; }
```

The test asserts this output:

```csharp
public int Value
{
    [System.Obsolete /* c */] get;
    set;
}
```

- **What is decided.** Laying the list out over several lines is demanded by FMT-BREAK-025.
- **What is not decided.** Where `get` goes behind an attribute list with a comment between its brackets. FMT-BREAK-027 explicitly "leaves the placement of a list with a comment or directive between its brackets unspecified". `00-lead.md` has no maintainer answer for it.
- **Why it matters.** This is the output that the lead's follow-up candidate 2 concerns: RH5530 reports it after formatting, with no fix. `02-test-implementer.md` declined to pin RH5530 on this output because "a test would lock an output the follow-up may change". This test locks the same output on the formatter surface.
- **Not a production defect.** The output is unchanged by the run, and the run's production code is correct here.

Suggested change for #1. Either of:

- Delete this formatter test. The cell it was written for, "a comment inside an accessor's attribute list counts as interior", is already pinned on the one owner by `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForCommentInsideAccessorAttributeList` and `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseForCommentInsideAccessorAttributeList`. The formatter calls that same owner.
- Ask the expected value as an output question.

Every input on the formatter surface that pins this cell has a comment or directive between the brackets, so no reshaped fixture avoids the unspecified placement.

**Finding #2.**

- **What the summaries say.** `GetSignatureStartToken` says "Gets the first token of a property, indexer, or event declaration's signature". `CanJoinSignatureOntoAccessorList` says "the signature … occupies a single line".
- **What the code does.** For an event without modifiers, `event Action E { add; remove; }`, `GetSignatureStartToken` returns the type token `Action`, not the `event` keyword.
- **The consequence.** For `event` and `Action E` on two lines, followed by `{`, `CanJoinSignatureOntoAccessorList` returns true, although the signature spans two lines.
- **Why it is only text.** No caller reaches this. `AccessorListLayout.Apply` receives only properties and indexers (`PropertyLayoutLineBreakRewriter:112`, `DeclarationBraceLineBreakRewriter:179`), and RH5408 receives only properties (`sdd/policy.md`, *Supported inputs*). Only the documented contract is wrong.
- **The test.** `CanJoinSignatureOntoAccessorListReturnsTrueForEventDeclaration` can stay, because its input has a modifier, or be dropped.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| M2: an auto accessor list with no comment or directive inside (`IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective`) | Two parts. First, the accessors' bodies and expression bodies. Second, the trivia strictly inside the list: the trailing trivia of `{` through the leading trivia of `}`, including the trivia inside the accessors' attribute lists. It excludes the leading trivia of `{` and the trailing trivia of `}` | The formatter, through `ShouldNormalizeAccessorListBraces`, against FMT-BREAK-024/025. The attribute-target bases, through `IsAttributeListOnInlineAutoPropertyAccessor`, against SHARED-ATTR-006 ("its accessor list contains no comment or directive"). RH5408 against RH5408-003 | One statement now, shared by all three. Both sides of each boundary are pinned: a comment in front of `{` and behind `}` does not count, and a comment behind `{` does count | holds |
| M1: an accessor carries an attribute list (`HasAttributedAccessor`) | `accessor.AttributeLists` of every accessor; the declaration's own lists are excluded | `AccessorListLayout.Apply` (FMT-BREAK-024 attributed branch), RH5408-002 | One statement. First, second, and both accessors are tested, and the case with only a property attribute is tested | holds |
| M4: the signature joins onto `{` (`CanJoinSignatureOntoAccessorList`) | Two parts. First, the trailing trivia of the token in front of `{` and the leading trivia of `{`. Second, the span from `GetSignatureStartToken` to the end of the token in front of `{`, which must be on one line. Interior trivia is excluded, because M2 covers it | `AccessorListLayout.CollapseAutoAccessorList`, whose first join is `CollapseTokenToSameLine(node, OpenBraceToken)` and which joins no gap inside the signature, so the signature must already be on one line. RH5408-001/002/003 | Same span on both sides. The formatter evaluates it on the phase's intermediate tree, the analyzer on the source, as before the run | holds for property and indexer; the event wording is #2 |
| Missing `{` | `OpenBraceToken.IsMissing` | `Apply` and `ShouldNormalizeAccessorListBraces` keep it; M2 deliberately does not (lead decision 3) | Unchanged for every caller | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| An accessor carries an attribute list | `rg "AttributeLists\.(Count > 0\|Any\(\))" src`: `SyntaxNodeUtilities.HasAttributedAccessor:300` is the owner. The other hits answer different questions: `GetOnlyMemberExpressionBodyRewriteUtilities:217` (one getter), `RH2001…Analyzer:75` and `RH2001…CodeFixProvider:569` (one accessor, the RH2001 shape), `DeclarationModifierUtilities:331` and `AttributeListCodeFixUtilities:45` (declaration lists) | one owner |
| Auto list with no comment or directive inside | `rg "IsAutoPropertyAccessorList\(\|InteriorContainsCommentOrDirective\(" src`. The composite exists only in `SyntaxNodeUtilities:286`. `RH5047…Analyzer.IsAutoPropertyAccessorList` adds a check on the owner kind to the Core call, which is that rule's own question | one owner |
| Auto list (`IsAutoPropertyAccessorList`) | `SyntaxNodeUtilities:272`. The formatter alias has been deleted, and `rg "LineBreakDetection\.IsAutoPropertyAccessorList"` finds nothing in `src` or `tests` | one owner |
| First token of the signature | `rg "Modifiers\[0\]\|Type\.GetFirstToken\(\)" src`: `SyntaxNodeUtilities.GetSignatureStartToken:309`. `DeclarationModifierUtilities.GetFirstTokenBehindAttributeLists:324` answers a wider question: where a modifier goes, for every member kind. It gives the same token for a property, but it is not this decision | one owner |
| The signature joins onto `{` | `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList:325`. `rg "GetSingleLineSignatureStartToken\|IsSignatureCollapsible\|CanCollapseAutoAccessorListToSingleLine" .` finds nothing. `GetOnlyMemberExpressionBodyRewriteUtilities:94/297` reach the token in front of `{` for a different rewrite | one owner |
| RH5408 eligibility and its initializer and semicolon gaps | `RH5408…Analyzer.IsEligibleSimpleAutoProperty` (internal), `IsInitializerCollapsible`, and `IsSemicolonGapCollapsible`. The fix calls the analyzer's member, and its private copies are deleted | one owner |
| Remarks saying "mirrors" or "must stay in step" | `rg -i "mirror\|stay in step"` over the six changed production files finds nothing | goal met |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Core `SyntaxNodeUtilitiesTests.HasAttributedAccessor*` (6) | Any accessor's own list counts, at any position; the declaration's lists do not | An implementation that checks only the first accessor, or counts the property's lists | direct unit, exact bool | adequate |
| Core `…IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective*` (16) | Two parts: bodies disqualify, and interior comments and directives disqualify (`/* */`, `//`, `///`, `/** */`, `#if` with disabled text, `#pragma`, a comment behind `{`, a comment inside an accessor's attribute list). Trivia in front of `{` and behind `}` does not | Either conjunct dropped, or the span widened to `FullSpan` or narrowed past `{`'s trailing trivia | direct unit, exact bool | adequate, both sides of the boundary (FC-001, FC-003, FC-005) |
| Core `…GetSignatureStartToken*` (3) | The first modifier, else the first token of the type; attributes are skipped | Returns the first attribute token, or the last token of a qualified type | token equality plus `ValueText` | adequate |
| Core `…CanJoinSignatureOntoAccessorList*` (17) | The `{` gap trivia and a signature on one line; interior trivia is excluded | `02`/`04` handovers report a mutation check: each conjunct replaced by `true` fails exactly its own tests | direct unit, LF and CRLF | adequate (the event test's wording: #2) |
| Core `AttributeTargetUtilitiesTests` (2 new) | A comment inside an accessor's attribute list is interior (SHARED-ATTR-006). A bodiless event accessor is accepted | The predicate is narrowed to properties, or the interior span stops at the attribute list | direct unit | adequate |
| Analyzer `RH5408 VerifySecondAttributedAccessorAutoPropertyIsNotFlagged`, `VerifyConditionalDirective…`, `VerifyPragmaDirective…` | RH5408-002 and RH5408-003 | A diagnostic is reported | `Verify(source)`, which runs the full verifier | adequate |
| Analyzer `RH5408 …IsNotOfferedACodeFix` (2 new) | The fix's re-check covers M1 and M2 for an injected diagnostic | A registered action. I traced each input: without the one conjunct under test, every other conjunct holds, and `FindUnsupportedSyntax` refuses neither input (a `#pragma` behind `{` is in no FMT-UNSUP gap). So the assertion discriminates | `GetCodeFixActionsAsync` with `Assert.IsEmpty` | adequate |
| Analyzer `RH5530 VerifyNoDiagnosticForCommentInsideAccessorAttributeListOfSingleLineProperty` | RH5530-001 reports only when the owner spans more than one line | A diagnostic on a single-line owner | `Verify(source)` | adequate; the expected value is decided by RH5530-001's condition |
| Formatter `AutoAccessorListLayoutTests` (5 new) | FMT-BREAK-025 layout for a directive or comment inside the list; FMT-INDENT-009 and FMT-INDENT-011 for directives and disabled text | Collapse, or a lost directive | `AssertRuleResult` (LF and CRLF, a second pass, phase stability) | adequate. The expected value of `SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` is not decided: #1 |
| Formatter `LineBreakDetectionTests` (2 repointed) | `IsAutoPropertyAccessorList` | Wrong bool | direct unit | adequate; the location is #3 |

## Failure classes dismissed

- **FC-002:** the qualifiers "inside", "behind `}`", and "in front of `{`" are explicit conditions, and each is tested on both sides.
- **FC-004, FC-019, FC-020, FC-021:** the run moves no token. The collapse and layout rewrites are unchanged, and only predicates that guard them moved. The trivia-in-a-gap cells of both guards are pinned in Core: none, `/* */`, `/** */`, `#if` with disabled text, `#pragma`, an own-line comment, and an end-of-line `//`.
- **FC-006, FC-022 to FC-027, FC-029:** the run changes no rewrite or syntax form. The nesting axis of *Parents of the handled node* is unreachable. On the owner axis, M1 and M2 do not depend on the owner, and M4's event member is #2.
- **FC-007, FC-008, FC-009, FC-030:** the fix's eligibility has the same conjuncts, and its output path (`FormatMemberOnLinesOfItsOwnAsync`) is unchanged. The existing `Verify(source, fixedSource)` tests and `GetFixAllScenario` pass, per the implementer's whole-project run.
- **FC-010, FC-011, FC-012:** the formatter's output is unchanged. The new formatter tests check the second pass and phase stability under LF and CRLF.
- **FC-013:** M4 now has one owner on both sides. The difference between the intermediate tree and the source tree predates the run (`01-skeptic.md`).
- **FC-014:** there is no new rule.
- **FC-015, FC-016:** these are the purpose of the run. They are closed, as shown under *Policy ownership*.
- **FC-017:** checked under *Assertion adequacy*.
- **FC-018, FC-036:** nothing is renamed.
- **FC-028:** `IsSingleLineSpan(declaration.SyntaxTree, …)` and the previous-token navigation are the formatter's calls from before the run.
- **FC-032:** the implementer ran the core, formatter, analyzer, and architecture projects in full after the last production change, and the cleaner rebuilt in Release.
- **FC-033, FC-034, FC-035:** there is no reproduction, because the issue is structural (lead decision 1). The expected values were checked against today's copies (`02-test-implementer.md`), not against a patched copy.
- **FC-037:** no text-only claim is made.
- **FC-038 to FC-043:** no shape is declared, and the precheck is not touched.
- **FC-044:** the guards read the syntax tree only. They model no result that the compiler or a later phase computes.

## Architecture findings

_None._ The skeptic's M1 to M6 are resolved: M1 to M4 have one owner each in `Reihitsu.Core`, and M5 and the eligibility as a whole have one owner on the RH5408 analyzer. The fix calls it, and the alias is gone. The production diff removes code: 103 insertions, 321 deletions, and no new type.

## Hints

- Lead decision 5 said what only the RH5408 pair shares would stay on the analyzer. `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` went to Core instead. That is right here, because the formatter shares it. The summary's claim about events is #2.

## Follow-up candidates

_None_ beyond the lead's two in `00-lead.md`. Finding #1 touches candidate 2, FMT-BREAK-027's unspecified placement of a list with a comment between its brackets.
