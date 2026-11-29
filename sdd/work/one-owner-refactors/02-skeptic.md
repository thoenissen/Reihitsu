Role: skeptic
Commit: c551cce
Verdict: #1517: proceed; #1519: proceed narrower; #1654: proceed; #862: proceed; #1937: proceed narrower; #1989: proceed

The prompt carried the lead's one-line summaries of each issue in `00-lead.md` (for example "move it to one owner"). I treated them as the issues' own proposals and checked them; I took no intended fix or hoped-for verdict from them. Sources: the six issues and their comments (the comments on #1937 and #1989 carry the agent footer, so they are agent text), `01-spec-author.md`, `git show 81353a7`, and the code at c551cce. Fixtures were written under the session scratchpad, outside the repository. Every `scripts/format.sh` result quoted below was run twice, and the second run changed nothing.

## thoenissen/Reihitsu#1517

### Premise

The premise is real, and whole-document formatting (the CLI) reaches it. It is internal only: the final output does not change, and the line-break phase's own output does.

- Two places in the line-break phase remove the whitespace that ends the trailing trivia of the token in front of a line break that the phase writes:
  - `TokenGapNormalizer.PlaceTokenOnOwnLine` with `trimPreviousWhitespace: true`, reached through `NormalizeGapBeforeOwnedToken` and `NormalizeGapBeforeToken`. The issue's description of this code (`RemoveTrailingWhitespace(RemoveTrailingEndOfLineTrivia(...))`) predates the current code; that expression now lives only in the join helper `CreateJoinedTrailingTrivia`.
  - `LineBreakInitializerRewriter.CleanupTrailingWhitespaceBeforeToken`, with 10 call sites.
- I traced the spec example: `scripts/trace.sh <fixture> --passes 1` on FMT-BREAK-029 example 2. The LineBreakPhase diff shows `M();` + line break + `}`, `new C` + line break + `{ ` (one space kept behind `{`), `X = 1` + line break + `};`. So the phase removes the spaces behind `M();`, `new C`, and `X = 1`, and keeps the one behind `{`. The CleanupPhase diff then removes the space behind `{`. This confirms the spec author's trace.
- I checked the rest of the phase for other removals of whitespace in front of a line break that stays: `rg "RemoveTrailingEndOfLineTrivia|RemoveTrailingWhitespace|WhitespaceTrivia" src/Reihitsu.Formatter/Pipeline/LineBreaks`. Every other hit removes whitespace only where the gap is joined, so the gap holds no line break afterwards and FMT-BREAK-031 decides it:
  - `CreateJoinedTrailingTrivia`;
  - the trailing trivia of the ternary `?` and `:` (`TernaryLineBreakRewriter` lines 156 and 194);
  - `LineBreakAssignmentRewriter` line 79.

  The two hits on leading trivia (`ArrayInitializerBraceLineBreakRewriter` line 118, `ChainLineBreakRewriter` line 200) remove whitespace that starts a line, which the new FMT-BREAK-029 explicitly leaves undecided. So the new reach in 81353a7 matches exactly the two components the issue names. Nothing else in the phase violates it today.
- One code fix reaches into the phase's helpers: RH5419 calls `LineBreakTriviaUtilities.JoinGaps`. That is the join path, which is not touched.

### Mechanism and candidates

_N/A_: this is not a bug. Every caller of the two removals is a candidate. They are dispatched through `TokenGapNormalizer` (23 call sites, in `BracePlacer`, `LineBreakBlockRewriter`, `MemberLineStartRewriter`, `LineBreakInitializerRewriter`, and `ArrayInitializerBraceLineBreakRewriter`) and through the 10 calls of `CleanupTrailingWhitespaceBeforeToken`.

The trims being removed are wider than what `CleanupPhase` checks, which matters once the cleanup phase is the only remover:

- `EndOfLineWhitespace.StripBeforeFollowingLineBreak`, which `CleanupPhase.StripTrailingWhitespaceAtEndOfLine` calls, removes only the last trivia, and only when it is a `WhitespaceTrivia`. It does so only when the trailing trivia holds no line break and the next token's leading trivia starts with an end-of-line trivia at index 0.
- `TriviaListUtilities.RemoveTrailingWhitespace` removes every trailing `WhitespaceTrivia`.
- `CleanupTrailingWhitespaceBeforeToken` accepts a brace whose leading trivia has whitespace in front of the line break (it checks the first non-whitespace trivia).

So the final output stays the same only as long as no gap the phase writes has two adjacent whitespace trivia at the end of the previous token's trailing trivia, or whitespace in front of the end-of-line trivia in the moved token's leading trivia. `PlaceTokenOnOwnLine`, `PrependEndOfLine`, and `EnsureTokenStartsLine` all insert the line break at index 0, and the parser never produces adjacent whitespace trivia. I found no input that produces either shape, but I did not prove that none exists.

### Breaking inputs

Failure classes: FC-015, FC-010 and FC-017 (LF and CRLF), FC-028, FC-019 and FC-021, and FC-031 (stale comments: the `TokenGapNormalizer` remarks, the `BracePlacer.NormalizeOwnedBraces` remark, `CleanupTrailingWhitespaceBeforeToken`'s own summary, and the doc comment of `LineBreakResidueWhitespaceTests.FinalOutputHoldsNoWhitespaceInFrontOfANormalizedBraceGap`). The *Trivia in a gap* matrix applies, because the change touches the gaps in front of moved tokens.

Candidate inputs. Each has whitespace in front of a line break that the phase writes, and each is checked for the final output and for the phase output under LF and CRLF:

| Input | Existing test |
|---|---|
| `}` behind a statement on its line (`M();   }`) | `LineBreakResidueWhitespaceTests.FinalOutputHoldsNoWhitespaceInFrontOfANormalizedBraceGap` (final output only) |
| object initializer `new C { X = 1 }` laid out (open brace, content, close brace), FMT-BREAK-029 example 2 | none found for the phase output; final output pinned by the FMT-BREAK-021 tests |
| collection expression `]`, list pattern `]`, positional `)`, property pattern `}`, parenthesized pattern `)`, `with` initializer, implicit `new() { }`, complex element initializer, array initializer `}` | final outputs pinned by the FMT-BREAK-022 and FMT-BREAK-046 tests; phase output none found |
| members on one line (`int a;   int b;`), statements on one line (`a();   b();`), accessors on one line | final output pinned by the member and statement line-start tests |
| `/* c */` between the token and the moved token (`M(); /* c */   }`) | none found |
| `/** c */` in the same position | none found |
| `// c` behind the token (the gap already holds a line break, so the normalizer returns early: unchanged) | none needed: the existing comment tests pin it |
| directive: cannot stand on the token's line; a directive line in the brace's leading trivia means the gap already holds a line break (unchanged) | none needed |
| node-level: `FormatNode` / `FormatNodeInDocumentAsync` on a block whose `}` stands behind `M();   `, and on a target whose first token's previous token lies outside (`previousInsideNode == false`, untrimmed today too) | none found |
| the two cleanup-coverage shapes from *Mechanism* (two whitespace trivia at the end of the trailing trivia; whitespace in front of the end-of-line trivia in the moved token's leading trivia) | not constructed; for the auditor |

The test classes that execute the line-break phase alone and compare its text may change their expected phase output. That output is internal, and the change doc covers it. They are `LineBreakPhaseIntegrationTests`, `PhaseCombinationTests`, `LineBreakRewriterTests`, `LineBreakPhaseBlankLineTests`, `JoinSeparatorPhaseTests`, and the other `Unit/LineBreaks/LineBreakPhase*Tests`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `TokenGapNormalizer`, `LineBreakInitializerRewriter`, `BracePlacer` remarks | must change |
| `CleanupPhase`, `EndOfLineWhitespace` | must stay (sole remover; see the coverage gap under *Mechanism*) |
| Other phases | must stay |
| Code fixes (incl. RH5419's `JoinGaps`) | not involved: results unchanged |
| Analyzers, `Reihitsu.Core`, rule docs | not involved |
| Spec / change doc | done in 81353a7 |
| Tests | `LineBreakResidueWhitespaceTests` gains the phase-output test of example 2; its third test's doc comment changes |

### Refuse option

Keep the narrow reach (the state on `main`, which the maintainer accepted for #1488's run). That costs nothing, but it leaves two owners of one decision. The requested change removes code rather than adding it: one boolean parameter and one ~25-line private method with its 10 calls. With the boolean gone, `NormalizeGapBeforeOwnedTokenPreservingPreviousTrivia` and `NormalizeGapBeforeOwnedToken` become identical. Declaring a shape unsupported is not an option: no shape is involved. _No simpler option._

### Output questions

_None._

### Internal choices

- Change doc. I recommend keeping it, as decision 2 already did: the reach of FMT-BREAK-029 changes.

### Issue goals

The goals are kept. "The formatter test suite keeps its final outputs" holds only for final outputs. Expected values of the phase-level tests listed above may change, and nothing visible is in question by that.

### Architecture findings

The issue itself is one: the line-break phase and the cleanup phase both decide the whitespace in front of a line break. No further finding within the run.

### Follow-up candidates

- Outside the line-break phase, other components still remove whitespace in front of a line break they write, although FMT-BREAK-029's *Why* calls the cleanup phase its one owner:
  - `DocumentationCommentFormattingPhase` (around lines 165–172, before it appends the relocated comment's line breaks);
  - the expression-body structural transforms (`ExpressionBodiedConstructorTransform` lines 68 and 74, `ExpressionBodiedMethodTransform` line 72, `ExpressionBodyToBlockConverter` line 141);
  - `TargetWriteBackUtilities` (lines 133, 183, and 233).

  The `EndOfLineWhitespace` remark says that node-level formatting applies `StripBeforeFollowingLineBreak`, but `TargetWriteBackUtilities` uses its own `TriviaListUtilities.RemoveTrailingWhitespace` calls, and only `CleanupPhase` calls `EndOfLineWhitespace`. This is maintenance (FC-015/FC-031). I expect no visible output change, but did not check it.

## thoenissen/Reihitsu#1519

### Premise

The premise is real for whole-document formatting. The braces of a property or indexer accessor list that FMT-BREAK-025 lays out (`LineBreakDetection.ShouldNormalizeAccessorListBraces` is true) are placed twice in the line-break phase:

- first by `LineBreakBlockRewriter.VisitAccessorList` (`EnsureBraceOnOwnLine`, `EnsureFirstContentOnNewLine`, `EnsureAccessorsStartOnSeparateLines`);
- then by `AccessorListLayout.Apply` (`NormalizeOwnedBraces`, `EnsureAccessorsStartOnSeparateLines`), which `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration` calls for properties (rewriter 10) and `DeclarationBraceLineBreakRewriter.NormalizeDeclaration` calls for indexers (rewriter 12).

The `BracePlacer.NormalizeOwnedBraces` remark states why the second placement exists: a rewriter that visits the braced node alone gets a detached node whenever a descendant changed, cannot reach the token in front of `{`, and leaves the brace in place. So `VisitAccessorList` places the opening brace only when no accessor below it changed. `AccessorListLayout` is the placement that always works, and it is also the only owner of the FMT-BREAK-024 collapse and of the attributed-accessor case. `AccessorListLayout` covers every list that `VisitAccessorList` changes for a property or an indexer, by the same `ShouldNormalizeAccessorListBraces` condition.

The second "Done when" goal (`FormatNodeInDocumentAsync` and `FormatNode` place the braces for an accessor-list target as for a whole document) has no caller. I listed every formatter call in `src/Reihitsu.Analyzer.CodeFixes` (19 `FormatNodeInDocumentAsync`, 4 `FormatNodeInDocumentWithContextAsync`, 2 `FormatNode`, plus the `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync` wrapper that `ExpressionBodyCodeFixUtilities` and `GetOnlyMemberExpressionBodyCodeFixProviderBase` use). Their targets are argument lists, statements, lambdas, chains, initializers, collection expressions, list patterns, conditionals, field and type declarations, local functions, and whole members. No call passes an `AccessorListSyntax`, and every property or indexer target (RH5401, RH5419, the expression-body fixes) contains the owning declaration. The CLI formats whole documents. This confirms the spec author's finding. For such a target, the opening brace would also be the root's first token, whose gap lies outside the target, so the goal could not hold for `{` in any case.

### Mechanism and candidates

_N/A._ Dispatch: `AccessorListSyntax.Parent` is one of the `BasePropertyDeclarationSyntax` kinds, `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, or `EventDeclarationSyntax`. Events are in scope of the issue's principle, but not of its goal.

### Breaking inputs

Failure classes: FC-015, FC-016 (the event sibling), FC-027, FC-020 and FC-021 (a comment or directive inside the list turns `ShouldNormalizeAccessorListBraces` true for an auto list), and FC-031. The *Parents of the handled node* matrix applies:

| Parent | Form | Accessors | Existing test |
|---|---|---|---|
| property, indexer, event | one line; several lines; `{` on the signature line; `{` on its own line | auto; block body; expression body; mixed; with attribute; with comment; with `#if` | `AccessorListAccessorLineBreakTests`, `AccessorListDeclarationBraceTests`, `AutoAccessorListLayoutTests`, `AutoPropertyTrailingCommentTests` (55 FMT-BREAK-024/025-tagged tests in total); check each cell against them |
| property inside a nested type | several lines | block body | none checked |

Nesting of the same kind is not possible, because C# has no local properties. The cell that matters most for the refactor is a property or indexer whose accessor body changes in the same pass (detached accessor list), for example `int P { get { return 1; } set { } }` on one line. In that cell, today only `AccessorListLayout` places the `{`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakBlockRewriter.VisitAccessorList` or `AccessorListLayout` (property/indexer path) | one must change |
| `PropertyLayoutLineBreakRewriter`, `DeclarationBraceLineBreakRewriter` | may change (callers of `AccessorListLayout`) |
| Event accessor lists (`VisitAccessorList` and `VisitEventDeclaration` in the same rewriter) | must stay in output; see *Issue goals* |
| `AttributeTargetFormattingRewriter` (follows the accessor-list layout) | must stay |
| Node-level entry points | not involved (unreached input) |
| Code fixes RH5401, RH5408, RH5419, RH5530, RH5531 | must stay (results unchanged) |
| Analyzers, Core, rule docs, spec | not involved |

### Refuse option

Make no change. The output is identical, but two placements remain. The requested change removes property and indexer handling from one path and adds no type. Declaring a shape unsupported is not applicable. _No simpler option._

### Output questions

_None._

### Internal choices

- Which rewriter keeps the property and indexer braces. This changes no visible output. The facts above favour the declaration-level path (`AccessorListLayout`): it already owns FMT-BREAK-024's collapse, and it is the path that places the `{` when the list is detached. The #1488 decision (`phase-tree-round-trip.md`, amended 2026-10-31) made `LineBreakBlockRewriter` the one owner of block and event-accessor-list braces. Either choice meets the issue.

### Issue goals

- Drop the goal "`FormatNodeInDocumentAsync` and `FormatNode` place them for an accessor-list target as for a whole document": no caller reaches it (*Supported inputs*). Dropping it changes no visible output. The PR states the difference.
- Adjacent, and the lead decides: event accessor lists are placed twice inside `LineBreakBlockRewriter` itself (`VisitAccessorList`, then `VisitEventDeclaration` with `NormalizeOwnedBraces`). This is the same duplication as in the issue, inside one component (FC-016). A fix is a few lines in a component the run already changes.

### Architecture findings

The issue itself is one (two rewriters own one brace placement). No further finding.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1654

### Premise

The premise is real in the code, but no output shows it.

- `LineBreakAssignmentRewriter.NormalizeEqualsValuePlacement` (rewriter 4) joins every line break behind the `=` of an equals-value clause except a collection-expression value, parameter defaults included, without checking the value's shape.
- `ListElementInteriorJoinRewriter.IsOwnedGap` (rewriter 8) has no exclusion for the gap behind a parameter default's `=`. So it would decide that gap too: it would join it unless the value starts with a multi-line literal (`SpansLines(token)`).
- No caller can make the two disagree. The assignment rewriter runs first and always joins, and the precheck refuses a comment, directive, or disabled text behind a parameter's `=` (FMT-UNSUP-020), so the list-element join never sees a line break in that gap. When a node-level target is the value itself, both refuse, because the token in front of the gap lies outside the root (`CanJoin` checks `root.FullSpan.Contains(previousToken.Span)`).

Observed: `scripts/format.sh` on

```csharp
class C
{
    void M(string s =
               """
               a
               """)
    {
    }

    void N(string s =
               @"a
b")
    {
    }

    void O(int a =
               1)
    {
    }

    void P(string s =
               $"""
               a {K}
               """)
    {
    }

    const string K = "k";
}
```

gives `void M(string s = """` with content and closing quotes under the opening quotes, `void N(string s = @"a` + line break + `b")`, `void O(int a = 1)`, and `void P(string s = $"""` with content at column 23 and closing quotes under the quotes. The result is stable, and `scripts/compile-fixture.sh` compiles the input. FMT-BREAK-016's statement already gives this output, so nothing visible is in question.

### Mechanism and candidates

_N/A._ The members on which the two components' decisions differ come from `IsOwnedGap`'s exclusions that can hold the token behind a parameter's `=`:

- the value starts with a multi-line literal: raw (`"""`), verbatim (`@"…⏎…"`), or a constant interpolated multi-line string (`$"""…{K}…"""`, `$@"…"`);
- every other value (a one-line literal, `-1`, `nameof(X)`, `default`): both would join.

Parameter-list owners from the dispatch, all reaching `VisitEqualsValueClause`: method, constructor, local function, delegate, parenthesized lambda (C# 12 defaults), indexer (bracketed list), and record, class, or struct primary constructor.

### Breaking inputs

Failure classes: FC-015, FC-022 (raw, verbatim, and interpolated literals), FC-027 (parameter-list owners above), and FC-033/FC-034. A whole-pipeline test of the multi-line literal default passes before and after the change whichever component owns the gap, because the assignment rewriter runs first. So it pins FMT-BREAK-016's output but cannot detect a second owner. Only a test that observes `ListElementInteriorJoinRewriter`'s decision without `LineBreakAssignmentRewriter` in front of it can detect one.

Candidate inputs:

| Input | Existing test |
|---|---|
| raw-string default behind `=` + line break (the spec example) | none found; seeded by the 81353a7 example |
| verbatim multi-line default | none found |
| one-line literal default behind `=` + line break, in a parenthesized list and in an indexer's bracketed list | check FMT-BREAK-016's 26 tagged tests; the bracketed list is named in FMT-BREAK-015's text |
| default in a lambda (`(int x =⏎1) => x`) and in a primary constructor | none found |
| `=` itself starting the line (`int a⏎= 1`), which is FMT-BREAK-015's gap and must stay joined | FMT-BREAK-015 tests |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ListElementInteriorJoinRewriter.IsOwnedGap` or `LineBreakAssignmentRewriter.NormalizeEqualsValuePlacement` | one must change |
| Spec (FMT-BREAK-016) | done in 81353a7 |
| Code fixes, analyzers, Core, rule docs | not involved |

### Refuse option

Make no change. Rewriter order and FMT-UNSUP-020 make the second decision unreachable, so this costs no output. The change is a few lines (one exclusion), and it removes a latent second owner that a reordering of `CreateRewriters` would expose. Declaring a shape unsupported is not applicable. _No simpler option._

### Output questions

_None._

### Internal choices

- The "Done when" test. Keep the spec example as a pipeline test of FMT-BREAK-016, and record that it does not enforce single ownership (see *Breaking inputs*). Whether to add a test that observes the list-element join alone is the test implementer's choice. No visible output depends on it.

### Issue goals

"A test covers the multi-line literal default so the two cannot disagree again" overstates what a pipeline test does. Change it to "a test pins the multi-line literal default's output". This changes no visible output.

### Architecture findings

The issue itself is one. No further finding.

### Follow-up candidates

- Same ownership class at a neighbouring gap: the join of the gap behind an assignment's `=` in front of an assigned collection initializer's `{` is split between two rewriters.
  - `LineBreakInitializerRewriter.VisitInitializerExpression` (`isAssignedCollectionInitializer`) removes the line break from the brace's leading trivia.
  - `LineBreakAssignmentRewriter.NormalizeCollectionInitializerAssignment` removes it from the operator's trailing trivia.

  The output is consistent today. This is maintenance (FC-015).

## thoenissen/Reihitsu#862

### Premise

The premise is real, and every property is reached through the analyzers, the code fixes, and the formatter. `rg "Body == null && .*ExpressionBody == null|Body != null \|\| .*ExpressionBody != null"` over `src` finds the accessor-list test in five places, not four:

1. `RH5047…Analyzer.IsAutoPropertyAccessorList`, which also requires a property or indexer parent;
2. `RH5408…Analyzer.IsAutoPropertyAccessorList` (negated form);
3. `LineBreakDetection.IsAutoPropertyAccessorList` (negated form; used by `ShouldNormalizeAccessorListBraces` and `AccessorListLayout.CollapseAutoAccessorList`);
4. `AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor` (inline);
5. `RH5408…CodeFixProvider.CanApplyCodeFix` (inline).

All five agree on every accessor list, including an empty one (all are vacuously true). They differ only in the owner restriction: RH5047 checks it explicitly, and the others are only ever called for a property or indexer list, or for an event list, which cannot be body-free without an error.

`Reihitsu.Core` already has the single-accessor test, `ConditionalGroupUnitUtilities.IsWithoutBody(AccessorDeclarationSyntax)` (internal). Core uses it with `Any` in `OrderingDeclarationUtilities.HasBackingField`, which is a different decision. Core is shipped in the package (`Reihitsu.Analyzer.Package.csproj` packs `Reihitsu.Core.dll` under `analyzers/dotnet/cs`). Both `Reihitsu.Analyzer` and `Reihitsu.Formatter` reference Core, and `Reihitsu.Analyzer` does not reference the formatter, so Core is the only shared home. Core's internals are visible only to `Reihitsu.Core.Test`, so a shared helper must be public.

### Mechanism and candidates

_N/A._

### Breaking inputs

Failure classes: FC-015, FC-016 (the fifth copy), FC-002 (RH5047's owner restriction must stay an explicit condition), and FC-031 (the RH5047 XML note and the `AttributeTargetUtilities` "must stay in step" note become stale).

| Input | Existing test |
|---|---|
| property, indexer, event accessor lists × auto / one block body / one expression body / `init` / empty list | RH5047, RH5408, attribute-target analyzer and code-fix tests, FMT-BREAK-024 formatter tests; none need a new case if each surface's outputs stay byte-identical (`coverage-first.md`) |
| C# 14 `field`-backed accessor (`get => field;`: expression body, so not auto in all five) | none found; behaviour unchanged by the refactor |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` (new or extended public helper) | must change |
| RH5047, RH5408 analyzers; RH5408 code fix; `LineBreakDetection`; `AttributeTargetUtilities` | must change (call the owner) |
| Diagnostics, code-fix results, formatter output | must stay |
| Rule docs, specs | not involved |

### Refuse option

Make no change. Five copies agree today, so this costs nothing visible. The change is one small helper and five call-site edits. A simpler option already exists in Core: the helper can be `accessorList.Accessors.All(IsWithoutBody)` on top of the existing `ConditionalGroupUnitUtilities.IsWithoutBody`, made public or moved. Declaring a shape unsupported is not applicable.

### Output questions

_None._

### Internal choices

- The issue's first question. I recommend a helper that takes only the accessor list, with RH5047 keeping its property/indexer restriction. That restriction is RH5047's own decision, and the formatter applies the test to every accessor list. No visible output changes either way.

### Issue goals

- The acceptance check "`rg` for `Body == null && accessor.ExpressionBody == null` finds only that owner" is a weak check:
  - It matches `ConditionalGroupUnitUtilities.IsWithoutBody`, a single-accessor test with another consumer, so the check fails unless that helper is the owner or is built on.
  - It misses the negated form `Body != null || … ExpressionBody != null` that copies 2 and 3 use.

  Change it to: "one implementation of the accessor-list test in either polarity". This changes no visible output.
- The goal's list of four callers should name the fifth copy, RH5408's code fix.

### Architecture findings

The issue itself is one. No further finding in scope.

### Follow-up candidates

These are adjacent scope candidates in files #862 already changes. The lead decides between scope and follow-up.

- `HasAttributedAccessor` is copied three times: `AccessorListLayout` (whose remark says it "mirrors" the analyzer), `RH5408…Analyzer`, and `RH5408…CodeFixProvider`.
- The composite test "the formatter keeps this accessor list on one line" (an auto list with no interior comment or directive) is stated in `LineBreakDetection.ShouldNormalizeAccessorListBraces`. It is mirrored in `AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor`, whose summary says it "must stay in step", and partly in RH5408's analyzer (line 130) and code fix (line 102).

Both are FC-015 and change no visible output.

## thoenissen/Reihitsu#1937

### Premise

The premise is real for the two layouts, and whole-document formatting and the RH5305 and RH5306 code fixes (node-level targets: a collection expression, a list pattern) reach it.

- Indentation: `CollectionExpressionContributor.Contribute`, `ListPatternContributor.Contribute`, and `RecursivePatternContributor.ContributePositionalClause` hold the same ~12 lines. They differ only in the node type and the debug label passed to `SetIfFirstOnLine`. The label is a debug aid (`LayoutModel` line 395), and no test asserts it.
- Line breaks: `LineBreakInitializerRewriter.VisitCollectionExpression`, `VisitListPattern`, and `LayOutPositionalClause` run the same helper sequence: collapse the separators, check whether the list is multi-line, put one element per line when there are more than one, put the first content on a new line, place the closer, and run `CleanupTrailingWhitespaceBeforeToken`. The positional clause first collapses the type-to-`(` gap.

The third goal is stale. "The closing-delimiter list is stated once" already holds: `CommentIndentationContributor` line 73 calls `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression`, which is the only list. This confirms the spec author's finding.

### Mechanism and candidates

_N/A._ The dispatch is wider than the issue says. FMT-BREAK-022 names six constructs, and `LineBreakInitializerRewriter` implements the same core sequence for the other three as well, with extra steps:

- the property pattern clause in `VisitRecursivePattern` (open brace on its own line, with the `case` exception);
- `VisitParenthesizedPattern` (no element list, open parenthesis on its own line);
- the complex element initializer in `VisitInitializerExpression` (`EnsureBraceOnOwnLine`).

FMT-INDENT-025 names exactly the issue's three constructs.

### Breaking inputs

Failure classes: FC-015, FC-016 (the three further FMT-BREAK-022 implementations), FC-027, FC-028 (RH5305 and RH5306 format these nodes as node-level targets), FC-019 and FC-021 (comments between elements and in front of the closer; the precheck refuses a comment between an element and a comma on a later line, FMT-UNSUP-009), FC-010 and FC-017.

| Axis | Members | Existing tests |
|---|---|---|
| Construct | collection expression; list pattern; positional clause, with and without a type (`o is (1, 2)`, `o is P(1, 2)`) | FMT-BREAK-022 (20 tagged), FMT-INDENT-025 (16 tagged) |
| Elements | 1; 2; 3 or more | check against those tests |
| Nesting | the construct inside itself (`[[1, 2], [3]]`, `[[1], ..]`, `(1, (2, 3))`); inside an argument, an initializer, a `switch` arm | check |
| Form | one line (stays); several lines (laid out) | covered |
| Entry point | whole document; RH5305 / RH5306 node-level target | RH5305/RH5306 code-fix tests |
| Line ending | LF; CRLF | check |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| The three indentation contributors | must change |
| `LineBreakInitializerRewriter` (three methods) | must change |
| `BraceBlankLinePolicy`, `CommentIndentationContributor` | must stay (goal already met) |
| RH5305, RH5306 code fixes | must stay (results unchanged) |
| Specs | not involved; a new formatter type would need a `Code owners` row (spec author's note) |
| Analyzers, Core, rule docs | not involved |

### Refuse option

Make no change. The output is identical, and the next delimited construct would add a fourth copy. The change replaces three copies per phase with one helper each. Expect a net decrease in production lines and no new type, unless one is wanted. Declaring a shape unsupported is not applicable.

### Output questions

_None._

### Internal choices

- Scope of the line-break helper. Option A covers exactly the issue's three constructs. It meets the issue, but FMT-BREAK-022 then still has four implementations: the helper, the property pattern clause, the parenthesized pattern, and the complex element initializer. Option B shares the common sequence with those three as well. It is a larger change in the same method family. Neither changes output. I recommend A, with B as a follow-up candidate, unless the implementer finds B costs about the same.
- #1517 deletes `CleanupTrailingWhitespaceBeforeToken`, which ends all three line-break copies. Implementing #1517 first, as the run's order does, shortens what #1937 has to share.

### Issue goals

Drop "the closing-delimiter list is stated once": it is already met on c551cce. This changes no visible output. The issue's file paths predate the source move (see the agent comment), so use the paths above.

### Architecture findings

The issue itself is one. The wider FMT-BREAK-022 implementation set is under *Internal choices*.

### Follow-up candidates

If the lead picks option A: share the FMT-BREAK-022 core sequence with the property pattern clause, the parenthesized pattern, and the complex element initializer.

## thoenissen/Reihitsu#1989

### Premise

The premise is real in the code, and whole-document formatting reaches it.

- `ContinuationJoinRewriter` (rewriter 7) joins every gap that `JoinedGapUtilities.GetGap` classifies and `IsJoinedGap` accepts.
- `ListElementInteriorJoinRewriter.IsOwnedGap` (rewriter 8) does not consult `JoinedGapUtilities`. Inside a list element, it would also join every such gap that its own exclusions do not cover.

So the overlap is wider than the modifier gap, as the agent comment says. The output is identical today: the continuation join runs first, and FMT-UNSUP-017 refuses trivia in those gaps.

### Mechanism and candidates

_N/A._ The candidates come from the `JoinedGap` values (`GetKeywordGapBehind`, `GetPunctuationGapBehind`, `GetGapInFrontOf`, `GetEqualsGap`, `GetModifierGap`), each set against `IsOwnedGap` for a gap inside a list element:

- **Both would join** (the true double ownership): `KeywordOperand` behind `await`, `new` (object, array, or implicit array creation), or a `throw` expression; `Modifier` of a lambda or anonymous method (`static`, `async`); `Cast`; `LambdaArrow` (expression body); `With` (the gap in front of `with`).
- **Continuation join only, `IsOwnedGap` excludes it:** `TypeTest` and `IsPattern` behind `is` (an operator wrap); `not` (inside a pattern, an owning construct); and `SwitchArmWhen`/`SwitchArmArrow`, `ForHeader`, `ForEachExpression`, `CatchFilter`, `BaseList`, and `return`/`yield` (all only inside owning constructs within a list element).
- **Neither joins, by design:** `ParameterModifier` (FMT-BREAK-015's own gap, per the unchanged exception); `AnonymousMemberEquals` and `LetClauseEquals` (FMT-BREAK-016; inside owning constructs); `and`/`or` combinators (FMT-BREAK-017).

I checked the FMT-BREAK-041 carve-outs inside an argument list for agreement, since those are where the two could produce different output. `scripts/format.sh` on the fixture below (compiles with `scripts/compile-fixture.sh`):

```csharp
using System;

record R(int A, int B);

class C
{
    void M(object o, R r, string s)
    {
        N(o is
          (1 or
           2));
        N(o is not
          (1 or
           2));
        N(s is not
          { Length: > 1,
            Length: < 5 });
        N(r is
          { A: 1,
            B: 2 });
        P(new
          { A = 1 });
        Q(r with
          { A = 1 });
        F(x =>
          {
              return x;
          });
        F(static
          (int x) => x);
        F(x =>
          x + 1);
        F(static
          delegate (int x) { return x; });
        N(o is
          string);
        N((int)
          1);
    }

    void N(object o)
    {
    }

    void P(object o)
    {
    }

    void Q(R r)
    {
    }

    void F(Func<int, int> f)
    {
    }
}
```

Results:

- Each gap behind `is` / `is not` in front of a multi-line parenthesized or property pattern keeps its line break (the pattern starts below the `is`).
- `P(new` keeps `{` on the next line.
- `Q(r with` keeps `{` on the next line.
- `F(x =>` keeps the block's `{` on the next line.
- `F(static (int x) => x);`, `F(x => x + 1);`, `F(static delegate (int x)` (block below), `N(o is string);`, and `N((int)1);` are joined.

So on every carve-out member, the list-element join agrees with FMT-BREAK-041 today. A second fixture with `N(await⏎t)`, `N(new⏎R(1))`, `N(new⏎int[] { 1 })`, `N(o ?? throw⏎new Exception())`, `N(r⏎with { X = 2 })`, `[A((int)⏎1L)]`, and `(await⏎t, 1)` gives each one joined. `r with` then starts its initializer below (FMT-BREAK-021). Both results were stable on the second run. The fixture's `F(async⏎x => x)` row needs a `Func<int, Task<int>>` overload to compile; its layout result was joined.

The spec author's claim that the two rules cannot give different output holds on every carve-out member I ran.

### Breaking inputs

Failure classes: FC-015, FC-016 (every FMT-BREAK-041 gap, not only the modifier gap), FC-027 (list kinds), and FC-031 (the `IsOwnedGap` remarks, the class summary's `x =>⏎x + 1` example, and the `ContinuationJoinRewriter` comments). The *Trivia in a gap* matrix: every trivia cell is refused by the precheck (FMT-UNSUP-017), and the change must keep it so.

| Axis | Members | Existing tests |
|---|---|---|
| Gap | the "both would join" set above; the carve-outs above | `ListElementInteriorJoinTests` has `N(static⏎(int value) => value)` (`LambdaParameterListWrappedAfterStaticModifierKeepsItsSpace`) and `values.Any(static value =>⏎value > 0)` (`LambdaExpressionBodyWrappedAfterArrowIsJoined`); `await`, `new`, and cast argument cases exist in `ListElementInteriorJoinTests`; `ContinuationJoinTests` rows 428–435 cover the lambda gaps outside lists |
| List kind | argument; attribute argument (cast); tuple; type argument (none of these gaps fits); parameter list (only `ParameterModifier`, which stays FMT-BREAK-015's) | partly |
| Entry point | whole document; node-level root standing in a list element (`RootConstruct.ListElement`, for example a lambda argument formatted by RH3004 or RH5205) | none found for these gaps |

The issue's "Done when" case `N(static⏎(int x) => x)` inside an argument list is already pinned by `LambdaParameterListWrappedAfterStaticModifierKeepsItsSpace` (`coverage-first.md`: no new test). Under the new FMT-BREAK-015/041 text, `LambdaExpressionBodyWrappedAfterArrowIsJoined` is tagged `[Requirement("FMT-BREAK-015")]`, but the arrow is FMT-BREAK-041's. Retag that test, and check the tag of the `static` test the same way.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ListElementInteriorJoinRewriter.IsOwnedGap` | must change (or the continuation join yields; one owner) |
| `ContinuationJoinRewriter`, `JoinedGapUtilities` | must stay in output; comments may change |
| Precheck (FMT-UNSUP-017) | must stay |
| Spec (FMT-BREAK-015, FMT-BREAK-041) | done in 81353a7 |
| Code fixes, analyzers, Core, rule docs | not involved |

### Refuse option

Make no change. Rewriter order hides the overlap, so this costs nothing visible. The change is a few lines: an exclusion that reads `JoinedGapUtilities.GetGap`, which the precheck and the continuation join already share. That is the existing owner of the gap list, so no new list is needed. Declaring a shape unsupported is not applicable.

### Output questions

_None._

### Internal choices

- #1654 and #1989 both change `IsOwnedGap`. One exclusion per issue keeps the two traceable. Either order works.

### Issue goals

Widen the goal from "the gap behind a lambda's modifier" to "every FMT-BREAK-041 gap inside a list element", as the agent comment and 81353a7 already do. This changes no visible output.

### Architecture findings

The issue itself is one. No further finding.

### Follow-up candidates

- **RH3004 · Use lambda syntax: the fix drops the `static` modifier of an anonymous method.** RH3004-003 names only `async`, and the fix (`RH3004UseLambdaSyntaxCodeFixProvider` line 86) rebuilds only `async`. This was found while checking a node-level path for #1989; it is outside the run's issues. Observed with `scripts/apply-fix.sh RH3004 <dir>`, under LF and CRLF:

**1 · RH3004 · Use lambda syntax — `static` anonymous method**

Input:
```csharp
using System;

class C
{
    void M()
    {
        N(static delegate (int x) { return x + 1; });
    }

    void N(Func<int, int> f)
    {
    }
}
```

Before (`main`):
```csharp
        N((int x) => x + 1);
```

After, A (recommended):
```csharp
        N(static (int x) => x + 1);
```

After, B: unchanged from today; the fix drops `static`.

Why A: the fix keeps the guarantee the author wrote, that the function captures nothing, just as it keeps `async`.

## Whole run

- Overlaps between issues, which the lead should sequence:
  - #1517 and #1937 both edit `LineBreakInitializerRewriter`: #1517 deletes `CleanupTrailingWhitespaceBeforeToken`, which ends each of #1937's three copies.
  - #1654 and #1989 both edit `ListElementInteriorJoinRewriter.IsOwnedGap`.
  - #1519 and #862 both touch `AccessorListLayout` and `LineBreakDetection.IsAutoPropertyAccessorList`.
- No issue of the run changes visible output in what I ran. No output question arises within the run's issues; the only output question is the RH3004 follow-up.
- Declaring a shape unsupported is not an option for any issue: none adds or keeps a guard for a shape the precheck could refuse.
- Escalation 9 is not expected: every change is a consolidation that removes code, and none needs a new type.
- Nothing in this handover rests on a test run; I ran only `scripts/trace.sh`, `scripts/format.sh`, `scripts/compile-fixture.sh`, and `scripts/apply-fix.sh`.
