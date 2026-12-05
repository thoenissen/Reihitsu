Role: spec author
Commit: c7d14be
Verdict: #1927: spec written; #1905: spec written; #1875: spec written; #1876: spec written

This pass amends the draft (`02-spec-author.md`, 0c6f070) to the maintainer's second-batch answers: 10A as narrowed by 12B and 13A', 11A, 12B, 13A', and 14A (`00-lead.md`, *Maintainer answers*, item 3). It also takes in the skeptic's spec-side findings (`03-skeptic.md`). My prompt carried no intended fix or suspected cause; it relayed only the maintainer's answer, which I recorded. The change doc is now `Status: Accepted`, with the five answers under `Decisions` ("The second batch"). No requirement ID was added or retired in this pass; the ledger is unchanged. No rule page changes.

Files changed in this pass:

- `sdd/changes/2026-12/unowned-gap-joins.md`
- `sdd/specs/formatter/line-breaks.md`
- `sdd/specs/formatter/unsupported-syntax.md`
- `sdd/specs/formatter/structural-transforms.md`
- `sdd/specs/formatter/indentation.md`
- `sdd/specs/formatter/documentation-comments.md`
- `sdd/specs/shared/expression-body-conversion.md`
- `sdd/formatter-architecture.md`

## thoenissen/Reihitsu#1927

### Changed requirements

Amended in this pass. Everything else is as `02-spec-author.md` lists it.

- **FMT-BREAK-051 (added, amended, 12B).**
  - A new condition, "A comment against a directive": a comment in front of a statement's `;` is refused. A directive or disabled text there is supported, the join is refused across it (FMT-BREAK-001), and the `;` keeps its line below the group (FMT-INDENT-034).
  - The Why gives the reason for keeping conditional tails.
  - A new other-side example: a fluent chain whose `#if` group closes in front of the `;`.
  - The empty-statement condition now names the embedded empty statements: `while (x)⏎;`, `if (b)⏎;`, `for (;;)⏎;`, `foreach (…)⏎;`, `lock (o)⏎;`, and `L:⏎;`. These keep their line. A `do … while (x)⏎;` joins (skeptic boundary).
  - A new condition, "Whatever stands in front of it": `() =>⏎{⏎}⏎;` and `new C⏎{⏎}⏎;` become `};` (skeptic boundary).
