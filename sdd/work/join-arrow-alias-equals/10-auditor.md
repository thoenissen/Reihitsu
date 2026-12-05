Role: auditor
Commit: d07911d089c9a8cac69910ad3cc465471600a1c5
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `d07911d` (checked out, `git rev-parse HEAD`), base `origin/main` `4ed267c05770bc73815be324f867239225aed337` (`git ls-remote origin refs/heads/main` gives the same SHA, and `git merge-base --is-ancestor` confirms the head contains it). The diff `4ed267c..d07911d` is what the handovers describe:

- production: six files under `src/Reihitsu.Formatter`;
- specs: `line-breaks.md`, `unsupported-syntax.md`, `indentation.md`, `pipeline.md`, and the precheck row of `sdd/formatter-architecture.md`;
- the change doc;
- the tests listed in `05-test-implementer.md` and `07-test-implementer.md`;
- the work files.

No production commit follows `caacd41` (`git log caacd41..HEAD -- src` is empty). Only `254eeb2` follows it under `tests`, so the implementer's whole-project runs and the cleaner's build and formatter run still apply (FC-032). Lane check: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

Fixtures are under `/tmp/aud/` and were run at `d07911d`. Each was formatted with `scripts/format.sh` under LF and CRLF, formatted a second time, and compared. All compile with `scripts/compile-fixture.sh` unless noted.

- `l/`: lambda joins in an attributed lambda, a query `select`, a `??` operand, a named argument, an argument on a later line, block bodies in an argument and in `Task.Run(async () ⏎=>`, discards, a multi-line parameter list, a chain, a nested lambda, a blank line, a cast, and an array initializer.
- `c/`: block bodies behind `return`, in a second argument, in a chain link, in an indexer initializer, and in a switch arm.
- `acc/`: `protected internal`/`protected set`, an explicit interface, `[A] get` with `init`, a lambda-valued accessor, an indexer with a switch and a binary continuation, instance and static events, a one-line accessor list with wrapped arrows, and the get-only lift.
- `u/`: `global` with a header comment, `using static` neighbours, a generic over several lines, a tuple, an array, `/* */`, own-line `//`, a namespace block, a file-scoped namespace with two directives on one line, `#if DEBUG` disabled text, and `#pragma` in the gap, which keeps the block from being reordered.
- `d/`: `/** */` and `///` in front of an alias's `=`.
- `a/`: a comment in front of a parenthesized lambda's `)`, with `//`, `/* */`, and `///`.
- `b/`: a comment behind a block body's `=>`, a comment inside the parameter list, a blank line inside an argument, and an interpolation hole.

Every output was stable on the second pass and identical under CRLF.

