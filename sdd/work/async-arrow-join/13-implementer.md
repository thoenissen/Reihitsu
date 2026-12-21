Role: implementer
Commit: (this commit)
Verdict: tests pass

Repair round 1, auditor finding #1 (`10-auditor.md`), as decisions 11 and 14 in `00-lead.md` and RH5110-003 (187aa30) state it. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond pointing at those files.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | New private `HoldsTabOnFirstLineOfAPartThatSpansLines`, added to the offer check in `RegisterCodeFixesCoreAsync`. For each part from `GetParts` (the code in front of the first clause, the code behind the last clause): when the text from the start of the part's first line to the part's first token holds a tab (a plain text scan, so whitespace, tokens, comments, and literals all count), and a later line of the part moves (`SyntaxIndentationUtilities.KeepsItsColumn` is false; blank lines, column-0 comment lines, and directive lines keep their column), the fix is withheld. A part on one line is not looked at, so `=>⏎→1+2;` (r2) stays offered. | RH5110-003 |

The shared `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` stays unchanged and still decides a tab in front of a later line, because SHARED-FIX-013 is unchanged in this round and the wider rule is RH5110's alone (`11-spec-author.md`). Widening it for the other fixes is the follow-up already registered in `00-lead.md`.

## Policy owners
- `rg -n "HoldsTabInFrontOf|KeepsItsColumn" src --type cs` lists `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine`, `HoldsTabInFrontOfWrappedMovingLine`, and `HoldsTabInFrontOfMovingLineAbove` (tab in front of a line), `KeepsItsColumn` (which lines move), and `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (shared parts check). None of them decides a tab in front of the first token on its line, so this is the one place that rule is checked. The moving-line decision is reused from `KeepsItsColumn`, not copied.
- `rg -n "IndexOf\('\\\\t'\)" src --type cs` finds the indentation scans in `SyntaxIndentationUtilities` and RH7004. Those scan only the indentation of a line, and this check scans everything in front of the token, so no existing helper fits.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 4 files changed, 220 insertions(+), 20 deletions(-).
- Delta of this round: 1 file changed, 41 insertions(+) (one private method of about 30 lines with its summary, and one line in the offer check). No new type.

## Deleted special cases
_N/A._

## Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"`: I did not rerun the tests before the change; the 8 failures were recorded by the test implementer in `12-test-implementer.md` on the same head. After the change: `Passed! - Failed: 0, Passed: 322`.
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 331`.
- `scripts/build.sh` (Release): 0 warnings, 0 errors. `scripts/format.sh` on the changed file formatted 0 files.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None new._
