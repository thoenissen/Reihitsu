Role: skeptic
Commit: 0f5b6d56846b750b1112150b0f22e54711b74b91
Verdict: proceed

My prompt carried no intended fix or suspected cause. The issue names a prescribed home (`Reihitsu.Core`); I treat it as a proposal and judge it below.

## Premise

The premise is real, but as a structural fact (FC-015), not as a behavior. No visible output differs between the copies today. Nothing fails that a test could reproduce. The issue says so itself ("expected to stay byte-identical").

Evidence, from reading the code at the commit above:

- **`HasAttributedAccessor`, three identical bodies** ("any accessor has `AttributeLists.Count > 0`"):
  - `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs:156`. Its summary says it "Mirrors" the analyzer.
  - `src/Reihitsu.Analyzer/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.cs:76`.
  - `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider.cs:66`. Its summary says it "Mirrors the analyzer's identical guard".
- **"Auto accessor list with no comment or directive inside it" (`IsAutoPropertyAccessorList(list) && InteriorContainsCommentOrDirective(list) == false`) is stated in four places:**
  - `LineBreakDetection.ShouldNormalizeAccessorListBraces` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakDetection.cs:32`), as the negation, behind a guard of its own against null and a missing `{`.
  - `AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor` (`src/Reihitsu.Core/AttributeTargetUtilities.cs:46`). Its summary says it "mirrors … and must stay in step".
  - The RH5408 analyzer, split in two: `IsAutoPropertyAccessorList` in `OnPropertyDeclaration` (line 188) and `InteriorContainsCommentOrDirective` in `IsSignatureCollapsible` (line 111).
  - The RH5408 code fix, split the same way: `CanApplyCodeFix` (line 87) and `IsSignatureCollapsible`.
- **The only answer difference between the copies** is the formatter's guard `accessorList == null || OpenBraceToken.IsMissing`. The Core copy lacks it. I have not established whether any parse produces an accessor list with a missing `{` that also holds an attributed accessor, so I make no claim that the case is reachable.

Who reaches the decisions:

- **The formatter:** CLI and whole-document formatting, through `LineBreakPhase` → `PropertyLayoutLineBreakRewriter` / `DeclarationBraceLineBreakRewriter` → `AccessorListLayout.Apply`, and `LineBreakBlockRewriter.VisitAccessorList` / `VisitEventDeclaration`.
- **RH5408:** its analyzer, and its code fix through `CanApplyCodeFix`.
- **The inline-accessor predicate:** every rule built on `TargetAttributePlacementAnalyzerBase` / `TargetAttributeListShapeAnalyzerBase` and on their code-fix bases, wherever the rule's scope admits an accessor's attribute list. That includes RH5527 (`[return:]`), which is pinned by its own tests.

So every copy is reached by a real caller.

Baseline, run at the commit above. Both runs are green:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5408|FullyQualifiedName~RH5527|FullyQualifiedName~RH5530|FullyQualifiedName~RH5531"` → `Passed: 154, Failed: 0`.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~AccessorList|FullyQualifiedName~AutoProperty"` → `Passed: 182, Failed: 0`.

For the lane: there is no failing behavior for a first "reproduction" test to show. What can be tested:

- the one owner's answers, as a unit test of the shared predicate;
- the existing tests, which stay as characterization;
- the absence of the copies.

Precedent: run #2017 (`squad/notes/2026-11-29-one-owner-refactors.md`) ran the same kind of issue in this lane. Its note recommends a test that proves single ownership, rather than a pipeline test that passes whichever copy does the work.

## Mechanism and candidates

**Mechanism:** the same yes/no question about an `AccessorListSyntax` is answered by separate code in more than one component. Agreement between the copies therefore rests only on remarks, not on one statement of the rule.

**Dispatch type:** `AccessorListSyntax`. Its parent is always a `BasePropertyDeclarationSyntax`: `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax` or `EventDeclarationSyntax`.

Which callers handle which owners:

- `AccessorListLayout`: property and indexer.
- `LineBreakBlockRewriter.VisitAccessorList` / `VisitEventDeclaration`: event.
- RH5408 analyzer and fix: property only.
- `IsAttributeListOnSingleLinePropertyAccessor` / `IsAttributeListOnInlineAutoPropertyAccessor`: any `BasePropertyDeclarationSyntax`, so events too. SHARED-ATTR-006 names only "property or indexer". An event whose accessors have no body does not compile: `public event Action E { [Obsolete] add; remove; }` gives `CS0073` twice (`scripts/compile-fixture.sh`). The formatter still formats it, and the analyzers still run on it.

**Candidate inputs, from the predicates' conjuncts and the owner types:**

- **Accessors:** one; two. Accessor bodies: none; block body on the first; block body on the second; expression body on either.
- **Accessor attributes:** none; on the first; on the second; on both; a property-level attribute only, which must not count.
- **Interior trivia:** none; `/* */` between accessors; `//` on its own line; `///` / `/** */`; `#if … #endif` (with disabled text) or `#pragma`; a comment inside an accessor's attribute list. Trivia outside the list must not count: a comment behind `}` (leading trivia of `{` belongs to the signature-gap guard instead).
- **Owner:** property, indexer, event, interface property.
- **Form:** one line; several lines.
- **Brace:** present; missing `{`. Only the formatter's copy guards this; reachability unknown, see *Premise*.

## Breaking inputs

**Failure classes that reach the change:**

- FC-015 and FC-016: the copies themselves. The sibling copies are under *Architecture findings*.
- FC-005: the shared predicate must keep counting directives as well as comments.
- FC-001: the scope must stay "the list's own span". A comment behind `}` must not count, and the signature gap is a separate guard.
- FC-031: the three summaries that say "mirrors" / "must stay in step", plus `LineBreakDetection.ShouldNormalizeAccessorListBraces`'s remark, describe the copies.
- FC-032: the RH5408 fix delegates to the formatter, so a formatter-side change can flip fix results.

**Matrices of *Matrices for every change* that apply:**

- *Parents of the handled node*: owner as above. The nesting axis is unreachable, because no property, indexer or event declaration can stand inside an accessor list.
- *Trivia in a gap*: the interior guard.

*Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch* and *Picking the last element* do not apply: the change removes no token, moves no declaration and builds no node, and `HasAttributedAccessor` asks "any", not a position.

Every cell below has to give the same answer before and after the change. These are the existing tests that already pin each one (`coverage-first.md`).

### `HasAttributedAccessor`

| Cell | Pinned by |
|---|---|
| no accessor attribute, multi-line property → reported, fixed, formatter collapses | RH5408 `VerifyMultiLineGetSetAutoPropertyIsDetectedAndFixed`; formatter `MultiLineAutoIndexerCollapses` (indexer) |
| first of two attributed | RH5408 `VerifySingleAttributedAccessorAutoPropertyIsNotFlagged`; formatter `SingleLineAttributedAutoPropertyRemainsUnchanged` |
| second of two attributed | formatter `SingleLineAutoPropertyWithAttributedSecondAccessorRemainsUnchanged`, `AttributeOnSecondAutoAccessorInMultiLineListStartsTheAccessorLine`; RH5408: none found for the second accessor alone |
| both attributed | RH5408 `VerifyAccessorAttributedAutoPropertyIsNotFlagged` |
| property attribute only → still reported | RH5408 `VerifyPropertyAttributedAutoPropertyIsDetectedAndFixed` |
| code fix withheld for an injected diagnostic on an attributed accessor | RH5408 `VerifyAccessorAttributedAutoPropertyIsNotOfferedACodeFix`. It feeds a diagnostic the analyzer does not report, so the fix's own re-check is pinned and cannot simply be deleted |
| indexer owner, one line / several lines | formatter `SingleLineAttributedAutoIndexerRemainsUnchanged`, `MultiLineAttributedAutoIndexerIsLaidOut` |

### Auto list with no interior comment or directive

| Cell | Pinned by |
|---|---|
| auto, one line, accessor attribute → inline | Core `IsAttributeListOnInlineAutoPropertyAccessorReturnsTrueForAutoAccessorOfSingleLineProperty`; RH5527 `VerifyNoDiagnosticForReturnSpecifierOnSingleLinePropertyAccessor` |
| expression body / block body, first or other accessor | Core `…ReturnsFalseForExpressionBodiedAccessor`, `…ReturnsFalseForBlockBodiedAccessor`, `…WhenTheOtherAccessorHasAnExpressionBody`, `…WhenTheOtherAccessorHasABlockBody`; RH5408 `VerifyPropertyWhoseSecondAccessorHasAnExpressionBodyIsNotFlagged`, `VerifyPropertyWhoseFirstAccessorHasABlockBodyIsNotFlagged`; formatter `MixedAccessorListLayoutTests` |
| `/* */` between accessors | Core `…ReturnsFalseForCommentInsideAccessorList`; RH5527 `VerifyDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithCommentInsideAccessorList`; formatter `AttributedAutoAccessorsWithInteriorCommentStartOwnLines` |
| `//` on its own line, `///` | RH5408 `VerifyCommentedAccessorListAutoPropertyIsNotFlagged`, `VerifyNoDiagnosticForDocumentedAccessorList`, `VerifyDocumentedAccessorListIsNotOfferedACodeFix`; formatter `InteriorCommentBeforeAccessorModifierLaysOutAccessors`, `AutoIndexerWithInteriorCommentIsLaidOut` |
| directive inside the list | none found by name for this predicate (FC-005). On the attribute-target side a directive forces several lines, so the single-line conjunct already answers there. On the formatter side, and in RH5408 via `IsSignatureCollapsible`, the directive is the deciding conjunct |
| comment inside an accessor's attribute list on a one-line property | none found. Observed today, see the fixture below |
| comment behind `}` → does not count | Core `…ReturnsTrueWhenCommentFollowsAccessorList`; RH5527 `VerifyNoDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithTrailingComment`; formatter `SingleLineAttributedAutoPropertyWithTrailingCommentRemainsUnchanged`; RH5408 `VerifyAutoPropertyWithTrailingCommentIsDetectedAndFixed` |
| event owner | formatter `AutoEventAccessorListRemainsUnchanged`; inline predicate for an event: none found |
| property attribute on the line above | Core `…ReturnsTrueWhenPropertyAttributeListIsOnPrecedingLine` |

**Fixture for the uncovered "comment inside an accessor's attribute list" cell.** Input (compiles, per `scripts/compile-fixture.sh`):

```csharp
internal class C
{
    public int Value { [System.Obsolete /* c */] get; set; }
}
```

`scripts/format.sh <dir>`, first pass (`Formatted 1 of 1`):

```csharp
internal class C
{
    public int Value
    {
        [System.Obsolete /* c */] get;
        set;
    }
}
```

The second pass reports `Formatted 0 of 1`, so the output is stable.

`scripts/apply-fix.sh RH5530` gives:

- on the input: `no-diagnostic` (LF and CRLF);
- on the formatted output: `no-fix-offered` (LF and CRLF).

Both are today's answers, and the change must keep them.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5408 analyzer | Must change: drop its copies. Its diagnostics must stay |
| RH5408 code fix | Must change: drop its copy. Its re-check must stay, pinned by the injected-diagnostic tests. Offered/withheld and results must stay |
| Fix All (RH5408 `BatchFixer`) | Not involved |
| Formatter (`AccessorListLayout`, `LineBreakDetection`) | Must change. Output must stay byte-identical |
| `Reihitsu.Core` | Must change: the one owner, and the remark of `IsAttributeListOnInlineAutoPropertyAccessor` |
| Attribute-target analyzers and fixes (placement and list-shape bases) | Must stay. They call the Core predicate and their answers do not change |
| Node-level entry points of `ReihitsuFormatter` | Not involved |
| Specs (`RH5408.md`, SHARED-ATTR-006/014, FMT-BREAK-024/025/032) | Not involved: no requirement changes |
| `sdd/formatter-architecture.md` | Must stay, unless `LineBreakDetection` loses the member named in the `LineBreakPhase` row's guard column; it names only the type |
| Rule docs | Not involved |
| Tests | Existing tests must stay without edits to expected values. The uncovered cells above need a test |

## Refuse option

**Refuse:** leave the copies. Cost:

- Visible: nothing. Every copy agrees today, apart from the missing-`{` guard.
- Risk: drift. The same principle was applied in #2017.

**The requested change:** a shared predicate or two in `Reihitsu.Core`, and the private copies deleted. Production lines go down. No new type, no new mechanism. This is no special case and no rare input class, so *Special cases do not grow the source* does not come into play.

**Declaring a shape unsupported:** not an option. The run refuses nothing, and no shape costs a special case here.

**Simpler options and existing helpers:**

- `rg` in `src/Reihitsu.Core` finds no existing helper for "any accessor carries an attribute list".
- `IsAutoPropertyAccessorList` and `InteriorContainsCommentOrDirective` are the existing building blocks of the composite.
- The code fix can reach analyzer internals (`InternalsVisibleTo("Reihitsu.Analyzer.CodeFixes")`; precedents RH7304, RH7306 and RH6002 call their analyzer's static helpers). For the analyzer/fix pair, the copy can be removed without Core.

## Output questions

_None._ The run puts no visible output in question.

## Internal choices

1. **Missing-`{` guard.** The formatter's composite carries `null || OpenBraceToken.IsMissing`; the Core copy does not.
   - Folding the guard into the shared predicate changes the analyzer-side answer for a list with a missing `{` (reachability unknown).
   - Leaving it in `ShouldNormalizeAccessorListBraces` keeps every caller's answer.
   - Recommendation: keep every caller's answer as it is.
2. **Name of the composite.** The issue calls it "the formatter keeps this accessor list on one line". That is not what it decides. The formatter keeps a list on one line only when the composite holds *and*:
   - for an unattributed list, the signature can be joined (`CanCollapseAutoAccessorListToSingleLine`);
   - for an attributed one, the declaration is on one line (`IsSingleLineExcludingAttributeLists`).
   Recommendation: a name and summary that state what it tests (an auto accessor list with no comment or directive inside it). A name that promises the layout would be a new FC-031 trap.
3. **Where the analyzer/fix pair's shared answer lives.** Either Core, or an `internal static` member of the RH5408 analyzer that the fix calls. Both keep every answer. Recommendation: Core only for what the formatter shares too.

## Issue goals

- **"no remark says that a copy 'mirrors' or 'must stay in step with' another":** keep it, but scope it to the remarks about these predicates:
  - `AccessorListLayout.cs:150`;
  - RH5408 fix `:60`;
  - `AttributeTargetUtilities.cs:41`.
  The repository has other "mirrors" remarks about unrelated decisions, which read literally would sweep in out-of-scope files:
  - `TargetAttributePlacementCodeFixProviderBase.cs:252`;
  - `BlankLineStatementSpacingRewriter.cs:59`;
  - `TargetAttributeListShapeCodeFixProviderBase.cs:229`. This one explains that the fix agrees with the analyzer through the shared Core call; it is not a copy.
  No visible change.
- **"Each predicate has one implementation":** keep it. Consider widening it to the sibling copies under *Architecture findings*. Those sit in the same three files and serve the issue's stated purpose; the lead decides scope. No visible change.
- **"existing tests pass without edits to their expected values":** keep it. Note that the RH5408 fix's injected-diagnostic tests pin the fix's re-check, so the fix must still ask the same question through the one owner.
- **"`Reihitsu.Core` is the only home both … reference":** correct for anything the formatter shares. It is not needed for what only the analyzer and its fix share.

## Architecture findings

Class: accessor-list / RH5408-eligibility decisions stated in more than one place. Members, enumerated over the three components that share the decision (formatter `AccessorListLayout`, RH5408 analyzer, RH5408 code fix) and Core. M1 and M2 are the issue's; M3–M5 are siblings it does not name.

| Member | Statements | Fails? |
|---|---|---|
| M1 accessor carries an attribute list | three copies (see *Premise*) | duplicated; answers agree |
| M2 auto list, no comment/directive inside | `ShouldNormalizeAccessorListBraces`, `IsAttributeListOnInlineAutoPropertyAccessor`, RH5408 analyzer, RH5408 fix. Restated again inside the formatter: `CanCollapseAutoAccessorListToSingleLine` re-checks `InteriorContainsCommentOrDirective`, which its only call site already established through `ShouldNormalizeAccessorListBraces == false`. `CollapseAutoAccessorList` re-checks `IsAutoPropertyAccessorList` | duplicated; answers agree apart from the missing-`{` guard |
| M3 first token of the signature, skipping property attributes (`GetSingleLineSignatureStartToken`) | three identical copies: `AccessorListLayout.cs:91`, RH5408 analyzer `:47`, RH5408 fix `:49` | duplicated; answers agree |
| M4 "the signature joins onto `{`": no comment/directive inside the list, no unjoinable trivia in front of `{`, signature on one line | `AccessorListLayout.CanCollapseAutoAccessorListToSingleLine` (`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and `SyntaxTokenNavigationUtilities.GetPreviousToken`, which forward to or match the Core and Roslyn calls), RH5408 analyzer `IsSignatureCollapsible`, RH5408 fix `IsSignatureCollapsible` | duplicated; answers agree for the same tree. The formatter evaluates it on the line-break phase's intermediate tree, the analyzer on the source |
| M5 initializer and semicolon gaps join (`IsInitializerCollapsible`, `IsSemicolonGapCollapsible`) | RH5408 analyzer and fix, verbatim | duplicated; answers agree |
| M6 `LineBreakDetection.IsAutoPropertyAccessorList` | a forwarding alias of the Core helper | holds: one statement |

The RH5408 fix's `CanApplyCodeFix` is the whole analyzer eligibility (M1, M2, M4, M5) restated.

Also related: `AccessorListLayout.CollapseAccessorTokensToSingleLine` collapses accessor attribute lists, but its only caller runs it only when no accessor has an attribute list (M1 false). Its attribute-list loop never iterates.

No member gives a different answer today. Every member is in a component the run already changes, and removing them deletes lines.

## Follow-up candidates

1. **RH5527 / RH5530 and the formatter disagree about an accessor-attributed property whose initializer value wraps.** This is outside the run's issue (it concerns the single-line conjunct, which already has one owner, `IsSingleLineExcludingAttributeLists`).
   - **Cause:** the analyzers evaluate "the declaration is on one line" on the source. The formatter evaluates it after FMT-BREAK-016 has joined the value (FMT-BREAK-032 says so), so the rules model a result the formatter computes (FC-044).
   - **Rarity:** accessor attributes on a property with a wrapped initializer value.

   **RH5527 · Return value attributes must follow placement rules — accessor attribute on a property whose initializer value wraps** (RH5530 behaves the same for `[Obsolete] get`)

   Input:
   ```csharp
   using System;

   internal class C
   {
       public int Value { [return: Obsolete] get; set; } =
           1;
   }
   ```

   Formatter today (`scripts/format.sh`):
   ```csharp
   public int Value { [return: Obsolete] get; set; } = 1;
   ```

   Before (`main`), the rule reports `[return: Obsolete]`, and the fix writes (`scripts/apply-fix.sh RH5527`, LF and CRLF):
   ```csharp
   public int Value { [return: Obsolete]
       get; set; } =
       1;
   ```
   Formatting that fix result gives a different end state than formatting the input:
   ```csharp
   public int Value
   {
       [return: Obsolete]
       get;
       set;
   } = 1;
   ```

   - After, A (recommended): unchanged. Reported, and fixed as above.
   - After, B: not reported, because the formatter keeps the list on the property's line once the value is joined.

   Why A: B needs the rule to predict the formatter's initializer join, which is machinery for a rare shape (`sdd/policy.md`, *Special cases do not grow the source*). The lead may decide that, with A recommended, no issue is worth filing.

2. **An accessor attribute list with a comment inside, on a property the formatter lays out**: the fixture under *Breaking inputs*. RH5530 reports the formatter's output, with no fix offered. FMT-BREAK-027 deliberately leaves the placement of a list with a comment between its brackets unspecified for every owner, so this is that known general gap, not something accessor-specific. It is a follow-up only if the lead finds no existing issue for FMT-BREAK-027's unspecified case.
