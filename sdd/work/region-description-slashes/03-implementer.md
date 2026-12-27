Role: implementer
Commit: 912c601
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RegionDirectiveUtilities.cs`, `GetRegionDescription` | Takes the first comment or message trivia of the keyword's trailing trivia and the end-of-directive token's leading trivia, instead of only the message trivia of the latter; summary and returns text say so | SHARED-REGDESC-001; FMT-REGION-002, -006, -007, -008 through `RegionNamingRewriter`; RH7301, RH7306, RH7308, RH7311 through the shared method |

## Policy owners
`rg -n "PreprocessingMessageTrivia|GetEndRegionText|GetRegionDescription\b" src`:

- Text behind `#region`: `RegionDirectiveUtilities.GetRegionDescription`, called by the formatter's region phase and every region rule.
- Text behind `#endregion`: `RegionDirectiveUtilities.GetEndRegionText`.
- `RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider` line 119 looks for the message trivia it rewrites; reached only when the description starts with a lower-case letter, so never for text starting with `//`. Unchanged.
- `CleanupPhase`, `TabReplacementPhase`, and `PlaygroundHighlighter` handle the trivia kind and read no description.

Lead decision 3: the narrow fix was made, not the shared reader, because its condition does not hold. `GetEndRegionText` keeps U+FEFF (`#region` / `#endregion <U+FEFF>Stale` keeps the character today, run through `scripts/format.sh`), and FMT-REGION-004 demands that this text is not changed, while `GetRegionDescription` leaves it out (pinned by `GetRegionDescriptionLeavesOutAByteOrderMarkInFrontOfTheText`). One reader changes one of the two results.

## Production diff size
 1 file changed, 12 insertions(+), 6 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
All with `scripts/test.sh --configuration Debug`. Before the change, only the core command was run: 4 failed, 17 passed, as handed over. The formatter and analyzer failures were not re-run before the change.

- `--project core --filter "FullyQualifiedName~RegionDirectiveUtilitiesTests"`: 21 passed, 0 failed
- `--project formatter --filter "FullyQualifiedName~Regression.Regions|FullyQualifiedName~TabReplacementTests"`: 106 passed, 0 failed
- `--project analyzer --filter` with the handed-over classes and `FullyQualifiedName~RH7309`: 471 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed

## Disputed tests or scope
_None._

## Architecture findings
The one in `01-skeptic.md`, decided by the lead (decision 3): `GetRegionDescription` and `GetEndRegionText` read the same kind of text separately. After this change they differ only for a character the compiler treats as whitespace and `string.Trim` does not (U+FEFF, U+001A). By decision 3, the shared reader goes to the deferred register as a cleanup.

## Follow-up candidates
- `register` (cleanup): one reader for the text behind `region` and `endregion` in `RegionDirectiveUtilities`; it has to settle the U+FEFF difference above. No corpus hit is known.
