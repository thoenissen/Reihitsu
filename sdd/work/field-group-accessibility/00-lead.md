# Run field-group-accessibility

- Issue: thoenissen/Reihitsu#2362 (`agent-filed`; its goals are proposals)
- Branch: `claude/focused-meitner-6o1kgv`; PR: thoenissen/Reihitsu#2548 (draft claim)
- Lane: `behavior-change` — the issue asks for new formatter output and leaves the output itself open to the maintainer.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when candidates exist. None skipped.

## Intake check

`scripts/format.sh` on the issue's input writes no blank line between `A` and `_b` nor between `S` and `_t`, and one between `_b` and `S`: the behavior the issue asks to evaluate does not exist on `main` yet. `sdd/changes/2026-12/blank-lines-members-types.md` (Decisions) records that accessibility starts no group, and that separating the groups by accessibility may be considered later, so the goal does not contradict that change doc: it reopens what the doc left open.

## Clarifications

- The issue is an idea to evaluate. The boundaries are the maintainer's to decide before any change: whether each accessibility starts its own group, how `protected internal` and `private protected` count, and the interaction with `readonly`. Keeping today's groups is one of the outcomes.
- The issue's one comment carries the agent footer, so it is no maintainer clarification. It says the issue was scheduled for 1.12.0 and goes before thoenissen/Reihitsu#2543.

## Maintainer answers

Batch 1 (2026-12-30), every question of `01-spec-author.md` answered as recommended:

- 1A — a change of accessibility between two fields of one kind starts a new group; gaps with a comment or a directive are laid out as between two kinds today, as the second input of question 1 shows.
- 2A — it applies to all five kinds: constants, static fields, instance fields, instance field-like events, static field-like events.
- 3A — each of the six accessibilities is its own group.
- 4A — a declaration without an accessibility modifier counts with the accessibility C# gives it: `private` in a class or struct, `public` in an interface.
- 5A — `readonly` starts no group, nor does any other modifier.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape question | Ask the gaps with a comment or directive on their own? | No, shown inside question 1 | FMT-BLANK-021 and FMT-BLANK-026 give one output once the groups differ | the output is shown with question 1 | - |
| 2 | Shape question | Offer "keep the author's blank line" as an option? | No | `sdd/policy.md`, *Formatter completeness* | no output changes by not offering it | - |
| 3 | Shape question | Under 4A, restate the accessibility rule? | No, refer to SHARED-ORDACC-001 and SHARED-ORDACC-002 | one statement per rule | spec wording only | - |
| 4 | Spec author | Change FMT-BLANK-022 in place or retire it? | In place | it is still the one decision which fields form a block | spec structure only | 786c830 |
| 5 | Spec author | Widen SHARED-ORDACC-001/-002 to the formatter? | No, FMT-BLANK-022 refers to them | one statement of the rule | spec wording only | 786c830 |
| 6 | Spec author | Example in RH5404-003 for the changed fix result? | Yes | it seeds the test | RH5404-003, unchanged, and answer 1A give the output | 786c830 |
| 7 | Spec author | Folder of the change doc | `2026-12/` | the run publishes in December | file location only | 786c830 |
| 8 | Spec author | Split declaration and RH5404 results the maintainer was not shown | No question; listed in the PR | unchanged FMT-BLANK-021, FMT-BLANK-022 (split fields read as written) and RH5404-003 give exactly one output each | resolved by unchanged requirements and answer 1A | 786c830 |
| 9 | Skeptic | `Why` says each step of RH7110's order is one block | Reword: one block per kind | true only per kind | explanation only | 0c98aea |
| 10 | Skeptic | Accept the change doc? | Yes, with the rewording of row 9 | skeptic: proceed | the outputs are answered | 0c98aea |

## Follow-up candidates

_None yet._

## State

Audit passed on 2096382aa7d26baa64c1a186cfc3c8ba7f543b70, no findings. Running: validator. Then: publish (lead.md, section 8); no follow-up candidates, so no issue manager.
