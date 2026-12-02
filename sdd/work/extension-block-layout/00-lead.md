# Lead — extension-block-layout

- Issues (prompt order): thoenissen/Reihitsu#1785 (`agent-filed`), thoenissen/Reihitsu#1636 (`agent-filed`). Goals of both are proposals.
- Slug: `extension-block-layout`
- Branch: `claude/sharp-ptolemy-emr8ah` (session-designated); draft PR thoenissen/Reihitsu#2067
- Base at claim: `2cd52bd` (origin/main)
- Lane: **behavior-change**
  - #1785: asks that an extension block's braces and members start their own lines (FMT-BREAK-002) — a requested change of visible formatter output; needs a change doc.
  - #1636: asks that an extension block's `where` clause starts its own line (FMT-BREAK-023) and that RH5110 reports and fixes it — requested change of formatter and analyzer output; needs a change doc.
  - Shared mechanism: which declaration kinds the formatter's line-break rewriters (and RH5110) treat as type-like owners of braces and constraint clauses; extension blocks are missing. Both issues are each other's companion (#1636's comment, #1785's body).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Maintainer clarifications

None. All comments on both issues carry the agent footer and are proposals. Summary of the agent comment on #1785: an observed `main` output where the extension block's braces stay where written while its members are laid out; the comment states that the type-kind lists differ across at least six places matching their own specs, and that a single derived kind set is not achievable because of typed `Visit<X>Declaration` overrides and type patterns.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub access for roles | No `mcp__github__*` tools exist in this session; roles read issues with `gh api` REST (read-only) | Session environment offers only `gh api` | Tooling only | – |

## Follow-up candidates

(none yet)

## State

- Audited SHA: –
- Last step finished: claim, prepare.sh green
- Next step: spec author
