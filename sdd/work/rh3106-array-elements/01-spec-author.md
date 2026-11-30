Role: spec author
Commit: be4f5f1
Verdict: change doc written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue comment is agent text (agent footer), so I treated its narrowing as a proposal, as `00-lead.md` decision 1 says.

## Changed requirements

- RH3106-003 — An anonymous method that takes its natural type is not reported — changed. The deliberate gap for elements of implicitly typed array creations is removed. Such an element is decided by the array's elements alone. When the other elements give the array no delegate type without the element, it is never reported, wherever the array or a value taken from it is used. When they do give one (an expression of a delegate type, a method group, a lambda, or another anonymous method with a parameter list), the element is reported and fixed. The list item, the sentence about what gives the array a delegate type, and the `Why:` changed. The gap's two bullets, its paragraph, and its two example blocks are replaced by three new example pairs/blocks.
- Change doc: `sdd/changes/2026-11/rh3106-array-elements.md` (Status: Draft).
- No new requirement ID, no ledger change, no `Uses` or code-owner change. The rule page `documentation/rules/RH3106.md` is left alone: the change narrows a report in a corner case, and the page shows only the `Action action = delegate() { };` normal case.

## Examples for the tests

These are the RH3106-003 blocks after `As a deliberate gap` was removed, in `sdd/specs/analyzer/RH3106.md`:
- the not-reported block with `Run(Action)`: invoked, `Invoke`, `BeginInvoke`, typed locals, assignment, argument, `Action[]`, `IEnumerable<Action>`, `new List<Action>(…)`, `.First()`, `.Length`, `.Method`, `is Action`, `.DynamicInvoke()`, `object`, `Delegate`, `new object()` sibling;
- the "not reported either" block: a `null` sibling, a parenthesized element, a nested `new[] { new[] { … } }`, and `new[,]`;
- the reported-and-fixed pair: a lambda sibling, a method-group sibling, and a delegate-typed sibling;
- the two-anonymous-methods pair: both lists reported. The fix removes one, and the other is then no longer reported.

The tests that today assert the gap (the reported lines at about lines 2543–2919 of `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzerTests.cs`) assert output that this change reverses.

## Examples checked

- RH3106-003, all 12 blocks of the requirement were extracted with the markup stripped and run through `scripts/compile-fixture.sh`: 12 compiled, 0 with errors.
- RH3106-003, `scripts/apply-fix.sh RH3106` on the same 12 blocks at be4f5f1:
  - The unchanged earlier blocks behave as before: b00–b03 and the after-blocks are `no-diagnostic`, and b04/b05 are `fixed`.
  - The new reported block (b08) is `fixed (3 iterations)`, and its result equals the spec's fixed block (b09), checked with `diff`.
  - The two-anonymous-method block (b10) is `fixed (1 iteration)`, with result `new[] { delegate { }, delegate () { } }`, which equals b11.
  - The new not-reported blocks b06 and b07 are `no-fix-offered` today. That is the change, not built yet.
- Per line of b07 at be4f5f1: the `null` sibling, the parenthesized element, and `new[,]` are `no-diagnostic` (unchanged). The nested `new[] { new[] { … } }[0][0]` is `no-fix-offered` (reported today, listed as change 2 in the change doc). The `new List<Action>(…)` and `.First()` lines are `no-fix-offered` (change 1).
- Why claims: `scripts/compile-fixture.sh` gives CS0826 for each of these:
  - `Action[] a = new[] { delegate { } };`
  - `new[] { delegate { } }[0]();`
  - `Action z = new[] { delegate { } }.First();`
  - `new[,] { { delegate { } } }`
  - `new[] { delegate { }, null }`
- `scripts/compile-fixture.sh` compiles `new[] { delegate { }, () => { } }` and `new[] { delegate { }, N }`.
- `scripts/test.sh --project architecture`: 281 passed.

## Output questions

1. The change doc's visible output changes (entries 1 and 2 in `sdd/changes/2026-11/rh3106-array-elements.md`). These are diagnostics reported today, with no fix, that stop being reported. Recommendation: accept. No compiling change exists at those positions (CS0826), and SHARED-DIAG-011 rules the report out.

2. Which sibling elements "give the array a delegate type"? This is not blocking: the recommended reading keeps today's output.
   - Input:
     ```csharp
     using System;

     class C
     {
         void N()
         {
         }

         void M()
         {
             var x = new[] { delegate () { }, () => { } };
             var y = new[] { delegate () { }, N };
             var u = new[] { delegate () { }, delegate () { } };
         }
     }
     ```
   - Real output (be4f5f1): every `()` shown is reported, and the fix removes it. In `u`, once one list is removed, the other is no longer reported.
   - Why it looks unclear: the old RH3106-003 text counted only "another element that is not an anonymous function and whose type is a delegate type", and its gap said a `var` initializer MUST NOT be reported. The issue's first example also claims `var u = …` is "not reported". The issue comment's "none of whose other elements gives a delegate type" does not say which elements count.
   - Requirement IDs: RH3106-003, SHARED-DIAG-011.
   - Reading A (outcome; written into the spec): a lambda, a method group, or another anonymous method with a parameter list gives the array its type, so the list is reported and fixed. Result: `var x = new[] { delegate { }, () => { } };`, `var y = new[] { delegate { }, N };`, `var u = new[] { delegate { }, delegate () { } };`.
   - Reading B (literal old text / issue example): only a non-anonymous-function element of delegate type counts, so `x`, `y`, and `u` are left as written and not reported.
   - Recommendation: A. It keeps today's output. Each fix result compiles, so SHARED-DIAG-011 (unchanged) requires the report. B would remove diagnostics that are reported and fixed today.

## Internal choices

- The change doc is filed under `sdd/changes/2026-11/` with `Date: 2026-11`. The alternative is `2026-12`, if the PR merges in December: the folder goes by merge month, so the lead may move it.
- "Any rank" (`new[,]`) is covered by the same requirement item rather than a separate one. Alternative: leave higher ranks unspecified. Today's output for them already agrees.
- No rule-page change. Alternative: add a note about arrays; rejected because this is a corner-case narrowing.

## Follow-up candidates

_None._
