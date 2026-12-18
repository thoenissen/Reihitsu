# Lead — attributed-accessor-list

Issues: thoenissen/Reihitsu#1552 (agent-filed), thoenissen/Reihitsu#2059 (agent-filed). Both are output questions on FMT-BREAK-024 (`sdd/specs/formatter/line-breaks.md`): when an accessor list that carries an accessor attribute stays on its declaration's line.
Branch: `claude/nice-rubin-t9tc2m` (session-designated). Draft PR: #2323. Base at claim: 42be213.
Slug: `attributed-accessor-list`.

## Lane

Behavior change. Both issues request changed formatter output (and a possible rewording of FMT-BREAK-024); the change is a visible output change, so a change doc is expected. One shared mechanism (FMT-BREAK-024 accessor-list layout in `LineBreakPhase`), so one run.
Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when candidates are marked `issue`. None skipped.

## Intake check (scripts/format.sh on main 42be213, fixtures in /tmp/intake)

- #1552: goal does not hold. `X P { [A] get; set; } = new X { A = 1 };` expands the accessor list (`{`, `[A]`, `get;`, `set;`, `}` each on a line, then `} = new X` with the initializer). Without `[A]`: `X P { get; set; } = new X` stays on one line, initializer below.
- #2059: goal does not hold. The wrapped-`this` indexer is joined and keeps `{ [A] get; }` on its line; the `[[A]\n int a]` indexer is joined to `int this[[A] int a]` but its list is laid out over lines. Matches the issue's "Today's output".

## Maintainer clarifications

- Triage comment on #2059 (maintainer-decided, 2026-12-01): milestone 1.8.0, one run together with #1552 because they share the open question on FMT-BREAK-024, after #2058 (closed).
- Later agent comment on #2059 (agent text, not a clarification): FMT-BREAK-058 now joins wrapped indexer parameter lists, so more indexers reach the question; not run against the two readings.

## Maintainer answers

- First batch (questions 1 and 2 of 01-spec-author.md): the maintainer chose the recommended options, 1A and 2A. 1A: on a property, an initializer that spans lines never counts; the attributed accessor list stays on the property's line, the initializer is laid out as without the attribute, `[A, B]` stays merged, and RH5530/RH5531 stop reporting code written as that output. 2A: the declaration is judged on the lines the formatter gives it; every declaration it joins onto one line keeps its list on that line (only the `long` indexer of question 2 changes); a wrap a comment keeps stays laid out.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Questions 1 and 2 of 01-spec-author.md hold no corpus hit: decide as rare shapes, or ask? | Ask both as the first batch | The maintainer triaged both issues as one open question for them to decide (triage comment on #2059), so the case passes the follow-up filter's "maintainer asked for it" and is not a rare shape under maintainer.md | Nothing decided; the maintainer decides the visible output | — |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: spec author 01 (shape question for both issues).
- Done: first batch answered (1A, 2A).
- Now: spec author writes change doc + spec diff.
- Next: route answers to the spec author (continue or fresh) for change doc + spec diff (FMT-BREAK-024/-027/-032; SHARED-ATTR-006/-014 under 1A), then skeptic.
