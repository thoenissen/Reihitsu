Role: implementer
Commit: 937576e
Verdict: tests pass

My prompt named the issue, slug, handovers, and the accepted change doc. It carried no intended fix, suspected cause, or hoped-for verdict.

Before the change, the handed-over filter `UnpairedSurrogate|LoneSurrogate` gave 44 failed and 12 passed on Debug. The six-class run is the one the test implementer reported as 45 failed out of 675. After the change, all 675 pass. No test, assertion, input, or expected output was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` | `ParseConfiguration` runs a scan for an unpaired surrogate escape after `ReadToEndOfDocument`. That order means a syntax error anywhere still wins (batch 2 A). When the scan finds an escape, the method adds "invalid JSON syntax" as a zero-length span at the `\`, converts the span from UTF-8 bytes to UTF-16 units with the existing `ConvertErrorSpansToCharacterPositions`, and returns `null`. `GetConfiguration` then hands back `Configuration == null` with one error, the same shape the `JsonException` path produces, so every consumer uses its defaults. The message is now the constant `InvalidJsonSyntaxMessage`, which both paths use. I updated the XML summary and `<returns>` of `ParseConfiguration` (FC-031). | RH0001-010, RH0001-003 |
| `src/Reihitsu.Analyzer/Data/JsonSurrogateEscapeScanner.cs` (new, internal static) | `FindUnpairedSurrogateEscape(Utf8JsonReader)` takes a copy of the reader, walks every `String` and `PropertyName` token starting from the root token (so a root string is included), and scans the raw `ValueSpan` of each escaped token. The scan steps over escapes as whole units: `\\` is 2 bytes and `\uXXXX` is 6, which gives backslash parity. It pairs a high escape only with a directly following low escape and returns the byte offset of the first unpaired `\`. `ParseHexadecimalDigits` accepts any mix of upper and lower case. | RH0001-010 |

## Policy owners
- `rg -n -i "surrogate" src --glob '*.cs' -l`: besides the two files above, it finds `Reihitsu.Playground/PlaygroundHighlighter.cs` (a span width over surrogate pairs) and `Reihitsu.Cli/Abstractions/DefaultFileSystem.cs` (a comment on strict UTF-8 decoding). Neither scans JSON escapes.
- `rg -n "Utf8JsonReader|ValueIsEscaped" src --glob '*.cs' -l`: only `ConfigurationManager.cs` and the new scanner.
- The "invalid JSON syntax" error has one owner, `ConfigurationManager`, now through `InvalidJsonSyntaxMessage`. The byte-to-character conversion stays in `ConvertErrorSpansToCharacterPositions`, which I reused rather than copied.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 136 insertions(+), 3 deletions(-).

New type: `Reihitsu.Analyzer.Data.JsonSurrogateEscapeScanner` (internal static, 115 lines). See *Disputed tests or scope*.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~UnpairedSurrogate|FullyQualifiedName~LoneSurrogate"` gave `Failed: 44, Passed: 12, Total: 56`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests|FullyQualifiedName~RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests|FullyQualifiedName~RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH4009NamespaceNotAllowedAnalyzerTests|FullyQualifiedName~RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests"` gave `Passed! - Failed: 0, Passed: 675, Total: 675`.
- `scripts/test.sh --configuration Debug --project analyzer` gave `Passed! - Failed: 0, Passed: 13541, Total: 13541`. This ran before the scanner was moved into its own type; the move did not change the logic. The six-class run above was repeated after the move, with 675 passed.
- `scripts/build.sh` (Release): 0 warnings, 0 errors after the move.
- `scripts/test.sh --project architecture` gave `Passed! - Failed: 0, Passed: 282, Total: 282`.

## Disputed tests or scope
- **New internal type.** At first I put the scan inside `ConfigurationManager`. The Release build then failed on the repository's own RH2111 rule: "This type has 553 lines of code, which exceeds the limit of 500". I moved the scan into the new internal static class `JsonSurrogateEscapeScanner` next to it in `Data/`. It has no other consumers and no public surface. This is reported because the scope rules list a new type. The type is not a guard for an unsupported input, so I did not return `blocked`.

## Architecture findings
_None._

## Follow-up candidates
_None._
