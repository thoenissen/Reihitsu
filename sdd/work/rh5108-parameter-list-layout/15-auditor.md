Role: auditor
Commit: 35b75158a62b4033f104ac62b7651d7739b149c7
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: 35b75158a62b4033f104ac62b7651d7739b149c7, checked out with a clean tree.
- Base: `origin/main` is 8a963c36810cd0efb2ad26c66dfec579be5a971f. It equals `git ls-remote origin refs/heads/main` and is merged into the branch.
- This is a repair-delta audit of `f8d11ad...HEAD`, against the first audit, `09-auditor.md`. The repair follows lead decisions 7 to 9: it refuses the class of finding #1. It is not a repair round.
- The scope did not grow. The delta matches handovers 10 to 14:
  - production: one file, `RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.cs`. It gains the private check `HoldsParameterThatSpansLinesFromTheParenthesisLine`, uses it in `RegisterCodeFixesCoreAsync`, and has an updated class summary;
  - spec: RH5105-005 is new, RH5105-003 refers to it, and `requirement-ids.txt` lists it;
  - the change doc: *Affected requirements*, *What*, section 5, and *Decisions*;
  - tests: five RH5105 test methods;
  - the work handovers.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Probes ran with `scripts/apply-fix.sh RH5105` on HEAD and on a worktree of main 8a963c3. The fixtures were under `/tmp` and are deleted, and so is the worktree.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Lead decision 7 refused the class by its cause. The check fires when a parameter's first token is on the reported `(` line and the parameter ends on a later line. The check runs on the text before the join and uses the same span as the parts the layout moves (`parameter.Span`, the same span `GetParameterParts` returns). Every failing member listed in finding #1 is now withheld, and a test covers each:<br>• right shift: `N`, and the raw-string row;<br>• left shift: `O`, and the raw-string row;<br>• a list of one parameter: `P`, and the raw-string row;<br>• raw-string later lines.<br>**Correction to 09.** Finding #1 listed "a later parameter that shares the `(` line and spans lines" as a member that holds. That is wrong in general. My `O` landed at 19/19 only because of its columns, as `10-spec-author.md` shows with `Q` and `S`. That member is now withheld too: spec example `Q`, and the rows "Raw string, later parameter on the parenthesis line" and "Middle of three parameters". So it is not a repeat that still fails. |
