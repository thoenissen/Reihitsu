Role: test implementer
Commit: base 1a5178d (tests and this handover are committed on top of it)
Verdict: tests written

Repair round 1, auditor finding #1 of `11-auditor.md`, as `00-lead.md` decision 11 routes it (#1559 only). My prompt named the change asked for (pin the label-colon decision through `SpacingPolicy`); that is decision 11 itself, so I worked from it and the spec. My prompt carried no suspected cause or hoped-for verdict. No production code was touched.

## thoenissen/Reihitsu#1559

### Tests
All in `tests/Reihitsu.Formatter.Test/Unit/HorizontalSpacing/SpacingPolicyTests.cs`, through `SpacingPolicy.GetDesiredSpacesAfter` (the class's `AssertDesiredSpaces` helper).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LabeledStatementColonInFrontOfEmptyStatementRequiresSingleSpace` (`L:;`) | FMT-SPACE-042, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 1 |
| `CaseLabelColonInFrontOfEmptyStatementRequiresSingleSpace` (`case 1:;`) | FMT-SPACE-042, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 1 |
| `PatternCaseLabelColonInFrontOfEmptyStatementRequiresSingleSpace` (`case int n when n>9:;`) | FMT-SPACE-042, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 1 |
| `DefaultLabelColonInFrontOfEmptyStatementRequiresSingleSpace` (`default:;`) | FMT-SPACE-042, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 1 |
| `LabeledStatementColonInFrontOfExpressionStatementRequiresSingleSpace` (`J:M();`) | FMT-SPACE-042 | `AssertDesiredSpaces` | Green: 1 |
| `LabeledStatementColonInFrontOfLabeledStatementRequiresSingleSpace` (`D:C:;`, outer colon) | FMT-SPACE-042 | `AssertDesiredSpaces` | Green: 1 |
| `EmptyStatementBehindNoLabelColonRequiresNoSpace` (`while(b);`) | FMT-SPACE-004, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 0 |
| `EmptyStatementBehindAnotherStatementRequiresNoSpace` (`M();;`) | FMT-SPACE-004, FMT-SPACE-002 | `AssertDesiredSpaces` | Green: 0 |

Both sides of the rule's condition: the first six are the "label's colon in front of its statement" side, each label kind and both statement kinds (empty and non-empty), with the four `;` cells pinning the order (label colon before no-space, FMT-SPACE-002). The last two are the other side: the `;` of an empty statement behind a token that is no label's colon stays with the no-space rule.

As the lead expected, all pass on the head: the rule already returns 1. They guard the structure the implementer builds next — once the rewriter takes the count from the policy, these tests are what pins the value it reads.

### Discrimination check
To show that the four `;` cells depend on the label rule standing ahead of the no-space rule, I temporarily added a data-driven test calling `NoSpaceSpacingRule.DesiredSpacesAfter` directly on the same four colon/`;` pairs. It returned 0 for all four, then I removed it (not committed). So if the label rule is moved behind the no-space rule, or removed, the policy returns 0 there and the four tests fail. I did not edit production code to watch them go red.

### Not covered, and why
- A switch label's colon in front of the next label (`case 1:case 2:`): FMT-SPACE-042 says that gap is not this rule's, but no requirement fixes the policy's value for it (the line-break phase gives the next label its own line, FMT-BREAK-034). I wrote no test for a value no requirement decides.
- A colon that ends no label (named argument, conditional operator): the policy gives 1 from FMT-SPACE-019 or FMT-SPACE-018, the same count as the label rule, so a policy-level test could not tell the two apart. The `while(b);` and `M();;` cells are the discriminating other side.
- Comments in the gap, line endings, idempotency: the policy is token-only and sees no trivia. The existing regression tests in `tests/Reihitsu.Formatter.Test/Regression/Spacing/LabelColonSpacingTests.cs` already pin the output, LF and CRLF, through the phase (coverage-first). They stay unchanged, because decision 11 changes no output.
- Coverage-first: `rg` for `SpacingPolicy` and label pairs in `tests/` found no existing policy-level test of a label's colon (this matches the auditor's finding), so none of the above was pinned.
- Failure classes: FC-003 is covered (both sides above). FC-015 is the finding itself; these tests pin the value of the one decision that remains. The rest have no surface here, because the change is structural and gives the same output.

## thoenissen/Reihitsu#1550
No change in this round. Decision 11 concerns #1559 only.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.HorizontalSpacing.SpacingPolicyTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --configuration Debug --project architecture
```
Results: SpacingPolicyTests `Passed: 19, Failed: 0`; architecture `Passed: 331, Failed: 0`. `scripts/format.sh` on the test file changed nothing.

## Follow-up candidates
_None._

Memory: I used no user memory. The snapshot held no notes.
