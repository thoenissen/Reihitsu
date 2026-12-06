Role: test implementer
Commit: ce84952
Verdict: tests written

The prompt carried the lead's decision 5 (`00-lead.md`). That decision rests on the unchanged requirement SHARED-BODY-003, so I followed it. The expected values come from SHARED-BODY-003 (`sdd/specs/shared/expression-body-conversion.md`), not from the fix's current output.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixKeepsTheCheckedOfTheOperatorHeadAsWritten` (**corrected**; was `VerifyFixSpacesTheCheckedOfTheOperatorHead`, tagged FMT-SPACE-032) | SHARED-BODY-003; FC-003 (the fix side of FMT-SPACE-032's boundary: formatting the document spaces the head, the fix does not) | `Verify` on `BatchCodeFixTestsBase` | pass |
| `RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixKeepsTheCheckedInFrontOfATupleTypeAsWritten` (**corrected**; was `VerifyFixSpacesTheCheckedInFrontOfATupleType`, tagged FMT-SPACE-032) | SHARED-BODY-003; FC-003 | `Verify` on `BatchCodeFixTestsBase` | pass |

Both tests still convert the body to a block. The fixed source now keeps the head as written: `operator checked+(C a, C b)` and `explicit operator checked(int, int)(C c)`. The summaries state why. The FMT-SPACE-032 tag is gone from both tests, and the requirement is still covered by the tagged formatter tests in `CheckedOperatorSpacingTests` and `DeclarationHeadKeywordJoinTests`. `EveryRequirementOfAnEnforcedSpecIsCovered` passes.

Correct, not remove. Existing SHARED-BODY-003 tests already pin "the head stays as written" in general, for example `VerifyFixKeepsALineBreakBetweenTheReturnTypeAndTheOperatorKeywordAsWritten`. But none pins a gap that FMT-SPACE-032 now changes when the document is formatted. These two tests are the only check that the fix does not pick up the new rule for the signature, which is the other side of the rule's boundary (`coverage-first.md`: the value was not pinned).

## Not covered, and why

- RH5110's `VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter` is unchanged. That fix formats the declaration through the formatter, and the implementer reports it green.
- The change doc's RH3205/RH3206 bullets are the spec author's. A spec author was working on them in parallel, and I did not touch or stage them.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests"
scripts/test.sh --project architecture
```

Results at ce84952 plus this change, in Debug: the analyzer filter has 55 passed and 0 failed; architecture has 282 passed and 0 failed.

## Follow-up candidates

_None._
