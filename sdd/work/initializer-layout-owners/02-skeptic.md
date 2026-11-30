Role: skeptic
Commit: 108bee5
Verdict: #2023: proceed (premise corrected: the join is split in two halves, not done twice); #2025: proceed (one goal changed); one output question (shape)

The prompt carried no intended fix or suspected cause. Experiments below used three throw-away worktrees outside the repository, each with one production edit, only to learn which existing tests and fixtures tell the variants apart; no expected value in this handover comes from a patched copy (FC-035): every quoted output is today's, from `scripts/format.sh` on this branch. Worktrees and fixtures are deleted.

## thoenissen/Reihitsu#2023

### Premise

Real as a structural defect, but the issue misdescribes it. It says both rewriters remove "the line break" and the output is consistent because they do the same thing twice. They do not. Each removes a different half of the gap. The join only happens when both run:

- `LineBreakInitializerRewriter.VisitInitializerExpression` (lines 246–253) runs first (`LineBreakPhase.CreateRewriters`, position 2). It removes every leading end-of-line and the whitespace from the `{` token's **leading trivia**. That trivia holds the blank lines and the indentation of the brace's line.
- `LineBreakAssignmentRewriter.NormalizeCollectionInitializerAssignment` (lines 70–80, called at 374) runs later (position 4). It removes the end-of-line from the `=` token's **trailing trivia**, which is where Roslyn puts the line break itself. It writes no separator, so the space comes from the spacing phase.

Evidence: one throw-away worktree per half, with that half's edit removed, each fed the same fixture with `scripts/format.sh`.

- **A — without the initializer half** (line 252 removed):
  - `Items =⏎{ … }` becomes `Items =                     {`. The joined gap keeps the brace line's indentation as a run of spaces.
  - `Items =⏎⏎{ 1, 2 }` keeps `Items =` and `{` on separate lines.
- **B — without the assignment half** (`NormalizeCollectionInitializerAssignment` removed): every case keeps `Items =⏎{`.

| Run | A | B |
|---|---|---|
| `scripts/test.sh --project formatter` | 2 of 7749 fail | the same 2 fail |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5304\|FullyQualifiedName~RH5111\|FullyQualifiedName~RH5303"` | 9 fail | 11 fail |

The two formatter failures are `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndClosingBraceOfAssignedCollectionInitializer` and `…RemovesBlankLineBetweenCommentAndEveryBraceAndChainedKeywordOfSpecificationExample`. Every analyzer failure is in an RH5304 test class.

So neither rewriter alone gives today's output. "The other no longer changes it" in Done-when holds only if the owner removes both halves.

Callers that reach the case:
- The CLI and whole-document formatting, for any nested collection initializer assignment written with `{` below the `=`.
- The RH5304 fix, which formats the `AssignmentExpressionSyntax` through `FormatNodeInDocumentAsync`.
- The RH5303 and RH5301 fixes, which format the enclosing object creation.

The node-level root that is the initializer itself (the `RootConstruct.AssignedCollectionInitializer` branch of `IsAssignedCollectionInitializer`) is reached by none of the fixes I checked: RH5301, RH5303, RH5304, and RH5111, which formats the assignment within its chain context. In that root the brace's leading trivia is written back anyway (FMT-PIPE-018). So no caller can see the initializer half there.

Severity: maintenance only, with no visible defect today, as the issue says.

Spec diff of 89aabad: checked against the code. Its example with no blank line and its example across a blank line both match today's output; I reproduced them independently with fixture `A1` below. Naming FMT-BREAK-016 as the owner contradicts no other requirement. The FMT-PIPE-024 row "keeps the opening brace of an assigned collection initializer on the assignment's line" still reads correctly, because the fact still decides FMT-BREAK-021's "no brace on its own line". One sibling the new sentence does not settle is the output question below.

### Mechanism and candidates

