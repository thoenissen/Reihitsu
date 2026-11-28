Role: test implementer
Commit: 40e6567 (tests run on this head, production code unchanged)
Verdict: tests written

My prompt named decisions 10 and 11 as the change asked for. It carried no intended fix, suspected cause, or hoped-for verdict beyond them.

## Changes

This round carries out decision 10 (pairing instead of kind comparison, the changed SHARED-BRACE-003 and SHARED-BODY-005 of cd43f0b) and decision 11 (markup handling of the three Fix All tests).

**Flipped (decision 10).** Both `…UnrelatedPragmaWarningStandsOutsideIt` tests are replaced. The inputs stay the same. The expected result moves from "no fix" to the fix with braces, which is main's output.

| Removed test | Replacement |
|---|---|
| RH3202 `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` | `FixIsOfferedForAPragmaWarningInsideTheBodyWhileAPragmaWarningForAnotherWarningStandsInFrontOfIt` |
| RH5406 `NoFixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` | `FixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAPragmaWarningForAnotherWarningStandsInFrontOfIt` |

**New (decision 10).**
- The spec's new `restore CS0219` counter-example, once per requirement, under LF and CRLF.
- One withheld case per requirement: a `#pragma warning restore` that names no warning, behind the body. Under SHARED-FIX-003 it ends the effect of the `disable CS0618` inside the body, so the closing brace would split the pair. This pins the other side of the pairing condition: a partner can be a directive that does not repeat the warning code.

**Reworded (decision 10).** These doc comments described a kind comparison and now describe pairing. Names, inputs, and expected values are unchanged.
- RH5406 `FixIsOfferedForAPragmaWarningPairWhollyInsideTheBody`
- RH3202 `FixIsOfferedForAPragmaWarningInsideTheBodyWhileOnlyADirectiveOfAnotherKindStandsOutsideIt`
- RH5406 `FixIsOfferedForAPragmaWarningInsideTheBodyWhileOnlyADirectiveOfAnotherKindStandsOutsideIt`

The new wording: a directive of another kind is no partner.

**Decision 11.** I changed three tests:
- RH3202 `FixAllConvertsTheMethodBesideAMethodWithASplitPragmaWarningPair`
- RH5406 `FixAllBracesTheBodyBesideABodyWithASplitPragmaWarningPair`
- RH7310 `FixAllRemovesTheRegionBesideARegionWithACommentDirectlyAboveIt`

Each now passes `FixedState.MarkupHandling = MarkupMode.Allow` and `BatchFixedState.MarkupHandling = MarkupMode.Allow`, following the existing RH8309 pattern. The RH5406 and RH7310 files needed `using Microsoft.CodeAnalysis.Testing;` for this. Expected texts are unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202 `FixIsOfferedForAPragmaWarningInsideTheBodyWhileAPragmaWarningForAnotherWarningStandsInFrontOfIt` | SHARED-BODY-005 | `Verify` | fail (no fix registered; passes on main `c337700`) |
| RH3202 `FixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBelowTheMemberNamesAnotherWarning` (LF, CRLF) | SHARED-BODY-005 | `Verify` | fail (no fix registered; passes on main) |
| RH3202 `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBelowTheMemberNamesNoWarning` | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | pass (fails on main: fix registered) |
| RH3202 `FixAllConvertsTheMethodBesideAMethodWithASplitPragmaWarningPair` (markup handling) | SHARED-BODY-005 | `Verify` with `MarkupMode.Allow` | pass |
| RH5406 `FixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAPragmaWarningForAnotherWarningStandsInFrontOfIt` | SHARED-BRACE-003 | `Verify` | fail (no fix registered; passes on main) |
| RH5406 `FixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBehindTheBodyNamesAnotherWarning` (LF, CRLF) | SHARED-BRACE-003 | `Verify` | fail (no fix registered; passes on main) |
| RH5406 `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBehindTheBodyNamesNoWarning` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | pass (fails on main: fix registered) |
| RH5406 `FixAllBracesTheBodyBesideABodyWithASplitPragmaWarningPair` (markup handling) | SHARED-BRACE-003 | `Verify` with `MarkupMode.Allow` | pass |
| RH7310 `FixAllRemovesTheRegionBesideARegionWithACommentDirectlyAboveIt` (markup handling) | RH7310-005 | `Verify` with `MarkupMode.Allow` | pass |

