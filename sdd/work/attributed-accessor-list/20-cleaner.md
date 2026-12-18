Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Issue 1552
Audit finding 19 #4 fixed: the `<remarks>` of `AccessorListLayout.ApplyToAttributedAccessorList` now names the accessor pass, the point before the accessors' attribute lists are shaped and placed, and what counts (FMT-BREAK-024), instead of "once every rewriter ... that joins a line break in the declaration has run". Comment only.

## Issue 2059
No change.

## Whole run
### Formatted
_None._ (`scripts/format.sh` formatted 0 of 1 file.)

### Warnings resolved
None.

### Unresolved
_None._

### Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `TEXT-ONLY PROOF: PASS — base=fb662b5 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- No focused tests run: the change is proven text-only.

### Follow-up candidates
_None._
