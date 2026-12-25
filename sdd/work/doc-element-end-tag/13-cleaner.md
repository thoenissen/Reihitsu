Role: cleaner
Commit: ac564e2
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 20 changed `.cs` files: 0 changed.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2009 (cognitive complexity 18, limit 15) | `DocumentationCommentFormattingPhase.BuildChanges` | The loop that walks back over the white space in front of an element moved unchanged into the new private method `GetGapStart` |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s). Before the change: 1 error (RH2009).
- formatter (`DocumentationComment`, `DocCommentElementNormalizerTests`, `ReihitsuFormatterDocumentationElementTests`): 2040 passed, 0 failed.
- analyzer (RH8304, RH8305, RH8307, RH5205): 217 passed, 0 failed.
- core (`DocumentationCommentUtilitiesTests`): 76 passed, 0 failed.
- architecture: 368 passed, 0 failed.

## Follow-up candidates
_None._
