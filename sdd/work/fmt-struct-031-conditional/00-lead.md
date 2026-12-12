# Lead — fmt-struct-031-conditional

- Issue: thoenissen/Reihitsu#2239 — `agent-filed` (goals are proposals), labels `bug`, `formatter`.
- Branch: `claude/upbeat-meitner-p5mjag` (session-designated). Draft PR: thoenissen/Reihitsu#2262.
- Slug: `fmt-struct-031-conditional`.
- Lane: **bug-fix**. Reason: the issue reports an observed-versus-expected difference — the formatter's output no longer compiles in the build that defines the conditional symbol — against unchanged requirements (FMT-STRUCT-031 with FMT-STRUCT-017 and FMT-PIPE-003). The spec author runs only to state the condition in FMT-STRUCT-031 (a clarification); no change doc expected.
- Roles: spec author (clarification) → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Maintainer clarifications: the only comment is an agent triage comment (milestone 1.8.0, own run); no maintainer clarification.

## Intake check

`scripts/format.sh` on `main` (c20d397), fixtures in `/tmp/intake`: the first input of the issue, h01, and h04 reproduce the issue's "Today's output" exactly. The goal does not hold yet; the run goes on.

## Maintainer answers

- Batch 1 (asked after 01-spec-author.md): question 1, the column of a kept semicolon behind a closing brace — A (brace's column, recommended) or B (one level deeper). Awaiting answer.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Which keep condition FMT-STRUCT-031 states | The spec author's three-part condition (01-spec-author.md, *Internal choices*), not the issue's proposed SHARED-EMPTY-007 condition; the issue's goal of one shared condition is dropped for that class | The issue's condition would keep the semicolon in `}⏎#if !X⏎;⏎#endif`, which the maintainer's answer 9 in `sdd/changes/2026-12/type-semicolon-removal.md` removes | Every output it changes broke a build (FMT-PIPE-003); the answered case keeps its output | pending |
| 2 | Spec author | A type with members whose gap holds disabled text | Keep the semicolon | Telling disabled `;` from disabled code needs reading disabled text; FMT-PIPE-003 leaves unprovable rewrites unchanged; rare class refused by its cause | Leaving a construct as written for a rare class (`maintainer.md`) | pending |
| 3 | Spec author | FMT-STRUCT-017 breaks the `X` build with no semicolon removed (`class E⏎{⏎}⏎#if X⏎;⏎#endif` → `class E;⏎#if X⏎;⏎#endif`) | Adjacent fix, taken into the run | Same mechanism, same component, small, gets a test, the CLI reaches it | Brings the output back to FMT-PIPE-003; the output equals the input | pending |
| 4 | Spec author | Change doc | Decide after the answer to output question 1: none for B; for A, a new FMT-INDENT requirement is new behavior and gets a change doc recording the answer | — | — | pending |

## Follow-up candidates

(none yet)

## State

- Last step: spec author handed over `shape question` (01-spec-author.md); batch 1 asked.
- Next: route the answer to the spec author (continue, or fresh with 01 and 00), for the full draft including decision 3; then the skeptic.
