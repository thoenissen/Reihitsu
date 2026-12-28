Role: cleaner
Commit: 5977bba
Verdict: clean

Repair round 1, worklist: finding 2 of `06-spec-checker.md`. The prompt carried no suspected cause or hoped-for verdict; it named the finding to correct and limited the change to comment text.

## Formatted
_None._

The documentation comment of `WouldMoveUnclosedAttributeValue` in the RH8309 code-fix provider was reworded to match RH8309-010: a `cref` value read as a reference and a `name` value read as a name end on their own line, and a `cref` value with a prefix is text.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh` on the file: `Formatted 0 of 1 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/verify-text-only.sh --base HEAD --head worktree` (base bcf6229, before the commit): `TEXT-ONLY PROOF: PASS — base=bcf6229 head=worktree — 2 changed file(s) (1 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`. The non-compiled file is the spec another agent was editing at the same time; it is not part of this commit.
- No test run: the change is a proven comment change.

## Follow-up candidates
_None._