Mechanism: the join of the gap between an assignment operator and the `{` of a `CollectionInitializerExpression` that is that assignment's right operand is split across two rewriters. Each removes only the trivia on its own side of the gap, so the decision has two owners that must change together. Membership is decidable: any `AssignmentExpressionSyntax` whose `Right` is a `CollectionInitializerExpression` and whose `=`–`{` gap holds a line break.

Dispatch:
- `IsAssignedCollectionInitializer`: `node.IsKind(CollectionInitializerExpression) && (node.Parent is AssignmentExpressionSyntax || root fact)`.
- `NormalizeCollectionInitializerAssignment`: `node.Right is InitializerExpressionSyntax` of kind `CollectionInitializerExpression`.

In C# such an assignment occurs only as a member of an object initializer (`ObjectInitializerExpression`, `InitializerExpressionSyntax`). Its target is an `IdentifierNameSyntax` (`Items = { … }`) or an `ImplicitElementAccessSyntax` (`[0] = { … }`).

Not members:
- An `ObjectInitializerExpression` on the right (`Inner = { X = 1 }`) is not handled by either half; it gets `EnsureBraceOnOwnLine`.
- An empty `{ }` is parsed as an `ObjectInitializerExpression`, so `Items = { }` is not a member either. See the output question.
- A `with` initializer member `r with { Items = { 1 } }` is a syntax error (`scripts/compile-fixture.sh`: CS1525 "Invalid expression term '{'"), so the formatter leaves it alone.

### Breaking inputs

Failure classes:
- FC-015/FC-016: the class is the split join. Both halves must go to one owner.
- FC-042: the initializer half keeps a guard that serves only FMT-UNSUP-020's declared shape. Line 250, `SyntaxTriviaUtilities.ContainsUnjoinableTrivia(node.OpenBraceToken.LeadingTrivia)`, with the comment at 248–249 that a comment "keeps its own line" and its blank lines are the blank-line phase's. Every caller refuses that input before the phase runs (fixtures `U1`–`U3`). The root-initializer input that holds only part of the shape is not reached by any caller, and the root's leading trivia is written back there in any case. Whichever rewriter owns the join, this guard has nothing left to decide.
- FC-031: these texts describe one half of the join as the whole: the summary of `NormalizeCollectionInitializerAssignment` ("Keeps a collection initializer on the same line as the assignment operator"), the comment at 248–249, and the summary of `IsAssignedCollectionInitializer` ("whose opening brace stays on the assignment's line").
- FC-010/FC-017: LF and CRLF, and a second pass.
- FC-028: whole document compared with the RH5304 node-level fix.
- FC-019/FC-021: trivia in the gap. The FMT-UNSUP-020 precheck covers it, and this run does not change the precheck.

Matrix *Trivia in a gap* (gap `=`–`{`):

| Trivia | Line | Today | Existing test |
|---|---|---|---|
| none | `{` on the `=` line (`Items = { 1, 2 }`) | `Items = {⏎1,⏎2⏎}`, brace stays | pinned widely, e.g. `ObjectInitializerAlignmentTests`, `ObjectInitializerContributorTests` |
| none | `{` on the next line | joined | `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndClosingBraceOfAssignedCollectionInitializer` (LF and CRLF); `RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyFormatterTests.VerifyFormatterFixesOpeningBraceOnNextLineAfterAssignment`; RH5304 analyzer tests `VerifyOpeningBraceOnNextLineAfterAssignmentIsDetectedAndFixed`, `VerifyFixPutsOpeningBraceOnEqualsLineAndLaysOutBlock` and its CRLF variant. Each fails with either half removed |
| none | blank line between `=` and `{` | joined, blank line gone | none found. The spec author's new FMT-BREAK-016 example covers it and is the only cell that fails when only the initializer half is removed while the brace sits behind a blank line |
| `/* */`, `/** */`, own-line `//`, end-of-line `//` on the `=` line, `#if`/`#else`/`#endif` | any | refused, file unchanged | generic rows of `UnsupportedAssignmentCommentTests` (FMT-UNSUP-020); nothing specific to a collection initializer is needed, because the precheck is unchanged |

