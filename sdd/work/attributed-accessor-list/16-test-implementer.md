Role: test implementer
Commit: 8383c42
Verdict: #1552: tests written (none needed); #2059: tests written

This is the architecture repair for decision 15 of `00-lead.md` (finding #3 of `14-auditor.md`). Expected values come from the change doc's subsection *Formatter — a line break the phase joins inside the list* (`U`, `V`) and FMT-BREAK-024's second bullet ("counts also where the phase removes it afterwards"; the list is laid out). For the other members of the class, the expected layout follows the requirement. The `param:`/`typevar:` list's position inside the laid-out list follows the pattern the change doc shows for `U` (list in front of its accessor, on the accessor's line). FMT-BREAK-027 leaves that position unspecified, and decision 15 fixes it as main's output (rare shape, lead's decision). No value was taken from a patched build. Production code is unchanged in this repair (FC-035 does not apply).

## thoenissen/Reihitsu#1552

### Tests
_None._ Row 15 does not touch the initializer bullet or #1552's cells. `P5` below has an initializer, and it passes.

### Not covered, and why
Nothing new to cover.

### Commands
_None new._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Tests
All tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributedAccessorListInsideJoinTests.cs` (`AALIJ`). Each uses `AssertRuleResult`: exact output, LF and CRLF, second pass, phase stability. The class summary now also names the line break removed after the judging point.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AALIJ.LineBreakBehindAParamListOfTheSetterLaysTheListOut` (`U`, the auditor's `P1`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBetweenTwoParamListsTheSetterMergesLaysTheListOut` (`V`, merge across the line break, `M1`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindTwoParamListsTheSetterMergesLaysTheListOut` (`[param: A] [param: B]⏎set;`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut` (`P2`, `[A] get; [param: A]⏎set;`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer` (`P5`, `= 1;`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut` (indexer, FC-016 sibling) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut` (`init`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindATypevarListOfTheSetterLaysTheListOut` (`[typevar: A]⏎set;`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.LineBreakBehindAParamListOfTheGetterLaysTheListOut` (`[param: A]⏎get;`) | FMT-BREAK-024 | AssertRuleResult | passes |
| `AALIJ.ParamListOfTheSetterOnTheLineKeepsTheListOnItsLine` (other side, FC-003: `int U { get; [param: A] set; }` stays on its line) | FMT-BREAK-024 | AssertRuleResult | passes |

No test fails on 8383c42: the filter passed 16 of 16 (the 6 earlier tests plus these 10). These tests pin main's output, which decision 15 keeps, so there is no failing state to watch on this branch or on main. The auditor's report (14, #3) already records this output as identical on HEAD and main.

Existing tests whose output the change doc changes: none. Row 15 changes no output. `rg` over `tests/` for `get; [param:` and for a line ending in a `param:`/`typevar:` list found only lists already laid out in the input (`NoElasticPhaseOutputTests`, `AccessorAttributeMergeCommaTests`) and parameter lists. None of these pins the line break inside a list written on one line, and none is touched.

### Not covered, and why
- **Behind a merged list `[param: A, B]⏎set;`**: this is one list with two attributes behind the line break, the same gap as `U`. `[param: A] [param: B]⏎set;` covers the merge.
- **One-line merge `int V { get; [param: A] [param: B] set; }` → `{ get; [param: A, B] set; }`**: already pinned by `NoElasticPhaseOutputTests` (`RequirementExample`, `AssertRuleResult`, FMT-PIPE-034).
- **`[method: A]⏎set;`**: same kept gap as `S` (`LineBreakBetweenTheAccessorAttributeListAndItsAccessorLaysTheListOut`). The attribute target does not change whether the line break is kept.
- **Analyzer (RH5530) parity on `U`/`V`**: row 15 changes no code and no analyzer behavior. The spec author reports no RH5530 diagnostic on `U` or `V` (15-spec-author.md).
- **Comment or directive in the gap**: a comment keeps the line break, which is already the kept side; row 15 adds no condition.
- **CRLF**: every test runs it through `AssertRuleResult`.

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributedAccessorListInsideJoinTests"
```

### Follow-up candidates
_None._

## Whole run
- My prompt carried no intended fix or hoped-for verdict beyond decision 15 as recorded.
- I ran `scripts/format.sh` on the test file: 0 of 1 files changed. The test run is in the timing log (16 passed).
- No production code touched.