| 2 | closed | Lead decision 8 settled it with one of the two options the finding offered: parity with the RH5107/RH5109 Fix All is accepted, and the provider's per-fix whole-document cost is recorded as a follow-up candidate in `00-lead.md`. The repair did not touch any Fix All provider. |
| Hint (unreachable fallback in `ApplyCodeFixAsync`) | settled | Lead decision 9 keeps the branch. `12-implementer.md` shows that the tree-edit alternative failed (23 tests) and that removing the branch needs either `!` or a throw. The branch is unchanged. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no new finding in the repair._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5105-005: a parameter that starts on the `(` line and spans lines withholds the fix | `HoldsParameterThatSpansLinesFromTheParenthesisLine`:<br>• for each parameter in order, the line of `parameter.SpanStart` (the first token, `[` of an attribute list included) and the line of `parameter.Span.End`, compared with the line of `OpenParenToken.SpanStart`;<br>• it stops at the first parameter that starts a later line;<br>• it runs on the document text before the join. | <br>• the spec sentence: "first token stands on the line of the reported opening parenthesis … ends on a later line";<br>• the parts the layout moves, `GetParameterParts` (`parameter.Span`);<br>• the line test of `HoldsTabInFrontOfALineOfAPart` (`part.Start` and `part.End` lines). | The same span and the same line test. The text the join edits is exactly the `(` line, and the check reads that line. Parameters are in source order, so the early exit cannot skip a parameter on the `(` line. Both sides are tested:<br>• withheld: `N`, `O`, `P`, `Q`, and 8 rows (raw, verbatim, name below type, ends on the next parameter's line, middle of three);<br>• kept: `R`, a left shift, a raw string that starts a later line, and two single-line parameters on the `(` line. | holds |
| The same guard under Fix All | `DocumentOrderFixAllProvider` registers each fix again on the document that the earlier fixes produced, so the guard is evaluated on the current text | SHARED-FIX-002 | Agree. `FixAllLeavesAListWhoseFixIsWithheldForAParameterThatSpansLines` asserts this. | holds |

Probes on HEAD (LF and CRLF), with the expected result of each:

| Shape | Expected result | Result on HEAD |
|---|---|---|
| An attribute list on the `(` line that spans lines (`([Obsolete(⏎"x")] int a, int b)`) | withheld | withheld |
| An interpolated raw-string default | withheld | withheld |
| A primary constructor with a multi-line first parameter | withheld | withheld |
| A leading comma on the next line (`(int a⏎, int b)`) | fixed | `void B(int a,⏎           int b)` |
| `)` on a later line (`(int a, int b⏎)`) | fixed | fixed |
| An anonymous method's list | fixed | fixed |
| Two single-line parameters on the `(` line, then a multi-line parameter on a later line | fixed, the multi-line part moved as one piece (+3) | as expected |

Every probe ran with 0 not-converged and 0 invalid-result.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| "a part on the line the RH5105 join moves spans lines" | Only `HoldsParameterThatSpansLinesFromTheParenthesisLine` in the RH5105 provider. `rg "SpansLines"` finds only formatter-internal list-join checks, which decide a different question. It is RH5105's own withholding, because only RH5105 edits text before the layout, so it does not belong in `MayLayOutParameterList`, which RH5106/RH5107/RH5108/RH5109 share. | one owner |
| Whether a fix may lay out a parameter list (comment, directive, tab, unsupported) | `ConstructPartsCodeFixUtilities.MayLayOutParameterList`, unchanged since 09 | one owner (reused from 09) |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix` (`N`, `O`, `P`, `Q`; LF and CRLF) | RH5105-005, withheld side: the diagnostic stays and no action is registered | Any action is registered, or a diagnostic is lost | `VerifyNoCodeFixIsOffered` (asserts the markup diagnostics, counts the actions) | adequate |
| `ParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix` (8 rows; LF and CRLF) | The same, over every kind of later line and every position on the `(` line | An action for any row | `VerifyNoCodeFixIsOffered` | adequate (FC-003, FC-022) |
| `SpecExampleParameterThatSpansLinesFromALaterLineKeepsTheFix` (`R`) | Kept side: whole-list layout, and the multi-line part moves as one piece | Any column differs, or the fix is withheld | `VerifyCodeFixWithEndOfLine` (exact text, LF and CRLF) | adequate. Formatter parity is not claimed, and rightly: the formatter also moves the `+`, which is operator placement (`11-test-implementer.md`) |
| `ParameterThatSpansLinesFromALaterLineKeepsTheFix` (left shift, raw string on a later line, two single-line parameters on the `(` line) | Kept side next to the boundary | The fix is withheld, or a part is torn | `VerifyEachCodeFixWithEndOfLine` (each fix, exact text) | adequate (FC-003) |
| `FixAllLeavesAListWhoseFixIsWithheldForAParameterThatSpansLines` | Fix All fixes the kept list and leaves the withheld list unchanged, with its diagnostic | The withheld list changes, or its diagnostic disappears | `Verify` with `FixedState` and `BatchFixedState` `MarkupHandling = Allow` (exact text, markup diagnostics asserted) | adequate (FC-008) |

## Failure classes dismissed

These are for the delta only. For everything the repair did not touch, the evidence in 09 is unchanged.

- FC-001, FC-002: see *Guard scope*. The span and the qualifiers "first token" and "ends on a later line" are explicit conditions in the check.
- FC-003: both sides are tested.
- FC-004, FC-005, FC-019 to FC-021, FC-040: any trivia in the list already withholds the fix (RH5105-004), whatever the order of the guards. The new check reads no trivia.
- FC-006, FC-009, FC-030: the repair only adds a withholding, so no output changes on the kept side.
- FC-007: the probes converged.
- FC-008: Fix All is tested, and the guard is re-evaluated on the current text.
- FC-010 to FC-014, FC-038, FC-039, FC-041 to FC-043: there is no formatter or analyzer change, and nothing is declared unsupported.
- FC-015, FC-016: one owner. The sibling fixes RH5106 and RH5108 make no text edit before the layout, as 09 probed.
- FC-017, FC-033, FC-035: the helpers are exact, every new test runs LF and CRLF, and the expected values come from the spec examples. `apply-fix.sh` on HEAD confirms them independently.
- FC-022: raw, interpolated raw, and verbatim strings were tested or probed.
- FC-023, FC-024, FC-036, FC-045: no names, types, or renames are involved.
- FC-025: no new expression-bodied shape on the kept side. The tail behind `)` is described under *Hints*.
- FC-026: the check uses positions, not token text.
- FC-028: the entry point is unchanged.
- FC-029: no key/value layout.
- FC-031, FC-037: the class summary and the new method's summary describe the new code. No `TODO`, and no tracker numbers.
- FC-032: every probe was built from HEAD or from main 8a963c3.
- FC-034: the issue's shape is unchanged.
- FC-044: the check reads syntax line numbers on the text it is given. It does not model the formatter's columns: it refuses by cause.
- FC-046: the check is linear in the parameters on the `(` line, once per diagnostic.

Checks 9 to 11:

- Check 9: the delta is inside the run's scope, and the lane check confirms it.
- Check 10: the withheld outputs are a rare-class withholding, which is not in question (lead decision 7, `maintainer.md`). The kept outputs follow RH5105-003 (answer 2A). The rule page is unchanged, which is correct.
- Check 11: the check is itself the refusal, the cheapest option.

## Architecture findings

_None._ The structural cause in finding #1 remains: the RH5105 text join and the layout-only mode both decide a part's column move. It is refused by its cause, and the refusal covers every part on the joined line, so no member reaches the two components together.

## Hints

- **Pre-existing, not changed by the run.** The RH5105 join also moves the first line of code behind `)` on the `(` line without its later lines. Two examples:
  - an expression body: `int E⏎        (int a) => a +⏎                   1;` gives `int E(int a) => a +⏎                   1;`. `a` moves from column 19 to 20, and `1` stays at 19;
  - a constructor initializer: `public C⏎        (int a) : base(a,⏎                       1)` gives `base(a,` moved by +4, and `1` stays at column 23.

  main 8a963c3 gives the same output, because the gap collapse there made the same join. That code is not a part of the list and no spec states its column, so I cannot confirm that it is a defect. If the lead files it, the structural cause is a single-gap text join that moves only the first line of a multi-line construct on the joined line.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
