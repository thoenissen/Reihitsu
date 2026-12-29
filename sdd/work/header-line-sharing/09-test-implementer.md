Role: test implementer
Commit: a43afc7
Verdict: #2252: nothing to do; #2251: tests written (skipped text in front of the list), reproduced (skipped text behind the list)

Repair round 1. The prompts carried no fix to the code beyond the decided behavior (the fix is withheld).

## thoenissen/Reihitsu#2252

Nothing to do: the worklist names no test for it.

## thoenissen/Reihitsu#2251

### Tests

`tests/Reihitsu.Analyzer.Test/Formatting/RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SkippedTextInFrontOfTheListWithholdsTheFix` (2 cases: `)`, `}`) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyNoCodeFixIsOffered` | pass |
| `SkippedTextBelowTheListDoesNotWithholdTheFix` (1 case) | SHARED-ATTR-032 | `VerifyCodeFixWithoutCompilerDiagnostics` | pass |
| `SkippedTextBehindTheListWithholdsTheFix` (2 cases) | SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | fail, both cases |

Each test runs under LF and CRLF, without comparing compiler diagnostics, because the fixtures hold a syntax error.

### The guard in front of the list

`SkippedTextInFrontOfTheListWithholdsTheFix` fails without the guard. Checked in a copy of the tree under `/tmp` in which the guard of `TryGetFixableAttributeList` was switched off: both cases failed with "No code fix may be offered", and `using System; ) [assembly: CLSCompliant(true)]` lost its `)`. The production code of the repository was not changed. `SkippedTextBelowTheListDoesNotWithholdTheFix` passed there too; it shows that a syntax error elsewhere does not withhold the fix, and it borders the case behind the list: the same `)` stands on the next line, in a gap the fix does not rewrite.

### Scenarios

The result texts are from `TryApplyCodeFixAsync`, LF, in the same copy; its switched-off guard concerns only the gap in front of the list. Rows 1 and 2 are also the failing test on the unchanged production code, which stops at LF, so CRLF was not observed.

| # | Scenario | Rule, placement | Result | Observed vs expected |
|---|---|---|---|---|
| 1 | `[assembly: System.CLSCompliant(true)] ) class C;` | RH5501, own line | reproduced | Fix offered, result `[assembly: System.CLSCompliant(true)]`, line break, `class C;`: the `)` is deleted. Expected: no fix |
| 2 | `using System; [assembly: CLSCompliant(true)] ) class C;` | RH5501, own line, both sides | reproduced | Fix offered, result has three lines without the `)`. Expected: no fix |
| 3 | `[assembly: ...] ) [module: ...]` | RH5501, own line | reproduced in the copy | The `)` between the two lists is deleted. Same gap as 1; no test of its own |
| 4 | `void M([A]`, line break, `) int x)` | RH5523, line of the parameter | not reproduced in the copy | Fix offered, result `void M([A] ) int x)`: the `)` stays |

For row 4, eleven further inputs were tried: `}`, `$`, `\`, `;`, `=`, `1`, `]`, `:` in place of the `)`, `$` and `1` on the line of the list, and a `record` parameter with a backtick. The fix kept the text in all of them. A lambda parameter gave no diagnostic. RH5523 is the only rule with this placement, so no input that loses text there is known. That is an observation on these inputs, not a proof.

### Not covered, and why

- RH5503 and the other rules that place a list on its own line: they share `TargetAttributePlacementCodeFixProviderBase`, whose `TryGetFixableAttributeList` and `PlaceAttributeListAsync` are private and `RegisterCodeFixesCoreAsync` sealed.
- Fix All: it registers the single fixes one after another (`DocumentOrderFixAllProvider`), so a withheld fix is withheld there too. By reading, not run.

### Follow-up candidates

_None._

## Whole run

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5501"
scripts/test.sh --project architecture
```

- Analyzer filter: 78 test cases, 2 fail (`SkippedTextBehindTheListWithholdsTheFix`), 76 pass.
- Architecture: 368 pass, 0 fail.

### For the lead

- SHARED-FIX-003 names comments, directives, disabled text, and literals, but not text the parser skipped. SHARED-ATTR-032 states the withholding only for the gap in front of the list. No requirement states it in words for the gap behind the list; the test is tagged SHARED-FIX-003, which the lead named for it.
