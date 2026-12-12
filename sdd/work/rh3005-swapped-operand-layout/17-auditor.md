Role: auditor
Commit: 34132a731fe711e0b852b519b22660716e385afb
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from thoenissen/Reihitsu#2253, `00-lead.md` (decisions 14 to 16), `11-auditor.md`, handovers 12 to 16, `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-010, RH3005-011), SHARED-FIX-002 and SHARED-FIX-007, FMT-PIPE-035, and the repair diff.

## Scope

- Head `34132a7` (checked out, clean tree). Base `origin/main` = `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`, as in the prompt (`git fetch` agrees). It is an ancestor of the head, so it is merged.
- Repair delta against `6468f71` (the tree `11-auditor.md` audited). The scope did not grow: production changes only the RH3005 code fix (a node-level withholding and the deletion of the right-operand end-column branch) and one Core doc comment; the spec adds RH3005-011 and clarifies RH3005-009/RH3005-010; tests add one class and change two. No new surface, no formatter change.
- The diff matches handovers 12 to 16. `scripts/lane-check.sh bug-fix`: `confirmed`.
- Evidence from `11-auditor.md` that the repair did not touch (the RH3005-010 boundary, the line classification, SHARED-FIX-010/013, the failure classes it dismissed) is reused and not repeated here.
- Fixtures are under `/tmp/aud17/` (`r`, `s`, `n`, `n2`, `n3`). All compile (`scripts/compile-fixture.sh`). Results come from `scripts/apply-fix.sh RH3005` and are identical under LF and CRLF.

## Previous findings

