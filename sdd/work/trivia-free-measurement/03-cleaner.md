Role: cleaner
Commit: see git log (this commit)
Verdict: clean

## Formatted
_None._ (11 changed C# files checked; the formatter skipped `scripts/trivia-free/trivia-free.cs` for syntax errors, as a file-based-program script; it changed nothing.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S4036 (error) use an absolute path for this command | `src/Reihitsu.Tooling/TriviaFreeCommand.cs` `RunGitAsync` | Added `ResolveGitExecutable`, which picks the first `git` found in the PATH directories as an absolute path (falls back to the plain name); the process start is otherwise unchanged |

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
Tooling tests, filter TriviaFree: Passed! Failed 0, Passed 24, Total 24.

## Follow-up candidates
_None._
