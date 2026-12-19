Role: test implementer
Commit: f99e942e51fceeeee5f875ba3b3f49fce7e5f200 (the commit that adds this handover)
Verdict: tests written

Repair round 1, auditor finding #1 (`10-auditor.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict. I took the expected value from FMT-BREAK-069, not from the finding's suggestion or from today's output.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Formatter.Test.Regression.LineBreaks.AttributeListInteriorTriviaPlacementTests.AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` (rewritten) | FMT-BREAK-069 | `AssertRuleResult(input, expected)` (LF and CRLF, second pass, phase stability) | green on head; red on base `17c411a` `src/` |

How I derived the expected output:
- FMT-BREAK-069 says that `int a` joins onto the line of the `]`. The trivia between the brackets stays between the same two tokens, and so does each line break a directive keeps there. So the output keeps `#if DEBUG`, the disabled text `        , B`, and `#endif` exactly as written. They are not re-indented, as in the spec's `O` example, where `    , Obsolete` stays put.
- The `]` column comes from FMT-BREAK-069's own `P` example: `void P([A // c⏎            ] int a)` puts `]` one column right of the `[`. Here `[` is at column 12 of `    void M3(`, so `]` is at column 13.
- The old assertion only checked that some trimmed line equals `] int a)` (FC-017). The new one pins the whole output, so it fails if the join drops or moves the directive, the disabled text, or `#endif`.

Watched red: I temporarily checked out base `17c411a`'s `src/`, then restored it. The test fails with `Formatter output mismatch under LF line endings`. Expected `] int a)`, actual `]⏎            int a)`. The trivia lines match in both, so the test fails only on the join that the change adds.

## Scenarios (bug fix)
_Not applicable: behavior change._

## Not covered, and why
- No new cells. The finding concerns how strong one existing test is. The other cells of `05-test-implementer.md` stand unchanged.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.AttributeListInteriorTriviaPlacementTests"
```
Result on head: 25 passed, 0 failed.

## Follow-up candidates
_None._
