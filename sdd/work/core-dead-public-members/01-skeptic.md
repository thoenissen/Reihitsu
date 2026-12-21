Role: skeptic
Commit: dcb72d1edb217a09f965f311fe9e240b012617a7
Verdict: proceed

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside.

## Premise

The premise holds for all six members. This is a maintenance removal with no behavior in question: `Reihitsu.Core` is no public API (`sdd/policy.md`, *Supported inputs*), and no caller in the repository reaches any of the six members.

I searched every file of the checkout except `sdd/work/` and `binaries/`, with a whole-word search per name: `rg -n "\b<Name>\b" . -g '!sdd/work/**' -g '!binaries/**'`. The search covers C#, Markdown, scripts, the Playground, Tooling, specs, rule docs, the deferred register, string literals, `nameof`, and `<see cref>`.

| Member | Declaration | Hits outside the declaration |
|---|---|---|
| `LineEndingUtilities.CountLineTerminators(string)` | `src/Reihitsu.Core/LineEndingUtilities.cs:171` | none |
| `SyntaxTriviaUtilities.GetLineIndentationTrivia(SyntaxTriviaList)` | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:620` | none |
| `RegionDirectiveBlankLineUtilities.IsAdjacentToNonFormattableLine(int, int, ISet<int>)` | `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs:62` | none |
| `SyntaxNodeUtilities.SpanContainsComment(SyntaxNode, TextSpan)` | `src/Reihitsu.Core/SyntaxNodeUtilities.cs:73` | none (see the search note below) |
| `SyntaxTriviaUtilities.HasCommentDirectlyAbove(SyntaxToken)` | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:302` | 17 calls, all in `tests/Reihitsu.Core.Test/SyntaxTriviaUtilitiesTests.cs` (lines 859–1067) |
| `TokenGapAnalysis.OfLeadingTrivia(SyntaxToken, int)` | `src/Reihitsu.Core/TokenGapAnalysis.cs:96` | 2 calls, in `tests/Reihitsu.Core.Test/TokenGapAnalysisTests.cs` (`#region OfLeadingTrivia`, lines 344–385) |

- **Overloads.** None of the six names has another overload: each name is declared exactly once. I also checked every overloaded public method name in Core for dead overloads: `Between`, `CanConvertSafely`, `ChangesMemberOrder`, `GetDiagnosticLocation`, `IsBlankLine`, `IsInsideSingleLineInterpolation`, `IsMissingRequiredBlankLineBefore`, `IsOutermostChainNode`, `MergeAttributeListGroup`, `MoveRangeContainsDirectives`, `ShouldReport`, `StartsLineAtLeadingTriviaIndex`, `WouldGlueIntoDifferentOperator`, `WouldMergeIntoOneToken`. Every overload of these names has a production caller, either directly or through its sibling overload.
- **Reflection and strings.** None. No name occurs in any string literal or text file.
- **Other assemblies.** None. `Reihitsu.Tooling`, `Reihitsu.Playground`, and every test project other than `Reihitsu.Core.Test` hold no reference.
- **Helpers the members call stay live after the removal.**
  - `LineEndingUtilities.GetLineTerminatorLength` is used by `SplitLines`, `TokenGapAnalysis.AnalyzeTriviaText`, and `DocumentationCommentUtilities:462`.
  - `TokenGapAnalysis.OfTriviaRange` has production callers.
  - `SyntaxTriviaUtilities.IsCommentTrivia` and `EndsWithLineBreak` are used by `EndsLine`, `EmptyTypeDeclarationSemicolonAnalysisUtilities:392`, and the RH7310 code fix.
  - `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices` is used by RH5023, RH6004, RH8301, RH8302, and RH8303. The "non-formattable line" concept stays live; only the adjacency predicate is dead, and production holds no private copy of it.
- **Using directives.** A Release build treats IDE0005 as an error (`Directory.Build.props:38`). The using directives in the touched files keep other uses after the removal:
  - `System.Collections.Generic` in `SyntaxTriviaUtilities.cs` is still needed for `IEnumerable<SyntaxTrivia>` at lines 343, 360, and 476.
  - `SyntaxFactory` stays in use at lines 21, 742, and 802.
  - `TextSpan` keeps 8 other occurrences in `SyntaxNodeUtilities.cs`.
  - The usings in the test files keep their other uses (`StringComparison` at lines 315 and following, `.First(` at line 802).
- **History.** The clone is shallow: the earliest commit, b2309f6, is the graft point, so `git log -S` cannot show when the callers went away. This does not affect the premise.

**Search note for the issue's "Done when".** A plain substring search for `SpanContainsComment` will never come back empty, because the live `SpanContainsCommentOrDirective` contains it (11 hits in `src` and `tests`). The search that proves the goal is a whole-word search (`rg -w`, or `\b…\b`) over `src/` and `tests/`. It must also leave out `sdd/work/`, because this run's own handovers name the members.

## Mechanism and candidates

