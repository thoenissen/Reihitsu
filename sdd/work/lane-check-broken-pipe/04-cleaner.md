Role: cleaner
Commit: 0c1b3e279126fcc29051fbedd52ad8df4cfcb1d3
Verdict: clean

The prompt named the correction itself (the class summary of `StandInDotnetFixtureTests` claimed something untrue of the real apps). The claim was checked against `FormatCommandHandler`, which reads a line through `IConsoleInput`.

The class summary no longer says "like the real apps". The remarks of `StandInDotnetFixture` make no claim about which real apps read standard input; they are unchanged.

## Formatted
_None._ `scripts/format.sh` over the changed file reported `Formatted 0 of 1 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `TEXT-ONLY PROOF: PASS — base=ca31203 head=0c1b3e2 — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- No build or test run: comment-only correction.

## Follow-up candidates
_None._
