Role: test implementer
Commit: 6d82069
Verdict: #1829: tests written; #2102: tests written

This round carries out decisions 6, 7, and 8 of `00-lead.md` on the seven disputed test cases of `06-implementer.md` (rows 1 to 5, rows 4 and 5 under LF and CRLF). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the specs as they stand at 656414f (`git diff origin/main -- sdd/specs`, FMT-BREAK-056 example amended in 07ffb3b), the amended change doc `sdd/changes/2026-12/declaration-head-joins.md`, and the unchanged SHARED-BODY-003. None came from a patched copy of the code (FC-035). The RH3202 expected output is the change doc's last *Code-fix results* example. The RH3205 expected output is the as-written result named in `07-spec-author.md`, *Examples for the tests*. Both issues share one test set, so the section for thoenissen/Reihitsu#2102 points to the section for thoenissen/Reihitsu#1829.

## thoenissen/Reihitsu#1829

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ContinuationJoinTests.GapsOutsideTheListKeepTheirLineBreak`: row "Between the loop variable's type and its name" removed, and the summary no longer names the `foreach` gap (decision 6) | FMT-BREAK-041 | AssertLineBreakIsKept | Passes (remaining rows) |
| `QueryClauseKeywordJoinTests.GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak`: row "Between a range variable's type and its name" removed, and the summary no longer names that gap (decision 6) | FMT-BREAK-048 | AssertLineBreakIsKept | Passes (remaining rows) |
| `DeclarationTypeNameJoinTests.SpecExampleEveryDeclarationKindJoinsItsTypeAndName`: the blank line in front of `int Local()` is removed from the expected output, mirroring the amended FMT-BREAK-056 example (decision 7) | FMT-BREAK-056 | AssertRuleResult | Passes |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixKeepsALineBreakBehindTheReturnTypeAndANullableReturnTypeAgainstTheNameAsWritten` (renamed from `VerifyFixJoinsTheReturnTypeAndTheNameAndSpacesANullableReturnType`). The fixed source keeps `public int⏎        Get()` and `public int?Find()` and replaces only the body. The `FMT-BREAK-056` and `FMT-SPACE-021` tags were dropped because the fix does not apply them (decision 8). LF and CRLF. | SHARED-BODY-003 | Verify (two diagnostics, Fix All) | Passes |
| `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixKeepsALineBreakBetweenTheReturnTypeAndTheOperatorKeywordAsWritten` (renamed from `VerifyFixJoinsTheReturnTypeAndTheOperatorKeyword`). The fixed source keeps `public static C⏎        operator +(C a, C b)`. The `FMT-BREAK-056` tag was dropped (decision 8). LF and CRLF. | SHARED-BODY-003 | VerifyCodeFixWithEndOfLine | Passes |

The two removed rows were not replaced. The joined output on their side is already pinned:
- `foreach (var⏎y in …)` by `ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin`, `DeclarationTypeNameJoinTests.ForEachVariantsJoinTheirLoopVariable`, and the spec-example test.
- `from int⏎w` by `SpecExampleEveryDeclarationKindJoinsItsTypeAndName` (a `from` clause) and `TypedRangeVariableOfAJoinClauseJoinsItsName` (a `join` clause).

### Scenarios (bug fix)

_N/A._ Behavior change.

### Not covered, and why

- **RH5417 change-doc example**: `07-spec-author.md` offers it as a seed "if one is wanted". Decisions 6 to 8 do not ask for it, so this round adds no test.
- **RH3206, RH3208, RH3209, RH3210, RH5113, RH5111 claims in the narrowed change doc** ("result unchanged"): this run wrote no test asserting a joined head for these fixes. Their existing tests assert the as-written head and pass unchanged. RH5111 is pinned by `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests`, as `05-test-implementer.md` notes.
- Everything else is unchanged from `05-test-implementer.md`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2102

### Tests

Shared with thoenissen/Reihitsu#1829. The removed `foreach (var⏎y in a)` row (decision 6) is this issue's case. Its joined output is pinned by the tests named above.

### Scenarios (bug fix)

_N/A._

### Not covered, and why

Shared with thoenissen/Reihitsu#1829.

### Follow-up candidates

_None._

## Whole run

### Commands

```shell
scripts/test.sh --project formatter
scripts/test.sh --project analyzer
scripts/test.sh --project architecture
```

Results on 6d82069 (Release, the production change 046efd9 included):
- `--project formatter`: Failed 0, Passed 8734. The implementer measured 3 failures and 8733 passes. Now 3 more tests pass and 2 data rows are gone.
- `--project analyzer`: Failed 0, Passed 13901. The implementer measured 4 failures and 13897 passes.
- `--project architecture`: Passed 282. Requirement coverage still holds after the dropped tags.

`scripts/format.sh` on the five changed test files changed nothing.

### Follow-up candidates

_None._
