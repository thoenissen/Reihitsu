Role: cleaner
Commit: 55693ec7cfa491adc4000a88cb3bcbe1a6a11d5d
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 16 C# files of `git diff --name-only 4b7d5dea HEAD -- '*.cs'`: `Formatted 0 of 16 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
`scripts/build.sh` (Release): `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.

Focused tests, Release:

- `--project core`, filter `~UsingDirectiveOrderingSafetyTests`: Passed 70, Failed 0.
- `--project formatter`, filter `~BlankLine|~UsingDirective|~HeaderElementLineStart`: Passed 1931, Failed 0.
- `--project analyzer`, filter `~RH720|~Formatting.RH505|~RH5020|~RH8303`: Passed 1802, Failed 0.

## Follow-up candidates
_None._