How the 6 failing cases fail on head: each is `content of '/0/Test0.cs' did not match`, and the actual text is the unchanged source. This means the fix is withheld by the kind guard. The expected texts are not derived from code. They come from the spec examples (CS0219), or are the same layout as the neighboring tests with one added header line (CS0168). I confirmed all of them in a throwaway worktree of main `c337700` (no kind guard), with the test files copied in: all 6 `…AnotherWarning…` cases passed there. On main, the two `…NamesNoWarning` tests and the RH3202 Fix All test failed, as expected, because main has no guard. The worktree is removed.

Run on head (Debug): the filter below over RH3202–RH3208, RH5406, RH5407, RH7310, RH7203, RH7004 gives `Failed: 6, Passed: 691, Total: 697`. The 6 are exactly the cases above.

## Scenarios (bug fix)

_N/A in this round._ The reproductions of 03-test-implementer.md stand unchanged.

## Not covered, and why

- **Other existing tests of the run under pairing.** I checked every test 03 added for SHARED-BODY-005 and SHARED-BRACE-003. Under SHARED-FIX-003's pairing they keep their outcome:
  - The `restore CS0618` splits, on the opening or closing side.
  - `#nullable disable` with `#nullable restore`. The restore has no target, so it stands for every setting.
  - `#line N` / `#line default` and the span form. A `#line` pairs with the next `#line` of any form, as 05-spec-author.md states.
  - Conditional groups and regions that cross the body or lie inside it.
  - The nested `if`.
  - The lone disable, and the pair wholly outside.

  `rg -n "kind|compared" ` over the run's test diff found no other wording that describes the kind comparison.
- **Warning-number forms (`618` vs `CS0618`), `#nullable` per-setting pairing, `#pragma checksum`.** These are details of `SyntaxTriviaUtilities.SplitsDirectivePair`, which decision 10 reuses from RH7004. They are not stated in SHARED-BRACE-003, SHARED-BODY-005, or SHARED-FIX-003 (05-spec-author.md, *Internal choices*), so no requirement example exists to derive them from. I added no test.
- **RH3203, RH3205–RH3208, RH5407 counter-cases for pairing.** Each rule already has its split test from 03. The `restore CS0219` and target-less `restore` sides are tested once per requirement, on RH3202 and RH5406. The other rules reach the same guard through the shared registration that 04-implementer.md describes (`ExpressionBodyToBlockCodeFixProviderBase`, `StatementBracesCodeFixProviderBase`). That makes the pairing condition one arm per family. RH3202 and RH3203 register on their own, so the implementer's call site for RH3203 is covered only by its split test.
- **Formatter tests.** Decision 10 keeps FMT-STRUCT-003's scope (conditional groups only). `DirectivePreservationTests` are unchanged.
- **Failure classes.** These are the same as in 03-test-implementer.md. FC-044 is now pinned in the other direction: the guard pairs instead of comparing kinds, and the CS0168, CS0219, and target-less tests show it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3203ExpressionStyle|FullyQualifiedName~RH3205ExpressionStyle|FullyQualifiedName~RH3206ExpressionStyle|FullyQualifiedName~RH3207ExpressionStyle|FullyQualifiedName~RH3208ExpressionStyle|FullyQualifiedName~RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests|FullyQualifiedName~RH5407UseBracesConsistentlyAnalyzerTests|FullyQualifiedName~RH7310EmptyRegions|FullyQualifiedName~RH7203UsingDirectives|FullyQualifiedName~RH7004"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectivePreservationTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

- **Architecture test red on head, not from tests.** `SpecStructureTests.UsesListsExactlyTheReferencedRequirements` fails on 40e6567, with and without this round's test changes. The message: `shared/expression-body-conversion.md: SHARED-BRACE-003 is in Uses but not referenced outside the non-goals`. The cause is commit cd43f0b, which removed the SHARED-BODY-005 sentence "as SHARED-BRACE-003 compares them", the spec's only reference to SHARED-BRACE-003 outside the non-goals. The `Uses` row needs updating. This is a spec-author fix inside this run, not a follow-up issue.