- **FMT-BREAK-048 (added, amended).** A new condition, "The clause's own keyword", follows lead decision 3 (parent reading). A keyword counts by the clause node it belongs to, so the `in` of a `foreach`, of a parameter modifier, or of variance is no query keyword. A nested query's clauses are the innermost ones: in `where (from y in ys⏎select y).Any()`, the gap in front of the nested `select` stays, and `from⏎y` joins. 11A needed no text change, because the draft already joins `let⏎n`, `equals b⏎into g`, and `descending⏎, -y`.
- **FMT-UNSUP-017 (changed, amended, 12B / 13A' / 14A).**
  - The intro says that in the two `;` gaps only a comment refuses.
  - The statement-`;` row is comments only, with the reason `a comment in front of the ; of a statement`.
  - The expression-body-`;` row is narrowed to methods, constructors, finalizers, operators, and conversion operators. Its examples are `int M() => 1 /* c */;`, `~C() => M() // c⏎;`, and `public static C operator -(C c) => c /* c */;`. Its reason is `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator`.
  - "These gaps only" gains two cases that do not refuse: a directive or disabled text in front of a statement's `;` or a converted body's `;`, and a comment in front of the `;` of a property, an indexer, or an accessor.
  - The Why is rewritten for both narrowings.
  - A new other-side example covers a property, an indexer, and accessors with `/* c */` in front of `;`, and a method whose `#if` group closes in front of `;`. The method is converted, and the group travels.
- **FMT-UNSUP-012 (changed, amended).** `=> 1 /* c */;` does not refuse the input under this requirement. FMT-UNSUP-017 refuses it only for a method, a constructor, a finalizer, an operator, or a conversion operator.
- **FMT-STRUCT-006 (changed, amended).** Only a comment in front of the `;` is refused. A directive there travels, as FMT-STRUCT-007 states. The example keeps the draft's `int Get() => 42;` without `/* why */`.
- **FMT-STRUCT-007 — reverted to `main`** (12B): a balanced group between the expression and the `;` travels into the created statement again.
- **FMT-STRUCT-024 — reverted to `main`** (12B): its example is the one on `main` again.
- **SHARED-BODY-001 (clarified, amended).** The file is reset to `main` and then re-amended. A member with a comment between its expression and `;` is reported, and its fix is withheld (FMT-UNSUP-017). A directive there does not keep the member from being reported, and the group travels (FMT-STRUCT-007). The Why gains "or in front of the `;`". A new negative example covers RH3202 on `int M() {|RH3202:=> 1|} /* c */;`. The balanced-group example is the one on `main` again.
- **FMT-INDENT-034 (clarified, amended, 12B).** The text again names "a `;` behind a conditional group" for every `;`, and the case of a documentation comment written behind code for a member declaration's `;`. The sentence about refused gaps excepts a directive in front of a statement's `;`.
- **FMT-DOC-003 — example reverted to `main`** (13A'): `int A => 1 /// stray⏎;` is a property, so it is no longer refused. The sentence now reads "the `;` of a member declaration", and the draft's `FMT-BREAK-009` Uses entry is dropped again.
- **FMT-SPACE-001 (example only, unchanged in this pass):** `return 1 /// stray⏎;` is still refused (a comment in front of a statement's `;`), so the draft's delegate example stays.
- **FMT-UNSUP-014 and FMT-UNSUP-015 (clarified, new in this pass, skeptic findings).** Each adds a pointer: FMT-UNSUP-017 refuses a comment in front of a rank specifier's `[` and behind `stackalloc`, behind a logical negation's `!`, and next to `::`.
- **`sdd/formatter-architecture.md`.** The PrecheckPhase row now reads "a comment in front of the `;` of a statement or of the expression body of a method, a constructor, a finalizer, or an operator".

### Examples for the tests

- **FMT-BREAK-051:** the new directive example (the `;` stays below `#endif`), plus the earlier examples.
- **FMT-UNSUP-017:** the new kept-side example (property, indexer, and accessor comments, and the method group that travels). The refused examples, with `return n /* c9 */;` and `int M() => 1 /* c */;`, and the reasons from the table. Reason texts are pinned verbatim.
- **SHARED-BODY-001:** the new RH3202 negative example (reported, no fix offered).
- **FMT-BREAK-048:** the nested-query sentence.
- All others as `02-spec-author.md` lists them, except those that depended on question 10. Of those, FMT-STRUCT-007 and SHARED-BODY-001's group example are `main` again, and FMT-STRUCT-006's example is the draft's.

### Examples checked

- **FMT-BREAK-051 directive example** (`/tmp/sa4/b051d`):
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/format.sh` gives the shown output, and a second pass is stable.
  - The change keeps this output, because a directive refuses the join, so today's output is the After.
- **FMT-UNSUP-017 kept-side example** (`/tmp/sa4/u17`):
  - Compiles.
  - `scripts/format.sh` gives the shown output, and it is stable.
  - Nothing in it is a new gap, so today's output is the After.
- **SHARED-BODY-001 RH3202 example** (`/tmp/sa4/sb`):
  - Compiles.
  - `scripts/apply-fix.sh RH3202` today reports it and fixes it to `return 1 /* c */;` (2 fixed). After the build, the fix is withheld; this is not built yet.
  - The markup span `=> 1` follows SHARED-BODY-002; the verifier has not checked it.
- **Reverted examples** (FMT-STRUCT-007, FMT-STRUCT-024, SHARED-BODY-001 group, FMT-DOC-003): text from `origin/main`, unchanged, where tests already pin them.
- **Change doc:** the two new blocks are the verified files above. The rest are the draft's verified blocks.
- **`scripts/test.sh --project architecture`:** 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, and it lists only FMT-BREAK-048 to FMT-BREAK-054 ("no test covers it"), as in the draft.

### Existing tests whose outcome the amended spec changes

I merged my list and the skeptic's and re-checked each entry against 10A (narrowed), 12B, and 13A'. I found them with `rg` for a comment in front of a `;`, for the rows the skeptic named, and for the query example; the list may be incomplete, and I did not run the tests. Every formatter test whose helper asserts a result (`AssertRuleResult`) fails on a refused input (`FormatterTestsBaseRefusalTests`).

Inputs now refused: a comment in front of a statement's `;`.

- `StrandedDocumentationTokenSpacingTests`:
  - `KeepsTerminatorIndentationBelowStrayDocumentationCommentBehindReturnExpression` (line 29)
  - `OverIndentedTerminatorBelowStrayDocumentationCommentTakesStatementColumn`
  - `KeepsTerminatorIndentationBelowStrayDocumentationCommentBehindTwoLineBlockComment`
  - `KeepsTerminatorIndentationBelowTwoLineStrayDocumentationComment`
  - `KeepsWhitespaceInFrontOfAndBehindStrayDocumentationComment`
  - `KeepsTerminatorIndentationWhenBlankLineFollowsStrayDocumentationComment`
  - `KeepsGapBetweenBlockCommentAndTerminatorBelowStrayDocumentationComment`
  - `RemovesGapBetweenDelimitedDocumentationCommentAndTerminatorOnSameLine`
- `StrandedDocumentationLineStartTests`:
  - `ReturnTerminatorBehindStrayDocumentationCommentTakesStatementColumn`
  - `OwnLineCommentAndTerminatorBehindStrayDocumentationCommentTakeStatementColumn`
- `HorizontalSpacingRewriterTests.KeepsIndentationOfTokenFollowingSingleLineDocumentationComment` (line 671; check whether it runs the precheck).
- `ExpressionBodiedAccessorTests`:
  - `BlockCommentBeforeSemicolonTravelsWithExpression` (`return _x /* why */;` in a `get` block)
  - `LineCommentBeforeSemicolonKeepsBlock`
  - `CommentBeforeStatementSemicolonKeepsBlock`
- `ThrowOperandPrecedenceExpressionBodyTests`:
  - `BlockCommentBeforeSemicolonFollowsClosingParenthesis`
  - `LineCommentBeforeSemicolonKeepsBlockBody`
- `UnsupportedJoinedGapCommentTests`:
  - `CommentBetweenTheKeywordAndTheSemicolonOfAStatementWithoutAnExpressionIsSupported` (rows "Return without an expression" and "Rethrow")
  - `CommentOutsideTheGapsIsSupported`, row "In front of the in of a foreach statement" (1A)

Inputs now refused: a comment in front of the `;` of a converted member's expression body.

- `UnsupportedExpressionBodyArrowCommentTests.CommentOutsideTheGapIsSupported`, row "In front of the semicolon" (`int M() => 1 /* c */;`, line 358).
- `StructuralTransformRequirementTests.ConvertedBodyKeepsCommentBeforeSemicolonAndJoinsNextLineExpression` (FMT-STRUCT-006's old example).
- `PipelineRequirementTests`:
  - `WrappingInABlockKeepsOwnLineAndTrailingCommentsOnTheirLines`
  - `ConvertedExpressionBodyKeepsTheSpaceBetweenTwoTrailingComments`
  - `EveryConvertedExpressionBodyKindKeepsItsTrailingComment` (method, constructor, finalizer, operator, conversion, and local function, the last through the statement row)
- `ExpressionBodiedMethodTests.PreservesCommentBeforeSemicolon`.
- `IdempotencyTests.ExpressionBodiedCommentIsIdempotent`: its fixture `LeadingSemicolonComment() => 42⏎// keep me⏎;` is refused. Its `LeadingSemicolonDirective` member, with `#pragma` in front of `;`, stays supported.
- Transform-level unit tests. They are unaffected if they call the transform directly, without the precheck, but their input is now refused for every entry point, so the test implementer decides whether to keep or retire them:
  - `ExpressionBodiedTransformTests.PreservesCommentLeadingSemicolonInMethod`, `…InConstructor`, `…InOperator`, and `…InConversion`. The indexer case at line 807 is a kept body and is unaffected.
  - `ExpressionBodiedLocalFunctionTransformTests.PreservesCommentLeadingSemicolonInLocalFunction`.

Inputs now refused: other new gaps (skeptic findings, re-checked).

- `UnsupportedLinkOperatorCommentTests.CommentNextToATokenThatIsNoLinkOperatorIsSupported`, rows "Behind a logical negation" and "Behind an alias qualifier".
- `UnsupportedLinkDotNameCommentTests.CommentBehindADotThatIsNoLinkIsSupported`, row "Behind an alias qualifier" (line 507).
- `UnsupportedAttachedPartCommentTests.CommentInFrontOfATokenThatStartsNoSuchPartIsSupported`, rows "Array rank specifier" and "Implicit stackalloc array creation".
- `ArgumentContinuationLineAlignmentTests.TupleElementInteriorLineHeldByLineCommentIsAlignedWithTheElement` (`(- // keep`).
- `BaseListContinuationAlignmentTests`: every method whose input holds `System. // c` (for example `LineInsideOnlyBaseTypeAndEnumUnderlyingTypeAlignsWithTheType` and `LineInsideLaterBaseTypeAlignsWithTheType`). FMT-INDENT-013's examples moved to `IEquatable< // c`.
- `MultiLineCommentGapSpacingTests.SpaceBehindMultiLineCommentAfterQualifiedNameDotIsRemovedAsBehindSingleLineComment` and `…InConstraintClauseIsRemovedAsBehindSingleLineComment`.

Outputs that change (joins):

- `QueryClauseAlignmentTests.SpecExampleQueryClausesAlignWithTheQuerysFirstToken`: `on x⏎equals b` now joins. FMT-INDENT-035's example was replaced by `where ( // c⏎x > 0)`.

Outcome unchanged, cause changed:

- `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.FixIsNotOfferedAcrossDirectiveAndDisabledText`: still no fix, but now the precheck refuses the input.

Removed from the earlier lists because 12B or 13A' leaves them unchanged:

- `ContinuationLineIndentationTests.SemicolonBehindAConditionalGroupIsAContinuationLine`
- `ExpressionBodyDirectiveGuardTests.MethodWithBalancedConditionalAfterExpressionIsStillConverted`
- `StructuralTransformRequirementTests.ExpressionBodyWhoseConversionWouldSplitAConditionalGroupIsKept`
- `RH3203…AnalyzerTests.VerifyExpressionBodyWithBalancedGroupBeforeSemicolonIsFixed`
- `UnsupportedExpressionBodyArrowLeadingCommentTests` row "Comment in front of the semicolon" (`int A => 1 /* c */;`, a property)
- `DocumentationCommentRequirementTests` FMT-DOC-003 (`int A => 1 /// stray⏎;`)
- The property, accessor, and indexer cases in `GetOnlyMemberExpressionBodyTests`, `AccessorListAccessorLineBreakTests`, `RH3209…`, `TrailingDocumentationCommentPreservationTests`, `HorizontalSpacingRequirementTests`, `RH6003…FormatterTests`, and `LineBreakRequirementTests` (`int P => 1 // c⏎;`)

Analyzer tests with a comment in front of a statement's `;` were checked and are not affected: RH3002, RH3104, RH3105, RH6003, RH5038, and RH7004. Their code fixes do not format through the formatter, or the analyzer test checks only that the diagnostic is reported. A local declaration's `;` was already FMT-UNSUP-004's.

### Output questions

_None._ Questions 10 to 14 are answered and recorded.

### Internal choices

- **The narrowed reason texts (14A).** `a comment in front of the ; of a statement` follows the lead's example. For the expression body I wrote `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator`, which names the members the row covers, conversion operators under "operator". Alternative: `a comment in front of the ; of an expression body that becomes a block`.
- **Restoring text.** FMT-STRUCT-007, FMT-STRUCT-024, and SHARED-BODY-001's group example are restored verbatim from `origin/main`, not reworded, so their existing tests keep their tags. FMT-DOC-003's example is restored too, and its sentence is narrowed to "a member declaration".
- **A local function's `;`.** It stays under the statement row (reason "of a statement"), not the expression-body row, because FMT-BREAK-051 owns it as a statement's `;`. Alternative: list local functions in the expression-body row too.

### Follow-up candidates

Unchanged from `00-lead.md` (1 to 8). Candidate 6 (`int Get() => 42; // why` becomes `} // why`) is still unchecked. The amended FMT-STRUCT-006 keeps "a comment … in the trivia of the removed semicolon MUST be carried into the block", the wording on `main`.

## thoenissen/Reihitsu#1905

### Changed requirements

No change in this pass beyond the FMT-UNSUP-015 pointer to `::` (see thoenissen/Reihitsu#1927). The list in `02-spec-author.md` stands.

### Examples for the tests

As in `02-spec-author.md`.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1875

### Changed requirements

No change in this pass.

### Examples for the tests

As in `02-spec-author.md`.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1876

### Changed requirements

No change in this pass beyond the FMT-UNSUP-014 pointer (see thoenissen/Reihitsu#1927).

### Examples for the tests

As in `02-spec-author.md`.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._
