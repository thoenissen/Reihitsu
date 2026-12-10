Role: test implementer
Commit: 0fc9a0b
Verdict: tests written

This is repair round 2. It carries out the test-implementer part of Decisions 20 and 21 in `00-lead.md`, for findings #5 and #7 of `26-auditor.md`, as `27-spec-author.md` names it. The prompt carried no suspected cause or hoped-for verdict. No production code was touched.

## Tests

All tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, placed just before `SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix` | RH3004-013 (FC-003, refused side) | `VerifyNoCodeFixIsOffered`, with `{\|CS0103:Increment\|}` and `{\|CS0103:Log\|}` marked | pass (passes on head; fails at 2e9d7af, see below) |
| `AnonymousMethodWhoseBodyCallsDeclaredMethodsKeepsTheFix` | RH3004-013 (FC-003, other side: "With the methods declared, both get the fix") | `Verify` (iterative and Fix All, exact text) | pass (passes on head and at 2e9d7af) |

- **Inputs.** The first test uses the RH3004-013 block verbatim. The second uses the same block with `int Increment(int value) => value + 1;` and `void Log(int value) { }` declared. Its expected text is the one `27-spec-author.md` gives: the expression body `(int value) => Increment(value)`, and the block body aligned under the parameter list.
- **Failing for the right reason.** In a throwaway worktree at 2e9d7af (since removed), I put both tests into `RH3004UseLambdaSyntaxModifierTests` and ran them with `NuGetAudit=false`, because the base no longer restores under the audit (NU1903, System.Text.Json):
  - The body-error test failed with "No code fix may be offered for the diagnostic at [71..79)", so main offered the fix.
  - The other-side test passed.
- **Class summary (finding #7).** It now says what the class holds:
  - the pair of parentheses around the lambda of a cast, binary, or null-forgiving operand, and the trivia around it;
  - the cases where the fix is withheld because the lambda would change what the code binds to: an operand, an argument, an indexer argument, or a collection-initializer element whose binding changes; an anonymous method the compiler reports no conversion for; and Fix All over several anonymous methods of one call.
- **Formatting and run.** `scripts/format.sh` changed nothing. The whole class passes on head: 60 tests.

## Scenarios (bug fix)

_Not applicable_: behavior-change lane, repair round.

## Not covered, and why

- **CS1662, CS1593, CS1661, CS8917 members.** As `27-spec-author.md` says, these are examples of the same single condition (`RewriteBindingUtilities.BindsAsBefore`: `GetConversion(replacement).Exists == false`). That condition is now pinned on three different errors: CS0246, CS1660, and CS0103. The spec lists them only as examples, not as the definition.
- **CRLF, comment or directive in the gap, formatter parity.** No layout, trivia, or formatter code changed in this round; the change is spec text and tests only.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnonymousMethodWhoseBody"
```

## Follow-up candidates

_None._