## thoenissen/Reihitsu#1648

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` lines 38–40 (class remarks) and 170–174 (`IsOwnedGap` inline comment) | FC-031 | – | PR-introduced | The run moves the gap in front of a lambda's `=>` inside a list element from this rewriter to `ContinuationJoinRewriter`, through `JoinedGapUtilities.GetGap`. FMT-BREAK-015 now names that gap among the ones it leaves to FMT-BREAK-041 (`Bar(x⏎=> x + 1)`). Both comments of the rewriter still name only "the gaps behind a lambda's modifier and behind a lambda's `=>`", which was FMT-BREAK-015's list before the run. They are not false ("among them"), but they leave out the ownership change this run makes. A reader looking for who joins `N(x⏎=> x)` is pointed away from the owner. The finding is comment-only and cannot reach compiled behavior, diagnostics, or rule metadata | Add "in front of a lambda's `=>`" to both lists, as FMT-BREAK-015 does |

### Against the specs
- FMT-BREAK-041's new list item, its "never meets a comment" clause, and its example (`f`, `g`, `h`, `k`) hold.
  - `JoinedGapUtilities.GetGapInFrontOf` maps a `=>` whose parent is a `LambdaExpressionSyntax` to `LambdaParameterList`, and `ContinuationJoinRewriter.IsJoinedGap` joins it. No refusal was added (`rg WouldJoinAcrossUnjoinableTrivia ContinuationJoinRewriter.cs`: none).
  - Every input class of `03-skeptic.md` for #1648 is a test row or a fixture above. The issue's own example (`()⏎=>⏎1`) is the row "Both gaps of the arrow" and spec lambda `f`.
- FMT-UNSUP-017's new row holds. `GetJoinedGapReason` maps the gap to `a comment or directive in front of the => of a lambda`, the reason the change doc prints. Its span is the same as for every other row.
- FMT-BREAK-015 (clarified): `ListElementInteriorJoinRewriter.IsOwnedGap` leaves every `GetGap` gap except `ParameterModifier` to its owner. Fixture `b/` (`N(x⏎⏎=> x)` → `N(x => x)`) and the new `ListElementInteriorJoinOwnershipTests` rows show this.
- FMT-INDENT-034, FMT-UNSUP-013 (clarified): the spec-text deletions that *Special cases → Deleted* lists are present in the diff. The code deletion, the refusal the join would have needed, was never added.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Precheck refuses the lambda gap (FMT-UNSUP-017) | `PrecheckPhase.FindTriviaInJoinedGap`: for each pair of neighbouring non-empty tokens inside the input with `GetGap == LambdaParameterList`, the trailing trivia of the last parameter token and the leading trivia of `=>`, filtered by `FindFirstUnsupportedOperatorTrivia` (comment, directive, disabled text) | `ContinuationJoinRewriter.SelectJoinableGaps`: the same token pairs and the same `GetGap` value, gated by `AreSeparatedByEndOfLine`. `LineBreakTriviaUtilities.JoinGaps` rewrites exactly those two trivia lists | Same pairs, same trivia lists, and the same input-boundary rule ("token in front outside the root" is neither checked nor joined) | holds |
| Which `=>` is a lambda's gap (`GetGapInFrontOf`) | `=>` whose parent is `LambdaExpressionSyntax`, which covers simple and parenthesized lambdas, an explicit return type, `static`, `async`, and attributes | FMT-UNSUP-017 row: "the last token of a lambda's parameter list". `GetGapBehind` takes precedence, but the token in front is a `ParameterSyntax` identifier or a `ParameterListSyntax` `)`. Neither gives a behind-gap: a parameter named `await`, `not`, `and`, or `or` has the kind `IdentifierToken`, and neither token is a modifier | Equal | holds |
| Accessor arrow join (`VisitAccessorDeclaration`, `ExpressionBody != null`) | `CollapseExpressionBody`: keyword → `=>`, and `=>` → first expression token | Precheck FMT-UNSUP-013 (trailing trivia of the token in front of the arrow + leading trivia of `=>`) and FMT-UNSUP-012 (trailing trivia of `=>` + leading trivia of the first expression token). `CollapseTokenToSameLine` also refuses unjoinable trivia | Same spans; the extra refusal is the existing shared one, also used by properties and indexers | holds |
| Using alias join (`NormalizeUsingAlias`, `Alias != null`) | Front gap: name trailing + `=` leading, refused by `WouldJoinAcrossUnjoinableTrivia` (FMT-BREAK-001). Behind gap: `=` trailing + first token of `NamespaceOrType` leading, joined by `JoinGaps` without refusal | Precheck FMT-UNSUP-022: `FindTriviaBehindToken(usingDirective.Alias.EqualsToken, usingDirective.NamespaceOrType)` (`PrecheckPhase.cs:740–742`) | Behind-gap spans are equal. The front gap is refused by the shared guard, as for a declarator's `=` | holds |
| Ownership of the lambda gap inside a list element | `ListElementInteriorJoinRewriter.IsOwnedGap`: `GetGap is not (None or ParameterModifier)` | `ContinuationJoinRewriter.IsJoinedGap` includes `LambdaParameterList` | Exactly one joiner | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The gaps FMT-BREAK-041 joins and FMT-UNSUP-017 refuses | `rg -n "JoinedGapUtilities\.\|GetGap\(" src` finds the statement `JoinedGapUtilities.GetGap` and its readers `ContinuationJoinRewriter.IsJoinedGap`, `PrecheckPhase.GetJoinedGapReason`, and `ListElementInteriorJoinRewriter.IsOwnedGap`. `rg EqualsGreaterThanToken src/Reihitsu.Formatter` finds no other line-break owner; `ArrowSpacingRule` only spaces | one owner |
| Code that builds a lambda, and so could write the shape (FC-038) | `rg "LambdaExpression\(\|=> {bodyText}"` over the fixes and the formatter finds only RH3004. Its `CreateLambdaExpression` interpolates `ParameterList` without trivia, and `ContainsDiscardedTrivia` withholds it for trivia between the parameter list and the block. `apply-fix.sh RH3004` gives `no-fix-offered` for `delegate (int x) /* c */ { … }` and for `// c` behind `)`, and `fixed` without a comment | no writer of the shape |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LambdaArrowJoinTests` (spec example, 16 + 3 + 5 rows) | Exact joined output, LF and CRLF, two passes, and each phase alone stable | Any other text, a second-pass change, or a refusal (`FormatterPass.Format` asserts `Unsupported == null`) | `AssertRuleResult` | adequate |
| `LambdaArrowJoinTests.JoinAppliesInANodeLevelRoot` | `FormatNode` of the lambda and of its statement, and `FormatNodeInDocumentAsync`, give the joined text | Different trimmed node text or document text | exact equality | adequate |
| `LambdaArrowJoinTests.ArrowOnTheParameterLineKeepsItsLayout` | The other side is unchanged | A change, or a refusal (also caught for `expected == null`, through `FormatterPass.Format`) | `AssertRuleResult(input)` | adequate |
| `UnsupportedLambdaArrowLeadingCommentTests` (refusal rows, directives, documentation modes, `#if DEBUG` in both builds, disabled text) | Input returned byte-equal, reason, location in the caller's tree at the exact span | Formatting, another reason, or another location | `AssertUnsupportedFor` | adequate |
| `…CommentOutsideTheGapIsSupported` | Not refused, and the output is a fixed point | A refusal or instability | `AssertSupported` | adequate |
| `…NodeThatHoldsOnlyPartOfTheGapDoesNotHoldTheShape`, `…FindUnsupportedSyntaxAnswersForABuiltNode`, `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | FMT-UNSUP-003 locality, and every entry point refuses | A part-node refused, or a holding node formatted | direct API, exact reason and location | adequate |
| `…OutputOfTheJoinedGapIsNotUnsupported` | FMT-UNSUP-005: the output is not refused, is stable, and no line starts with `=>` | A refusal on the second pass, or a kept `=>` line | `FormatSyntaxTree` ×2 | adequate |
| `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaGivesTheReasonOfTheLambda` | The lambda gap is FMT-UNSUP-017's, not FMT-UNSUP-013's (FMT-UNSUP-013 is ordered earlier, so the reason tells them apart) | FMT-UNSUP-013's reason reported | `AssertUnsupportedFor` | adequate |
| `ArrowSpacingTests.CommentInFrontOfTheArrowOfALambdaIsUnsupported`, `StrandedDocumentationLineStartTests.WrappedLambdaArrowBehindStrayDocumentationCommentIsUnsupported` | The flipped expectations (answer 1A) | Formatting instead of refusal | `AssertUnsupportedFor` | adequate. `07-test-implementer.md` shows that FMT-SPACE-013 and FMT-SPACE-017 stay pinned elsewhere |
| `ListElementInteriorJoinOwnershipTests` new rows | The list-element join leaves the lambda gap | The rewriter run alone joins it | rewriter alone | adequate |
| `RH5205…VerifyFixJoinsAnArrowWrittenBelowTheParameter`, `…NoFixIsOfferedForALambdaWithACommentInFrontOfItsArrow`; `RH5417…NoFixIsOfferedForAMemberThatHoldsALambdaWithACommentInFrontOfItsArrow` | Exact fix result under LF and CRLF; no action offered | Another result, or an action offered | `VerifyCodeFixWithEndOfLine`, `VerifyNoCodeFixIsOffered` (LF and CRLF) | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
- FMT-BREAK-041's sentence "The construct around it is then laid out by the requirements that lay it out when it is written on one line" is unchanged by the run. It can be read as putting `Func<int, int>[] col = [x⏎=> x];` on one line. The run's row "Element of a collection expression" expects `[⏎x => x⏎]`. That follows FMT-BREAK-022's as-written rule ("When one of them spans several lines…"), the `ContinuationJoinRewriter` remark (a collection written over several lines "is decided as written"), and `main`'s output for the gap behind a lambda's `=>` (`[x =>⏎x]`, `03-skeptic.md`). The ambiguity predates the run, so it is not a finding here.

### Follow-up candidates
- Formatter: an attributed lambda written on one line is split, `Func<int, int> a = [A] (int x) => x;` → `Func<int, int> a = [A]⏎    (int x) => x;` (fixture `/tmp/aud/e/e.cs`, observed at `d07911d`; `05-test-implementer.md` observed the same on `main`). No requirement names a lambda's attribute list (FMT-BREAK-027 speaks of declarations; FMT-INDENT-028 only anchors the block). No test pins it, so the output is undecided and would be an output question. There is no structural cause; this is a spec gap.

## thoenissen/Reihitsu#1863

### Findings
_None._

### Against the specs
- FMT-BREAK-026 (accessor) holds for `get`, `set`, `init`, `add`, and `remove`, in properties, indexers, events (instance and static), explicit interface implementations, and interfaces. Both gaps are joined, a blank line goes with the join, and multi-line expressions are laid out on the joined line (fixture `acc/`, test rows).
- `VisitAccessorDeclaration` runs inside `base.VisitPropertyDeclaration`, before `AccessorListLayout.Apply`. It runs before `DeclarationBraceLineBreakRewriter`, which lays out indexer and event accessor lists. A one-line accessor list with wrapped arrows (`Z` in `acc/`) is laid out as when written joined, and the second pass is stable.
- The issue's own example is spec example `V`.

### Guard scope
See #1648 (row "Accessor arrow join").

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Join of an expression body's arrow in the line-break phase | `rg -n "ArrowToken\|ExpressionBody" src/Reihitsu.Formatter/Pipeline/LineBreaks` finds only `PropertyLayoutLineBreakRewriter.CollapseExpressionBody`, now reused for accessors. `AccessorExpressionBodyTransform` (structural) only converts block bodies | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AccessorArrowJoinTests` spec example and rows | Exact output, LF and CRLF, two passes, phase stability | Any other text | `AssertRuleResult` | adequate |
| `AccessorArrowJoinTests.JoinAppliesInANodeLevelRoot` | `FormatNode` of a property joins both accessors' arrows | A trimmed output line without `get => _v;` or `set => _v = value;` | trimmed-line membership | adequate for its stated invariant (the join happens). The exact text through a node-level root is pinned by `RH5417…VerifyFixJoinsTheArrowOfASiblingAccessor` |
| `RH5417…VerifyFixJoinsTheArrowOfASiblingAccessor` | Exact fix result (answer 3A) | Another result | `VerifyCodeFixWithEndOfLine` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1646

