Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 2 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Finding 4 (comment) | `LineBreakListRewriter.cs`, summary of `CollapseDelimitedListToSingleLine` | Re-derived from the callers (`VisitTypeArgumentList`, `VisitTypeParameterList`, `VisitFunctionPointerParameterList`): the summary now names only angle-bracket lists. |
| Hint (comment) | `IndexerParameterListJoinTests.cs`, summary of `FormatNodeJoinsTheWrappedListOfADetachedIndexer` | Dropped the claim that it formats as RH5419's fix does; it now says `FormatNode` joins like the document entry point. |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=4c1894c head=worktree — 9 changed file(s) (7 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s)

Build and tests were not rerun: documentation comments only.

## Follow-up candidates
_None._
