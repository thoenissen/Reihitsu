Role: test implementer
Commit: af1c439
Verdict: #973: tests written; #1298, #1300, #1350, #1452: no change in this round

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the RH1003 spec on this branch (commits 69c7454 and af1c439) and from maintainer answers 3 (option B) and 4 (option A) and decisions 8 and 9 in `00-lead.md`. None comes from code. I checked the cells that the spec examples do not spell out (field initializer, `yield return`, parentheses, lambda, array initializer, `dynamic` as the last part) against `main` (af11578) with the run's harness. `main` reports all six, so answer 3B ("keeps `main`'s output") decides them.

## thoenissen/Reihitsu#973

### Tests

File: `tests/Reihitsu.Analyzer.Test/Performance/RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzerTests.cs`. Helper for every test: `Verify` on `AnalyzerTestsBase<RH1003…Analyzer>`, with positional markup (exact span and count).

"Fails now" means the test fails on af1c439 only on the diagnostic count or span. No actual diagnostic is a `CS####`, so the `dynamic` fixtures compile.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecExampleOfDynamicChainConvertedToStringIsReported` | RH1003-001, RH1003-003, RH1003-004 | `Verify` | fails: expected 6, actual 2 (only the sub-chains `"a" + name + "b"` of `t` and `u`) |
| `VerifySpecExampleOfDynamicChainNotConvertedToStringIsNotReported` | RH1003-001 | `Verify` | passes (FC-003: the side where the own type is not `string` and the converted type is not `string`; this includes the explicit cast, decision 9) |
| `VerifyStringSubChainOfDynamicChainUsedAsStringIsReportedOnce` | RH1003-003, RH1003-004 | `Verify` | fails: span ends at column 36 (the sub-chain) instead of 46 (the whole chain) (decision 8) |
| `VerifyDynamicChainConvertedToStringIsReportedInEveryParent` | RH1003-001 | `Verify` | fails: expected 6, actual 0 (FC-027 parent axis) |
| `VerifyTwoPartDynamicConcatenationConvertedToStringIsIgnored` | RH1003-001 | `Verify` | passes (FC-003: the two-part side under the new head condition) |
| `VerifySpecExampleOfIntegerAdditionInDynamicChainIsOnePart` | RH1003-005, RH1003-001 | `Verify` | fails: expected 1 (`z`), actual 0; `w` is unreported as expected (answer 4) |

Both sides of the head condition (auditor finding #1):
- Own type `string`, whatever the conversion: already pinned by `VerifySpecExampleOfChainConvertedToObjectIsReported` and `VerifyChainConvertedToOtherTypeIsReportedInEveryParent`, which are unchanged.
- Own type not `string` and converted to `string`: reported. The new tests are the spec example, every parent, and the RH1003-003 single report.
- Own type not `string` and not converted to `string` (`dynamic`, `object`, explicit cast): not reported. The new spec example covers it.
- The three-part boundary under the new condition: two-part `dynamic` chains are not reported.

### Existing tests whose output the change touches

The spec diff changes the outputs only for `dynamic` chains. `rg -n dynamic` over the RH1003 test file found no existing test with a `dynamic` chain, and `tests/Reihitsu.Analyzer.Test/Shared/GeneratedCodeTests.cs` has none either. So no existing test is changed or left with a changed output.

### Not covered, and why

- A user type with an implicit conversion to `string` as the chain head: the auditor's hint and decision 4 rule it rare, so it gets no test.
- A `dynamic` chain passed to a `string` parameter: the call is bound dynamically, so the argument is converted to `dynamic`. The spec example's `object`/`dynamic` side already covers that branch of the head condition.
- Line endings and trivia (FC-004/005/019–021): the analyzer rewrites nothing and its spans do not depend on line endings.
- Code fix, formatter, and unsupported-shape classes: RH1003 has `Code fix: None` and `VerifyNoCodeFixIsOffered` stays; it has no formatter counterpart.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1003"` (on af1c439: 23 passed, 4 failed, the four marked "fails now" above).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1298

No change in this round.

## thoenissen/Reihitsu#1300

No change in this round.

## thoenissen/Reihitsu#1350

No change in this round.

## thoenissen/Reihitsu#1452

No change in this round.
