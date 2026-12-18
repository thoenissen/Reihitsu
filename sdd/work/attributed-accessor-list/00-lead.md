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
| 2 | Spec author 02 | Comment-kept break in front of `=` (`int V { [A] get; set; } // v` then `= 1;`) | List stays on the declaration's line | Follows answer 1A's reason (nothing after the list counts); rare shape, no corpus hit | Answered pattern of 1A; rare shape decided by the lead, listed in PR Review notes | a439a0b |
| 3 | Spec author 02 | RH5527, RH5528 and every rule using SHARED-ATTR-006/-014 change with RH5530/RH5531 | Change together | Answer 1A: the rules must not ask for a layout the formatter decided against; one shared requirement; rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 4 | Spec author 02 | RH5531 newly reports the second list of `[A] [B]` on such a property (merge, as the formatter does) | Report it | Follows 1A (`[A, B]` stays merged; analyzer follows formatter); rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 5 | Spec author 02 | RH5111 fix result changes because it formats the whole property | Accept | Fix result follows the formatter output 1A decided; rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 6 | Spec author 02 | New conditions inside FMT-BREAK-024 vs new ID; rule pages RH5527/28/30/31 unchanged | As recommended | Keeps test tags; pages stay true | Internal | a439a0b |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: spec author 01 (shape question for both issues).
- Done: first batch answered (1A, 2A).
- Done: spec author 02 (change doc `sdd/changes/2026-12/attributed-accessor-list.md`, Draft; spec diff). Decisions 2-5 taken as answered pattern / rare shapes.
- Now: skeptic on the spec diff.
- Next: accept change doc after skeptic; status-only follow-up sets Accepted; then test implementer (no output questions open unless skeptic raises one).
- Next: route answers to the spec author (continue or fresh) for change doc + spec diff (FMT-BREAK-024/-027/-032; SHARED-ATTR-006/-014 under 1A), then skeptic.