### Findings
_None._

### Against the specs
FMT-BREAK-016 (using alias) holds.

- Plain, `global`, a namespace block, a file-scoped namespace, both gaps, a blank line, `unsafe`, `global::`, array, nullable, tuple, and a multi-line generic target are joined (fixture `u/`, test rows).
- A comment, `/** */`, `///`, `#pragma`, or `#if false` in front of the `=` keeps it on a continuation line (FMT-BREAK-001, FMT-INDENT-034), and an own-line comment gets FMT-BLANK-011's blank line (fixtures `u/` and `d/`).
- A block that `UsingDirectiveOrderingSafety.CanSafelyReorder` refuses still gets its joins without being reordered (`u3.cs`).
- A using directive in disabled text is left as written.
- The issue's own example is the first row of `EqualsOfEveryAliasJoinsTheAliasName`.
- No code fix formats a node that holds a using directive. The RH7201–RH7207 fixes run the using-directive phase alone (FMT-PIPE-030).

### Guard scope
See #1648 (row "Using alias join").

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Placement of a using alias's `=` and target | `rg -n "VisitUsingDirective\|NameEqualsSyntax\|Alias" src/Reihitsu.Formatter` finds `LineBreakAssignmentRewriter.NormalizeUsingAlias`, which reuses `NormalizeOperatorPlacement` and `NormalizeValuePlacement` as the anonymous-member and `let` joins do. The precheck (FMT-UNSUP-022) refuses behind the `=`. `OperatorSpacingRule` only spaces. The using-directive phase builds only leading and trailing trivia | one owner |
| The front-gap refusal (FMT-BREAK-001) | the shared `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, as for every declarator `=` | shared, kept (change doc *Checked and kept*) |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UsingAliasEqualsJoinTests` (spec and change examples, 11 + 2 + 6 rows) | Exact output with ordering and group blank lines, LF and CRLF, two passes | Another order, an unjoined or wrongly joined line, or a dropped comment or directive | `AssertRuleResult` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None_ beyond the `global`/`using static` wrap already recorded in `00-lead.md`.

