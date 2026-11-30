Role: test implementer
Commit: (this commit; see `git log -1 -- sdd/work/formatter-skip-query/12-test-implementer.md`)
Verdict: #1816: tests written (decision 11, test part); #1723: no change

Repair round 1, finding #1 of `10-auditor.md`, test part of decision 11 in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 11; nothing was ignored.

## thoenissen/Reihitsu#1816

### Coverage first

`rg -n "DocumentSkipReason" tests --glob '*.cs'` finds only the allow-list regex of `PublicApiSurfaceTests`, which pins the type name, not its members. `rg -ln "Enum.GetValues|Enum.GetNames" tests` finds no test over this enum. No existing test pins the member set, so one new test is written.

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.ArchitectureTests.Formatter.DocumentSkipReasonMembersTests.DocumentSkipReasonMembersAreTheOnesEveryCallerLists` (new) | FC-015, FC-016 (no requirement tag: it guards the callers' mapping, not a specified output) | `Enum.GetValues` + `Assert.AreSequenceEqual`, modelled on `TypeDeclarationKindsTests` | passes |

The test pins each member with its value (`None = 0`, `SyntaxErrors = 1`, `Generated = 2`, `HiddenCode = 3`), in declaration order. Its failure message lists the actual members and names the callers to update: `FormatCommandHandler.GetSkipResult`, `PipelineTraceCommand.GetInvalidTraceExitCode`, `PlaygroundFormatter.Format` with its page, plus the owner `ReihitsuFormatterHelpers.GetDocumentSkipReason` and the specs that state the order (FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-033, CLI-007, CLI-008, CLI-021, PLAY-009). The callers `FormatDocumentAsync` and `FormatSyntaxTree` are not named: they compare against `None` and need no change (`11-implementer.md`).

It sits in `Reihitsu.ArchitectureTests`, which references the formatter; the Playground is not referenced there, so its caller is named by path in the message.

Watched fail: with a probe member `"Probe = 4"` added to the expected list, the test failed with the message above (`Failed: 1`); the probe was removed and the test passes.

## thoenissen/Reihitsu#1723

_No change._

## Not covered, and why

- A test that drives a new reason through each caller: no input can produce a reason that does not exist (decision 5). The throwing defaults from `11-implementer.md` together with this pin cover the purpose.

## Commands

`scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~DocumentSkipReasonMembersTests"`
`scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282`.
`scripts/format.sh tests/Reihitsu.ArchitectureTests/Formatter/DocumentSkipReasonMembersTests.cs`: `Formatted 0 of 1 file(s).` (after a first pass that formatted it)

## Follow-up candidates

_None._