_N/A._ No behavior fails. The class is "a public `Reihitsu.Core` member that no production code reaches", and the class axes are covered under *Architecture findings* and *Follow-up candidates*. Two failure classes from the catalog apply, and both are checked above:

- FC-036, the removal analogue of a rename reaching `nameof`, reflection, or strings: none of those exist here.
- FC-031, stale comments: no `<see cref>` or prose names a removed member.

## Breaking inputs

None: the change removes code that no caller runs.

Coverage of what the removed tests assert (`coverage-first.md`):

- **`OfLeadingTrivia` tests (2).** `OfLeadingTrivia` only forwards to `OfTriviaRange(token.LeadingTrivia, 0, endExclusive)`. Neither assertion is unique:
  - "Comment line, then line break: 0 blank lines" goes through the same `AnalyzeTriviaList` path as `BetweenBlankLineCountReturnsZeroForCommentOnlyGap`.
  - "Two line breaks at the start of the file: 1 blank line" has the same starting state as `OfTriviaRangeBlankLineCountReturnsOneForOneBlankLine`. The `EndOfLineTrivia` kind is checked, not its text, so CRLF versus LF does not matter.
  - Drop both tests and the `#region OfLeadingTrivia` block. `GetFirstClassToken` stays, because lines 581 and 596 still use it.
- **`HasCommentDirectlyAbove` tests (17).** They pin only this dead method's combined decision; no production copy of "comment directly above" exists (searched with `rg -i "directly ?above|CommentAbove" src`).
  - The tests also happen to exercise the live `SyntaxTriviaUtilities.EndsWithLineBreak`, which is reached through `EndsLine` in many formatter phases and through RH7310. That helper has **no direct test**: `rg "EndsWithLineBreak|EndsLine\(|EndsWithLineTerminator" tests` finds nothing.
  - The facts the removed tests reach only through it are:
    - a `///` comment ended by `\n` ends its line (`"/// summary\nint target;\n"`, true);
    - one ended by a lone `\r` ends its line (`"/// summary\rint target;\r"`, true);
    - an unterminated `///` at the end of the file does not (`GetRoot("/// summary")`, end-of-file token, false);
    - a `/** */` comment does not end its own line (`"/** summary */\nint target;\n"`, true through the `lineBreaksSeen == 1` branch).
  - No other test pins these as facts of `EndsWithLineBreak`. See *Internal choices*, item 1.
  - The private helper `GetTokenAt` (`SyntaxTriviaUtilitiesTests.cs:1197`) is used only by these 17 tests (lines 862–1070). It becomes dead and goes with them. `GetRoot` and `GetFirstTrivia` stay in use.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core`: the six members | must change (removed) |
| `Reihitsu.Core` helpers they call (`GetLineTerminatorLength`, `OfTriviaRange`, `IsCommentTrivia`, `EndsWithLineBreak`, `GetNonFormattableLineIndices`) | must stay |
| `Reihitsu.Core.Test`: `HasCommentDirectlyAbove` tests, `GetTokenAt`, the `OfLeadingTrivia` region | must change (removed) |
| Analyzers, code fixes, Fix All | not involved |
| Formatter, CLI, Playground, Tooling | not involved |
| Specs, change docs, rule pages, resources | not involved: no hit in `sdd/` outside `sdd/work/` or in `documentation/` |
| `Reihitsu.ArchitectureTests` | not involved in this run (see *Issue goals*) |

## Refuse option

The refuse option is to make no change and leave the dead members in place. It costs 0 lines against roughly 140 removed production lines and roughly 270 removed test lines. Refusing only keeps unused policy code that has to be maintained in step with live code, so nothing argues for it. Removal has no visible effect and no input class, so rarity does not apply. Declaring a shape unsupported is not an option, because no formatter or code-fix shape is involved. There is no simpler option: removal is already the minimal change.

## Output questions

_None._ No visible surface is touched.

## Internal choices

1. **Should the run add a direct `EndsWithLineBreak` test to replace the incidental coverage the `HasCommentDirectlyAbove` tests lose?**
   - Option a: add one small data-driven test in `SyntaxTriviaUtilitiesTests` for `SyntaxTriviaUtilities.EndsWithLineBreak`. It would cover a `///` comment ended by `\n`, `\r\n`, and lone `\r` (true); an unterminated `///` at the end of the file (false); a `//` comment (false); a `/** */` comment (false); and a directive line ending in `\n` (true).
   - Option b: drop the tests with nothing added.
   - **I recommend option a.** The issue asks that removing a member keep a test of behavior production still relies on. `EndsWithLineBreak` is live, and these are the only Core tests whose results depend on its CR and end-of-file branches. The cost is one test, with no production change and no visible output.
2. **How to state "a search finds nothing" in the PR.** Use a whole-word search over `src/` and `tests/` (see the search note under *Premise*). I recommend that form, not a substring search.

## Issue goals

