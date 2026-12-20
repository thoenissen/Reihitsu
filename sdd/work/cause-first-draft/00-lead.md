# Lead — cause-first-draft

- Issue: thoenissen/Reihitsu#2343 — squad: state requirements and refusals by their cause from the first draft. Labels `maintenance`, `agent-filed`: its goals are proposals. No comments.
- Branch: `claude/wizardly-darwin-2y7p7q` (designated by the session). Draft PR: thoenissen/Reihitsu#2348. Claim commit pushed.
- Slug: `cause-first-draft`.

## Intake check

Text goal, read on `main` (1b07ee5):

- `squad/roles/spec-author.md` step 6 already asks to state a *boundary* by its cause in syntax-tree terms, with lists only as explanation. It does not name requirements, refusals (withheld fix, construct left as written), or a declared unsupported shape, and does not say "from the first draft".
- `squad/roles/skeptic.md` has no check of a draft for a requirement, refusal, or declared shape stated as a list of shapes.

The goal does not hold yet; the run goes on.

## Lane

Tooling — the issue changes only `squad/roles/*.md`, which the lane-check table classifies as tooling.

Roles: implementer (writes the role-file text), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither); test implementer (the changed files are prose; no test pins their wording; the architecture tests already check their Markdown links); cleaner (no C# and no file the build reads changes).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Audited SHA

—

## Worklist / next step

Next: spawn the implementer.
