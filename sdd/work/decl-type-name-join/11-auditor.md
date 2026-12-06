Role: auditor
Commit: 5a63513491815c48d85f3d36c9670524eef36d06
Verdict: #1829: findings; #2102: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Both issues share one production change, one spec diff, and one test set. The full audit is under thoenissen/Reihitsu#1829. The section for thoenissen/Reihitsu#2102 adds only what applies to that issue alone. Every fixture was written under `/tmp/aud/` (outside the repository).

## thoenissen/Reihitsu#1829

### Scope

- Head: 5a63513491815c48d85f3d36c9670524eef36d06 (checked out, clean tree).
- Base: `origin/main` 8c93e55149cb22f2609f3e702fae0520ad276d88. It matches `git ls-remote origin refs/heads/main` and is an ancestor of the head.
- `git diff 8c93e55` matches the handovers: 6 production files (`JoinedGap`, `JoinedGapUtilities`, `DeclaredNameSpacingRule`, `LineBreakPhase`, `ContinuationJoinRewriter`, `ListElementInteriorJoinRewriter` (comments only)), the specs and change doc that 02/04/07 name, and the tests that 05/08 name.
- Production code is unchanged since 046efd9. Tests are unchanged since 6d82069. Both commits sit on top of the current base, so the test results in 06 and 08 still apply (FC-032).
- Full audit (first audit of the run).

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs` `BlockCommentOnItsOwnLineKeepsTheLineBreaks` (line 1370), `DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreak` (1396), `SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreak` (1422); `DeclarationHeadKeywordJoinTests.cs` `BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks` (429) | FC-017, FC-019 | – | same requirement | See *Finding 1* below. | See *Finding 1* below. |

#### Finding 1

**What goes wrong.** FMT-BREAK-056 and FMT-BREAK-057 say that a comment in the gap keeps its line breaks, "also on its own line". For an own-line comment, that means two line breaks: type → comment, and comment → name.

These four tests are the own-line comment cells of the *Trivia in a gap* matrix. Each one uses `AssertLineBreakIsKept(input, "<comment>", "<name>")`. That helper only checks two things:
- some line ends with the comment, and the next line starts with the name;
- the output is stable.

So the line break between the type (or `delegate`) and the comment is never observed. For example, the output `public int /* c */⏎    Get()` would pass `BlockCommentOnItsOwnLineKeepsTheLineBreaks`, because the line `public int /* c */` ends with `/* c */`.

Two of the tests promise more in their summaries ("keeps the line breaks on both sides of it"):
- `BlockCommentOnItsOwnLineKeepsTheLineBreaks`;
- `BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks`.

No other test pins the type → comment line break for an own-line comment. The cells that hold:
- the directive cells (`ConditionalGroupKeepsTheLineBreaks`, `PragmaDirectiveKeepsTheLineBreaks`, `ConditionalGroupWithDisabledTextKeepsTheLineBreaks`, `PragmaDirectiveBehindTheTypeOfALocalKeepsTheLineBreaks`, `ConditionalGroupBehindTheTypeOfAFieldWithOneDeclaratorKeepsTheLineBreaks`, `ConditionalGroupBehindTheImplicitKeywordKeepsTheLineBreaks`, `PragmaDirectiveBehindTheEventKeywordOfAnEventWithAccessorsKeepsTheLineBreaks`, `ConditionalGroupWithDisabledTextBehindTheOperatorKeywordKeepsTheLineBreaks`);
- the same-line comment cells (`BlockCommentOnTheLineOfTheTypeKeepsTheLineBreak`, `CommentsInTheGapOfEveryOtherDeclarationKindKeepTheLineBreak`, `SpecExampleCommentInTheGapKeepsTheLineBreak`).

All of these assert the exact output (`AssertRuleResult`). Two cells use `AssertLineBreakIsKept` but have no own-line comment, so the weakness does not reach them: `DelimitedDocumentationCommentBehindTheDelegateKeywordKeepsTheLineBreak` (a same-line `/** */` that another phase moves) and `DesignationBehindAListPatternKeepsItsLineBreak` (no comment). The weak helper was chosen for a reason: the blank line that the blank-line phase writes in front of such a comment is not decided (lead decision 5). But that blank line does not stop a check of the front line.

**Suggested change.** In each of the four tests, also assert that a line of the output ends with the token in front of the gap, for example `AssertLineBreakIsKept(input, "public int", "")` or `AssertLineBreakIsKept(input, "delegate", "")`. This leaves the undecided blank line unpinned. Alternatively, narrow the two summaries to the line break that is asserted. Test-only.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A gap is a declaration's type/name gap (FMT-BREAK-056) | `JoinedGapUtilities.GetDeclarationOfTypeEndingWith`: the ancestors of the previous token whose span ends where the token ends; the parent kind and its `Type`/`ReturnType` slot; for `catch`, a non-`None` identifier. The `var` of a `VarPattern` goes through `GetKeywordGapBehind`. | `DeclaredNameSpacingRule.IsDeclaredName` (by right token); `ListElementInteriorJoinRewriter.IsOwnedGap` (reads `GetGap`); `PrecheckPhase.GetJoinedGapReason` (reads `GetGap`, default arm `null`) | For variable declarations, `foreach`, `catch`, `from`/`join`, declaration expressions, and declaration patterns, the spacing rule's own switch selects the same token pair as the helper. Traced: it requires the right token to be the first identifier and the left token to be the type's last token, which is the helper's pair. For the member kinds, the spacing rule reads the helper. The owned-gap and precheck readers read the one `GetGap`. | holds |
| `GetGapBehind` now returns `DeclarationTypeName` before `GetGapInFrontOf`/`IsQueryKeywordGap` are consulted | the gap behind a type's last token | `GetGapInFrontOf(token)`, `IsQueryKeywordGap` — previously reached for these gaps | The token behind a declaration's type is always an identifier, `this`, `operator`, `(` of a parenthesized designation, or the first token of an explicit interface specifier. `GetGapInFrontOf` returns `None` for each, and neither token is a query keyword, so no former gap is shadowed. The precheck answer is unchanged (`None` before, `null` reason now). | holds |
| `GetKeywordGapBehind` keyword gaps (FMT-BREAK-057) | the keyword token's kind and its parent node | `delegate` of an anonymous method or a function-pointer type; `checked`/`operator` in a `checked` expression or statement and in a cref; `event`/`implicit`/`explicit` elsewhere | Each arm is keyed on the declaration parent (`DelegateDeclarationSyntax`, `EventFieldDeclarationSyntax`/`EventDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`, `OperatorDeclarationSyntax`), so a lookalike never matches. A cref is structured trivia, which `DescendantTokens()` does not visit. | holds |
| A head gap is joined only without a comment, directive, or disabled text (FMT-BREAK-001) | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`: the previous token's trailing trivia and the next token's leading trivia, which make up the whole gap | FMT-UNSUP-004 (comment inside a variable declaration or event field), FMT-UNSUP-010 (directive in a field with several declarators) | The guard covers the whole gap and every comment kind (documentation comments included, FC-040) and `IsDirective`. The precheck refusals are a subset that refuses first. Measured: `/tmp/aud/f2` (EOL comment behind `operator`, `/* */` behind `checked`, `#pragma` behind `event`, `#if/#else` behind an indexer's type, EOL comment in `catch`, a `/* */` in `from int`, a switch arm, a `var` pattern, and `out int`). All kept, output stable, LF and CRLF identical. | holds |
| Head joins run first in the phase (`LineBreakPhase.CreateRewriters`, `joinsDeclarationHeads`) | the whole root, head gaps only; the second run excludes head gaps | `LineBreakInitializerRewriter` (pattern layout), `PropertyLayoutLineBreakRewriter` / `AccessorListLayout` (FMT-BREAK-024), FMT-BREAK-026 arrow collapse | Every later rewriter sees the joined head. Measured in one pass with a stable second pass, LF and CRLF (`/tmp/aud/f1`, `/tmp/aud/f4`, `/tmp/aud/f6`): auto-properties with an initializer, `get`-block properties, expression-bodied property and indexer, event accessors, generic method with constraints, attribute on a method and a local function, switch arm, `case` label, `is` in a conditional, interpolation hole, lambda block, top-level statements, explicit interface operator/property/event, instance `+=` operator, `explicit operator checked int`, `ref` return, `fixed`, `var` pattern with a parenthesized designation. | holds |
| A gap whose front token lies outside the node-level root is not joined | `SelectJoinableGaps` iterates the root's tokens only | RH5111 target (variable declarator) inside its context (the declaration); chain fixes RH5112 | RH5111 on `long⏎    x =⏎        Foo(1,⏎2)` gives `long⏎    x = Foo(1,⏎            2)` with `2` aligned to the document column. RH5112 on a chain behind a wrapped head aligns `.Select` under `.Where` in the document (`/tmp/aud/rh5111`, `/tmp/aud/rh5112`, LF and CRLF, 1 iteration). | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gaps are joined head gaps (FMT-BREAK-056/057) | `JoinedGapUtilities.GetGap` → `GetGapBehind`/`GetKeywordGapBehind`/`GetDeclarationOfTypeEndingWith` (one statement). Readers: `ContinuationJoinRewriter.IsJoinedGap`, `ListElementInteriorJoinRewriter.IsOwnedGap`, `PrecheckPhase.JoinedGap` (`GetJoinedGapReason` default arm), `GenericConstraintLineBreakRewriter` (`NameSeparator` only). No analyzer or code fix models the join: `rg` for `FMT-BREAK-041`, `JoinedGap`, and "behind the type" in `src/Reihitsu.Analyzer*` and `src/Reihitsu.Core` finds nothing. RH5401 and RH5419 read the `FormatNode` result. | one owner |
| A type in front of the name it declares, for spacing (FMT-SPACE-021) | `DeclaredNameSpacingRule.IsDeclaredName`: its pre-existing switch for parameters, tuple elements, variable declarators, `foreach`, `catch`, `from`, `join`, and designations, plus `IsMemberType`, which reads `JoinedGapUtilities.GetDeclarationOfTypeEndingWith` | Two statements of the same set for the shared kinds (see *Guard scope*, parity traced). The difference is justified: FMT-SPACE-021 also covers parameters, tuple elements, and recursive/list designations, and FMT-BREAK-056 does not. See *Hints*. |
| FMT-BREAK-001 unjoinable trivia | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Core); `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` wraps it | one owner, reused |
| When a join runs relative to the layout rewriters | `LineBreakPhase.CreateRewriters` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationTypeNameJoinTests` (38 tests) and `DeclarationHeadKeywordJoinTests` (15) — `AssertRuleResult` rows | Exact one-pass output per declaration kind and trivia cell; second pass equal; phase stability; LF and CRLF | Any gap left split, joined across trivia, or mis-spaced; a second pass that changes it | `FormatterTestsBase.AssertRuleResult` (exact, both endings, second pass, `PhaseStabilityCheck`) | adequate |
| `…OnItsOwnLine…` and `BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks` | Both line breaks around an own-line comment are kept | The type joined onto the comment's line | `AssertLineBreakIsKept` (comment → name only, plus stability) | weaker than the guarantee — finding #1 |
| `DesignationBehindAListPatternKeepsItsLineBreak` | `xs is [1]⏎f` is not joined | `f` joined | `AssertLineBreakIsKept` | adequate (no trivia; the boundary is the join itself) |
| `CommentOnItsOwnLineBehindTheTypeOfALocalIsRefused`, `BlockCommentBehindTheEventKeywordOfAnEventFieldIsRefused` | FMT-UNSUP-004 refuses, with the reason and the location | Input changed, or no or a wrong refusal | `AssertUnsupportedFor` (both endings, reason, location) | adequate |
| `FormatNodeJoinsTheTypeAndTheNameOfAProperty`, `FormatNodeInDocumentAsyncJoinsTheTypeAndTheNameOfTheTargetMethodOnly` | FC-028 entry points join inside the target only | Join missing, or the sibling method joined | direct `FormatNode` / `FormatNodeInDocumentAsync`, exact text, LF and CRLF | adequate |
| `DeclaredNameSpacingTests` (4 new) | FMT-SPACE-021 member kinds get one space; the conversion `operator int?(` gap is not the rule's | Missing space, or a space written in front of `(` | `AssertRuleResult` | adequate |
| `FieldDeclarationSplitTests` (7 changed), `RH7101…FormatterTests`, `RH7101…AnalyzerTests`, `RH2001…TriviaTests` | Each split or converted field has a joined head | Head left split | `AssertRuleResult` / `Verify` (Fix All, re-analysis) | adequate. See *Hints* on what the field split's own repeat clause can still show. |
| `RH5419…` (3 new, 3 changed), `RH5401…VerifyFixJoinsALineBreakBetweenTheTypeAndTheName` | The fix is offered and joins for a bare type gap, and withheld for a line comment or a directive | No fix, or a fix across trivia | `Verify` (Fix All, re-analysis) / `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `RH3202…VerifyFixKeepsALineBreakBehindTheReturnType…`, `RH3205…VerifyFixKeepsALineBreakBetweenTheReturnTypeAndTheOperatorKeywordAsWritten` | SHARED-BODY-003: the signature stays as written | Signature joined or spaced | `Verify` / `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |
| `ContinuationJoinTests`, `QueryClauseKeywordJoinTests` (rows removed, one expected value changed) | FMT-BREAK-041/048 rows that remain; the `foreach (var y in xs)` join | — | `AssertLineBreakIsKept` / `AssertRuleResult` | adequate. The removed sides are pinned by `ForEachVariantsJoinTheirLoopVariable`, `TypedRangeVariableOfAJoinClauseJoinsItsName`, and the spec-example test. |

### Failure classes dismissed

- FC-001, FC-002: see *Guard scope*. The qualifiers "first declarator", "has a name" (`catch`), and "type in front of the name" are explicit conditions of the predicate.
- FC-005, FC-020: the guard uses `IsDirective || DisabledText`, separate from comments. `#if`, `#if false`, and `#pragma` cells are tested and measured.
- FC-006: the join writes only `CreateJoinSeparator`. Two words get a space (`int @class` tested, `delegate int`, `operator checked int` measured). An operator token behind `operator`/`checked` joins with no space, as on one line. No type ends in `/` in front of `*`. Every output measured above compiles (`scripts/compile-fixture.sh` on `/tmp/aud/f4` and `/tmp/aud/f6`: only CS8805/CS0227 from the fixture shape).
- FC-007, FC-008, FC-009: RH5419 and RH5401 decide by the `FormatNode` result. Their new tests run Fix All and re-analysis. RH5111 and RH5112 converge in 1 iteration on a wrapped head.
- FC-010, FC-012: every fixture's second pass is `Formatted 0`, and LF and CRLF outputs are identical. Head joins run before every layout rewriter, so no later rewriter splits what they join.
- FC-011: no loop.
- FC-013, FC-014: no new rule. RH6001, RH6005, RH6016, and RH6020 give no diagnostic on the spaced member types (`/tmp/aud/sp`). RH6008, RH6011, RH6012, and RH6015 were measured by the skeptic. The analyzers that stay silent on a wrapped head (RH5408, RH5401, RH5419) do not flag formatter output. That is the P11 gap already recorded as `00-lead.md` follow-up 5.
- FC-015: see *Policy ownership*.
- FC-016, FC-027: every Roslyn parent the skeptic listed is in a test. I measured further parents (`/tmp/aud/f1`, `f4`, `f6`); all hold.
- FC-018, FC-036: no rename.
- FC-022: no literal touched. A raw string behind a joined `var` was measured (`/tmp/aud/f1`).
- FC-023: `@class` tested.
- FC-024, FC-025: explicit interface members, static abstract operators, and the expression-bodied method, property, indexer, operator, and local function are tested or measured. Constructors and finalizers have no type gap.
- FC-026: no token re-resolution.
- FC-028: see *Guard scope*, last row.
- FC-029: no key/value layout.
- FC-030: `FormatNodeInDocumentAsync…TargetMethodOnly` pins it. The RH7101 context formats only the field.
- FC-031: every changed summary and remark describes the new code. `rg` finds no stale statement in `src` that a type/name gap is kept.
- FC-032: production and tests are unchanged since the results in 08.
- FC-033, FC-034, FC-035: not a reproduction. Expected values come from specs, not a patched copy (05, 08).
- FC-037: no text-only claim.
- FC-038 to FC-043: nothing is declared unsupported (answer 3A). The precheck is unchanged.
- FC-044: no computed result is modelled.
- Matrices:
  - *Trivia in a gap*: every cell is covered, but the own-line comment cells are asserted weakly (finding #1).
  - *Parents of the handled node*: covered.
  - *Picking the last element*: the first-declarator cells for one, two, and three declarators are covered.
  - *Both sides of a removed token*, *Documentation-comment ownership*, and *Tokens that touch once elastic trivia is removed*: not applicable. No token is removed, no declaration or first token moves, and no fix builds nodes for this.
  - *Tab width*: not applicable. No column is computed in the line-break phase.

### Architecture findings

_None._

### Hints

- **Spacing switch next to the shared helper.** `DeclaredNameSpacingRule` keeps its pre-existing right-token switch for variable declarations, `foreach`, `catch`, `from`/`join`, and designations. It reads `GetDeclarationOfTypeEndingWith` only for the member kinds, through a closed `is` list. Parity holds today (traced). But a kind later added to the helper's switch would not reach FMT-SPACE-021 unless it is also added to `IsMemberType`. Not a finding, because the sets differ by requirement.
- **FMT-STRUCT-021's repeat clause is no longer observable.** No entry point can observe the clause that the field split repeats the line break behind the type in every field. FMT-BREAK-056 now joins it, and a comment or directive in that gap of a field with several declarators is refused (FMT-UNSUP-004, FMT-UNSUP-010). The modifier-gap part was already in that state through FMT-BREAK-041. So no test can falsify this part of FMT-STRUCT-021. Not a defect of the change.
- **`/** */` behind `delegate` is moved by another phase.** `delegate /** c */⏎int D();` formats to `delegate⏎⏎    /** c */⏎    int D();`: the documentation-comment phase moves the comment off the keyword line. `public int /** d */⏎Get()` keeps it on the type line (`/tmp/aud/f3`). This predates the run, is decided by FMT-DOC, and is covered by lead decision 5 (dropped).

### Follow-up candidates

1. **Formatter · head gaps the run does not cover: the `using` keyword of a `using` declaration, and the gap inside a `ref` type.** Rare input, an output question. Measured at head (`/tmp/aud/f7`, `/tmp/aud/f1`): `using⏎var w = …;`, `ref⏎int q = ref …;`, and `ref⏎int R()` keep their line breaks with a continuation indent, while `await⏎using var` (FMT-BREAK-041) and every other head gap of the declaration now join. FMT-BREAK-056 states these gaps are not its own, so nothing in the run is wrong. Structural cause: the head keywords are listed one by one, across FMT-BREAK-041 and FMT-BREAK-057, and no single statement covers a declaration's head. Decide with the lead's follow-up 1 (type-declaration keyword and name).

## thoenissen/Reihitsu#2102

Shared with thoenissen/Reihitsu#1829. This issue's cases are fields, `int` and `var` locals, `foreach` variables, and a comment or directive in the gap. They hold in the tests named in 05/08 and in my fixtures (`/tmp/aud/f1`, `f4`: `using var`, `await using var`, `var` with a raw string, `foreach ((int p, int q) in ps)`, `await foreach`, top-level locals). Finding #1's `BlockCommentOnItsOwnLineKeepsTheLineBreaks` is a method cell. This issue's own comment cells are refused inside a variable declaration (FMT-UNSUP-004, asserted with `AssertUnsupportedFor`), or kept on the type's line in `foreach (var /* c */⏎z` (exact output). So finding #1 reaches this issue only through the shared FMT-BREAK-056 guarantee.

## Whole run

- Lane: `scripts/lane-check.sh behavior-change --base 8c93e55`, result `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Scope: no edit outside the run's scope. Production is the 6 files the handovers name. No `TODO` and no tracker number in the `src`/`tests` diff.
- Visible output (check 10): every changed or added expected value is decided by one of:
  - FMT-BREAK-056 and FMT-BREAK-057 (answers 1A and 2A);
  - FMT-BREAK-001 (answer 3A);
  - FMT-SPACE-021 (decision 2), the typed range variable and `var` pattern (decision 1), RH5419-004 (decision 3), all under the standing instruction;
  - unchanged SHARED-BODY-003 (decision 8);
  - unchanged FMT-BREAK-031 and FMT-SPACE-002 for `operator checked-(` (follow-up 3 open).

  No rule page changed. No `undecided output`.
- Cost of special cases (check 11): no production code serves only a rare class. The `catch` identifier check and the keyword arms are part of the requirement. The two-run order serves auto-properties and patterns that hold a declaration, which are common.
- Commands:
  - `scripts/format.sh` twice on `/tmp/aud/f1` to `f7` (LF and CRLF copies of f1, f2, f4);
  - `scripts/apply-fix.sh` for RH5111 (`/tmp/aud/rh5111`), RH5112 and RH5201 (`/tmp/aud/rh5112`), and RH6016, RH6020, RH6005, and RH6001 (`/tmp/aud/sp`);
  - `scripts/compile-fixture.sh` on f4 and f6;
  - `scripts/lane-check.sh behavior-change`.

  I re-ran no test suite. The validator runs the default set.
