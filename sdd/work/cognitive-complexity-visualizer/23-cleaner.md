Role: cleaner
Commit: 3ab27dd (base; this handover is the commit on top of it)
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Formatted
_None._ `scripts/format.sh --force` over the 4 `.cs` files this run changed since 3d92d99 (`PlaygroundUnknownNames.cs`, `ComplexityKeyboardTests.cs`, `ComplexityPage.cs`, `ComplexityUnknownTypeTests.cs`): "Formatted 0 of 4 file(s)." The other `.cs` files in `3d92d99..HEAD` came with the merge of main; this run did not change them.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project playground --no-build`: 417 passed, 0 failed.
- `scripts/test.sh --project architecture --no-build`: 368 passed, 0 failed.

## Follow-up candidates
_None._
