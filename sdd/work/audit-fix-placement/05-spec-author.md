Role: spec author
Commit: 7ca596a
Verdict: spec written

This is the structural round for decision 10, which supersedes decision 1. It is still a clarification in the bug-fix lane. No change doc. Rule pages unchanged. No requirement ID, `Uses` row, or code owner was added or removed. `scripts/lane-check.sh bug-fix --head worktree`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

My prompt named only decision 10. It carried no fix or verdict beyond that.

## Changed requirements

- SHARED-BRACE-003 — The fix is withheld where it cannot wrap the body as written — clarified (decision 10).
  - Bullet *A directive inside the body whose partner stands outside it*: the kind comparison and the explicit kind list (pragma/nullable/line, conditional, region) are gone. The fix is now withheld when the new braces would split a pair of directives across a brace, as SHARED-FIX-003 (*Comments and directives in place*) defines the split and the partners. The opening brace stands in front of the body's first token, the closing brace behind its last token. One directive of the pair is inside the body and its partner is outside it.
  - The bullet states both sides. Fix kept: a pair wholly inside the body, a pair wholly outside it, and a directive inside with no partner. Fix withheld: `restore CS0618` behind the body for a `disable CS0618` inside it. Fix kept: `restore CS0219` there.
  - Bullet *A directive or disabled text between the header and the body*: its sentence about a directive behind the body now hands that directive to the next bullet ("is not this case") instead of saying it never withholds the fix. Under pairing, a directive behind the body that is the partner of one inside it does withhold the fix.
  - *Why*: the sentence "compares directive kinds instead of pairing them" is replaced. The partners are SHARED-FIX-003's definition, which every fix that adds braces uses. A directive without a partner forms no pair.
  - Pragma example: "no `#pragma warning` stands outside the body" now reads "the `disable` has no partner". A new counter-case example: `#pragma warning restore CS0219` behind the body keeps the fix, with the output.
- SHARED-BODY-005 — No fix where the new braces would split a directive pair — clarified (decision 10). The same restatement over the span from the expression's first token through the `;`. The opening brace goes in place of `=>` and the closing brace in place of the `;`. The kind list and the kind comparison are gone. The sentence that hands conditional and region directives to SHARED-BODY-001 stays, and so do the FMT-UNSUP-012/013 sentence and the FMT-STRUCT-007 note. The same *Why* and example edits as above, with a new counter-case `restore CS0219` below the member.

## Examples for the tests

- SHARED-BRACE-003, new counter-case (RH5406): `restore CS0219` behind the body. The fix is offered. Output in the spec.
  - This is the input the test implementer has to flip in `NoFixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` (RH5406, with `#pragma warning disable CS0168` at the top of the file): that test now expects the fix.
  - The doc comment of `FixIsOfferedForAPragmaWarningPairWhollyInsideTheBody` says "counterpart of the kind comparison" and needs new wording.
- SHARED-BODY-005, new counter-case (RH3202): `restore CS0219` below the member. The fix is offered. `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` (RH3202) flips to the fix.
- Every other example of both requirements is unchanged and still withholds or keeps the fix under pairing:
  - restore CS0618 split, start or end;
  - `#nullable disable` with a target-less `#nullable restore`, which names every setting;
  - a conditional group ending behind the body (`#if`/`#else` pair split);
  - a region whose `#endregion` is behind the body;
  - a group wholly inside the body;
  - a lone disable;
  - a pair wholly around the member.
- `#line` cases keep their outcome: a `#line` pairs with the next `#line` of any form.

I ran both new counter-case inputs with `scripts/apply-fix.sh` (RH5406, RH3202) on a worktree of main `c337700`, which has no kind guard. Both are fixed under LF and CRLF. The output is exactly the block in the spec. Head 7ca596a withholds them, which is the change decision 10 asks for.

## Output questions

_None._ Decision 10 records that the `…UnrelatedPragmaWarning…` inputs return to main's output.

## Internal choices

- SHARED-FIX-003 is unchanged. Its rule that a partner is "the directive that ends its effect" decides the pairing. The details that `SyntaxTriviaUtilities.SplitsDirectivePair` implements (pairing per warning code, `CS0168` = `168`, a directive naming no warning stands for every warning, `#nullable` per setting, `#line`/`#pragma checksum` with the next directive of their kind) are not written into any spec. The alternative is to spell them out in SHARED-FIX-003. I rejected it because it would widen the shared requirement for every fix beyond this run; the restore-CS0219 examples pin the one distinction the tests need.
- Brace positions are stated as the fix's insertion points: in front of the first token and behind the last token of the body, or in place of `=>` and `;`. A directive in the leading trivia of the expression body's `;` therefore counts as inside the span. This is unchanged from the earlier wording ("through the `;`").
- No `#line` example was added. The behavior equals the kind comparison's for every arrangement I found, and the existing `#line` tests keep their expectation.

## Follow-up candidates

_None new._ Observation for the lead: SHARED-ORDER-006 models `#pragma warning`/`#nullable` pairs more strictly for moves (SHARED-ORDER-006's *Why*: `restore` returns to the project setting, a pair with an open directive of its kind in front of it does not close its own effect). That is a different question: moving code across a pair, not putting braces between partners. It is not in scope.

## Repair note

Commit cd43f0b left SHARED-BRACE-003 in the `Uses` row of `shared/expression-body-conversion.md`. It had been added only for the removed sentence "as SHARED-BRACE-003 compares them", so `SpecStructureTests.UsesListsExactlyTheReferencedRequirements` failed. I removed it from the row. `scripts/test.sh --project architecture`: 247 passed, 0 failed (with the implementer's concurrent `src/` edits in the tree).
