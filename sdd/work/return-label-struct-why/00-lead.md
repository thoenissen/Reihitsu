# Lead — return-label-struct-why

- Issues: thoenissen/Reihitsu#1659 (agent-filed), thoenissen/Reihitsu#1538 (agent-filed)
- Branch: claude/serene-noether-3id8ys (session-designated); draft PR #2384
- Slug: return-label-struct-why
- Lane: tests

## Issues and intake

### thoenissen/Reihitsu#1659
Output question whether the FMT-SWITCH-006 exemption (a `break`-only section never braces the switch) extends to a section whose only statement is a terminal `return` or `throw` under a multi-line delimited label (FMT-SWITCH-004). An issue comment (maintainer account, agent footer, so agent text under `sdd/policy.md`, *Issue intake*) records answer B: the exemption stays limited to `break`; such a section keeps its braces, one level under the label; and the run with #1538 adds a regression test that pins this layout.

Intake check (`scripts/format.sh`, origin/main a3b5b25): the issue's input formats as B — the `return`-only and the `throw`-only section under `case Point { X: 1 }:` are braced, braces one level under `case`, the switch is braced, a blank line separates the sections. Unchanged FMT-SWITCH-004 and FMT-SWITCH-006 already demand this output, so no output question is open. No existing test pins a `return`- or `throw`-only section under a multi-line label (searched `SwitchCaseBraceRequirementTests`, `SwitchCaseBracesTests`, `SwitchCaseBraceRewriterTests`). → tests lane (coverage-first).

### thoenissen/Reihitsu#1538
Text goal: the `Why:` of FMT-STRUCT-003 (`sdd/specs/formatter/structural-transforms.md`) says "Bracing rebuilds the body's surrounding trivia from its comments only", which the issue says the code no longer does. Intake: the sentence still stands on main (line 115). Goal does not hold yet. Lane on its own: docs; the tests lane admits the text change.

## Roles

Tests lane: spec author (FMT-STRUCT-003 `Why:` text for #1538; nothing for #1659 unless its tests need a spec example), skeptic (spec against the code, both issues), test implementer (#1659 regression tests), cleaner, spec checker, validator. Skipped: implementer and auditor (not in the tests lane).

## Maintainer answers

(none in this run)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The two issues' own lanes differ (#1659 tests, #1538 docs); split (escalation 8)? | One run in the tests lane, no split asked | The maintainer named both in one prompt, and the issue comment on #1659 plans exactly this combined run; docs widens to tests along the lane order, and both are tiny, so no issue waits on an expensive one | Lane choice is internal; #1538 changes spec text only | claim |
| 2 | Intake | Is #1659's output still in question, given its answer is recorded only in agent text? | No: treated as decided | Unchanged FMT-SWITCH-004/006 demand the braced output; the run pins main's output and changes none | No output changes | — |
| 3 | Spec author | FMT-SWITCH-010 `Why:` repeats the stale 'rebuilds trivia from its comments only' sentence (same `BlockWrapTriviaUtilities` carry) | Adjacent fix in this run, by the spec author | Same stale statement as #1538, text only, a few lines, cheaper here than as its own run | Spec text only; no output changes | d2b7c77 |
| 4 | Skeptic | #1659: three existing tests already pin a `return`-only section under a multi-line label | Narrow #1659's tests to the unpinned `throw`-only section: one test on the issue's shape (spec author's fixture, `return` and `throw` sections) | coverage-first; the `throw` case is unpinned | Pins main's output, changes none | — |
| 5 | Skeptic | #1659 goals: the A/B question and the issue's stale 'today' output | Dropped; the PR states the issue's example was not today's output | Unchanged FMT-SWITCH-004/006 decide the output | No output changes | — |
| 6 | Skeptic | FMT-SWITCH-010 `Why:` (d2b7c77) misstates the switch carry (`keepBlankLinesAboveFirstComment: true`); FMT-STRUCT-003 `Why:` should say only leading trivia is dropped | Route both corrections, and the optional wholly-inside-group sentence, to a fresh spec author | Spec text must match the code; the spec author is editing that clause anyway | Spec text only | 73ea67d |

## Follow-up candidates

- FMT-SWITCH-010 refuses a `#if` group lying wholly inside a section, while FMT-STRUCT-003 braces the matching `if` body (02-skeptic.md). Open question outside the run's issues; no user-code damage, no corpus hit → `register`.

## Next step

Spec author amendment done (03-spec-author.md, 73ea67d). Next: test implementer (#1659 throw-only test, decision 4).