## Whole run

### Visible output is decided (check 10)
Every new or changed expected value of a visible surface is covered:

- the lambda joins by answer 1A (batch 1);
- the accessor joins by 2A;
- the alias joins by 3A;
- every refusal and every withheld fix (RH5205, RH5417, and the flipped `ArrowSpacingTests`, `StrandedDocumentationLineStartTests`, and `UnsupportedExpressionBodyArrowLeadingCommentTests` rows) by batch-2 1A;
- the RH5205 and RH5417 fix results by batch-2 answers 2 and 3.

The layouts around each join are demanded by unchanged requirements: FMT-INDENT-028's block anchor, FMT-BREAK-021's object initializer, FMT-BREAK-022's as-written collection (see the #1648 hint), FMT-BLANK-011, and the using-ordering requirements. No rule page changes. A rule page that shows a wrapped arrow (RH5040, RH5401, RH5419) shows a member arrow, which the run does not change.

### Cost of special cases (check 11)
The new production code is one enum member, one `GetGap` arm, one `IsJoinedGap` arm, one reason, one accessor visitor that reuses `CollapseExpressionBody`, and one alias visitor that reuses the existing `=` helpers. None of it serves only a rare class.

The declared shape's *Special cases → Deleted* items are all absent from the code or deleted from the specs. Under FC-042, no guard that only serves the shape survives: `rg EqualsGreaterThanToken` and `rg ArrowToken` over the formatter phases find no lambda-arrow comment handling.

