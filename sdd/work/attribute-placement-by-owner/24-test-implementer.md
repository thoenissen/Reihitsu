Role: test implementer
Commit: 18b00523
Verdict: tests written

Repair round 3, the finding of `23-validator.md`. No test was added, no expected value or assertion was changed, and no production code was touched.

`tests/Reihitsu.Analyzer.Test/Formatting/ParamAndTypevarAttributeListSources.cs` declared its mark pattern as a `[GeneratedRegex]` partial method. The self-hosting compilation runs no source generators (`tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs`), so the method had no implementation part there (CS8795). The pattern is now a `static readonly Regex` with the same pattern text and the same `RegexOptions.ExplicitCapture`, and with `Regex.InfiniteMatchTimeout`; the class is no longer `partial`.

## Tests

| Run | Result |
|---|---|
| `scripts/build.sh` (Release) | 0 warnings, 0 errors |
| The 22 test classes that use the file | 731 passed, 0 failed |
| Architecture tests | 368 passed, 0 failed |
| Line-count rows (RH2008, RH2111) | 16 passed, 0 failed |

The other test files this run changed hold no generator-backed declaration: the lines they add against `origin/main` contain no `partial` and no `GeneratedRegex`, `LibraryImport`, `JsonSerializable`, or `LoggerMessage` attribute. The line-count rows compile the whole test project without errors.

## Not covered, and why

- **The default run:** left to the validator.

## Commands

```shell
scripts/test.sh --no-build --project analyzer --filter "<FullyQualifiedName~.<class> for each class that names ParamAndTypevarAttributeListSources, joined by |>"
scripts/test.sh --no-build --project architecture
scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"
```

## Follow-up candidates

_None._
