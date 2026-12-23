Role: implementer
Commit: 7318dcb
Verdict: tests pass

Carries out batch 3, A and decision 25.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | `RemoveDirectiveLines`: the condition that kept the line break of a final directive is deleted, and the summary says the line break goes behind a directive as behind code | SHARED-FIX-007, RH7303-004, RH7310-004 |

The other comments of the class and those of the RH7303 and RH7310 code fixes that cite SHARED-FIX-007 were read; none states the old exception.

## Policy owners
`rg RemoveDirectiveLines src -g '*.cs'`: one owner, `RegionDirectiveBlankLineUtilities`; readers are the RH7303 and RH7310 code fixes.

## Production diff size
Run: 9 files changed, 527 insertions(+), 255 deletions(-). This round: 1 file, 2 insertions(+), 3 deletions(-). No new type or member.

## Deleted special cases
_N/A._

## Tests run
| Command | Failed | Passed |
|---|---|---|
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303\|FullyQualifiedName~RH7309\|FullyQualifiedName~RH7310"` (Debug and Release) | 0 | 500 |
| `scripts/test.sh --project core` | 0 | 1126 |
| `scripts/test.sh --project architecture` | 0 | 367 |

The failing state was not run again before the change; the 11 failures are those `17-test-implementer.md` reports. `scripts/format.sh` changed nothing. `scripts/build.sh` (Release): 0 warnings, 0 errors.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

The prompt carried no intended fix and no hoped-for verdict.
