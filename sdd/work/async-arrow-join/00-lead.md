# Run: async-arrow-join

- Issue: thoenissen/Reihitsu#2098 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.9.0.
- Branch: `claude/inspiring-mendel-5lwvta` (session-designated). Draft PR: #2376.
- Slug: `async-arrow-join`.
- Lane: behavior change — the issue requests changed formatter output (a wrap on either side of the `=>` of an async expression body that FMT-STRUCT-025 keeps, for a return type that is an alias or custom task type) and names an output question.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if candidates are marked `issue`.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (fbb4eb8): every wrap at the `=>` stays as written (only the missing final newline was added). The goal does not hold yet; the run goes on.

## Clarifications

The issue's only comment, under the maintainer's account, records "answer A (join)" from a 1.9.0 question round, but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. The output question is therefore still asked in this run (before the test implementer); the comment is mentioned to the maintainer.

## Maintainer answers

- Shape batch, question 1 (01-spec-author.md): **1A** — a wrap directly in front of or behind the `=>` of an async method or local function whose expression body is kept because its return type is an alias or custom task type is joined; a wrap inside the expression stays.
- Shape batch, question 2: **2A** — the join applies to every member arrow the formatter keeps, whatever kept it (conditional group crossing the body, unsafe rewrite), for methods, local functions, constructors, finalizers, operators, conversion operators; disabled branches stay as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author (shape) | Which spec carries the join | Widen FMT-BREAK-026 to every expression-bodied member whose arrow reaches the line-break phase, as the spec author recommended; no separate requirement keyed on FMT-STRUCT-025/007 | One rule in one place, matching answers 1A and 2A | Spec ownership is internal; the output is the maintainer's answers | (spec author's draft) |
| 2 | Spec author (shape) | Continue or fresh spec author for the full draft | Fresh | Context growth 74k with cold cache (>50k) | Process only | — |

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Next step

Fresh spec author writes the full draft (change doc + spec diff) on answers 1A, 2A.
