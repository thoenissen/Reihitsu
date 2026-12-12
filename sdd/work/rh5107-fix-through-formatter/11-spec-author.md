Role: spec author
Commit: 67cdd355672f1c3a3fe6effaec58c2ae413f8ffd
Verdict: text written

My prompt named the issue, slug, branch, audited SHA, and the one finding to route (`09-auditor.md` finding 2). It carried no intended fix, suspected cause, or hoped-for verdict beyond that routing.

Finding 2 fixed:

- `documentation/rules/RH5107.md`, *How to fix it*: the first sentence now reads "Move the comma to the end of the line of the parameter in front of it." The old sentence claimed that every parameter starts its own line, aligned under the first parameter. That is wrong: after the fix, the first parameter stands behind `(`, and moving a comma alone leaves `int a, int b` on one line in input `D`. The second sentence, which states what the code fix does to the whole list, is unchanged.
- `sdd/changes/2026-12/rh5107-fix-through-formatter.md`, item 14, the *after* quote: the same sentence replaced, so the quote matches the page.

Both edits are prose. No example, metadata, requirement ID, or `Uses` row changes. `RuleDocumentationExampleTests` reads only the examples, and the page still does not mention the formatter. `scripts/lane-check.sh docs --head worktree` reports a mismatch because it compares the whole run against its base, which needs behavior-change, the lane the run claimed. My own diff is the two Markdown files above. The concurrent cleaner edit of the C# provider is not mine and is not staged by me.

## Changed requirements
_None._ Rule-page prose and the change doc's quote of it only.

## Examples for the tests
_None._

## Examples checked
_None._ No example was added or changed.

## Output questions
_None._

## Internal choices
- I took the auditor's suggested sentence word for word. The alternative was "Move the comma to the end of the preceding line", the old wording, but "preceding line" is vague when a blank line stands in front of the comma.

## Follow-up candidates
_None._ The code-fix title candidate in `00-lead.md` (decision 14) stands.
