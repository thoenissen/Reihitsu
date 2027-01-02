# The layout and the guard of the argument-list fixes are stated in several specs

| | |
|---|---|
| Kind | cleanup |
| Component | the specs of RH5118, RH5124, RH5125, and RH5127 |

## Input

- The guard — a comment or a directive in a gap the fix lays out withholds it: RH5118-004, RH5124-007, RH5125-005, and RH5127-005.
- The layout — the list as the formatter lays it out, each argument as one part: RH5118-003, RH5125-004, and RH5127-004.

RH5126-004 and RH5126-005 refer to RH5127's statements. The code has one owner for both, `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` and `MayLayOutAroundArguments`.

## Output today

The statements describe the same behavior; checked by reading them, and by running the RH5118 fix on the lists RH5126 and RH5127 cover.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | attribute-argument-lines | #2587 |
