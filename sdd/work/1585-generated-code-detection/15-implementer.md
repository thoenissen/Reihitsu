Role: implementer
Commit: c809e0a
Verdict: tests pass

Repair round 2, both findings of `12-auditor.md`. The prompt called the auditor's suggested change a suggestion. For finding 1, the solution is the same as that suggestion, because the compiler compares directories ordinally and leaves no other key for the cache.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Cli/EditorConfigLookup.cs`, `CheckAsync` | Finding 1: the directory cache is keyed ordinally on every platform, so each spelling of a directory gets configurations with its own path. The problems are then reduced to one per file by `PathComparison.Comparer`; the spelling reached first names the file (decision 14) | CLI-028, CLI-007, CLI-029 |
| same, `IsGlobal` | Finding 2: the `RegexParseException` of the compiler library is caught where the headers are first evaluated, and becomes a problem of the file. The library evaluates no header of a global file, so decision 12 needs no code. The file is left out of the configurations, so no later evaluation throws | CLI-029 |
| same, `IsRoot` | Reads the text as a global configuration and takes `root` from its global options, which evaluates no header, so `root = true` counts beside a broken header (decision 11). It replaces the former question about a file above; its special case for the root directory of the file system is gone | CLI-028, CLI-029 |

On Windows, a file reached through several spellings is read once per spelling. The class summary no longer says "once".

## Finding 1, simulated
Not run on Windows. Checked in a throwaway copy outside the repository: `PathComparison.Comparer` set to `OrdinalIgnoreCase`, the `OSCondition` of `OnWindowsAFileReachedThroughTwoSpellingsIsReportedOnce` removed, and a symbolic link added to it for the second spelling.

| Code | `SettingReachesFilesSelectedThroughAnySpellingOfTheirDirectory` (6 rows) | `OnWindowsAFileReachedThroughTwoSpellingsIsReportedOnce` (2 rows) |
|---|---|---|
| before | 5 failed, 1 passed | header failed (finding 2), refused read passed |
| after | 6 passed | 2 passed |

The drive-letter test cannot run on Linux. By reading, it is the case of a parent directory with another spelling.

## Policy owners
- Path comparison — `rg -l 'PathComparison' src`: owner `PathComparison`. The directory cache leaves it on purpose; a comment there gives the reason.
- "The file could not be read" — `ConfigurationFileProblem.CreateUnreadable`, reused for the headers.
- `root` and `is_global` — `EditorConfigLookup` only. Parsing stays with `AnalyzerConfigSet`. The one comparison made here is the value of `root` with `true`, ignoring case, as CLI-028 states it. The old and the new `IsRoot` agreed on all 27,783 texts of three lines, built from 21 line forms and three line breaks (probe outside the repository).

## Production diff size
Whole branch, `git diff --shortstat origin/main...HEAD -- src`: 19 files changed, 563 insertions(+), 186 deletions(-). This round: 1 file changed, 57 insertions(+), 38 deletions(-). No new type or public member.

## Deleted special cases
_N/A._

## Tests run
All with `scripts/test.sh --configuration Debug`, on Linux:

- `--project cli --filter "FullyQualifiedName~EditorConfig|FullyQualifiedName~Generated|FullyQualifiedName~FormatCommandHandler|FullyQualifiedName~PipelineTrace"`: 489 passed, 3 skipped (Windows only), 0 failed. The 32 tests that `14` names as red are among them; they were not run again before the change.
- `--project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
