Role: cleaner
Commit: see git log
Verdict: clean

No intended fix, cause, or verdict in the prompt was used; I worked from decision 13 and finding 4.

## Formatted
_None._ Comment-only edits.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | | |

## Unresolved
_None._

## Checks
Reworded two test summaries in tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs (the CanJoinSignatureOntoAccessorList event test and the accessor-list predicate event test). They now state what each pins, with no claim about how event declarations are judged. The other event mentions in the diff (production doc comments, FMT-BREAK-025 test) describe existing layout and are unchanged.
TEXT-ONLY PROOF: PASS — base=b6b1b31 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)

## Follow-up candidates
_None._