| # | Status | Why |
|---|---|---|
| 1 | closed | Every failing member listed (g1, f4, f6) now has two operands that span lines, so RH3005-011 withholds it, and each has a test (`FixIsWithheldWhenTheRightOperandEndsOnALineAJoinInsideItMoves`, `…CastJoin…`, `…PrefixOperatorJoin…`). The members listed as holding are accounted for: f2, f3, and f7 are withheld by RH3005-011, with f7 named as accepted over-refusal; f1 and f8 stay offered and are tested as RH3005-009's new "formatting lays it out" example (b1, b3). The left operand's column no longer depends on the right operand's text before joins: behind a right operand on one line it is `comparisonColumn + Right.Span.Length + operator + 2`, and behind a right operand that spans lines the left operand is on one line and has no later lines. RH3005-009 and RH3005-010 now say what the code does. |
| 2 | closed | The summary of `MovesWithWrappedCode` names the RH3005 operand. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `RH3005UseReadableConditionsOperandLayoutTests`: `SpecExampleAnOperandTheFormatterDoesNotLetKeepItsCodeIsLaidOutAsFormattingLaysItOut`, `FixLaysOutARightOperandAsFormattingWhereAJoinMovesALaterLineLeftOfTheStatement`, `FixLaysOutARightOperandAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved` | FC-017 | – | same requirement | The repair adds a MUST clause to RH3005-009: when one operand is laid out as formatting lays it out, "the other operand, which is then on one line (RH3005-011), keeps its code as written". The tests check this for only one side. A right operand that keeps its code behind a left operand in the other mode is checked by b3 (`Get(x,  _a)`). A left operand behind a right operand in the other mode is checked only with the left operand `0`. A one-token operand has no spacing or line layout to lose, so no observation could falsify the clause there. Every RH3005 test with a right operand in the other mode uses `0` as the left operand (the b1/b2 cells, and F03 `var b5 = 0 < Get(`). The behavior holds today. In `/tmp/aud17/r`, `var b1 = (Max  +Two) < Get(⏎x,⏎_a);` gives `Get(x,⏎_a) > (Max  +Two);` with `_a` under `x`. The case-3 chain (`r2`) gives `list.FirstOrDefault()?.ToString().Length > (Max  +Two);`. Nothing pins this. It is the counterpart of the formatter behavior that decision 16 dropped (code standing behind a part that the layout-only mode lays out in its other mode). | Add one test, or two, for a left operand on one line whose spacing is not the formatter's, standing behind a right operand in the other mode: one through a join (r1), and optionally one through case 3 (r2). Use `VerifyCodeFixWithEndOfLine`, under LF and CRLF, tagged RH3005-009. Another option is to give spec example b1/b2 such a left operand. The tests must use exact comparison: the left operand's spacing is not the formatter's, so `VerifyCodeFixLaysOutAsFormatter` does not apply. |
| 4 | low | `sdd/specs/analyzer/RH3005.md`, RH3005-011, the closing sentence "as `b3` of RH3005-009 shows, and … as `b4` there shows" | – | – | PR-introduced | RH3005-009 now has two examples, and each has a `b3`. The sentence means the first example, whose `b3` has only the right operand spanning lines. In the second example, the one this repair added, `b3` has only the **left** operand spanning lines, the opposite of what the sentence claims. This is spec text only and cannot reach compiled behavior. | Name the first example, for example: "as `b3` of the first example of RH3005-009 shows, and … as `b4` there shows". |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3005-011: both operands span lines (registration guard) | `SyntaxNodeUtilities.IsSingleLine(Left) \|\| IsSingleLine(Right)`. It measures `node.Span`, from the first token's start to the last token's end, with no outer trivia, and compares the start line with the end line (`CoversSingleLine`). | The spec states the same: the last token ends on a later line than the first token starts on, with a line break inside a token counting, and one in front of the first token or behind the last token not counting. The other predicates for this decision are `TryMoveOperand`'s `operand.Span.End <= firstLine.End` and the formatter's parts (`GetParts` = `Left.Span`, `Right.Span`, FMT-PIPE-035). | They agree: the same span, the same line test, and the same part boundaries. Both sides are tested: a line break between tokens and one inside a verbatim token (withheld), a line break in front of the right operand's first token and one behind its last token (offered), and one operand spanning lines against both. | Holds |
| `TryMoveOperands`: the right operand spans lines, so the left operand is returned as written | `IsSingleLine(binaryExpression.Right)` | The registration guard ensures the left operand is then on one line, and `TryMoveOperand` returned a one-line operand unchanged before the repair too | They agree. The left operand and its trivia are the same node as before, so `BuildSwappedExpression` sees no difference. | Holds |
| The left operand's first-token column behind a right operand on one line | `comparisonColumn + Right.Span.Length + operatorText.Length + 2`. Counted in UTF-16 characters, so a tab counts as one. | The column at which the formatter's layout-only mode puts the left part: behind the kept right part, which keeps its code as written, with one space on each side of the operator. | They agree. `Span.Length` equals the old `rightOperand.ToString().Length` for a one-line operand. In `/tmp/aud17/r` and `/tmp/aud17/s`, `+ Two` lands under `Max` behind each of these right operands: a tab inside (`Get(x,\t_a)`), a surrogate pair (`Len("😀")`), a block-bodied lambda, a switch expression, `new[]{1,2}`, an anonymous object, and `(x>0?x:-x)`. In each case the formatter kept the right operand as written. | Holds |
| RH3005-010, left side behind a right operand on one line | Unchanged predicate. Its shift is now always `Right.Span.Length + op + 2 > 0`. | FMT-PIPE-035 | They agree. Only a later line written left of the statement can reach the boundary. The re-seeded tests cover column 3 → 7 (withheld) and column 4 → 8 (offered). I checked the expected columns by hand. | Holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| An operand spans lines | `SyntaxNodeUtilities.IsSingleLine` / `IsSingleLineSpan` (Core, reused twice by the repair); `TryMoveOperand`'s `operand.Span.End <= firstLine.End` (added in the first round) | Two expressions in one file, and they are equal: the same `node.Span`, and "the end is within the start line" is the same as "the start line equals the end line". `TryMoveOperand` needs `firstLine` anyway. Parity holds, so this is no finding. See *Hints*. |
| Whether a part can keep its lines (FMT-PIPE-035) | `KeptParts` / `KeptPartLayout` (formatter); RH3005-010 in `TryMoveOperand` | Unchanged from `11-auditor.md`. The left-operand prediction that diverged is deleted. RH3005-010 still pre-decides from the first-token shift, and RH3005-009 and RH3005-010 now state that join cases are left to the formatter. RH3005-011 keeps the other operand on one line, so no later line depends on that decision. |
| Which later lines of moved code move | Core `MovesWithWrappedCode` / `TryShiftWrappedLines` and `KeptPartLayout` | Decision 7 stands. The repair does not change it. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| MultiLineOperands: the nine `…Withheld…` tests and the spec example b1/b2 | The diagnostic is reported, and no action is registered for any diagnostic | An action is registered | `VerifyNoCodeFixIsOffered` | Adequate. Eight of them failed before RH3005-011 was built (13, 14), so they isolate it. The column-0 cell is also withheld by RH3005-010, which 13 states. |
| MultiLineOperands: spec example b3, and `FixIsOfferedWhenALineBreakStandsBetweenTheOperatorAndARightOperandOnOneLine` | The fix is offered, and the result is the formatter's own layout | Any byte differs, or formatting the expected value changes it | `AssertFormattingChangesNothing` + `VerifyCodeFixWithEndOfLine` | Adequate. I checked the columns by hand (`+ Two` at 30 under `Max`). |
| MultiLineOperands: `FixIsOfferedWhenALineBreakStandsBehindTheLastTokenOfARightOperandOnOneLine` | The fix is offered, and the `&&` continuation outside the comparison is kept | Any byte differs | `VerifyCodeFixWithEndOfLine` (exact) | Adequate. Formatting the result would move `&&`, which is outside the target (FC-030), so an exact comparison is right. |
| MultiLineOperands: `FixAllLeavesAComparisonWithTwoOperandsThatSpanLinesAndFixesTheOther` | Fix All, in one iteration, fixes b3 and leaves b1 and its diagnostic as written | b1 changes, b1's diagnostic disappears, or another iteration is needed | `Verify` with markup in `FixedState`/`BatchFixedState` (`MarkupMode.Allow`), `NumberOfFixAllIterations = 1` | Adequate |
| Layout: the RH3005-009 "formatting lays it out" example and its three single cells | The operand that is not allowed to keep its code gets the formatter's layout, and the other operand keeps its code | A column differs, or the other operand's spacing changes | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixLaysOutAsFormatter`, and for b3 `VerifyCodeFixWithEndOfLine` | Adequate for the operand in the other mode, and for a right operand that keeps its code (b3). Not adequate for a left operand that keeps its code: finding #3. |
| Unkept: the two re-seeded RH3005-010 left-side boundary tests | Column 7 is withheld, column 8 is offered and moved by the shift | An action at column 7, or any byte differing at column 8 | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | Adequate. I checked the expected value by hand: `x > (Max` with `+ Two` in column 8. |
| Removed tests: Layout `FixMovesTheLaterLinesOfBothOperandsThatSpanLines`, Unkept `…InColumnZero`, `…OneColumnLeftOfTheStatement` | — | — | — | Their inputs are now withheld by RH3005-011. Spec example b1 covers the first. The two re-seeded tests take over the RH3005-010 left side. Nothing is lost. |

## Failure classes dismissed

Only what the repair moved. The rest is as dismissed in `11-auditor.md`.

- FC-001, FC-002: see *Guard scope*. "Spans lines" counts a line break inside a token and nothing outside the operand's span, and it is decided on the code as written. Each of these qualifiers in the spec is an explicit part of the predicate.
- FC-003: both sides of each RH3005-011 condition are tested (see *Assertion adequacy*). The RH3005-010 left boundary is tested on both sides after the re-seed.
- FC-044: finding #1's class is refused by a cheap node check on its cause (the right operand spans lines). The guard models no joins. The deleted branch was the prediction.
- FC-008 and SHARED-FIX-002: in the nested shape `(Max⏎+ Two) < (0 < Get(⏎x, _a) ? 1 : 2)` (`/tmp/aud17/n`), the outer fix is withheld on the starting code. The inner fix (offered, like `/tmp/aud17/n3/w1`) joins `Get(x, _a)`, and that releases the outer fix. SHARED-FIX-002 states explicitly that such a diagnostic is not covered. The input is rare, and the outcome is the specified one. `apply-fix.sh` reports n1 as `no-fix-offered` only because it asks for actions on the first diagnostic alone (`FixtureRunner`, `diagnostics[0]`), not because the inner fix is withheld.
- FC-007, FC-009: an offered action still swaps the operands, and the guard only removes offers.
- FC-046: the guard adds two `GetLineSpan` calls, each O(log n), in front of `TryMoveOperands`, and removes an allocation (`rightOperand.ToString()`). The cost goes down.
- FC-027: the parents covered are unchanged. The new tests add an `&&` continuation behind a right operand on one line.
- FC-031: the summaries of `TryMoveOperands` and `ApplyCodeFixAsync`, the guard comment, and `MovesWithWrappedCode` all describe the new code. `TryMoveOperand`'s summary did not need a change.
- FC-017: finding #3.
- FC-042: no shape is declared.
- *Tab width*: a tab inside a right operand on one line counts as one column in the left operand's column, consistently with the formatter (`r3`).
- Check 10, *Visible output is decided*: RH3005-011 and the re-seeded RH3005-010 cells withhold the fix for a rare class, so nothing is in question. The new RH3005-009 expected values are the formatter's own layout of the operand in the other mode, under answer OQ2 (A), plus a one-line operand kept as written, under answer OQ1 (A). The offered RH3005-011 cells move later lines with the first token, under OQ1 (A). The rule page is unchanged.
- Check 11, *Cost of special cases*: the repair deletes production code (the end-column branch) and adds one cheap node check. Nothing serves a declarable shape.

## Architecture findings

_None._ Finding #1's structure (decision 7, and RH3005-010 pre-deciding FMT-PIPE-035's other mode) is narrowed by the refusal. The remaining overlap, the RH3005-010 restatement for a single operand, now has a stated boundary in the spec, and no input reached a divergence.

## Hints

- `TryMoveOperand` tests "one line" with `operand.Span.End <= firstLine.End`, while the two new call sites use `SyntaxNodeUtilities.IsSingleLine`. The two are equal (see *Policy ownership*). Using one form throughout would read more plainly, but this is no finding.
- `scripts/apply-fix.sh` checks only the first diagnostic of a fixture for an offered action. A fixture whose first diagnostic is withheld reports `no-fix-offered` even when a later diagnostic is fixable. This is pre-existing tooling behavior outside the run. See *Follow-up candidates*.

## Follow-up candidates

- `Reihitsu.Tooling` `FixtureRunner` (behind `scripts/apply-fix.sh`) asks for actions only on `diagnostics[0]`. A fixture whose first diagnostic has its fix withheld is reported as `no-fix-offered` as a whole, and a fixable later diagnostic is never applied (seen in `/tmp/aud17/n/n1.cs`). The structural cause: the runner equates "the first diagnostic has no action" with "no fix is offered". A candidate only if the lead judges it worth an agent-filed tooling issue.
