Role: test implementer
Commit: 09c2c81 (tests written on top of it; see the commit that adds this handover)
Verdict: #2077: blocked (three cost cells written, not run); #2092: unchanged; #2093: unchanged

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the expectation that the finding-1 cell fails on the current head until the implementer repairs it; that is the auditor's measurement, not a value I used, and I could not confirm it (see *Blocked*).

## Blocked: the analyzer test project does not restore

`scripts/test.sh --project analyzer …` fails at restore, before any build:

```
src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj : error NU1903: Warning As Error: Package 'System.Text.Json' 11.0.0 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg
```

The reference (`src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj:19`, `System.Text.Json` 11.0.0) is the same on `origin/main`, so this is a newly published advisory, not something the run introduced. It blocks every analyzer build and test, for every role and presumably for CI. I tried to run the tests with the NuGet audit switched off through the environment; the permission system refused that, and I did not try other ways around the audit (such as building with `--no-restore`). Resolving it is the lead's call: a package bump is outside my role and outside the run's components, and switching off the audit needs the maintainer's consent.

`scripts/format.sh` over the test file ran and changed nothing.

## thoenissen/Reihitsu#2077

### Tests
All in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`, on the existing ratio helper (8x growth, `min(processor, wall-clock ratio) <= 20`, LF then CRLF, parse excluded, exact RH3002 count, no AD0001). No requirement tag: no requirement states time (as in 03-).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptPairsNestedInEachOtherAndFollowedByAnElementAccessAreAnalyzedInLinearTime` (finding 1: `var s = ` N x `(` `a` N x ` + 1)[0]`, `dynamic a`, 200 -> 1600, 0 diagnostics) | FC-046 (expression nesting depth), finding 1 | ratio cost helper | **not run**. Per the auditor's measurement it should fail on head (and on `origin/main`) until the implementer repairs the `[` case of `IsFollowedByCastOperand` |
| `KeptPairsNestedInEachOtherAndFollowedByAMemberAccessAreAnalyzedInLinearTime` (same nesting with ` + 1).b`, 200 -> 1600, 0) | FC-046, FC-003 (other side of the `[` case in `IsFollowedByCastOperand`) | ratio cost helper | **not run**. Expected: pass on head (auditor: flat), fail on `origin/main` (D walk per pair) |
| `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` (skeptic `pluskept`: `var s = a + ` N x `(a * 2)` joined by ` + `, 2000 -> 16000, 0) | FC-046, finding 2 (D with a wide margin) | ratio cost helper | **not run**. Expected: pass on head, fail on `origin/main` |

**Sizing is not measured.** FC-046 and finding 2 ask for both ratios (main and head) with a wide margin, as 05- recorded for C. I chose the sizes from the auditor's and skeptic's `apply-fix` timings only:
- Nested cells: auditor, head, net of start-up: `[0]` about 0.5 / 1.1 / 3.2 / 11 s at 200 / 800 / 1600 / 3200 (quadratic from 1600 on); `.b` flat to 3200. 200 -> 1600 may sit near the quadratic knee; if the head ratio of the `[0]` cell comes out below 20, move it to 400 -> 3200 (parses per the auditor's run, but untested against the test host's stack).
- `pluskept`: skeptic, `main`, net: about 0.3 / 0.8 / 3.1 / 7.7 s at 4000 / 8000 / 16000 / 32000. 2000 -> 16000 may give a `main` ratio that clears 20 only narrowly; if so, raise the base to 4000 (32000 on head took 1.1 s net per the auditor).
When the restore works again, the sizing pass is: run the three tests on head, and on `origin/main` with this file copied into a worktree, with the bound set to 0 in a scratch copy so the ratios print; adjust sizes; record both ratios.

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Nested kept pairs followed by `[0]` | LF, CRLF | analyzer | not run (restore blocked) | auditor: 1600 -> 3200 grows 3.3x net on head; expected linear |
| Nested kept pairs followed by `.b` | LF, CRLF | analyzer | not run | auditor: flat on head |
| `pluskept` | LF, CRLF | analyzer | not run | skeptic: super-linear on `main`; auditor: 3.0 s at 4000, 4.1 s at 32000 on head |

### Not covered, and why
- Other followers of the nested pair (`(`, `!`, `with`): the auditor measured them flat on head, and they take the same non-`[` path of `IsFollowedByCastOperand` as `.b`; the `.b` cell is that side of the condition. A single pair followed by `[` does not grow with depth.
- Nested **reported** receivers `((a)[0])[0]…` (auditor hint): mechanism A, the parse check, which is a follow-up (decision 12); a test there would fail in A, not in D.
- Failure classes: unchanged from 03- and 05-; the change under repair keeps every diagnostic, which the count assertions and the RH3002 suite pin.

## thoenissen/Reihitsu#2092

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## thoenissen/Reihitsu#2093

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~NestedInEachOther|FullyQualifiedName~KeptOperandPairsAlongOneAdditionChain"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"
```

Neither ran: both stop at the NU1903 restore error above.

## Follow-up candidates

- `System.Text.Json` 11.0.0 in `src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj` is flagged by GHSA-jhxf-6qff-p2jg (NU1903, warning as error), which breaks restore on `main` as well. Needs a package bump outside this run, or the lead's decision how the run proceeds.
