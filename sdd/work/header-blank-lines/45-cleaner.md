Role: cleaner
Commit: e2c92746dfc51f517a6cb2dfa00bbca4b33aa341
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 21 C# files of `git diff --name-only --diff-filter=d 7db56cf3 HEAD -- '*.cs'`: `Formatted 0 of 21 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
`scripts/build.sh` (Release): `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.

Focused tests:

- `--project core`, filter `~UsingDirectiveOrderingSafety`: Passed 79, Failed 0.
- `--project formatter`, filter `~SkippedText|~BlankLine|~UsingDirective|~HeaderElementLineStart|~Precheck`: Passed 6260, Failed 0.
- `--project analyzer`, filter `~RH720|~SkippedText|~Formatting.RH505|~RH5020|~RH8303|~RH3202`: Passed 2122, Failed 0.
- `--project cli`, filter `~SkippedText|~Unsupported`: Passed 112, Failed 0.

## Follow-up candidates
_None._
