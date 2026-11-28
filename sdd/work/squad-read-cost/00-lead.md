# Lead — squad-read-cost

- Issues (prompt order): thoenissen/Reihitsu#2005, thoenissen/Reihitsu#2007, thoenissen/Reihitsu#2008 — all three `agent-filed` (goals are proposals).
- thoenissen/Reihitsu#2006 was named in the prompt but split off into its own run in another session by the maintainer (see Maintainer answers); it is not part of this run.
- Slug: `squad-read-cost`
- Branch: `claude/cool-ritchie-qr6913` (session-designated). Draft PR: #2010.
- Lane: **tooling**. Reason: every issue changes `AGENTS.md`, `CLAUDE.md`, `squad/**`, `.claude/**` (tooling paths by the lane-check table), plus text under `sdd/` and, for #2005, the architecture test `PhaseOwnershipDocumentationTests` (test path). #2005: moves sections out of `AGENTS.md` into docs and updates links and required reads — tooling. #2007: splits `squad/README.md` into a core and parts, updates role-file reads — tooling. #2008: adds failure-class matrices and role-file steps under `squad/` — tooling.
- Roles run: test implementer (the moved phase-ownership table has a test that reads it), implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).
- Order inside the run: #2005 before #2007 (#2007 asks to land after #2005, both change the same required reads); #2008 edits the same role files.

## Maintainer answers

1. Escalation 8 (batch size/mechanism): maintainer chose to split — #2005, #2007, #2008 in one run (this one); #2006 alone in a separate run, which the maintainer started in another session.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Test implementer | New home of the formatter phase-ownership table | `sdd/formatter-architecture.md` (constant `OwnershipMapFile`), not `sdd/specs/formatter/architecture.md` | Every `*.md` under `sdd/specs/` is treated as a spec by `SpecCatalog`; the issue's path was an example | Internal doc location | 31c35d8 |
| 2 | Test implementer | Size test for `AGENTS.md` / squad core | No test and no follow-up; size measured with `wc -c` at audit | The issues' targets are approximate; a test would turn an estimate into a rule | Internal tooling | 31c35d8 |
| 3 | Test implementer | #2008 tests | None | No test reads the files it changes | Internal | 31c35d8 |

## Follow-up candidates

(none yet)

## State

- Last step finished: test implementer (01, 31c35d8; 3 tests red by design until the table moves; new `MarkdownLinkTests`). Lane check: confirmed tooling.
- Next: implementer.
