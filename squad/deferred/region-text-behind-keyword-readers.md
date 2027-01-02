# The text behind a region keyword is read in two ways

| | |
|---|---|
| Kind | cleanup |
| Component | `RegionDirectiveUtilities` in `Reihitsu.Core` |

## Input

- `src/Reihitsu.Core/RegionDirectiveUtilities.cs`: `GetRegionDescription` takes the first comment or message trivia behind the `region` keyword and trims it.
- `src/Reihitsu.Core/RegionDirectiveUtilities.cs`: `GetEndRegionText` joins all trivia behind the `endregion` keyword and trims the result.

## Output today

The two agree except for characters the compiler reads as whitespace and `string.Trim` does not remove, such as U+FEFF. `scripts/format.sh` drops a U+FEFF in front of a `#region` name and keeps one in front of the text of the `#endregion` of a region without a description. One shared reader has to settle which of the two results holds.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | region-description-slashes | #2525 |
