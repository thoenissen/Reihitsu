# Lead — indexer-parameter-join

- Issues (prompt order): thoenissen/Reihitsu#1889 (`agent-filed`), thoenissen/Reihitsu#2123 (`agent-filed`). Goals of both are proposals.
- Branch: `claude/festive-heisenberg-lpjc7h` (session-designated). Draft PR: thoenissen/Reihitsu#2139.
- Slug: `indexer-parameter-join`
- Lane: **behavior change**.
  - #1889: asks for new formatter behavior (join the wrapped parameter list of an expression-bodied indexer onto one line); changes requirements FMT-BREAK-011/012 and the SHARED-DIAG-010 exception — a requested change of behavior, not a deviation from a spec.
  - #2123: asks for the same join for every indexer (accessor-list indexers too), with the open question whether methods follow — new behavior, behavior change.
  - Shared mechanism: the formatter's line-break decision for an indexer's bracketed parameter list (`sdd/specs/formatter/line-breaks.md`).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Maintainer clarifications: the triage comments on both issues carry the agent footer, so they are agent text; they record a triage decision (milestone 1.7.0, both issues in one run, after #2127/#2128 — both closed — and before #956). No clarification of the intended output.
- Both issues ask an output question (whether and how far the join goes); it goes to the maintainer as a batch before the test implementer, with the answers kept consistent between the two issues.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author), answered "as recommended": **1A** — every indexer (expression body or accessor list) joins a wrapped parameter list onto one line; methods and all other parameter lists stay wrapped; a list holding a comment, directive, or disabled text stays as written. **2A** — a list with a parameter that spans lines stays one parameter per line.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Claim pushed (f17ca95), prepare.sh green.
- 01-spec-author: shape question (Q1 which declarations join; Q2 a parameter that spans lines). Asked as the run's first batch; answered 1A, 2A.
- Next: continue/spawn spec author with the answers for the full draft (change doc + spec diff).
