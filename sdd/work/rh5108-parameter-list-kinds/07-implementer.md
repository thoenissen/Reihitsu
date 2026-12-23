Role: implementer
Commit: dddd0e2
Verdict: #1158: tests pass; #1843: tests pass

Follow-up for decision 5 of `00-lead.md`. The prompt and the handovers carried no suspected cause and no hoped-for verdict.

## thoenissen/Reihitsu#1158

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5108ParameterListMustFollowDeclarationAnalyzer.cs` | `OnParameterList` returns when the first parameter holds no token (`GetFirstToken()` gives `SyntaxKind.None`), before the line comparison and for every kind of list. A first parameter that holds a token is judged as before. | SHARED-DIAG-007, RH5108-002 |

### Policy owners

- An empty first parameter: `rg -n "(Arguments|Parameters)(\[0\]|\.First\(\)).*GetFirstToken" src/Reihitsu.Analyzer` finds RH5108 and RH5101. RH5101 locates its diagnostic on the argument node, not on a token, so it does not take its location from an absent token (read, not run).
- The same check on an absent token stands in other analyzers (`rg -n "IsKind\(SyntaxKind.None\)" src/Reihitsu.Analyzer`), each for its own token; there is no shared helper to reuse.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._ The dispute of `05-implementer.md` is settled: the corrected formatter test passes.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1843

### Changes

The same change; it covers the primary constructors of classes and structs.

### Policy owners

As for thoenissen/Reihitsu#1158.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 12 insertions(+), 108 deletions(-). This follow-up: 1 file changed, 7 insertions(+). No new type.

### Tests run

| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5108"`, before the change | 8 failed, 108 passed, as `06-test-implementer.md` states |
| the same project, filtered to RH5105 to RH5109, after the change | 506 passed |
| `scripts/test.sh --configuration Debug --project architecture` | 367 passed, before this handover was written |

The Analyzer self-hosting tests were not run again: this follow-up touches no rule page and no package README.
