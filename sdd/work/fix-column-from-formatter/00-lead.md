# Lead — fix-column-from-formatter

- Issue: thoenissen/Reihitsu#1684 — `agent-filed` (goals are proposals). Milestone 1.8.0. Labels: analyzer, maintenance, agent-filed. No comments.
- Branch: `claude/zen-babbage-95fo61` (session-designated). Draft PR: #2279.
- Slug: `fix-column-from-formatter`
- Lane: **behavior-change**. Reason: the issue's `Lane: bug-fix` line is a proposal. Its goal deletes the refusal inside an initializer or anonymous object that SHARED-STMT-004 states, so code fixes become offered where they are withheld today — a code-fix availability change on a visible surface, which needs a spec change and a change doc. The structural part (delegating the column to the formatter) is production code. Should the spec author find that no visible output changes and no change doc is needed, the lane narrows by the lane check.
- Roles run: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist.
- Intake check: none. The goal is structural (the fixes no longer compute a column themselves) and the refusal's removal is a decision, not an input a repository script runs to show the goal already holding; recorded per lead.md section 3. The skeptic keeps the premise check, including whether delegation is possible at all and the related open issue about a layout-only mode of the node-level entry point.
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | 01 | How the fix obtains the column (formatter call vs. reading the line) | Left out of the spec; skeptic checks the premise, implementer chooses | Mechanism is internal | Output is fixed by the Q1 answer | — |
| 1 | Claim | Lane | behavior-change, not the issue's proposed bug-fix | Removing the refusal changes where a code fix is offered; needs a change doc | The lane is internal; visible changes are asked as output questions | claim |

## Follow-up candidates

(none yet)

## Worklist / next step

- 01 spec author: verdict `shape question` (Q1: column of a moved statement, readings A today / B one level below the list's opening line / C whole-document column). Handover `01-spec-author.md`.
- Asked as first batch: Q1 with neighbour Q2 (RH5103-005 lambda block on the preceding statement's line). Waiting for the maintainer.
- Next: continue spec author with the answers for the full draft.
