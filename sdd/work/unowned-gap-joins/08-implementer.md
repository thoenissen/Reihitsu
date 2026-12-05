Role: implementer
Commit: 8aa2eef
Verdict: test disputed

Lane: behavior change. I worked from `00-lead.md`, the accepted change doc `sdd/changes/2026-12/unowned-gap-joins.md`, the spec diff against `origin/main`, `03-skeptic.md`, `05-test-implementer.md`, and `07-test-implementer.md`. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

Status on 8aa2eef: formatter 2 failed of 8496, analyzer 1 failed of 13861, core, cli, tooling, and architecture all pass, and the Release build is clean. The three failing tests are disputed below. Each follows a spec example that the spec's own requirements contradict, so the code cannot satisfy both.

The change is one mechanism for all four issues. `JoinedGapUtilities.GetGap`, the one table that the precheck and the joins read, gains one row per new gap. `ContinuationJoinRewriter` joins the new rows. `PrecheckPhase` gives each row its reason. No new type was added, and no new join path.

## thoenissen/Reihitsu#1927

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New members `ForEachIn`, `QueryKeyword`, `RelationalPattern`, `PrefixOperator`, `StatementSemicolon`, `ExpressionBodySemicolon` (refusal only) | FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-051, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | Rows for the gaps: in front of a `foreach`'s `in` (`CommonForEachStatementSyntax`); behind a `RelationalPatternSyntax` operator; behind a `PrefixUnaryExpressionSyntax` operator; in front of a statement's `;` (expression, local declaration, `return`, `throw`, `break`, `continue`, `goto`, `yield`, `do`, and a local function with an expression body; the empty statement and the `for` header are excluded); and in front of the `;` of a `BaseMethodDeclarationSyntax` expression body. A query keyword is decided by its parent clause (decision 3): `GetQueryClauseOfKeyword` maps a join's `into` to the `join` clause and `ascending`/`descending` to the `orderby` clause, and the gap is the keyword's when that clause holds the other token. The query check runs last, so every other row keeps its reason | FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-051, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Joins the new gaps. A statement's `;` is not joined across a directive or disabled text (`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, answer 12B). The class and method summaries now cover the new owners | FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-051, FMT-BREAK-001 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | Ten new reason constants, verbatim from the FMT-UNSUP-017 table (14A). The joined-gap search moved to the new partial file below, because the type crossed RH2111's 500-line limit, which fails the Release build | FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.JoinedGap.cs` (new partial file of the existing type) | `FindTriviaInJoinedGap` and `GetJoinedGapReason`, moved here, with the new reasons added. A new overload `FindTriviaInJoinedGap(gap, previousToken, token)` counts only a comment in the two `;` gaps (12B), and counts a comment, a directive, or disabled text everywhere else | FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` | Comments only. Its existing `GetGap is not (None or ParameterModifier)` check already hands every new gap to its owner. The summary and the inline comment now name the new owners | FMT-BREAK-015 |

## thoenissen/Reihitsu#1905