- **"The six members and the tests that exist only for them are gone": keep.** Every premise of it holds.
- **"`scripts/test.sh` passes": keep.**
- **"A search for each name finds nothing": change** to a whole-word search over `src/` and `tests/`. As written it cannot hold for `SpanContainsComment`, because the live `SpanContainsCommentOrDirective` contains the name. No visible output changes.
- **"Optionally, add an architecture test…": drop from this run.** I recommend handing it on as a follow-up candidate (below), not building it here. No visible output changes. The reasons:
  - **A precise guard is not cheap.** A name search is not sound, for two reasons. It misses dead overloads that share a live name, and it misses members whose name is also used by an unrelated live symbol (for example `Kind`, `Tokens`, `Node`). A sound guard needs IL or symbol data. `ArchUnitNET` is already referenced, and `FixAllProviderCreationTests` uses `MethodCallDependency`, so there is a precedent.
  - **An IL-based guard has known false positives.** Public `const` fields are inlined and leave no IL reference: `DocumentationCommentUtilities.SingleLineCommentExterior` would be flagged although `DocumentationCommentUtilities.cs:111` uses it. Overrides and interface implementations are called only virtually. Enum members leave no IL reference. I did not verify whether `ArchUnitNET` records method-group references (`ldftn`, for example `.Any(SyntaxTriviaUtilities.IsCommentTrivia)`). Each of these needs an exclusion.
  - **Dead chains slip through.** A member called only by another dead public member counts as called unless the check computes reachability to a fixed point.
  - **"Production" has to be defined.** Does `Reihitsu.Tooling` or `Reihitsu.Playground` count as a caller?
  - **The guard would grow this run's scope at once.** On first run it would fail on further dead members that already exist (see *Follow-up candidates*), so this run would have to remove the whole class, not the six listed members.
  - **The class does recur.** The issue names two earlier removals, `ShiftContinuationExteriorMarkers` and `OrderUsings`, so a guard has real value. It belongs in a change of its own, where the definition and exclusions can be decided.

## Architecture findings

_None._ The members are dead, not duplicated. One adjacent observation: `FluentChain.HasPrefix` (`FirstInvokedLinkIndex > 0`) is also restated inline as `FirstInvokedLinkIndex <= 0` at `FluentChain.cs:131`, in the same class. This is minor, and it is moot if `HasPrefix` is removed (below).

## Follow-up candidates

These come from the issue's own statement that its list is a lower bound. I found them with a name-based scan of the line-leading `public` declarations in `src/Reihitsu.Core` (355 names), checking for whole-word hits in `src/` outside Core and then within Core. A name shared with a live symbol can hide a member, so this list is a lower bound too.

1. **`FluentChain.HasPrefix` has no production caller.**
   - It is a public instance property (`src/Reihitsu.Core/FluentChain.cs:91`), referenced only by `tests/Reihitsu.Core.Test/FluentChainTests.cs` (lines 78, 93, and 114 in `HasPrefixMatchesTheExemption`, with 9 data rows).
   - It is the same class as this issue, in the component this run already changes, and it is a one-line removal, so it fits *Scope* in `squad/findings.md`. The lead may pull it into the run.
   - If it is removed, the 9 boundary rows of `HasPrefixMatchesTheExemption` must be rewritten to assert `FirstInvokedLinkIndex > 0`, not dropped. `FirstInvokedLinkIndex` is live and decides SHARED-CHAIN-005 through `IsRootLineShortOfFirstInvokedLink`. The rewrite is needed only if no other test pins those boundaries; I did not check that, and it is for the test implementer.
   - It does not damage user code. Corpus: not applicable (it is a cleanup, not a behavior).
2. **`FluentChain.AttachedParts` and its model have no production reader.**
   - The model is `FluentChain.AttachedParts` (line 75), `FluentChainAttachedPart` (`src/Reihitsu.Core/FluentChainAttachedPart.cs`), and `FluentChainAttachedPartKind` (`src/Reihitsu.Core/Enumerations/FluentChainAttachedPartKind.cs`).
   - `FluentChain.Collect` builds the list (lines 197–207 and 439–525) and the constructor stores it. Only `FluentChainTests` reads it (lines 29, 53, 66, and 283).
   - Removing it means editing the live `Collect` recursion, not deleting a leaf. Some `AttachedParts` assertions also pin indirectly that an attached part is not a link, which a removal would have to move onto `Links`.
   - It is larger than a few lines and touches live code, so I recommend a separate follow-up, not scope for this run. It does not damage user code; it is a cleanup.
3. **An architecture test that fails for a public `Reihitsu.Core` member with no production caller.**
   - It is a test or tooling follow-up, which the follow-up filter does not filter.
   - The facts it needs are listed under *Issue goals*: the `ArchUnitNET` `MethodCallDependency` precedent in `tests/Reihitsu.ArchitectureTests/Analyzer/FixAllProviderCreationTests.cs:79`; exclusions for `const`, overrides, interface implementations, and enum members; the unverified method-group question; chain reachability; and which assemblies count as production.
   - Items 1 and 2 must be gone, or listed as exclusions, before it can land.

No memory notes were used. The memory index was empty, and nothing in this handover comes from memory.
