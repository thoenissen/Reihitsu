# Lead — attribute-list-in-front

- **Issue:** thoenissen/Reihitsu#2542, `agent-filed` (its goals are proposals). Milestone 1.12.0.
- **Branch / PR:** `claude/festive-mayer-vjhw5x`, draft PR 2549.
- **Lane:** behavior-change — the issue asks for new diagnostics and names an open output question.
- **Roles run:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. **Skipped:** none.
- **Clarifications:** the issue's one comment is agent text (scheduling: goes before #2543, whose rules judge this fix's output). No maintainer clarification.

## Intake check

The goal does not hold yet. The issue's two inputs, run on `b670827` with `scripts/apply-fix.sh`: RH5505 and RH5517 report `no-diagnostic` under LF and CRLF. `scripts/format.sh` splits both inputs as the issue shows.

Context: `sdd/changes/2026-12/header-element-diagnostics.md` holds the maintainer's answers for the same question on RH5501 and RH5503 (its *Decisions*).

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | How is the requirement stated? | By its cause: the first list of a declaration whose `[` stands on the line of the token in front of it, with the exclusions the answers give | A list of token kinds would miss members | Spec wording; the answers fix the outputs | |
| 2 | spec author | Fix for a list inside an initializer (SHARED-ATTR-009) whose line has to break in front | Withheld | No column is known there; computing it is the machinery `sdd/policy.md` rules out | Rare input class, withheld by *Code-fix coverage*; name it under the PR's review notes | |

## Follow-up candidates

_None yet._

## State

Last step finished: spec author, `Verdict: shape question` (01-spec-author.md). Waiting for the maintainer's answers to its output questions 1 to 3, asked as the run's first batch with the labels of that handover. Next: record the answers, then spec author for the full draft (cold cache by then: fresh agent).
