Role: spec author
Commit: 030ce81
Verdict: spec written

## Changed requirements
- RH5111-007 — A tab inside a line in front of the assignment withholds the fix — changed: the condition on a wrapped link is gone, in the normative sentence, the `Why:`, and the examples
- RH5111-006 — clarified: its pointer to the refusal says "whether or not a link is wrapped"
- FMT-PIPE-017 — clarified: the RH5111 fix is withheld for every such tab, also when no line of the target is aligned to a token in front of it
- `sdd/changes/2026-12/comment-touches-code.md`: the bug-fix paragraph under *What*

## Examples for the tests
RH5111-007, both examples. Two constructs of the first one are new: `a[0,→1].E(0)⏎.E(1)?.E(2).E(3).C =⏎5` and `(a +→a)?.B.C =⏎5`; the second was on the other side before. The second example now holds an unwrapped assignment indented with tabs, with a tab behind its operator.

## Examples checked
In a scratch worktree of 030ce81, with `→` replaced by a tab:
- RH5111-007, first example: `scripts/apply-fix.sh` with `--diagnostics-only`, and `scripts/compile-fixture.sh` — compiles, the five diagnostics are the example's. The fix is still offered today for the last two constructs; `.E(3)` and `.C` of the fourth end up three columns too far right, the fifth is laid out right
- RH5111-007, second example: same commands and `scripts/apply-fix.sh` — input and output compile, the diagnostics and the fixed output match, under LF and CRLF
- `scripts/test.sh --project architecture`, with the changed specs copied into the worktree: 367 passed, 0 failed

## Output questions
_None._

## Internal choices
- Row 18 gives the line length as one way the layout wraps a link. That does not hold for a code fix, which passes no limit (SHARED-FIX-014). The `Why:` names the way that does, a wrapped link in front of the assignment (SHARED-CHAIN-005). The decision stands without it.
- RH5111-006 still speaks only of a link that the author wrote at the start of a line. A link that only the layout wraps is laid out right with spaces, which FMT-PIPE-017 covers; I did not widen RH5111-006, because the task is RH5111-007.
- The rule page stays as it is: a withheld fix does not change it.

## Follow-up candidates
_None._
