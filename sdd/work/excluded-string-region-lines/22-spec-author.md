Role: spec author
Commit: 0300970
Verdict: text written

Finding 5 of handover 21, a documentation finding after a passing audit. Only `sdd/changes/2026-12/excluded-string-directive-lines.md` changes, in section 12:

| Place | Change |
|---|---|
| First paragraph | the condition also names a documentation comment next to the `#endregion` line that the formatter would rewrite |
| Paragraph behind the example | the reason why the result was already the *after* also says that no documentation comment stands there |

The other places that name the correction were read and hold, because they state no condition: *What* (last paragraph), the decision on the boundary, and the decision "An `#endregion` line moves with its part". The new condition agrees with `KeptParts` and `KeptLinesAbove`, which rebuild the kept lines only where a phase changed them.

`scripts/verify-text-only.sh --base eb0c07d6ac2420c426a571258ca3af3db8f8e018 --head worktree`, run before this handover was written:

> TEXT-ONLY PROOF: PASS — base=eb0c07d head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

_None._ No example changed, and nothing was built or run, as the prompt asked. The documentation-comment case rests on the auditor's measurement in handover 21.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
