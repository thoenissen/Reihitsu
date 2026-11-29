Role: test implementer
Commit: cd408c04a4b58d4b97ed0e190249651c77330518
Verdict: #2011: tests written; #2013: no scenario

Repair round 1. The prompt said the finding's suggested change is only a suggestion. It carried no intended fix, suspected cause, or hoped-for verdict to ignore. Production code is unchanged. The mutations below were temporary local edits, reverted with `git checkout`.

## thoenissen/Reihitsu#2011

Worklist: auditor finding #1 (`05-auditor.md`), FC-017. Two ordering guarantees that `scripts/README.md` states could not fail: ordinal order across the fixtures of a directory (a), and source order of the errors within one fixture (b).

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CompileFixtureCommandTests.ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` (changed) | FC-017 (b) | `TemporaryDirectoryFixture`, `CompileFixtureCommand.ExecuteAsync` | passes on head. The fixture is now `DeclarationErrorBeforeParseErrorSource`: CS0246 at 3,13 ahead of CS1002 at 5,19, and Roslyn's `GetDiagnostics` returns CS1002 first. The test asserts the exact sequence of error positions `[D.cs(3,13), D.cs(5,19)]`, that the first error line follows the header directly, and both IDs |
| `CompileFixtureCommandTests.ExecuteAsyncReportsTheFixturesOfADirectoryInOrdinalPathOrder` (new) | FC-017 (a) | same | passes on head. Five fixtures `a.cs`, `c.cs`, `e.cs`, `B.cs`, `D.cs`, created in that order. The test asserts the exact header sequence `B, D, a, c, e`, which differs from the culture order, the case-insensitive order, the creation order, and the reverse creation order |
| `CompileFixtureCommandTests.ExecuteAsyncCompilesEveryFixtureBelowADirectory` (summary only) | — | same | passes. The summary no longer claims ordinal order, because the new test now owns that claim. Its assertions are unchanged |

No test carries a requirement tag: this is tooling with no spec requirement.

### Mutation evidence (each against head plus the new tests, `--filter "FullyQualifiedName~CompileFixtureCommandTests"`)
| Mutation | Result |
|---|---|
| `GetErrorDiagnosticsAsync`: `OrderBy`/`ThenBy` keyed on a constant (no sort) | `ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` fails: CS1002 (5,19) is printed before CS0246 (3,13) |
| `CompileFixtureCommand`: fixture `OrderBy` keyed on a constant (enumeration order) | `ExecuteAsyncReportsTheFixturesOfADirectoryInOrdinalPathOrder` fails |
| fixture order `StringComparer.InvariantCulture` | the same test fails |
| fixture order `StringComparer.OrdinalIgnoreCase` | the same test fails |
| fixture order replaced by `.Reverse()` of the enumeration | the same test fails, and so does `ExecuteAsyncCompilesEveryFixtureBelowADirectory` |

With three names, the reversed enumeration of this filesystem happened to equal the ordinal order and the test passed. That is why the test uses five names. On a filesystem whose unsorted order is arbitrary, an accidental match is left at about 1 in 120.

## Not covered, and why
- The `ThenBy(Id)` tie-break: the auditor states that it is not a documented guarantee.
- The ordering tests target `CompileFixtureCommand`. Decision 6 moves fixture selection into a shared helper for both commands, so the implementer's refactor must keep these tests green. `CodeFixRunCommand`'s own ordering is outside this finding.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.CompileFixtureCommandTests"
scripts/test.sh --project tooling   # 288 passed on this head
```

## Follow-up candidates
_None._

## thoenissen/Reihitsu#2013

Nothing on the worklist. No test written or changed.