### Analyzer and formatter agreement (FC-013)
`scripts/apply-fix.sh` for RH5205, RH5206, and RH5302 over the formatted outputs of `acc/`, `c/`, and `l/` reports `no-diagnostic` for all 6 arms of each run.

### Failure classes dismissed
- FC-001, FC-002, FC-003: see *Guard scope*. Both sides of each boundary are tested: comment in the gap, comment in front of `)`, comment above or behind the statement, comment behind a block body's `=>`, and an anonymous method.
- FC-004, FC-005, FC-019, FC-020, FC-021, and the *Trivia in a gap* matrix:
  - The lambda gap refuses every cell: none, `/* */`, `/** */`, `//`, `///`, `#pragma`, `#region`, `#if false` with disabled text, and `#if DEBUG` in both builds, each on one line, on a line of its own, and at the end of a line (test rows).
  - Every accessor cell was refused before the run (pinned tests).
  - The alias front gap keeps every cell (rows, plus fixture `d/` for `/** */` and `///`). The alias behind gap is refused (FMT-UNSUP-022).
- FC-006, FC-022, FC-023, FC-024, FC-025: the joins remove only whitespace and line breaks. Raw and regular holes, explicit interface implementations, `static`, `async`, explicit return types, and discards are rows or fixtures, and all compile.
- FC-007, FC-008, FC-009, FC-030: no code fix changed. The RH5205 and RH5417 results are pinned. RH5417's sibling join is answer 3A. The RH3004 lambda builder cannot write the shape (see *Policy ownership*, #1648).
- FC-010, FC-011, FC-012: every fixture was stable on a second pass under LF and CRLF. The tests check phase stability. No loop was added. The using phase is stable across the join (it groups whitespace-insensitively; directives inside a directive block reordering both before and after).
- FC-013, FC-014: see above, and no new rule.
- FC-015, FC-016: one owner per policy (tables). Siblings — every accessor kind and parent, every lambda kind and parent, and every alias position — are covered.
- FC-017: assertions per test above.
- FC-018, FC-036: no rename.
- FC-026: the joins are token-identity based (`JoinGaps` replacement map). Nested lambdas and several gaps in one statement are rows.
- FC-027 and the *Parents of the handled node* matrix: local, field, assignment, `return`, property body, argument (first, later, named), object initializer, collection, indexer initializer, switch arm, conditional, `??`, cast, query `select`, chain link, nested lambda, and interpolation holes, each on one line and over several lines.
- FC-028, FC-041, FC-043:
  - Node-level roots are tested (`FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, part-nodes).
  - RH5205 asks `FindUnsupportedSyntax` about the lambda it formats.
  - RH5417 withholds on the member (test).
- FC-029: no key/value layout.
- FC-031: finding #1. Every other changed summary describes the new code: `JoinedGap.LambdaParameterList`, the `JoinedGapUtilities` and `ContinuationJoinRewriter` summaries, `PropertyLayoutLineBreakRewriter`, `CollapseExpressionBody`, `VisitAccessorDeclaration`, `LineBreakAssignmentRewriter`, `NormalizeValuePlacement`, `NormalizeUsingAlias`, and `LambdaParameterListCommentReason`. Source carries no `TODO` and no tracker number.
- FC-032: no production change after the full-project runs (see *Scope*).
- FC-033, FC-034, FC-035:
  - Refusal tests compare the input byte-equal.
  - The issues' own examples are rows.
  - Expected values come from spec examples or hand-written fixed points (`05-test-implementer.md`), not from formatter output of the input.
- FC-037: no text-only claim.
- FC-038: no phase writes a comment into the lambda gap. A comment in front of `)` stays in front of it when the `)` line is joined (fixture `a/`: `//`, `/* */`, and `///`, stable). RH3004 cannot write the shape. `OutputOfTheJoinedGapIsNotUnsupported` covers the joined output.
- FC-039: nested lambdas, a lambda inside another lambda's block, and a lambda in a switch arm are rows.
- FC-040: documentation modes None, Parse, and Diagnose are rows.
- FC-042: see check 11.
- FC-044: no guard models a computed result.
- The *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, and *Tab width* matrices do not apply. No token is removed, no declaration's first token or modifiers move, no fix builds tokens, nothing is picked by position, and no column computation changes.

### Architecture findings
_None._

### Follow-up candidates
See #1648 (attributed lambda layout).
