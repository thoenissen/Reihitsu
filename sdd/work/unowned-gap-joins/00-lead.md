# Lead — unowned-gap-joins

- Branch: `claude/ecstatic-einstein-q562n8` (designated by the session)
- PR: thoenissen/Reihitsu#2100 (draft, claim)
- Base at claim: `origin/main` c9a7d5d
- Slug: `unowned-gap-joins`
- Lane: **behavior change**

## Issues

All four carry `agent-filed`: their goals, target behavior, and recommended options are proposals.

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1927 | yes | behavior change | Asks whether to join line breaks in gaps no rule owns (`foreach … in`, `from x in`, `on x equals`, relational `>⏎1`, prefix unary operator, `return⏎;` / `throw⏎;`); a new join is changed visible output with a change doc |
| thoenissen/Reihitsu#1905 | yes | behavior change | Asks whether to join a qualified name split at its `.`; new join, change doc |
| thoenissen/Reihitsu#1875 | yes | behavior change | Asks whether to join a postfix `++`/`--` written below its operand; new join, change doc |
| thoenissen/Reihitsu#1876 | yes | behavior change | Asks whether to join `new int⏎[3]` and `stackalloc⏎[]` brackets; new join, change doc |

Shared mechanism: each asks whether the line-break phase joins a line break in a gap that no requirement owns yet, following the scheme of FMT-BREAK-041 (join an empty gap, refuse a gap holding a comment or directive).

Roles the lane runs: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Clarifications on the issues (summarized)

No maintainer-written clarification exists; every comment is agent text (coordinator notes, triage notes), i.e. proposals:

- #1927: coordinator note says the issue's Before is outdated — since FMT-INDENT-034 all six gaps stay as continuation lines (the issue's option B); a new Before is needed.
- #1905: triage note — planned for the run on joins no phase owns; the comment-held split's column follows the general continuation rule (FMT-INDENT-034). Agent note: a qualified name wrapped behind its dot is already joined inside a constraint and inside list elements (FMT-BREAK-015), not in a member/local type, using alias, namespace name, explicit interface specifier, cast, `typeof`, `default`, object-creation type, base type. A comment-held line in a qualified name is a rare input (RH5044, RH5046, RH5104 report it). Coordinator note: Before outdated (now the continuation column, option B for a plain break).
- #1876: coordinator note — `new⏎[]` is already joined (FMT-BREAK-041); only `new int⏎[3]` and `stackalloc⏎[]` remain.
- #1875: no comments.

## Maintainer answers

1. Escalation 8 (16 issues named): the maintainer chose to run #1927 together with #1905, #1875, #1876 in this session; the other issues of the prompt go to later runs.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub MCP tools are not available in this session | Roles read issues with `gh api repos/thoenissen/Reihitsu/issues/<N>` and `.../comments` (read-only); the lead writes the PR through `gh api` | Only `gh api` reaches GitHub here | Tooling only | — |

## Follow-up candidates

From `01-spec-author.md` (outside the run; each stays as today in every option of the run):

1. A declaration's type and its name on two lines (`int⏎x`, `foreach (var⏎y`) — 01-spec-author, #1927 FC1
2. `yield⏎return` / `yield⏎break` — 01-spec-author, #1927 FC2
3. Range operator `1⏎..⏎2` outside a list — 01-spec-author, #1927 FC3
4. `orderby y,⏎-y` orderings after a comma — 01-spec-author, #1927 FC4
5. Other gaps inside a type: `int⏎?`, `int⏎*`, `List⏎<int>` — 01-spec-author, #1876 FC5

## State

- Last step finished: spec author handover `01-spec-author.md` (a5823dc), verdict shape question for all four issues; questions 1–9 (9 = escalation 10) posted to the maintainer as the first batch.
- Next: on the answers, record them here, continue the spec author for the full draft, then the skeptic.
