Role: test implementer
Commit: f6c986a142732651d738f000a47f22a48820890e — the tree the tests were written on; they are in the commit of this handover
Verdict: tests written

Repair round 1, finding 1 of `08-auditor.md`, by answer 5A. Four new tests, all red until the repair; the other 158 tests of the filter below pass.

## Tests

`A28` is `tests/Reihitsu.Analyzer.Test/Formatting/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests.cs`, `A21` is `RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests.cs` next to it. Each source ends directly behind the colon, and the compiler diagnostics are turned off.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A28.`SpecExampleASpacedColonAtTheEndOfTheFileIsNotReported` | RH6028-002; FC-003 | `Verify` | Fails: `where T :` is reported |
| A28.`SpecExampleTheFixWritesNothingBehindAColonAtTheEndOfTheFile` | RH6028-002, RH6028-004; FC-003, FC-007 | `Verify` | Fails: the fix writes a space behind the colon |
| A21.`SpecExampleASpacedColonAtTheEndOfTheFileIsNotReported` | RH6021-002; FC-003 | `Verify` | Fails: `class D :` is reported |
| A21.`SpecExampleTheFixWritesNothingBehindAColonAtTheEndOfTheFile` | RH6021-002, RH6021-004; FC-003, FC-007 | `Verify` | Fails: the fix writes a space behind the colon |

No existing test asserts an output the repair changes: no other fixture of these two classes ends directly behind a colon.

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- Further incomplete code at the end of the file (spaces or a comment behind the colon, the colon of a constructor initializer): answer 5A adds nothing beyond its examples.
- CRLF: the sources are one line without a line break.
- The other side of the condition, code behind the colon: pinned by `SpecExampleAWrittenColonWithoutAConstraintIsReportedAndFixed` (`where T:{}`) and the gap tests of both classes.
- RH6005, which stays unchanged (decision 5 of `00-lead.md`): no test added.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6028|FullyQualifiedName~RH6021"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
