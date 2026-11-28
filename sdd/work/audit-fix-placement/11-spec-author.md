Role: spec author
Commit: 446162a
Verdict: spec written

Repair round 1, decision 12 of `00-lead.md` (audit finding #1). My prompt named the change to make, decision 12. I took it from `00-lead.md` and `10-auditor.md`, not from the prompt. It carried no suspected cause or hoped-for verdict.

## Changed requirements
- RH7310-005 — No fix where a comment above the region would stand with the code below it — clarified (decision 12 reverses decision 9). The fix is now withheld only when the line directly below `#endregion` holds more than whitespace and does not start with `}`. A `}` directly below `#endregion` keeps the fix. A blank line and then `}` already kept it. The text names the `}` by its cause: it is the token whose leading trivia holds the `#endregion`, the closing brace of the declaration or block that encloses the region. *Why* is rewritten. The old sentence said the blank line below `#endregion` always stays between the comment and the code. That was false at a body edge. It now says a closing brace is no code the comment could describe, and that at the end of a body the removal takes the blank lines in front of the `}` (SHARED-FIX-007, *Removed directive line*).
- `Uses` row of RH7310 gains SHARED-FIX-007, because *Why* now references it (`UsesListsExactlyTheReferencedRequirements`).

## Examples for the tests
- RH7310-005: two examples added.
  - `}` directly below `#endregion`: fix offered. Output is `int _a;` ⏎ blank ⏎ `// The methods follow` ⏎ `}`. This replaces `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly`, which flips.
  - A blank line, then `}`: fix offered with the same output. This is the new test for the boundary the auditor found untested.
- The withheld example (code directly below `#endregion`) is unchanged, and so is the blank-then-code example.

Checked with `scripts/apply-fix.sh RH7310` under LF and CRLF, on fixtures in the session scratchpad:
- On the branch (446162a): blank-then-`}` gives the stated output, blank-then-code gives the stated output, and code-direct and `}`-direct are withheld. The `}`-direct result is the part this round changes.
- On origin/main 76f7166, in a temporary worktree I removed afterwards: `}`-direct gives the stated output.

## Output questions
_None._ Decision 12 states that both closing-brace inputs keep main's output.

## Internal choices
- The normative sentence keeps the cheap source-line condition: the line directly below `#endregion` does not start with `}`. It does not describe the removal's result. Both give one answer for every member the auditor listed: `}`-direct, blank lines then the `}` of a type or a namespace, blank then code, and code-direct. The alternative was "the nearest non-blank line below". That would also catch a comment line between `#endregion` and `}`. The source-line reading withholds that case, as it does today.
- No rule page change. This is a withheld fix in a corner case.

## Follow-up candidates
_None._ The RH7310-004 wording observation from 02-spec-author.md is still in `00-lead.md`.
