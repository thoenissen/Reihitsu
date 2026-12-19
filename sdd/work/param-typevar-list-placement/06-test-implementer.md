Role: test implementer
Commit: <see git log: "Correct disputed tests for param-typevar-list-placement [skip ci]">
Verdict: #1557: tests written (11 disputed tests corrected as decision 17 states); #1131: nothing to test

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer statements quoted as background agree with answers 1A–4A in `00-lead.md`. Each corrected value comes from the requirements below, not from the implementer's output.

## thoenissen/Reihitsu#1557

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AttributedAccessorListInsideJoinTests`: LineBreakBehindAParamListOfTheSetterLaysTheListOut, LineBreakBetweenTwoParamListsOfTheSetterLaysTheListOut, LineBreakBehindTwoParamListsOfTheSetterLaysTheListOut, LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut, LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer, LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut, LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut, LineBreakBehindATypevarListOfTheSetterLaysTheListOut, LineBreakBehindAParamListOfTheGetterLaysTheListOut | FMT-BREAK-024, FMT-BREAK-027 (and FMT-BREAK-032 on the two-list tests), tags unchanged | AssertRuleResult | passes |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyParamListOfAClassStaysWhereItStandsAfterTheFix` (LF, CRLF) | FMT-BREAK-027, tag unchanged; FC-030, FC-032 | VerifyEachCodeFixWithEndOfLine | passes |
| `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.VerifyParamListOfAMethodStaysWhereItStandsAfterTheFix` (LF, CRLF) | FMT-BREAK-027, tag unchanged; FC-030, FC-032 | VerifyEachCodeFixWithEndOfLine | passes |

What changed:

- **Formatter, 9 tests, 11 lines.** The line behind the first accessor list — the accessor (`set;`, `init;`, `get;`) and, in the two-list tests, `[param: B]` — was expected one column left of the list (7 spaces of indentation in the member's accessor list instead of 8). Corrected to the accessor's indentation, the list's column: FMT-BREAK-024's example (`[param: A]⏎set;`, `[param: A]⏎[param: B]⏎set;`) and FMT-BREAK-032's example place an accessor's lists and the accessor at one indentation, and the unchanged indentation requirements give every accessor and its lists the accessor's indentation; `get;` and the first list in the same tests already stood there. `grep -nE '^ {39}[^ ]'` on the file found exactly these 11 lines and none remain. No placement, split, or merge expectation changed.
- **Analyzer, 2 tests.** Each marks two diagnostics (`D`/`E`, `M`/`N`), so `VerifyCodeFixWithEndOfLine`'s last step (one fix application on the plain source, which fixes the first diagnostic only) cannot reach the expected text. Switched to `VerifyEachCodeFixWithEndOfLine`, the base helper for a source that marks several diagnostics: it runs the markup verification and applies the fix once per diagnostic, checking the line ending of each step. The expected texts are unchanged; they are change doc `sdd/changes/2026-12/param-typevar-lists-on-declarations.md` section 5's output.

### Scenarios (bug fix)

_N/A_ (behavior change).

### Not covered, and why

Nothing new: this round corrects expected values and one helper choice; the matrix and its *Not covered* list are those of `04-test-implementer.md`.

### Commands

```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ParamAndTypevarListOnOtherOwnerPlacementTests|FullyQualifiedName~AttributedAccessorListInsideJoinTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~AccessorAttributeMergeCommaTests|FullyQualifiedName~NoElasticPhaseOutputTests|FullyQualifiedName~AttributeListStructuralTransformTests"
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5523|FullyQualifiedName~RH5524|FullyQualifiedName~RH5529|FullyQualifiedName~RH5513|FullyQualifiedName~RH5514|FullyQualifiedName~RH5505|FullyQualifiedName~RH5506|FullyQualifiedName~RH5530|FullyQualifiedName~RH5531|FullyQualifiedName~AfterTheFix"
```

Results on the implementer's code (e1918f6 + this commit), Debug build, 0 errors:
- `AttributedAccessorListInsideJoinTests`: 16 passed, 0 failed.
- The two analyzer tests: 4 passed, 0 failed.
- Formatter filter above: 172 passed, 0 failed.
- Analyzer filter above: 503 passed, 0 failed.

`scripts/format.sh` on the 3 changed test files: 0 of 3 changed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1131

Nothing to test: the issue changes only `Uses` references.
