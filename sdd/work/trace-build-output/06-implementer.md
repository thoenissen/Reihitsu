Role: implementer
Commit: b099bab (the state this repair started from; the repair is in this handover's own commit)
Verdict: tests pass

Repair round 2, finding 1 of `05-spec-checker.md`. Text only: no command and no assertion changed. No test was run for this repair; the verdict rests on the results in `02-implementer.md` and `05-spec-checker.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/README.md` | The IDE0005 paragraph says the script apps "are built in Debug" and no longer names `dotnet run` as the builder | none (a tool) |
| `.github/dotnet-coverage.settings.xml` | The header comment says the tests run the apps "directly or through a wrapper script" and that each app "is built in Debug", without naming the builder | none |

Both texts leave the building command out, because it now differs between the wrappers.

Searched `scripts/`, `.github/`, `squad/`, `tests/`, and `AGENTS.md` for `dotnet run`, `dotnet build`, `trace.sh`, `script app`, `wrapper`, and `Debug`: no further statement became untrue. The comment at the end of `scripts/trace/trace.cs` ("dotnet run also uses process exit code 1 for build and launch failures") stays: it describes `dotnet run` in general and is still true, although `trace.sh` now meets only the launch failure there, because a failed build ends the script earlier.

## Policy owners
_N/A._ The repair touches no policy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. Delta of the round: two texts, no new type.

## Deleted special cases
_N/A._

## Tests run
None. The settings file still parses as XML.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