Matrix *Parents of the handled node*:

| Cell | Today | Existing test |
|---|---|---|
| assignment in `new C { … }` | joined | as above |
| assignment in `new() { … }` (`D a = new()⏎{⏎Items =⏎{ 1, 2 }⏎};`) | `Items = {⏎1,⏎2⏎}` | none found |
| assignment in a nested object initializer (`Inner =⏎{⏎Items =⏎⏎{ 3 }⏎}`) | outer brace stays on its own line; inner `Items = {⏎3⏎}` joined | none found |
| target an index (`[0] =⏎{ 1 }` in a `Dictionary<int, List<int>>`) | `[0] = {⏎1⏎}` | none found |
| complex elements inside (`Pairs =⏎{ { 1, 2 } }`) | `Pairs = {⏎{ 1, 2 }⏎}` | none found for the next-line form |
| one element (`Items =⏎{ 1 }`) | `Items = {⏎1⏎}` | none found |
| node-level through the RH5304 fix (root = the assignment) | joined | the RH5304 tests above |

Fixtures:
- Fixture `A1`: a class with `List<int> Items`, `Dictionary<int, List<int>> Map`, `Dictionary<int, int> Pairs`, and `D Inner`, holding the shapes above as `var a … h = new C { … }`.
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/format.sh`: produces the outputs quoted above. A second run reports "Formatted 0 of 1 file(s)".
- Fixture `N2` (`new()` and nesting): compiles. Outputs as quoted. Second run: 0 files changed.
- `U1`, `U2`, `U3`: `Items =⏎// c⏎{ 1 }`, `Items = /* c */ { 1 }`, and `Items =⏎#if DEBUG⏎{ 1 }⏎#else⏎{ 2 }⏎#endif` inside `new C { … }`. `scripts/format.sh` reports for each: `unsupported syntax: a comment or directive behind an assignment operator or the = of a declaration. The file was left unchanged.`

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakInitializerRewriter` (formatter, line-break phase) | must change: it gives up its half of the gap or takes the whole gap; its FC-042 guard goes either way |
| `LineBreakAssignmentRewriter` | must change: the counterpart of the above |
| Other line-break rewriters, blank-line phase, horizontal-spacing phase | must stay: the spacing phase writes the space in the joined gap (FMT-BREAK-031); today's assignment half writes no separator |
| Precheck, FMT-UNSUP-020 | not involved; must stay |
| `ReihitsuFormatter` entry points, `RootConstruct` facts | not involved: the fact still decides FMT-BREAK-021's brace placement |
| Analyzers RH5111, RH5301, RH5303, RH5304 | not involved: `apply-fix.sh` on formatter output of the empty and the nested object initializer gives `no-diagnostic` for all four (no FC-013) |
| Code fixes RH5301, RH5303, RH5304, RH5111 and their Fix All | not involved; output must stay; the RH5304 tests above pin it |
| `Reihitsu.Core` | not involved: `ContainsUnjoinableTrivia` has other callers |
| Rule docs | not involved |
| Spec | changed by the spec author (FMT-BREAK-016, FMT-BREAK-021) |
| Tests | the spec author's new example; everything else is pinned |

### Refuse option

- **No change.** Zero lines. Today's output is right, and the construct is common: RH5304 reports exactly this layout. Refusing costs only the drift risk the issue names.
- **The requested change.** A net removal of a few lines in two methods, with no new type and no mechanism. It also removes a dead guard (FC-042).
- **Declaring a shape unsupported** is not an option. No special case here is bought by a shape; the trivia shape of the gap is already declared (FMT-UNSUP-020).
- **Existing helpers.** The assignment rewriter already joins the same gap for a collection expression's `[`: `NormalizeCollectionExpressionAssignment`, with `NormalizeTrailingTriviaToSameLine` and `RemoveLeadingEndOfLineAndWhitespace`. `LineBreakTriviaUtilities.JoinGaps` (used by `NormalizeValuePlacement`) also joins both halves and writes the minimal separator.

### Output questions

**1 · Formatter — `shape` — the brace of an empty initializer, and of an object initializer, assigned to a member**

Today the formatter joins the brace onto the `=` only when the initializer has at least one element and none of its elements is an assignment. The parser reads an empty `{ }` as an object initializer, not a collection initializer. The new spec sentence names "the collection initializer it assigns (`Items = { … }`)". Read by what the user means, it covers `Items = { }`; read by syntax, it does not. FMT-BREAK-016's first sentence ("the value MUST start on the line of the operator") also reads as covering `Inner = { X = 1 }`, which the formatter breaks. RH5111-002 and the RH5304 non-goals call the nested object initializer an exception "because its opening brace goes on a line of its own".

Input:
```csharp
var a = new C { Items = { } };
var b = new C { Inner = { X = 1 } };
var k = new C { Items = { 1 } };
```

Before (`main`, `scripts/format.sh`, stable on a second run):
```csharp
var a = new C
        {
            Items =
            {
            }
        };
var b = new C
        {
            Inner =
            {
                X = 1
            }
        };
var k = new C
        {
            Items = {
                        1
                    }
        };
```

After, A (recommended): as Before. The spec states that the brace of an initializer assigned to a member that is empty or sets members starts its own line.

After, B: `a` and `b` lay out like `k`:
```csharp
var a = new C
        {
            Items = {
                    }
        };
var b = new C
        {
            Inner = {
                        X = 1
                    }
        };
```

Why A: to the parser, `{ }` and `{ X = 1 }` are the same syntax, and the layout rules RH5111 and RH5304 already treat both as nested object initializers whose brace starts its own line. B would change output in a bug-fix run that promises none.

### Internal choices

1. **Which rewriter owns the join.** Two readings, the same output:
   - (a) The assignment rewriter takes both halves, like its collection-expression and value joins. This matches FMT-BREAK-016's other gaps and the spec author's mapping. The initializer rewriter then keeps only the fact-driven "no brace on its own line, closing brace on its own line" of FMT-BREAK-021.
   - (b) The initializer rewriter takes both halves. It sees the gap from the brace side only, and in a root that is the initializer it has no `=` to edit.

   Recommend (a). Either way, the test that tells the halves apart is the blank-line example. The FC-042 guard is removed, and the FC-031 texts are rewritten.
2. **If the answer to question 1 is A**, add one sentence to FMT-BREAK-016 or FMT-BREAK-021 (spec only, no output change). It states that FMT-BREAK-016's "value starts on the operator line" excepts an object initializer assigned to a member, an empty `{ }` included, whose opening brace FMT-BREAK-021 puts on its own line. This gives that gap an owner too; FMT-INDENT-023 already assumes such a brace starts its line. Recommend doing it in this run: the run edits exactly this paragraph.

### Issue goals

- "One rewriter owns the gap; the other no longer changes it": keep it, with this addition. The owner has to remove both the operator's trailing end-of-line and the brace's leading end-of-lines and whitespace, because each rewriter does only one of these today. No visible change.
- "The spec requirement that states the join names its single owner": done by 89aabad. Keep it.
- "A test pins the output of an assigned collection initializer whose `{` is written on the line below the `=`": already pinned. Under coverage-first, the plain next-line case needs no new test: the formatter test `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndClosingBraceOfAssignedCollectionInitializer` and the RH5304 tests above pin it, and each fails with either half removed. Change the goal to the cell nothing pins: the brace behind a blank line, which is the spec author's new example. The one-element, index-target, `new()`, nested, and complex-element cells above are the further candidates. No visible change.

### Architecture findings

The issue itself is one: `LineBreakInitializerRewriter` and `LineBreakAssignmentRewriter` share the join of the `=`–`{` gap of an assigned collection initializer. Shown by experiments A and B above.

Plus an FC-042 remnant: the `ContainsUnjoinableTrivia` guard at `LineBreakInitializerRewriter.cs:250` serves only the shape FMT-UNSUP-020 declares.

### Follow-up candidates

_None._ The sibling nested object initializer and empty initializer are output question 1.

## thoenissen/Reihitsu#2025

### Premise

Real as a duplication, and no defect. Every construct is reached by the CLI and by whole-document formatting, and by the code fixes that format an enclosing node through the formatter. The issue's count of "four implementations" holds. The per-construct sequences differ from `LayOutDelimitedList` (lines 126–149) as follows:

| Step | `LayOutDelimitedList` | property pattern clause (`VisitRecursivePattern` 419–449) | `VisitParenthesizedPattern` (453–478) | complex element initializer (`VisitInitializerExpression` 216, 223–239) |
|---|---|---|---|---|
| collapse separators (FMT-BREAK-038) | yes | yes, on the clause | none: the pattern has no separators | yes, at line 216, shared with every initializer kind |
| delimiters on one line: return | yes | yes | yes | yes |
| more than one element: one per line | yes | yes | none: no element list | yes |
| opening delimiter on its own line | no | yes, unless introduced by a `case` label; `MoveTokenToNewLine` on the whole recursive pattern, because the token in front of `{` lies outside the clause | yes, `MoveTokenToNewLine` | `BracePlacer.EnsureBraceOnOwnLine`, which places the open and the close brace; the open-brace part is never decisive (below) |
| first content on a new line | yes | yes, on the recursive pattern | yes | yes, but **after** the closing brace is placed |
| closing delimiter on its own line | `NormalizeGapBeforeOwnedToken` | the same, on the recursive pattern | the same | the close part of `EnsureBraceOnOwnLine`, which calls the same `NormalizeGapBeforeOwnedToken` |

**The complex element initializer has no real extra step.** Experiment C ran a worktree whose complex-element branch had `EnsureBraceOnOwnLine` replaced by first content followed by `NormalizeGapBeforeOwnedToken` on the close brace only. That is exactly `LayOutDelimitedList`'s order, with no opening-brace step.

| Run | Result |
|---|---|
| `scripts/test.sh --project formatter` | 7749 of 7749 pass |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH53"` | 485 of 485 pass |
| fixtures `A1`, `P1`, `Q1`, `K1`, `K2` | identical to today's output |

`K2` includes complex elements led by `/** d */` and `/* c */` comments, which `PlaceTokenOnOwnLine` treats separately.

The reason: a complex element initializer is always an element of a collection initializer. The enclosing initializer's FMT-BREAK-021 steps (`EnsureElementsOnSeparateLines`, `EnsureFirstContentOnNewLine`, lines 241–265) already put its `{` at the start of a line. As the formatting root, the `{` has no token in front of it, so the step does nothing there either. The line of that brace therefore has two owners today: the inner visit, which runs first, and the outer visit, which then finds nothing to do.

### Mechanism and candidates

_N/A._ No defect.

The dispatch, for the class "constructs FMT-BREAK-022 names", is the visitor overrides of `LineBreakInitializerRewriter`:
- `VisitCollectionExpression` (`CollectionExpressionSyntax`)
- `VisitListPattern` (`ListPatternSyntax`)
- `LayOutPositionalClause` (`PositionalPatternClauseSyntax`)
- `VisitRecursivePattern` (`PropertyPatternClauseSyntax`)
- `VisitParenthesizedPattern` (`ParenthesizedPatternSyntax`)
- `VisitInitializerExpression` (`InitializerExpressionSyntax` of kind `ComplexElementInitializerExpression`)

The first three already use the helper.

The same core steps also appear in two FMT-BREAK-021 paths of the same rewriter, the collection/object initializer and `VisitAnonymousObjectCreationExpression`. They have no multi-line check, because FMT-BREAK-021 lays those out always. They are outside FMT-BREAK-022 and outside the issue.

### Breaking inputs

Failure classes:
- FC-015/FC-016: one sequence, several copies.
- FC-012: a reordered close/first-content step. The steps act on different gaps unless the element list is empty, so the empty multi-line clause is the cell to cover.
- FC-027: nesting.
- FC-010/FC-017: LF and CRLF, and a second pass.
- FC-031: the summary of `LayOutDelimitedList` lists "collection expressions, list patterns, and positional pattern clauses" as its only users.

Matrix *Parents of the handled node*, with forms. Today's outputs come from `scripts/format.sh`. Every fixture compiles (`scripts/compile-fixture.sh`) and is stable on a second run.

| Cell | Input | Today | Existing test |
|---|---|---|---|
| property clause, behind `is`, two subpatterns | `o is P { X: 1,⏎Y: 2 }` | `o is P⏎{⏎X: 1,⏎Y: 2⏎}` | `LineBreakRequirementTests.WrappedCollectionExpressionAndPropertyPatternGetOneElementPerLine`; `ContinuationJoinTests.MultiLinePropertyPatternKeepsItsOpeningBraceBelowIs` |
| property clause, one subpattern | `o is P {⏎X: 1 }` | `o is P⏎{⏎X: 1⏎}` | none found |
| property clause, empty, multi-line | `o is P {⏎}` | `o is P⏎{⏎}` | none found |
| property clause behind a combinator, empty | `o is { } or P {⏎}` | `o is { }⏎or P⏎{⏎}` | none found for the empty clause; `PatternChainLayoutTests.ChainWhoseOnlyBreakIsNextToAMultiLinePropertyPatternIsWrappedAtEveryCombinator` pins a non-empty one behind `or` |
| property clause nested in a subpattern | `o is P { B: { X: 1,⏎B: null } }` | `P⏎{⏎B:⏎{⏎X: 1,⏎B: null⏎}⏎}` | `RecursivePatternAlignmentTests` (FMT-BREAK-022 rows) |
| property clause, `case` label, two subpatterns | `case P { X: 1,⏎Y: 2 }:` | `case P {⏎X: 1,⏎Y: 2⏎}:` | `PatternChainLayoutTests.SpecExampleBraceOfAPropertyPatternInACaseLabelJoinsItsCombinator`; `InitializerLeadingCommaTests.CommaInListPatternAndCasePropertyPatternEndsTheSubpatternsLine` |
| property clause, `case` label, empty, multi-line | `case P {⏎}:` | `case P {⏎}:` | none found |
| parenthesized pattern behind `is` | `o is (P { X: 1 }⏎or null)` | `o is⏎(⏎P { X: 1 }⏎or null⏎)` | `ContinuationJoinTests.SpecExampleMultiLineParenthesizedPatternKeepsItsOpeningParenthesisBelowIs`; `PatternChainLayoutTests.CombinatorInFrontOfAMultiLineParenthesizedPatternStartsItsLine` |
| parenthesized pattern behind `not` | `o is not (⏎1 or 2)` | `o is not⏎(⏎1 or 2⏎)` | `PatternAnchorBehindWrapperTests` (behind-`not` rows) |
| parenthesized pattern nested | `o is ((1 or⏎2) or 3)` | `o is⏎(⏎(⏎1⏎or 2⏎)⏎or 3⏎)` | none found |
| complex element, multi-line, two elements | `{ { 1,⏎2 }, { 3, 4 } }` | `{⏎1,⏎2⏎},⏎{ 3, 4 }` on lines of their own | `InitializerLeadingCommaTests.CommaInNestedCollectionAndComplexElementInitializersEndsTheElementsLine` |
| complex element, closing brace written on the next line | `{ { 1, 2⏎} }` | `{⏎1,⏎2⏎}` | none found |
| complex element, one element | `new List<int> { { 1⏎} }` | `{⏎1⏎}` | none found |
| complex element on one line | `{ { 1, 2 } }` | stays on one line | `ComplexElementInitializerLineBreakTests.DictionaryStylePairsStaySingleLine`, `SingleDictionaryStylePairStaysSingleLine` |
| complex element inside an assigned collection initializer | `Pairs = { { 1,⏎2 } }` | `Pairs = {⏎{⏎1,⏎2⏎}⏎}` | none found |
| complex element led by a comment | `{ /** d */ { 1,⏎2 } }` | `/** d */ {⏎1,⏎2⏎}` | none found for this inline form; `CommentLedFirstTokenAnchorTests` pins complex elements behind a comment that leads the line |

A natural home for the rows that are not covered is `DelimitedListLayoutParityTests`, whose rows today cover only the three unified constructs. That is the test implementer's call.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakInitializerRewriter` | must change |
| `BracePlacer`, `TokenGapNormalizer`, `LineBreakTriviaUtilities` | must stay (shared with other rewriters) |
| Other phases | not involved |
| Analyzers and code fixes (the RH53xx layout rules, whose fixes delegate to the formatter) | not involved; output must stay (all 485 RH53 tests passed under experiment C) |
| `Reihitsu.Core`, rule docs, spec | not involved (FMT-BREAK-022 names no implementation, as the spec author found) |

### Refuse option

- **No change.** Zero lines. The constructs are common, the copies agree today, and the drift risk is the only cost.
- **The requested change.** One file, roughly 30 lines rearranged, no new type.

The parenthesized pattern shares only three calls with the helper: the multi-line check, first content, and the close delimiter. It has no separators and no element list. Putting it on the helper needs the helper to accept "no element list", a parameter that serves one caller. The cheaper option is to share the delimiter steps only. Declaring a shape unsupported is not an option.

### Output questions

_None._

### Internal choices

1. **The complex element initializer's opening-brace step.**
   - (a) Drop it. The construct becomes a plain `LayOutDelimitedList` call, and FMT-BREAK-021's element placement in the enclosing initializer stays the one owner of that brace's line.
   - (b) Keep it as a helper parameter, as the issue proposes.

   Same output (experiment C). Recommend (a): (b) would carry the second owner into the shared helper.
2. **The parenthesized pattern.**
   - (a) Put it on the helper with an optional element list.
   - (b) Share only the delimiter steps, through a smaller helper that the list helper calls too.
   - (c) Leave it.

   Same output. Recommend (b). It meets the issue's purpose (one implementation of "first content on a new line, closing delimiter on its own line, unless written on one line") without a parameter that serves one caller.
3. **Where the property clause's opening-brace step runs.** Today it runs between the one-per-line step and first content, on the recursive pattern. Running it before or after the helper's call on the clause gives the same output, because the steps edit different gaps. The empty multi-line clause (`o is P {⏎}`, `case P {⏎}:`) is the cell that would show a difference, and no test pins it.

### Issue goals

- "The three extra steps … stay where they are or move into the helper's parameters": change it. Only two extra steps exist: the property clause's opening brace with the `case` exception, and the parenthesized pattern's opening parenthesis. The complex element initializer's "brace on its own line" is a second owner of a decision FMT-BREAK-021 already makes, not an extra step (experiment C). No visible change.
- "The FMT-BREAK-022 requirement under `sdd/specs/`" (Files or areas): no edit needed, as the spec author found.
- "The formatter test suite keeps its outputs": keep it. Add the cells marked "none found" above, because the suite alone did not tell experiment C apart from today, and it would not tell a reordered empty-clause layout apart either.

### Architecture findings

`VisitInitializerExpression` places the opening brace of a complex element initializer twice:
- in the inner visit, through `EnsureBraceOnOwnLine` (line 235);
- in the enclosing collection initializer's visit, through `EnsureElementsOnSeparateLines`/`EnsureFirstContentOnNewLine` (lines 241–265, FMT-BREAK-021).

The inner one decides first and the outer one finds nothing left to do. Removing the inner one changes no test and no fixture (experiment C). This is the issue's own class, "one owner per formatter decision", in a component the run changes.

### Follow-up candidates

_None._
