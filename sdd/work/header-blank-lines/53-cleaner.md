Role: cleaner
Commit: 6b7f7a0c5b353e165a320e1522b61aa3c05dc86a
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 10 C# files of `git diff --name-only --diff-filter=d 76e1191a HEAD -- '*.cs'`: `Formatted 0 of 10 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
`scripts/build.sh` (Release): `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.

Focused tests:

- `--project core`, filter `~UsingDirectiveOrderingSafety|~GapSeparationPoints`: Passed 91, Failed 0.
- `--project analyzer`, filter `~RH720|~SkippedText|~Formatting.RH505`: Passed 1718, Failed 0.
- `--project formatter`, filter `~SkippedText|~Brace|~Switch|~StructuralTransform|~UsingDirective|~CommentLedFirstTokenAnchor`: Passed 2552, Failed 0.

## Follow-up candidates
_None._
