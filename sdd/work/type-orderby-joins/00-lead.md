# Run: type-orderby-joins

- Issues: thoenissen/Reihitsu#2097, thoenissen/Reihitsu#2105, thoenissen/Reihitsu#2106 (all `agent-filed`)
- Branch: `claude/dazzling-einstein-ousb57`; pull request thoenissen/Reihitsu#2402 (draft); base `6890905`
- Lane: behavior-change. Each issue asks for new formatter output (a join) and names an output question; all share the line-break phase's join mechanism.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Intake check (`scripts/format.sh` on `main`, each issue's own input)

- thoenissen/Reihitsu#2097: **already holds**. Output is `global using System;` and `using static System.Math;`. Decided by FMT-BREAK-070, pinned by `HeadKeywordJoinTests.SpecExampleDirectiveHeadKeywordsAndNamesJoin`. Escalation 4: close without a run?
- thoenissen/Reihitsu#2105: does not hold. `-y` stays on its own line, four columns right of `orderby`.
- thoenissen/Reihitsu#2106: does not hold. All four wraps stay (`int⏎? n`, `int⏎* p`, `List⏎<int> l`, `new List⏎<int>()`).

## Clarifications

Each issue has a comment recording "answer A" from the 1.9.0 question round. The comments carry the agent footer, so by `sdd/policy.md`, *Issue intake*, they are proposals; the answers are confirmed with the first batch.

An earlier recorded answer (`sdd/changes/2026-12/unowned-gap-joins.md`, *Decisions*, 11A) keeps `orderby n⏎, -n` as written and joins the comma behind `descending`.

## Maintainer answers

Open, asked in the first batch:

1. Close thoenissen/Reihitsu#2097 without a run? (recommended: yes)
2. thoenissen/Reihitsu#2105: join an ordering behind a comma? (recommended: A, join)
3. thoenissen/Reihitsu#2106: join the gaps inside one type? (recommended: A, join)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

Last step: intake check. Next: record the answers, then spawn the spec author.
