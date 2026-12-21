Role: cleaner
Commit: see git log (subject ends in [skip ci])
Verdict: clean

No intended fix, cause, or verdict in the prompt was used; work followed the audit findings and decision 18.

## Formatted
_None_ (the formatter changed 0 of 2 files).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | – | – |

Comment fixes: finding #3, `JoinedGapUtilities` class summary now says the expression-body `;` gap is one "the formatter keeps (FMT-BREAK-009), which the precheck refuses as well". Finding #4 sits in `JoinedGap.cs` (`DirectiveHeadKeyword` summary, not `JoinedGapUtilities`): `<c>global using</c>` is on one line.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- No tests run: comment-only change.
- TEXT-ONLY PROOF: PASS — base=4a01b89 head=worktree — 3 changed file(s) (1 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s)

## Follow-up candidates
_None._
