Role: auditor
Commit: df914c809c4afdd877055aa4be6adfb3c3c60dde
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the six issues (read through `issue_read`, with the agent-footer comments on #1937 and #1989 treated as agent text), `00-lead.md`, handovers 01 to 07, the spec diff, the change doc, and the diff `af11578...df914c8`.

## Scope

- Head: `df914c809c4afdd877055aa4be6adfb3c3c60dde`, checked out, clean tree.
- Base: `origin/main` is `af11578c40985d76222a1bfc99dedb4eb8c5c6b7` (`git ls-remote`). It is an ancestor of the head.
- This is a full audit. The diff is what the handovers describe: 18 production files, 12 test files, `line-breaks.md`, one change doc, and `sdd/work/`. `scripts/lane-check.sh behavior-change` reports "confirmed".

### How the central claim was checked

All six issues claim that visible output does not change, so I compared it against `main` directly. I built the CLI at `af11578` (a detached worktree in the session scratchpad) and at the head, both Debug. I then ran both on the same inputs and compared the results byte for byte. A mutator (`python3 -I`, in the scratchpad) produced the mutated corpora from the 957 `.cs` files under `src/`:

| Corpus | Mutation | Result (main vs head) |
|---|---|---|
| close | every line holding only closers (`}`, `];`, `)`, …) joined onto the line above behind three spaces | 881 of 957 formatted by each; byte-identical |
| open | every lone `{` joined onto the line above behind three spaces | 939 formatted; byte-identical |
| wrap | random wraps behind ` = `, ` => `, `static (`, `await `, `new `, `, ` (with residue spaces) | 778 formatted; byte-identical |
| all | all three mutations | 944 formatted; byte-identical |
| all, CRLF | the `all` corpus with CRLF line endings | 957 formatted; byte-identical |
| tab | `all` with `\t` mixed into the join residues | 942 formatted; byte-identical |
| hand fixtures | 5 files, LF and CRLF: 1519 (property, indexer, and event lists in about 40 shapes: interface, abstract, record, struct, nested, `init`, `field`, attributes, `/* c */`, `#if`, detached lists); 1517 (residue in front of every moved closer and opener, `/* c */`, `/** c */`, tabs); 1654 (defaults in all owners, raw, verbatim, `-1`, `nameof`); 1989 (every `JoinedGap` member inside an argument, with the carve-outs); 1937 (1, 2, and 3 elements, nested, empty `[⏎]`, `o is (⏎)`, comments, trailing comma, `case`, switch arm, argument) | byte-identical |
| comment gaps | `/** c */` and `/* c */ /* d */` in front of a moved `}`, `{`, and `]`, plus tab, LF and CRLF | byte-identical |

On the head's output, `--check` on the `close`, `all`, CRLF, and `tab` corpora reports "0 of 957 file(s) need formatting", so a second pass is a no-op. No output line ends in a space or a tab.

Code-fix surface: `scripts/apply-fix.sh` from each tree on the same fixture (residue whitespace, collection expressions, list and positional patterns, initializers, `static` lambdas and anonymous methods in arguments), LF and CRLF, for RH5403, RH5305, RH5306, RH5301, RH5303, RH3004, and RH5102. The output of each rule is byte-identical between the trees. Every arm reports `fixed`. RH5205 gives `no-diagnostic` on both. No added line ends in whitespace.

## thoenissen/Reihitsu#1517

### Findings
_None._

### Checks
- **Against the spec.** FMT-BREAK-029 (new reach) holds:
  - `PlaceTokenOnOwnLine` no longer rewrites the previous token's trailing trivia.
  - `CleanupTrailingWhitespaceBeforeToken` and its ten calls are gone.
  - I searched `src/Reihitsu.Formatter/Pipeline/LineBreaks` for `WithTrailingTrivia(`, `RemoveTrailingWhitespace`, `RemoveTrailingEndOfLineTrivia`, `SetTrailingWhitespace`, and `WithoutTrivia`. Each remaining edit of trailing trivia does one of two things. It joins the gap (`CreateJoinedTrailingTrivia`, the ternary `?` and `:`, `LineBreakAssignmentRewriter` line 79), so FMT-BREAK-031 decides it. Or it appends a line break and keeps the whitespace in front (`EndLineInFrontOf`, used by the binary, ternary, chain, list, and constraint rewriters). The two leading-trivia trims (`ArrayInitializerBraceLineBreakRewriter` line 118, `ChainLineBreakRewriter`) remove whitespace that starts a line, which the requirement leaves undecided.
  - The final output is unchanged: see the differential under *Scope*.
- **The two cleanup-coverage shapes left open by 02 and 03.** `EndOfLineWhitespace.StripBeforeFollowingLineBreak` removes only the last trivia, and only when the next token's leading trivia starts with a line break. The removed `RemoveTrailingWhitespace` removed every trailing whitespace trivia.
  - Adjacent whitespace trivia: the parser does not produce it, and `TabReplacementPhase` (line 66) replaces each whitespace trivia one for one. The only whitespace the line-break phase adds is the single join separator, which follows a `RemoveTrailingWhitespace`.
  - Whitespace in front of the line break in the moved token's leading trivia: `PlaceTokenOnOwnLine` inserts the line break at index 0. No phase between the line-break phase and cleanup puts anything in front of index 0: the spacing phase skips gaps that hold a line break, and the indentation and blank-line phases edit behind it.
  - The space, tab, and CRLF corpora found no input where the narrower span matters.
- **Documentation mode (decision 15).** With documentation comments parsed, `/** c */` behind `M();` is leading trivia of `}`. Placement then goes through `TryPlaceTokenBehindLeadingDocumentationComment`, which returns before the removed trim, so nothing changed there. Not parsed, it is a `MultiLineCommentTrivia` in the trailing trivia of `;`. The whitespace behind it was removed by `RemoveTrailingWhitespace` before and is removed by `StripBeforeFollowingLineBreak` now. The CLI (parsed mode) differential on both comment kinds is identical.
- **Node-level (FC-028).** A previous token outside the node was not trimmed before either. The code-fix differential (RH5403 formats `if (b) { M(o, b);   }`) is identical.

## thoenissen/Reihitsu#1519

### Findings
_None._

### Checks
- `VisitAccessorList` decides `isLaidOutByDeclaration` from the original node's parent, before the base visit. That is correct: `CSharpSyntaxRewriter` hands the visit the attached child.
  - Property and indexer lists are left to `AccessorListLayout.Apply`. Its two callers are `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration` (every property with an accessor list) and `DeclarationBraceLineBreakRewriter` (every indexer).
  - `Apply` performs `NormalizeOwnedBraces` plus `EnsureAccessorsStartOnSeparateLines` whenever `ShouldNormalizeAccessorListBraces` holds. That is a superset of what the removed path did.
- Rewriters 2 to 9 now see property lists that are not yet laid out. None of them reads the layout of an accessor list:
  - `ListElementInteriorJoinRewriter` treats accessor lists as owning constructs.
  - `LineBreakContainedBlockRewriter` places the accessor bodies on their own.
  - The 1519 fixture and the corpora are identical.
- Event lists: each gap now has one placement. The list's visit places the first accessor, the later accessors, and `}`; all their previous tokens are inside the list, so this works on a detached list too. `VisitEventDeclaration` places `{`. The differential cells (`Ev`, `Ev2`, `Ev3`, `Ev4`, nested `Y`) are identical. `EventAccessorListTargetGetsItsBracesPlaced` still pins the node-level event-list target.
- Dropped goal (decision 4): I confirmed that no code fix passes an `AccessorListSyntax` as target. `rg AccessorList src/Reihitsu.Analyzer.CodeFixes` shows only reads. The attribute-placement fix formats a `MemberDeclarationSyntax`.

## thoenissen/Reihitsu#1654

### Findings
_None._

### Checks
- The new exclusion (`previousToken` is `=` with an `EqualsValueClauseSyntax` parent) agrees with its owner. `LineBreakAssignmentRewriter.VisitEqualsValueClause` places every equals-value value: `NormalizeCollectionExpressionEqualsValue` for a collection expression, `NormalizeEqualsValuePlacement` otherwise. It runs as rewriter 4, before rewriter 8.
- One equals-value gap with a line break is one the owner does not join: the `=` holds no trailing line break while the value starts a line. That needs a comment, directive, or disabled text in the gap, which FMT-UNSUP-020 refuses.
- Decision 18 (every equals-value clause, not only parameter defaults) is the owner's own reach. Inside a list element, outside an owning construct, only a parameter default reaches it. An attribute's named argument uses `NameEquals` and is not affected.
- The 1654 fixture (method, constructor, indexer, delegate, lambda, local function, record primary constructor, raw, verbatim, `-1`, `nameof`) is identical, LF and CRLF.

## thoenissen/Reihitsu#862

### Findings
_None._

### Checks
- `SyntaxNodeUtilities.IsAutoPropertyAccessorList` (`Accessors.All(IsAccessorWithoutBody)`) is semantically identical to all five former copies. The foreach/early-return and `All` forms agree on every list, including an empty one.
- RH5047 keeps its property/indexer restriction as an explicit condition (FC-002).
- `rg "Body == null && .*ExpressionBody == null|Body != null \|\| .*ExpressionBody != null" src` finds only `SyntaxNodeUtilities.cs:262`. `rg "Accessors\.(All|Any)|\.Body (==|!=) null"` finds no further copy of the accessor-list test; see *Hints* for RH2001.
- `OrderingDeclarationUtilities.HasBackingField` keeps `Any` over the moved single-accessor test, so its behavior is unchanged.

## thoenissen/Reihitsu#1937

### Findings
_None._

### Checks
- `LayoutComputer.AlignDelimitedList` is a line-for-line lift of the three contributor bodies. The order is unchanged: closer first, then the elements, same columns. Only the debug label differs per caller.
- `LayOutDelimitedList` runs the former sequence on the list node: collapse, multi-line check, elements, first content, closer.
- For the positional clause, the first-content and closer steps now run on the clause instead of the recursive pattern. The tokens they reach (`(`'s next token, `)`'s previous token) lie inside the clause in every shape, the empty `(⏎)` included. The FMT-BREAK-043 type-to-`(` join stays on the pattern.
- The 1937 fixture and the corpora are identical.
- The closing-delimiter goal is already met. `CommentIndentationContributor` line 73 calls `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression`, which is the only list.

## thoenissen/Reihitsu#1989

### Findings
_None._

### Checks
`IsOwnedGap` now excludes every gap that `JoinedGapUtilities.GetGap` classifies, except `ParameterModifier`. I set this against `ContinuationJoinRewriter.IsJoinedGap`.

| Gap | Continuation join | List-element join on `main` | Now |
|---|---|---|---|
| `KeywordOperand`, `Modifier`, `Cast`, `LambdaArrow`, `With` | joins | would join (shadowed) | excluded |
| `IsPattern` and `not` where FMT-BREAK-022 starts the pattern's line | keeps | excluded (`IsOperatorWrap` on `is`; patterns are owning constructs) | excluded |
| `PatternCombinator` `and`/`or` | keeps | excluded (`IsOperatorWrap` on `BinaryPatternSyntax`) | excluded |
| `AnonymousMemberEquals`, `LetClauseEquals` | keeps | excluded (anonymous object and query clause are owning constructs) | excluded |
| `TypeTest`, `SwitchArm*`, `ForHeader`, `ForEachExpression`, `CatchFilter`, `BaseList`, `return`/`yield` operand | joins | excluded (operator wrap, or only inside owning constructs) | excluded |
| `ParameterModifier` | keeps | joins | joins (unchanged) |

So no gap changes from joined to kept: the decision moved, and the output did not. This matches the 1989 fixture, which covers every row inside an argument, and the corpora. Trivia in these gaps stays refused by FMT-UNSUP-017. The precheck, the continuation join, and the list-element join now all read the one gap list.

## Whole run

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| #1519: which rewriter lays out an accessor list | `AccessorListSyntax.Parent` of the attached list, before the rewrite | `AccessorListLayout.Apply` callers: `PropertyLayoutLineBreakRewriter.VisitPropertyDeclaration`, `DeclarationBraceLineBreakRewriter.NormalizeDeclaration` (indexer) | Property and indexer go to the layout; event goes to the block rewriter. The kinds are disjoint and together cover `BasePropertyDeclarationSyntax`. | holds |
| #1989: gaps the list-element join leaves to their owners | the two neighbouring tokens, through `JoinedGapUtilities.GetGap` | `ContinuationJoinRewriter.IsJoinedGap` over the same `GetGap`; `PrecheckPhase` (FMT-UNSUP-017) | Same token pair. Every non-joined `GetGap` member was already excluded on `main` (table above). | holds |
| #1654: gap behind an equals-value `=` | `previousToken` `=` with an `EqualsValueClauseSyntax` parent | `LineBreakAssignmentRewriter.VisitEqualsValueClause` (both normalizers) | Same clause. The only unjoined case needs trivia that FMT-UNSUP-020 refuses. | holds |
| #1517: whitespace in front of a line break the phase writes | removed: the trim of the previous token's trailing whitespace (inside the node) | `CleanupPhase.StripTrailingWhitespaceAtEndOfLine`: last trivia only, next token's leading trivia starting with a line break | Narrower span, but no input reaches the difference (adjacent whitespace trivia or whitespace in front of index 0). The space, tab, and CRLF corpora are identical. | holds |
| #862: RH5047 owner restriction | `accessorList.Parent is PropertyDeclarationSyntax or IndexerDeclarationSyntax` | RH5408 (property only by its registration), `AttributeTargetUtilities`, formatter (any list) | Unchanged from `main`; the restriction stays the caller's (FC-002) | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whitespace in front of a line break, within the line-break phase | `CleanupPhase` via `EndOfLineWhitespace.StripBeforeFollowingLineBreak`. In the phase, only join paths and leading-trivia trims remain. | one owner within the run's reach. The removers outside the phase (documentation-comment phase, expression-body transforms, `TargetWriteBackUtilities`) are the 02-skeptic follow-up already in `00-lead.md`. |
| Property/indexer accessor-list braces | `AccessorListLayout.Apply` (called for properties and for indexers) | one owner |
| Event accessor-list braces | `LineBreakBlockRewriter.VisitAccessorList` (interior and `}`) and `VisitEventDeclaration` (`{`), for disjoint gaps | one owner per gap |
| Auto-property accessor-list test | `SyntaxNodeUtilities.IsAutoPropertyAccessorList`. Callers: RH5047 (adds its owner restriction), RH5408 analyzer and code fix, `AttributeTargetUtilities`, and `LineBreakDetection.IsAutoPropertyAccessorList`, a one-line forwarder (decision 17). | one owner |
| Single-accessor "no body" test | `SyntaxNodeUtilities.IsAccessorWithoutBody` | one owner (see *Hints* for RH2001's fix) |
| FMT-INDENT-025 placement (three constructs) | `LayoutComputer.AlignDelimitedList` | one owner |
| FMT-BREAK-022 sequence (three constructs) | `LineBreakInitializerRewriter.LayOutDelimitedList` | one owner for the issue's three. The property pattern clause, parenthesized pattern, and complex element initializer are the decision 8 follow-up. |
| Gap list of FMT-BREAK-041 / FMT-UNSUP-017 | `JoinedGapUtilities.GetGap`, read by `PrecheckPhase`, `ContinuationJoinRewriter`, and `ListElementInteriorJoinRewriter` | one owner |
| Gap behind an equals-value `=` | `LineBreakAssignmentRewriter`. `ListElementInteriorJoinRewriter` excludes it. | one owner |
| Closing-delimiter list | `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression`, called by `CommentIndentationContributor` | one owner (already on `main`) |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LineBreakResidueWhitespaceTests.LineBreakPhaseKeepsTheWhitespaceWhereItRewritesTheTrailingTriviaOfThePreviousToken` and the 14-row `…InFrontOfALineBreakItWrites` | the phase output keeps the residue in front of each line break it writes (FMT-BREAK-029); the final output ends no line in whitespace and a second pass is stable (FMT-CLEAN-001) | `M();` + EOL instead of `M();   ` + EOL. Failed on cc8000b (reproduction). | `ObservedPipeline.GetPhaseOutput`, `FormatterPass`, `AssertSecondPassIsStable`; LF and CRLF | adequate. The final-output side asserts the requirement, not byte identity; byte identity is established by the differential under *Scope*. |
| `…KeepsTheWhitespaceInFrontOfALineBreakItKeeps`, `JoinedGapLosesTheWhitespaceInFrontOfTheRemovedLineBreak` | the kept-break side and the join side of the condition (FC-003) | whitespace lost in front of a kept break; or `x =   Foo` kept | same | adequate |
| `ListElementInteriorJoinOwnershipTests` (18 + 4 rows) | the list-element join alone leaves FMT-BREAK-016 and FMT-BREAK-041 gaps untouched, and still joins its own (`out`, `f:`, a parameter modifier, in front of a default's `=`) | any join of an owned gap; no join of an own gap. 16 rows failed on cc8000b. | rewriter run alone on `SecondPassInput`; exact equality, LF and CRLF | adequate; it is the only test that can falsify a second owner |
| `ParameterDefaultValueGapTests` (FMT-BREAK-016 example, verbatim, interpolated raw, 6 owners) | the multi-line-literal default starts on the `=` line; a one-line default is joined | any other layout | `AssertRuleResult` (exact, LF and CRLF, second pass, phase stability) | adequate |
| `AccessorListBracePlacementTests`, `MixedAccessorListLayoutTests` | unchanged FMT-BREAK-024/025 output for events, detached indexer lists, nested types, and mixed bodies in both orders | any layout drift; an `Any`/first-accessor-only helper fails the mixed cells | `AssertRuleResult` | adequate for output. Single ownership in #1519 is not falsified by any test; see *Hints*. |
| `DelimitedListLayoutParityTests` (9 rows) | the same 1-, 3-element, and nested shapes are laid out identically across the three constructs | a drift in one construct | `AssertRuleResult` | adequate |
| RH5047 and RH5408 analyzer tests (5 new), `AttributeTargetUtilitiesTests` (2 new) | mixed accessor lists are not auto lists, in both orders (FC-003) | a diagnostic, or `true` | `Verify`, direct call | adequate |
| Retagged `ListElementInteriorJoinTests` (4), `ParenthesizedLambdaLineStartTests` (2); doc comment of `ReihitsuFormatterDetachedRootTests` | tags and comments only; assertions unchanged | – | – | adequate |

### Visible output is decided
Every expected value that the diff adds to a test of a visible surface is byte-identical to the output of `main`. I checked this by running the `af11578` CLI and `apply-fix` side by side. Each value is also demanded by an unchanged requirement:
- FMT-BREAK-016's multi-line-literal sentence, which predates the run;
- FMT-BREAK-041's "also inside a list element";
- FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-024, FMT-BREAK-025, FMT-INDENT-025, FMT-CLEAN-001;
- RH5047-001 and RH5408-001.

The run's spec changes restate ownership or the phase-internal reach of FMT-BREAK-029; the change doc lists no visible change. No rule page changed. No `undecided output`.

### Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020, FC-021 (*Trivia in a gap*): traced, not dismissed. For #1517, a `/* */` comment, a `/** */` comment in both documentation modes, an end-of-line `//` comment (the gap already holds a line break), and a directive (it cannot share the line) all hold. For #1654 and #1989, the precheck refuses trivia in the gap (FMT-UNSUP-017, FMT-UNSUP-020). For #1937, a comment between elements and in front of the closer is identical in the differential.
- FC-006, FC-022 to FC-026, FC-029, FC-036: no token is built, removed, renamed, or reordered. FC-022 was traced for #1654 (raw, verbatim, interpolated raw) and is covered by tests.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: the only code-fix change is RH5408's call into the shared predicate, which is semantically identical. Code-fix results are identical for 7 rules (`apply-fix` differential).
- FC-010, FC-011, FC-012, FC-017: no loop is added. The residue the cleanup phase now removes is not read by the phases in between (FMT-SPACE-001; indentation reads first tokens). A second pass is a no-op on four corpora.
- FC-013, FC-014: no rule is added; diagnostics are unchanged.
- FC-027: parents enumerated in the fixtures (#1519: property, indexer, event in a class, abstract class, interface, record, struct, nested type; #1937: initializer, argument, `case`, switch arm, nested in itself; #1654: seven parameter-list owners).
- FC-028: node-level and document results traced; the code-fix differential is identical.
- FC-031: the summaries and inline comments of every changed method describe the new code. The stale `EndOfLineWhitespace` remark is pre-existing and already a follow-up.
- FC-032: every result above was gathered on a build of the audited head.
- FC-033, FC-034, FC-035: the reproductions use the issues' and specs' own shapes. Expected values match the `main` build, so none was taken from a patched copy.
- FC-037: no text-only claim in the run.
- FC-038 to FC-042, FC-044: no unsupported shape is declared or changed, and no computed result is modelled.
- *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Tab width*: no token is removed, no declaration or documentation comment moves, no `SyntaxFactory` node is built in a fix, and no element is picked by position. Tabs in the residue are covered by the tab corpus.

### Architecture findings
_None._ Each issue removes a second owner. None of the narrow changes adds a copy, a prediction, or a second statement of a rule.

### Hints
- **#1519, ownership not pinned.** No test fails if `LineBreakBlockRewriter.VisitAccessorList` places property or indexer braces again: the output would be the same. The single owner is not a spec sentence (specs name no rewriter for it), so this is not a missing required test. If the lead wants parity with decision 14, the counterpart of `ListElementInteriorJoinOwnershipTests` would run `LineBreakBlockRewriter` alone on `int P { get { return 1; } set { } }` and assert the list unchanged.
- **RH2001's code fix.** `RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider.IsSupportedPropertyShape` (lines 567–575) tests `accessor.Body != null || accessor.ExpressionBody != null` across two lines, so the issue's line-based `rg` misses it. It belongs to another decision (which shapes the fix can convert, together with attributes, modifiers, and accessor kinds), so I do not count it as a copy of #862's predicate.
- **Dictionary-indexer key alignment.** `ArgumentAlignmentContributor.AlignDictionaryKey` repeats the FMT-INDENT-025 placement (elements one level deeper, closer in the opener's column) and then aligns separators and continuations. It is another requirement, so it is outside #1937.
- **Pre-existing, unrelated, rare.** `var c = new C /** c */   { X = 1 };`, with documentation comments parsed, formats to `new C`, a blank line, and then `/** c */   {` with the initializer below. `main` and the head give the same result, and it is stable. It is a documentation comment inside an expression. I did not trace which requirement decides it.

### Follow-up candidates
_None_ new. The candidates in `00-lead.md` stand.

### Commands
- `git rev-parse HEAD`; `git ls-remote origin refs/heads/main`; `git merge-base --is-ancestor`; `scripts/lane-check.sh behavior-change`.
- `git worktree add --detach <scratchpad>/main-wt af11578`; `dotnet build src/Reihitsu.Cli -c Debug` in both trees; `dotnet <tree>/src/Reihitsu.Cli/bin/Debug/net11.0/Reihitsu.Cli.dll --force --suppress-unsupported <copy>` and `--check`; `diff -r`.
- `scripts/apply-fix.sh <RH id> <scratchpad>/aud-fx` from both trees, for RH5403, RH5305, RH5306, RH5301, RH5303, RH3004, RH5102, and RH5205.
- I re-ran no test project. I relied on the implementer's and cleaner's results as the role says.
