Role: cleaner
Commit: ae4b6a3f2784d9e37e680e7ee53a0f30297034f2
Verdict: clean

## Formatted
_None._ (`Formatted 0 of 1 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

Comment correction for auditor finding 1, in the class summary of `ReihitsuCodeFixProviderBase`, checked against both providers: RH7303 asks `StandsNextToSkippedText` about both directives; RH7310 removes the `#endregion` too and does not ask. The sentence now reads: "The fix of RH7303 also removes the partner of a reported region directive, which can stand in the trivia of another token, so it asks `StandsNextToSkippedText` about both directives".

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- Focused tests: not run; only comment text changed, as the proof shows
- `TEXT-ONLY PROOF: PASS — base=da3b2dd7 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
