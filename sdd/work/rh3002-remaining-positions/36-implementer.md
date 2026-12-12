Role: implementer
Commit: 9a0c0606
Verdict: tests pass

This round carries out decision 21, which settles auditor 33's finding 7. It is an architecture-finding change, not a repair round. My prompt asked me to make the failing tests of handover 35 pass by following the spec, and to make the guard's comments state the corrected fact. It carried no suspected cause or hoped-for verdict beyond decision 21. I worked from RH3002-013 as it reads at 24eddcc.

Escapes: every `\u0077ith` in this handover is the six-character Unicode escape of `w`, backslash included, followed by `ith`. A Python script built it from `chr(92)`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002ReadingChangeUtilities.cs` | `StartsElementAsSpreadOrWithElement`: the identifier counts as the `with` element only when its written text is exactly `with` (`firstToken.Text == "with"`). This replaces `ValueText == "with"` and the `@` prefix test, so the `@` special case is gone. An escaped spelling such as `\u0077ith` and `@with` are now decided by RH3002-001 and RH3002-002, as on `main`. The inline comment now states the corrected fact: the parser reads the `with` element only for the exact spelling, and a name written with `@` or a Unicode escape invokes a method named `with`. The XML summary now says "written exactly so" in place of "written without `@`" (FC-031). The `using System;` that only the removed `StringComparison` needed is removed. | RH3002-013 |

## Policy owners
- `rg -n '"with"' src/Reihitsu.Analyzer src/Reihitsu.Core src/Reihitsu.Formatter` finds one code owner, `RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement`. The other hits are doc comments.
- The guard is still the only owner of RH3002-013 at every depth (handover 26). Its cost is unchanged: it compares one string in place of the old two-part check.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 154 insertions(+), 10 deletions(-). This was measured before the commit and covers the run up to handover 35.
- This round: 1 file, 6 insertions(+), 9 deletions(-). No new type.

## Deleted special cases
_N/A._ No shape is declared unsupported. Decision 21 deletes the `@` prefix test (`Text.StartsWith("@", ...) == false`), because the written-text comparison already covers `@with`.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: Passed 576, Failed 0, of 576. This includes the 4 cases that handover 35 watched fail.
- `scripts/test.sh --project analyzer` (Release): Passed 15509, Failed 0, of 15509.
- `scripts/format.sh` on the changed file: 0 of 1 reformatted.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