### Changes
| File | What changed | Requirement |
|---|---|---|
| `JoinedGap.cs`, `JoinedGapUtilities.cs` | `NameSeparator`, on both sides of the `.` of a `QualifiedNameSyntax`, the `::` of an `AliasQualifiedNameSyntax`, and the `.` of an `ExplicitInterfaceSpecifierSyntax` (`GetNameSeparatorGap`). A member access's `.` is not one of these | FMT-BREAK-052, FMT-UNSUP-017 |
| `ContinuationJoinRewriter.cs`, `PrecheckPhase*.cs` | Joined, with its reason | FMT-BREAK-052, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs` | `JoinUnstructuredWraps` skips the gaps that `GetGap` names `NameSeparator`, so one owner remains (FC-015, skeptic's surface table). Output is unchanged, because the continuation join runs first | FMT-BREAK-037, FMT-BREAK-052 |

## thoenissen/Reihitsu#1875

### Changes
| File | What changed | Requirement |
|---|---|---|
| `JoinedGap.cs`, `JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, `PrecheckPhase*.cs` | `PostfixOperator`, in front of the `++`/`--` of a `PostfixUnaryExpressionSyntax` (the null-forgiving `!` is a different kind and stays FMT-BREAK-040's). The join runs before `LineBreakListRewriter`, so the list is judged as the line it becomes | FMT-BREAK-053, FMT-UNSUP-017 |

## thoenissen/Reihitsu#1876

### Changes
| File | What changed | Requirement |
|---|---|---|
| `JoinedGap.cs`, `JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, `PrecheckPhase*.cs` | `ArrayRankSpecifier`, in front of the `[` of an `ArrayRankSpecifierSyntax`, and `StackallocOperand`, behind the `stackalloc` of a `StackAllocArrayCreationExpressionSyntax` or an `ImplicitStackAllocArrayCreationExpressionSyntax` | FMT-BREAK-054, FMT-BREAK-041, FMT-UNSUP-017 |

## Policy owners

- Joined gaps (which gap is joined and refused): `rg -n "RelationalPatternSyntax|PrefixUnaryExpressionSyntax|PostfixUnaryExpressionSyntax|ArrayRankSpecifierSyntax|ExplicitInterfaceSpecifierSyntax|AliasQualifiedNameSyntax|QualifiedNameSyntax|QueryContinuationSyntax|OrderingSyntax" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/Precheck src/Reihitsu.Formatter/Pipeline/Core -g '*.cs'`. The search found these owners:
  - `JoinedGapUtilities`: the one owner.
  - `ListElementInteriorJoinRewriter.IsOperatorWrap`: its postfix entry still serves the gap *behind* a postfix operator. The gap in front of it is already excluded through `GetGap`.
  - `ChainLineBreakRewriter.VisitPostfixUnaryExpression`: chain normalization of the null-forgiving `!` (FMT-BREAK-040), not a join of these gaps.
  - No private copy.
- Join refusal across trivia: `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, reused for the statement `;` (the existing owner, as the change doc's *Checked and kept* names).
- Precheck reasons: `PrecheckPhase.GetJoinedGapReason`, the one map of `JoinedGap` to reason.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 398 insertions(+), 106 deletions(-). About 110 of the deleted and inserted lines are the move of the existing joined-gap search into `PrecheckPhase.JoinedGap.cs`. The change adds no new type: the new file is a partial of `PrecheckPhase`. The enum gains ten members.

## Deleted special cases

The change doc's *Deleted* list names one production entry, "the refusal each new join would need". That refusal was never written, so there is nothing to delete. The joins carry no refusal except the statement `;` across a directive (answer 12). The rest of the list is spec text, which the spec author has already removed.

I found one further special case. See *Disputed tests or scope*.

## Tests run

- `scripts/test.sh --configuration Debug --no-build --project formatter`: Failed 2, Passed 8494, Total 8496. Before the change, `05-test-implementer.md` measured 380 failing.
- `scripts/test.sh --no-build --project analyzer` (Release): Failed 1, Passed 13860, Total 13861. Before the change, `05` measured 18 failing.
- `scripts/test.sh --no-build --project formatter` (Release): Failed 2, Passed 8494.
- `core`: Passed 1003. `cli`: Passed 482, Skipped 1. `tooling`: Passed 288. `architecture`: Passed 282.
- `scripts/build.sh` (Release): Build succeeded, with no warnings and no errors. Before the file split, RH2111 failed the Release build on `PrecheckPhase` at 523 lines.
- `scripts/test.sh --no-build --project selfhosting`: Failed 1, Passed 6473, Total 6474. The one failure is `WorkingDocumentsDirectoryContainsNoFiles`, expected while this run's `sdd/work/unowned-gap-joins/` exists. Every formatter idempotency, stability, and line-count row passes.

## Disputed tests or scope

1. **`ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin` and the `EachGapOfABlockStatementIsJoined` row "In of a foreach statement behind a deconstruction".**
   - What the tests assert: `foreach (var (a, b)⏎in ps)` gives `foreach (var (a, b) in ps)`, with a space, as FMT-BREAK-041's example shows.
   - What the code gives: `foreach (var (a, b)in ps)`. The join writes the minimal separator, and `)` and `in` do not merge into one token (FMT-BREAK-031: "MUST leave the gap between them without whitespace"). No FMT-SPACE requirement puts a space in front of a `foreach`'s `in`. FMT-SPACE-024 spaces only *behind* it, and FMT-SPACE-002 only collapses. `main` keeps `foreach (var (a, b)in ps)` written on one line unchanged (checked with `scripts/format.sh`).
   - Why they disagree: the example contradicts FMT-BREAK-031 and FMT-SPACE-002. Writing the space in the join would break FMT-BREAK-031. Adding a spacing rule would also change the one-line input, which is visible output that no answer covers.
   - The options are to change the example and the tests to `(a, b)in`, or to add an FMT-SPACE requirement for the space in front of a `foreach`'s `in` that covers the one-line input too. The second option is an output question.
   - The test implementer's prototype hit the same thing (`05`, *Sanity run*). `00-lead.md` records no decision on it.
2. **`RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.DelimitedCommentTrailingTheExpressionStaysBehindIt`, property B (`get { return _value /* d */; }`).**
   - What the test asserts: the fix is offered and gives `B => _value /* d */;`. This is decision 8, read from SHARED-FIX-010.
   - What the code does: the fix is withheld. `GetOnlyMemberExpressionBodyCodeFixProviderBase.CanConvert` asks `FindUnsupportedSyntax` about the getter *as written*, and the getter now holds a comment in front of a statement's `;` (FMT-UNSUP-017's statement row).
   - Why they disagree: that check is the unchanged requirement SHARED-GETONLY-006: "The code fix MUST NOT be offered when the getter as written — the accessor declaration, from `get` through its semicolon or block — holds a shape the formatter refuses." Decision 8 weighed SHARED-FIX-010 only. SHARED-GETONLY-006 decides the other way for this input, and SHARED-GETONLY-003's example B contradicts it.
   - I did not change the provider, because making the test pass would break SHARED-GETONLY-006. The spec author has to reconcile SHARED-GETONLY-003's example with SHARED-GETONLY-006. Either the example becomes a no-fix case, or SHARED-GETONLY-006 excepts a shape the conversion keeps intact, here the comment in front of the statement's `;`. The second option is a narrower guard.
3. **A further special case the declaration makes dead (not deleted; the change doc lists the conversion as *Checked and kept*).** `ExpressionBodyToBlockConverter.ExtractSignificantTrivia` (`src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/ExpressionBodyToBlockConverter.cs`) carries a *comment* from the leading trivia of an expression body's `;` to the created statement's `;`. Every caller is a converted body: a method, constructor, finalizer, operator, conversion operator, or local function. The precheck now refuses a comment in front of each of those `;`, either through the expression-body row or the statement row. So the `IsCommentTrivia` half of the predicate, and the "any comment … moves" wording of `CreateBlock`'s and `CreateStatement`'s summaries, serve no input. The directive half still serves 12B. Deleting the comment half is about one line plus the summaries. The spec clause is the spec author's, so I report it rather than delete it.

## Architecture findings

_None._ The new families fit the existing one-table design (`JoinedGapUtilities.GetGap`), as the skeptic expected.

## Follow-up candidates

- Adjacent-fix candidate (text only, about one line): the summary of `BaseTypeListContributor` (`src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/BaseTypeListContributor.cs`) still says "an enum's underlying type included (FMT-INDENT-013)". The spec removed that case, because no line can start inside a name any more. The change doc's *Checked and kept* notes that only the comment names it.
- `00-lead.md` candidates 1 to 8 stand as they are. I found no new defect outside the run.
