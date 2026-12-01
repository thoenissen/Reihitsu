# Lead — interface-indexer-accessor-list

- Issue: thoenissen/Reihitsu#1653 — `agent-filed` (goals are proposals). Milestone 1.7.0.
- Slug: `interface-indexer-accessor-list`
- Branch: `claude/epic-ramanujan-wbsfto` (session-designated). Draft PR: thoenissen/Reihitsu#2054.
- Lane: **tests**.
  - Reason: the issue asks, as an output question, whether an interface indexer wrapped before `[` (`int this⏎[int a] { get; }`) keeps its accessor list on the declaration's line once joined, and recommends option A (it stays). The lead ran `scripts/format.sh` on `main` (e6602900): the input already becomes `int this[int a] { get; }`, identical to the unwrapped baseline. Nothing visible changes; the run pins existing behavior with a spec statement (where none decides it yet) and tests. The issue's "a change doc is needed" is a proposal that does not hold, as no behavior changes.
- Roles run: spec author (writes the spec text when the run adds one), skeptic (spec against the code), test implementer, cleaner, spec checker, validator. Skipped: implementer and auditor (not in the tests lane).
- Maintainer clarifications: none. The one issue comment is an agent-written coordinator note (agent footer) and is a proposal, not a clarification: it observed option A already on `main` and proposed pinning it with a test and closing the issue.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Behavior change (issue's proposal) or tests | Tests | `main` already gives option A | Output unchanged; pinned as it is | claim |
| 2 | Lane | Change doc required? | No | No behavior changes | Same | — |
| 3 | Spec author | New requirement or clarify FMT-BREAK-024 | Clarify FMT-BREAK-024 (no new ID), as the spec author proposed | The accessor-list layout already belongs to FMT-BREAK-024; one owner | States today's output | 1570f16 |
| 4 | Skeptic | FC-010 class (indexer accessor list expanded in pass 1, collapsed in pass 2 when the only wrap is joined by a later LineBreakPhase rewriter: attribute list wrapped from its parameter, wrapped member access in a default value) — adjacent fix or follow-up | Follow-up, filed as a `bug`, named first under Review notes | Pre-existing on `main`; fixing needs production code and a rewriter-order change outside the tests lane; rare inputs, converges in pass 2 | The run changes no output; `main`'s output is left as it is | — |
| 5 | Skeptic | `shape` question: does the clarification's "judged on the lines this phase gives it" also cover the attributed-accessor sentence of FMT-BREAK-024 (`b01`, `b02`, `f01`)? | Not asked in this run: the clarification is scoped to the auto-accessor sentence (the issue's case); the attributed-accessor reading becomes a follow-up carrying the skeptic's question with readings A/B | Attributed accessors and attributes inside the parameter list are outside the issue; reading A would change `b02` and need production code | Today's outputs stay; nothing pinned for `b01`/`b02`/`f01` | cecad89 |
| 6 | Skeptic | Comment or directive between `this` and `[` | Follow-up with the spec author's open question | Not the issue's shape (a plain wrap) | Not pinned | — |

## Follow-up candidates

- An auto accessor list behind a declaration that stays over several lines (`int this[int a,⏎int b] { get; }`, `int⏎P { get; }`): no requirement decides whether the list stays on the last line; today it is expanded. Carries an open output question with readings A/B — `01-spec-author.md`; extended with the members in `02-skeptic.md`, follow-up 2 (incl. comment/directive between `this` and `[`).
- Formatter bug (FC-010; FMT-PIPE-004, FMT-BREAK-024): indexer accessor list expanded in pass 1, collapsed in pass 2 — `02-skeptic.md`, follow-up 1, *Breaking inputs*. Safety rail on `main` (idempotency): file as `bug`, name first in Review notes.
- Attributed-accessor reading of FMT-BREAK-024 for a joined declaration (`b01`, `b02`, `f01`) — the skeptic's `shape` question with readings A/B, `02-skeptic.md`, *Output questions*.

## Worklist / next step

- Spec author done (1570f16). Skeptic done (cc60c0a, output question → decision 5). Spec amendment done (cecad89, `03-spec-author.md`). No output questions open before the test implementer. Test implementer done (ab6292c, 16 tests in `WrappedIndexerAccessorListLayoutTests`, green on unchanged code). Next: cleaner, spec checker, validator.
