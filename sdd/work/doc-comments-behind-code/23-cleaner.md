Role: cleaner
Commit: this handover's own commit
Verdict: clean

The prompt carried no intended fix or verdict; its one directed change is decision 20's fallback. This pass concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so it has one section.

## Whole run

### Formatted
_None._ (`Formatted 0 of 7 file(s).`: the changed `.cs` files since `20-cleaner.md` that are also in the run's diff against `origin/main`; `AnalysisCostVerifier.cs` left out.)

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S1172 | `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs` | File taken unchanged from thoenissen/Reihitsu#2453 (head 0dcc5e57): the unused `syntaxTree` parameter goes, a lambda adapts the method to the delegate, arguments are wrapped. Nothing else taken from that pull request |

### Unresolved
_None._

### Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project formatter`, the six changed test classes: 203 passed, 0 failed
- `--project analyzer`, the RH7201 test class: 39 passed, 0 failed
- `--project architecture`: 367 passed, 0 failed
- `--project cost`, run on its own (holds the tests that use `AnalysisCostVerifier`; the other projects exclude them): analyzer 88 passed, formatter 35 passed, 0 failed
- Text-only proof: not applicable (no comment fix after an audit)

### Follow-up candidates
_None._
