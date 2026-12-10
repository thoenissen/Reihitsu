Role: implementer
Commit: 27b891c (base); production change in 5a6f183
Verdict: blocked

This is the architecture route for auditor finding #4. It follows `00-lead.md` Decisions 15–17 and RH3004-013 as `18-spec-author.md` (62b5fee) wrote it. The tests are those of `19-test-implementer.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond Decision 15, which names the owner to use.

The run was interrupted once by an API rate limit. It started again from a clean tree at 27b891c.

**Why the verdict is blocked: Decision 15's stop condition holds.** One test of the analyzer project fails: `RuleDocumentationExampleTests.EveryNonOptedOutDocumentPassesVerification`. Under the shared check, the RH3004 rule page's own example no longer gets a fix. That is an existing RH3004 expected output turning into no fix, so I stopped and am reporting it, as Decision 15 asks. All 280 RH3004 tests pass.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | Removed `IsOperandOfUserDefinedOperatorAsync` (the walk through SHARED-DIAG-005 wrappers plus the user-defined-operator read). Added `BindsAsBeforeWithLambdaAsync`. It builds the replacement the fix writes (`CreateReplacementExpression` over `CreateLambdaExpression(…, null)`, so the RH3004-012 pair is included where the fix adds it). It then returns `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType`, following the spec author's internal choice "would convert to another type". Without a semantic model it returns `false` and the fix is withheld. `RegisterCodeFixesCoreAsync` calls it in place of the old check. Fix All already registers each fix again on the code the earlier fixes produce (`DocumentOrderFixAllProvider`, SHARED-FIX-002), so nothing changed there. | RH3004-013; RH3004-012 user-defined clause removed |
| same | Rewrote the XML summary and returns of the new method. The summaries of the remaining methods describe unchanged code. | FC-031 |

## Policy owners
- `rg -n "BindsAsBefore|UserDefinedOperator|GetOutermostTransparentWrapper" src --type cs`. It found these owners:
  - `RewriteBindingUtilities.BindsAsBefore` and `BindsAsBeforeWithSameConvertedType` (Reihitsu.Core). Used by the RH3106 analyzer at lines 73 and 86, by the RH3106 fix at line 63, and now by the RH3004 fix.
  - `ValueTransparencyUtilities.GetOutermostTransparentWrapper`. RH1001 still uses it; RH3004 no longer does.
- No other user-defined-operator check remains in RH3004.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 105 insertions(+), 19 deletions(-). That was measured before this change, at 27b891c.
- This change on its own: 1 file changed, 15 insertions(+), 23 deletions(-).
- No new type.

## Deleted special cases
- Replaced by the cause check, as RH3004-013 and Decision 15 require:
  - `IsOperandOfUserDefinedOperatorAsync` with its wrapper walk.
  - Its `UserDefinedOperator` symbol and candidate test.
  - Its "no semantic model on a binary operand withholds" branch.

## Tests run
- Before, at 27b891c in a separate worktree (Debug), `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: `Failed: 17, Passed: 263, Total: 280`. This matches `19-test-implementer.md`.
- After, the same command: `Passed! - Failed: 0, Passed: 280, Total: 280`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Failed! - Failed: 1, Passed: 14416, Total: 14417`. The failing test is `RuleDocumentationExampleTests.EveryNonOptedOutDocumentPassesVerification`:
  ```
  RH3004 (documentation/rules/RH3004.md) [CodeFixDoesNotConverge]: Code fix threw: InvalidOperationException: No code fix action was registered for the diagnostic.
  ```
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282`.

## Disputed tests or scope

**This is escalation 9 under Decision 15. The shared check withholds the fix for the rule page's example.**

- **Input.** The page's example is the bare top-level statement below. `RuleDocumentationExampleVerifier` compiles it as a console application with no `using System;`, so `Func<,>` does not resolve.
  ```csharp
  Func<int, int> increment = delegate(int value) { return value + 1; };
  ```
- **Main.** The fix is offered and writes:
  ```csharp
  Func<int, int> increment = (int value) => value + 1;
  ```
- **Now.** The diagnostic is reported and no fix is offered.
- **Established with a throwaway probe test in `Reihitsu.Core.Test`, deleted afterwards and never committed:**
  - The anonymous method and the lambda both have `NoConversion` to the unresolved `Func<int, int>`.
  - The operation trees of the original and the replacement are identical in their error counts.
  - `BindsAsBefore` returns `false`. The reason is its absolute check `replacedModel.GetConversion(replacedExpression).Exists == false` (`src/Reihitsu.Core/RewriteBindingUtilities.cs`, first `if` after the speculative model). That check does not compare with the original. Its contract says "the replacement converts to a type in its position".
- **Input class.** An anonymous method whose target type does not bind: a missing `using`, a missing reference, a type still being typed. The code does not compile with the anonymous method either, and the lambda leaves the same error.
- **What RH3004-013 says.** "Code that already has an error there with the anonymous method … gains no error where the lambda leaves the same candidates and the same error, and the fix is offered."
- **Conclusion.** The spec offers the fix here. The shared owner, as written, withholds it.
- **Options, for the lead:**
  - **(a) Change the shared owner.** It would reject only a replacement that *loses* a conversion the original had:
    ```csharp
    (replacedModel.GetConversion(replacedExpression, cancellationToken).Exists == false && semanticModel.GetConversion(expression, cancellationToken).Exists)
    ```
    I applied this temporarily and reverted it; it is not committed. With it, these passed:
    - `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3106|FullyQualifiedName~RH3004|FullyQualifiedName~RuleDocumentationExampleTests"`: `Passed: 514, Failed: 0`.
    - `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~RewriteBindingUtilities"`: `Passed: 28, Failed: 0`.

    The whole analyzer project was not run with it. The cost is scope: it is a shared helper with other consumers. The RH3106 analyzer (lines 73 and 86) and the RH3106 fix (line 63) would also accept a replacement where neither side converts. That changes RH3106 reporting and fixing on code that does not compile. No test pins that today, and RH3106-002 does not state it. The `BindsAsBefore` XML summary and the SHARED owner wording would need to follow. That is the spec author's and test implementer's work.
  - **(b) Accept withholding for this class.** It is code that does not compile, which is rare in a build. The rule page example would then need `using System;`, which is the spec author's file. The RH3004-013 sentence on pre-existing errors would also need to be narrowed to "the same candidates", because today it covers this input.
  - **(c) A private RH3004 copy** of the relative conversion check. Rejected: it is a second owner of one policy (FC-015).

  I did not choose between them. The production change committed here is the RH3004 side only, and it is the same under (a) and (b).

## Architecture findings
_None new._ The `BindsAsBefore` conversion check is the decision above. It is shared by RH3106 (analyzer and fix) and RH3004 (fix). The input is the rule page example.

## Follow-up candidates
_None._
