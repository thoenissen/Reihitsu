# Lead state — switch-section-directive-reach

- Issue: thoenissen/Reihitsu#2554 (`agent-filed`: goals are proposals), milestone 1.12.0
- Branch: `claude/happy-hopper-7falnc` (designated); PR thoenissen/Reihitsu#2556 (draft)
- Lane: `behavior-change` — a bug that damages other builds, but FMT-SWITCH-010 states today's behavior as intended (a directive nested in a statement does not block the section), so the requirement changes and a change doc is needed.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.

## Intake check

The goal does not hold yet. `scripts/format.sh` on `main` (1facd33) over both inputs of the issue and an `else` variant of shape 2 braces section 1 in each:

- Shape 1: `{` is written in front of `if (b)`, `}` behind `N(1);` inside the `#if !X` group; with `X` the `}` is missing.
- Shape 2: `}` is written in front of `#if X`, so the `finally` is cut off from its `try` with `X`.
- `else` variant (`while (true) if (b) return 1;` followed by `#if X else return 2; #endif` in front of the next label): `}` is written in front of `#if X`, so the `else` is cut off. The inner `if` body is braced as well, by a different phase.

## Maintainer's clarifications

- The issue comment (carries the agent footer, so not a clarification of the goals) places the issue in 1.12.0 as a run of its own.
- Standing rule of the maintainer for the formatter's braces, also summarized in the issue: what cannot be formatted safely is not formatted; adding braces is a service, not an obligation. The maintainer does not want many rare `#if` shapes asked one by one.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Question 1: does a conditional directive anywhere inside a section, or an `#if` directly behind an open `if`/`try`, keep it unbraced, also where braces would do no harm? | Yes (option A) | The maintainer's recorded answer in `brace-embedded-statements.md`, *What cannot be formatted safely is not formatted*: refused by a cheap check on the cause, also where the braces would do no harm, and a further shape of this kind needs no question of its own; the same two conditions were chosen there for bodies | Decided by a recorded maintainer answer and the standing rule above | 74c9a8f |
| 2 | Spec author | Question 1, option C: declare the shape unsupported? | Not an option, so no escalation 10 | By `sdd/policy.md`, a shape that deletes no special case is not declared, and the handover says this one deletes none | The output stays as decided in row 1 | - |
| 3 | Spec author, skeptic | Question 2 / finding 1: braces hide a section's own local or label from code another build has elsewhere in the switch. Take it in? | Yes: a section that directly declares a local or label stays unbraced when a conditional directive stands elsewhere in the switch block; only that section, not the switch. (First decided as a follow-up, reversed on the skeptic's evidence.) | Same cause as the issue states, damages user code (also silently, when a field has the local's name); otherwise the changed requirement itself would demand the damage for an `#if` directly behind such a section | The recorded maintainer answer of row 1: a body whose braces could change or break another build stays unbraced, by a cheap check on the cause, without a question per shape. The PR lists it with before and after | fcbbd8b, 6704036 |
| 4 | Skeptic | Architecture finding: the check for an `#if` behind an open `if`/`try` is private to `ControlFlowBraceTransform` | Share it in this run: one helper used by both phases, no new type, no copy | A copy would be a second owner of one decision; idempotency depends on both agreeing | Internal structure; bodies keep their output | 6704036 |
| 5 | Auditor | Hint: look up the next token only after the statement's end is checked | Not taken | Not measurable at realistic sizes; the order is the one the body phase had | Internal | - |

## Follow-up candidates

None (the local/label case joined the run, decision 3).

## State

Audit passed, audited SHA 1ae4829ace71be0787360efdcaf76a2e11733a17. Next: validator (running), then section 8 (note, delete work folder, trigger commit, PR text).
