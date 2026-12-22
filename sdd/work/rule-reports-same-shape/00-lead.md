# 00 — Lead

Slug: `rule-reports-same-shape` — Lane: docs — Branch: `claude/epic-franklin-c23txb`

## Issue

- thoenissen/Reihitsu#2130 — `agent-filed`; its goals are proposals. The maintainer's triage comment carries the agent footer and only assigns a milestone; there is no maintainer clarification.
- Intake check (text goal, read on `main` at 709b14e): the goal does not hold yet. `sdd/specs/formatter/line-breaks.md`, which the issue names, has since been split; the requirements now stand in:
  - `line-breaks-joins.md`: FMT-BREAK-009 — its `Why:` already lists constructs RH5113 reports; the listing is still to be verified
  - `line-breaks-lists-expressions.md`: FMT-BREAK-011, FMT-BREAK-016, FMT-BREAK-017
  - `line-breaks-declarations.md`: FMT-BREAK-023
  - `line-breaks-attributes-accessors.md`: FMT-BREAK-024, FMT-BREAK-026, FMT-BREAK-027
  - `structural-transforms.md`: FMT-STRUCT-001

Lane reason: only Markdown spec wording changes; no output and no requirement changes.

Roles run: spec author, spec checker. Skipped: skeptic, test implementer, implementer, cleaner, auditor (docs lane); validator (docs lane, build-free diff that touches no rule page).

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | FMT-BREAK-069 makes the same claim but the issue does not name it. Correct it here? | Yes, adjacent fix | Same defect, same file, one clause | Only a `Why:` changes | 00fce25 |
| 2 | Spec author | Name the rules' requirement IDs in each `Why:`? | No, describe the reports in words | Keeps the `Uses` rows small; the rule's spec states the detail | Spec wording | 00fce25 |
| 3 | Spec author | The `Why:` of SHARED-ATTR-005 makes a claim about the formatter that FMT-BREAK-069 contradicts. Correct it here? | Yes, adjacent fix, by a fresh spec author (the first one is large) | One sentence in the counterpart of FMT-BREAK-027; cheaper than a run of its own | Only a `Why:` changes; what the rules report stays | 7078cc2 |
| 4 | Spec author | RH5111-001 names fewer assignments than the rule reports | Register, not an issue | Damages no user code; a search of `src/` found no such shape; `thoenissen/Scruffy` is not reachable from this session | Not part of this run | follows |

## Follow-up candidates

- RH5111 is silent on a simple assignment that is the whole value of a declarator (`var a = b⏎= 5;`) — `03-spec-checker.md` — `register`, in one entry with the next one (same shape: a nested simple assignment).
- RH5111-001 is narrower than what RH5111 reports (nested simple assignments) — `01-spec-author.md` — `register` (rare shape, no corpus file known, no damage).

## State

Repair round 1: findings 1 to 5 of `03-spec-checker.md`, all `PR-introduced`, all routed to a fresh spec author (`04`). Then a fresh spec checker (`05`).
