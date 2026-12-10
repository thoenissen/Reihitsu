Role: spec author
Commit: b398918
Verdict: needs a test

This pass carries out Decision 20 of `00-lead.md`, for finding #5 of `26-auditor.md`. It is repair round 2. The prompt pointed at the auditor's suggested change, which it called a suggestion. I took the wording from `RewriteBindingUtilities.BindsAsBefore` itself, not from the suggestion. The prompt carried no suspected cause or hoped-for verdict beyond Decision 20.

## Changed requirements

- **RH3004-013 — The fix is withheld where the lambda changes what the code binds to — clarified.** No ID was added or removed.
  - **Normative sentence.** The sentence after the CS9342 case used to list two target-type conditions (CS0246, CS1660). It now states the class by its cause, as the shared check decides it (`replacedModel.GetConversion(replacedExpression).Exists == false`):
    - where the compiler reports no conversion for the lambda in the anonymous method's position, as it reports none for the anonymous method there, the fix is withheld, whatever error takes the conversion away;
    - the class is left to correction by hand.
  - **Members, given as examples only.** The sentence says "they are examples of the class, not its definition". The members are:
    - a body error (CS0103);
    - a returned value that does not convert to the return type (CS1662);
    - a parameter list that does not match (CS1593, CS1661);
    - no delegate type from the target: `object` (CS8917) or `int` (CS1660);
    - a target type that does not bind (CS0246).
  - **Why the condition reads the lambda's conversion.** That is the check's input. A lambda that loses a conversion the anonymous method had is already covered by the first sentence's "a compile error it did not have".
  - **`Why:`.** The sentence "once the type binds, the fix is offered" is replaced. The new text says:
    - with no conversion, whether the code binds as before cannot be read from the compiler's result;
    - the condition is that result, not the error behind it, and a list of errors would miss members;
    - withholding costs only code that does not compile;
    - once the error is corrected, the fix is offered.
  - **New example, before the CS0246/CS1660 block.** The new block is "Code where the compiler reports no conversion for the anonymous method, here because its body calls methods that are not declared". It holds `Func<int, int> a = delegate (int value) { return Increment(value); };` (expression-body path) and `Action<int> b = delegate (int value) { Log(value); };` (block-body path), with `using System;`. Both are reported and no fix is offered. The other side is stated too: with the methods declared, both get the fix.
  - **Existing block.** It is unchanged, and now starts with "The same holds where the target type does not bind, or is not a delegate type:".
- **Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`.** Status stays `Accepted`.
  - **Entry 9.** Its new title is "An anonymous method the compiler reports no conversion for". It now leads with a block of five lines: body errors `a` and `b`, plus `c` (CS0029/CS1662), `d` (CS1593), and `e` (CS8917). Each block shows its before (fixed on 2e9d7af, same errors) and its after (no fix). The CS0246/CS1660 block follows as "The same holds…". The entry closes by saying the lines are examples of the class, stated in RH3004-013 by the compiler's result.
  - **Decision paragraph.** The sentence "The fix is withheld where the lambda changes what the code binds to" now names the class by the compiler's result, with its members as examples, in place of "target type does not bind, or is not a delegate type". The rejected alternative (a relative check in the shared owner, which would change RH3106) is kept.
  - **Unchanged.** The intro ("entries 6 to 9 on 2e9d7af") and the *Unchanged* reference to entry 9 for the rule page still hold. *What* never named the class.
- **Rule page.** Unchanged: this is a withheld fix in a corner case of code that does not compile (job 4).

**New output for the lead's PR listing.** Entry 9 now lists members a user meets while editing, the body error first. Decision 20 already classes them as a rare class of code that does not compile.

## Examples for the tests

**Needs a test** for RH3004-013's new block, "Code where the compiler reports no conversion for the anonymous method, here because its body calls methods that are not declared". The test implementer writes it in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, beside `SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix`, tagged `[Requirement("RH3004-013")]`:

- **Name:** `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix`.
- **Input:** the block verbatim, with `{|CS0103:Increment|}` and `{|CS0103:Log|}` marked.
- **Assertion:** `VerifyNoCodeFixIsOffered`, which covers both diagnostics.
- **Other side, optional:** a test of the same block with `Increment` and `Log` declared, verified to the fixed text below. It would document "with the methods declared, both get the fix". RH3004-003's tests already cover that shape in general.

```csharp
Func<int, int> a = (int value) => Increment(value);
Action<int> b = (int value) =>
                {
                    Log(value);
                };
```

The other members (CS1662, CS1593, CS8917) need no test of their own. They are examples of the same single condition, and the CS0246, CS1660, and body-error tests pin it on three different errors.

## Examples checked

All fixtures are under `/tmp/sa27`. Each was run with `scripts/apply-fix.sh RH3004` (LF and CRLF) and with `scripts/compile-fixture.sh`.

- **RH3004-013 new block** (`/tmp/sa27/body`):
  - At b398918: no-fix-offered for both endings.
  - Compiler: parsed only, by design. It gives exactly two CS0103 errors (`Increment`, `Log`).
- **RH3004-013 other side** (`/tmp/sa27/near2`, methods declared):
  - At b398918: fixed to the text above.
  - It compiles.
- **Change-doc entry 9, first block, after.** At b398918:
  - `/tmp/sa27/body`: no-fix-offered.
  - `/tmp/sa27/members` (`c`, `d`, `e`, one file each, each with only the `using` it needs): no-fix-offered.
  - Compiler errors: CS0029 + CS1662 (`c`), CS1593 (`d`), CS8917 (`e`).
- **Change-doc entry 9, first block, before.** On a temporary worktree at 2e9d7af, since removed:
  - every line was fixed to the text the entry shows;
  - `/tmp/sa27/after` holds those results, and they compile with the same errors: CS0103 ×2, CS0029, CS1662, CS1593, CS8917.
- **Change-doc entry 9, second block (CS0246/CS1660).** Unchanged, as checked in `21-spec-author.md`.
- `scripts/test.sh --project architecture` was not re-run. No requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._ Decision 20 settles the class as a rare class of code that does not compile, by Decision 18's reason.

## Internal choices

- **The condition is stated on the lambda's conversion ("as it reports none for the anonymous method there"), not on the anonymous method's conversion.** The check reads the replacement. The case where only the lambda loses the conversion belongs to the first sentence's "compile error it did not have". The alternative, phrasing it on the anonymous method as the auditor suggested, would state an input the check does not read.
- **Errors are named only as examples, with an explicit "not its definition".** This follows Decision 20 and spec-author job 6. The alternative was a complete list, which finding #5 showed misses members.
- **The change doc's entry 9 lists five lines of the new class beside the old two.** Each listed line was fixed on main and is not fixed now. The alternative, one representative line, would leave changed code-fix results unlisted.

## Follow-up candidates

_None._
