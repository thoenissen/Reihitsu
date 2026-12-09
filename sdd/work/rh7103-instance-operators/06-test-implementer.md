Role: test implementer
Commit: (this commit; parent 0704a75)
Verdict: tests written

Follow-up round for decision 6 in 00-lead.md. Worked from 00-lead.md, 04-test-implementer.md, 05-implementer.md, and RH7103-002 in `sdd/specs/analyzer/RH7103.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decision the lead recorded; the expectations below follow RH7103-002, whose interface example marks `static abstract T operator {|RH7103:+|}` after `void operator +=(int x);` as reported.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StaticExplicitOperatorImplementationAfterAnInstanceOneIsReported` (changed: markup added on the interface's `static abstract` `+`) | RH7103-002, RH7103-003 | `Verify(source)` | pass — two diagnostics: the interface's `+` and `C`'s explicit `+` |
| `StaticExplicitDecrementImplementationAfterAnInstanceExplicitIncrementImplementationIsReported` (changed: markup added on the interface's `static abstract` `--`) | RH7103-002, RH7103-003 | `Verify(source)` | pass — two diagnostics: the interface's `--` and `C`'s explicit `--` |

Rest of the class checked for the same omission: the only other interfaces are in `StaticAbstractOperatorAfterAnInstanceOperatorOfAnInterfaceIsReported` (already marked), `PublicStaticOperatorAfterAnInstanceExplicitOperatorImplementationIsNotReported` (interface holds only the instance `+=`, nothing to report), and `StaticOperatorAfterAnInterfaceInstanceOperatorWithADefaultBodyIsReported` (already marked). `Verify` asserts the exact diagnostic set, and the whole RH7103 filter passes on 0704a75 plus this change, so no other test in the class or in the other RH7103 classes misses an expected diagnostic.

## Scenarios (bug fix)
_N/A._ (behavior change)

## Not covered, and why
No new tests: the round only corrects expectations the spec already decides.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7103"
#   Passed!  - Failed: 0, Passed: 250, Total: 250
```
`scripts/format.sh` on the test file: formatted 0 of 1 file(s).

## Follow-up candidates
_None._
