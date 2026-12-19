Role: cleaner
Commit: (this commit)
Verdict: clean

The prompt carried no intended fix; the comment was re-derived from the specs.

## thoenissen/Reihitsu#1557

### Formatted
_None_ (`scripts/format.sh`: Formatted 0 of 1 file(s)).

### Warnings resolved
Auditor finding 1 (FC-031), `src/Reihitsu.Core/AttributeTargetUtilities.cs`, summary of `TryResolveLayoutTarget`: SHARED-ATTR-003 is now cited only for `param:` on a parameter and `typevar:` on a type parameter (the owner's own target); the crossed case cites SHARED-ATTR-028 (a crossed list is not exempted), as the change doc decides.

### Unresolved
_None._

### Checks
- `TEXT-ONLY PROOF: PASS — base=8c401a1 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- No build or test run: only an XML comment changed (no timing.log entry).

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1131
_N/A — no change._
