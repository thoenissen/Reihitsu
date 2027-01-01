Role: spec author
Commit: b2bf345
Verdict: change doc written

Repair round 1: both findings of `09-spec-checker.md` are repaired in `sdd/changes/2027-01/type-closing-brace-semicolon.md`. Only Markdown changes. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

- Finding 1: the header lists RH5404-004 and RH5110-003 as affected, no longer as wording only. `What` names both code fixes, and "Not changed" no longer excludes only the RH5404 result.
- Finding 2: `Visible output changes` gains *The fix of RH5404 keeps the same semicolon* and *The fix of RH5110 keeps the same semicolon*, each with input, output before, and output after. The prose sentence about RH5404 is gone.

The checker's fixture for finding 1 does not show the change: on `main` the RH5110 fix keeps its semicolon as well. Its body keeps its lines and moves as one piece, so it is not laid out. The finding itself holds for a body that is laid out. The doc uses such an input, with `};` in column 0, and says that a body that is not laid out keeps the semicolon before and after.

## Changed requirements

_None._ The specs already state both results (RH5404-004, RH5110-003, FMT-STRUCT-031).

## Examples for the tests

None new. An observation for the lead: I found no RH5110 test that lays out an extension block below a conditional directive, which is the changed clause of RH5110-003. The RH5110 entry of the change doc is such an input.

## Examples checked

`main` is `origin/main` at 92b97ee in a worktree that is removed again; the branch is at b2bf345. For each of the three inputs, the result of `scripts/apply-fix.sh` on each side is byte-identical to the doc's block under LF; the CRLF run gives the same diff. The marked spans match `--diagnostics-only`. Inputs and outputs compile without `X` (`scripts/compile-fixture.sh`).

- RH5404, extension block on one line: with `X` defined, the input and the "after" block compile, and the "before" block gives CS1002, as the doc says. The block is empty, because one with a member is no object initializer and does not compile with `X` even with its semicolon.
- RH5404 on the class around the extension block: the block is laid out with the class, so its semicolon stays now as well.
- RH5110, body laid out: everything compiles with `X` too, so no build needs this semicolon, as the doc says. `};` on one line, `;` behind a member, and `;` on a line of its own were run; the semicolon goes on `main` and stays on the branch in all three.

By their calls of the formatter, no other code fix lays out a type declaration or an extension block.

`scripts/test.sh --project architecture`: 375 pass, 0 fail.

## Output questions

_None._ Both changes are the rare-class refusal of decision 1.

## Internal choices

- The RH5404 result for a class around the extension block is listed too, beyond the findings. Alternative: only the block itself; the doc would then miss a changed result again.

## Follow-up candidates

_None._
