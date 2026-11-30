Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

The prompt carried no intended fix or verdict; I worked from `00-lead.md` and `08-auditor.md`.

## Formatted
_None._ Only a documentation comment changed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | Rewrote the summary of `OrderingDeclarationUtilities.TryGetMemberDeclaration` to state what it does: nearest `MemberDeclarationSyntax` accepted by `IsCheckedDeclaration`; accessors and local functions resolve to the enclosing member; a local function among top-level statements returns `false`. |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=cecac95 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)

## Follow-up candidates
_None._
