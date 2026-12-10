Role: spec author
Commit: 31a7cc3
Verdict: needs a test

This pass carries out Decision 23 of `00-lead.md` (finding #8 of `31-auditor.md`, an architecture finding; not a repair round). My prompt carried no intended fix or hoped-for verdict; it named the auditor's repair a suggestion. I re-derived the wording from `RewriteBindingUtilities.BindsAsBefore` (the absolute check `replacedModel.GetConversion(replacedExpression).Exists == false`) and from running the inputs below. No production code, test, or rule page changed.

## Changed requirements

- **RH3004-013 — The fix is withheld where the lambda changes what the code binds to — clarified.** No ID added or removed.
  - **Normative text.** The list "Its members include … (CS0103) … (CS1662) … (CS1593, CS1661) … `object` (CS8917) or `int` (CS1660) … (CS0246)" is gone. The class stays stated once, by the compiler's result (no conversion for the lambda in the anonymous method's position). A new sentence says why it is not a list: whether an error takes the conversion away depends on the position. The examples now name their position: in a variable's initializer, CS0103 in the body, CS0246, and CS1660 leave no conversion; `object` as the target of an anonymous method without a natural type (one that returns `null`, CS8917) leaves none, while one with a natural type converts to `object` and is fixed. One sentence states the other side: in an argument, a cast operand, or the value of `+=`, the same body error keeps the conversion, the lambda keeps the error, and the fix is offered, as for CS9342.
  - **`Why:`.** "it has bound the lambda to no type in its position" is replaced by "the code around it has nothing to bind the lambda with", and the list sentence now adds that the same error takes the conversion away in one position and leaves it in another.
  - **Examples.** The CS0103 block's lead-in now says "here in variable initializers". A new before/after block follows it, "In an argument, the same error leaves the conversion in place": `N(delegate () { Foo(); })` with `void N(Action a)`, fixed to the block-body lambda, CS0103 before and after. The CS0246/CS1660 lead-in now reads "The fix is withheld too in variable initializers where the target type does not bind, or is not a delegate type:" (the block is unchanged).
- **Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`.** Status stays `Accepted`.
  - Entry 9: both explanations name the position (variable initializers). The CS8917 line now gives its cause: `e` returns `null`, so it has no natural type that would convert to `object`, and `object e = delegate (int value) { return value; };` is fixed as before. The closing paragraph gains the position sentence: the argument and `+=` with a body error are fixed as before, and the cast operand gets the pair of entry 1.
  - Decision paragraph: the error list is replaced by the position statement, and the class is stated by the compiler's result.
  - No visible output is newly listed: the argument and `+=` results are main's (checked below), and the cast operand is entry 1's change applied to code with an error.
- **Rule page.** Unchanged (job 4: a corner case of code that does not compile).

## Examples for the tests

**Needs a test**, in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, tagged `[Requirement("RH3004-013")]`:

1. **New test**, for RH3004-013's new block "In an argument, the same error leaves the conversion in place". Suggested name: `SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix`. Input is the block verbatim with `{|CS0103:Foo|}` marked; expected is the fixed block with `{|CS0103:Foo|}` marked (iterative and Fix All, so the fixed and batch states need `MarkupMode.Allow`, as the CS9342 test beside it does). It pins main's unchanged output, so it passes on main and on the head.
2. **Correct three test comments** that say "converts/convert to no type". The compiler gives no conversion. The converted type can still be the delegate type.
   - Line 1060, `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix`: "so the anonymous methods convert to no type" becomes, for example, "so the compiler reports no conversion for the anonymous methods in these variable initializers".
   - Line 1138, the CS0246 comment, and line 1161, the CS1660 comment: same correction ("so the compiler reports no conversion for the anonymous method").

   The auditor named only line 1060. Lines 1138 and 1161 carry the same wrong wording, so I name them too.
3. The existing tests pinned by RH3004-013's blocks are unchanged: no existing example block changed its code.

## Examples checked

Fixtures are under `/tmp/sa32`, one file per position. Each was run with `scripts/apply-fix.sh RH3004` (LF and CRLF) on the head and with `scripts/compile-fixture.sh`.

- **New argument block** (`arg`): fixed on the head to exactly the "after" block shown. On a temporary worktree at 2e9d7af (since removed) it gave the same fix, so the output is main's. The before and after (`argafter`) are each parsed only, with one CS0103 (`Foo`) each, by design.
- **Cast operand** (`cast`): fixed on the head to `(Action)(() => { Foo(); })` with the block laid out under the parameter list. On 2e9d7af no fix was offered (RH3004-005's withholding, which entry 1 changes). One CS0103.
- **`+=` value** (`addassign`): fixed on the head and on 2e9d7af. One CS0103.
- **Variable initializer** (`init`) and **`return`** (`ret`) with a body error: no-fix-offered on the head. One CS0103 each.
- **CS8917** (`obj`, `object e = delegate (int value) { return null; };`): no-fix-offered. It gives exactly CS8917.
- **Natural type** (`objnat`, `return value;`): fixed to `object e = (int value) => value;`, and it compiles.
- The CS0103 variable-initializer block and the CS0246/CS1660 block are unchanged in code, as checked in `27-spec-author.md` and `21-spec-author.md`.
- `scripts/test.sh --project architecture` was not run, because no requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._ Decision 23 settles it as text only. The behavior named is the code's and, for the argument and `+=`, main's.

## Internal choices

- **Dropped CS1662, CS1593, and CS1661 from the spec's text** instead of tying each one to a position. The variable-initializer examples (CS0103, CS0246, CS1660, CS8917) illustrate the class, and change-doc entry 9 still lists CS1662 and CS1593 as variable-initializer lines. The alternative was more examples, which is the list the finding says to avoid.
- **Stated CS8917 only in prose, not as a new line in the CS0246/CS1660 example block.** That block is used verbatim by an existing test, so adding a line would grow the test change. The alternative was an example line plus a test update.
- **Named the cast and `+=` positions in the "elsewhere" sentence, but gave only the argument an example block and a test,** as Decision 23 asks.

## Follow-up candidates

_None._
