# Lead — spec-example-surfaces

- Issue: thoenissen/Reihitsu#2300 — `agent-filed` (goals are proposals). Labels: documentation, maintenance, agent-filed. Milestone 1.9.0.
- Branch: `claude/inspiring-feynman-28kcga` (session-designated). Draft PR: #2365.
- Slug: `spec-example-surfaces`.
- Intake check: text goal, read on `main` at 4826d71. Does not hold yet: `sdd/README.md:55` says `Example:` gives "before/after C# blocks"; `squad/roles/spec-author.md:42` says "before/after C#"; `sdd/templates/spec.md:24` has a bare `Example:` skeleton. The CLI and Playground specs (and `sdd/specs/shared/attribute-targets.md`) use `shell`/`text` fences. The run goes on.
- Lane: **tooling**. Reason: the issue changes `squad/roles/spec-author.md` (tooling by the lane-check table) next to `sdd/README.md` and `sdd/templates/spec.md` (text); no production, wording, or change doc. The issue's own `Lane: tooling` agrees.
- Roles: implementer (writes the Markdown; the tooling lane runs no spec author) → spec checker → auditor (reduced audit if the diff is Markdown-only) → validator (build-free case: architecture tests).
- Skipped: spec author, skeptic (not in the tooling lane); test implementer (no tool with tests is changed — no test reads `Example:` fences; checked `tests/Reihitsu.ArchitectureTests/Sdd/*`); cleaner (no C# or build file changes).
- Maintainer clarifications: one comment, agent-authored triage (milestone 1.9.0, own docs run) — a proposal, not a clarification.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Lane | tooling | `squad/roles/spec-author.md` is tooling | Process docs only | claim |
| 2 | Lane | Test implementer | skipped | No tested tool changes; no test reads Example fences | Process docs only | – |
| 3 | Implementer | Name non-C# inputs (json/xml/razor) and tab-marker `text` blocks under the code sub-bullet | Accepted | "Done when" asks existing specs to conform; these fences exist today | Spec-writing rule only | 6c05a4c |

## Follow-up candidates

None yet.

## Worklist / next step

- Implementer done (01). Spec checker: consistent (02). Reduced audit: pass (03), audited SHA 62358165647878931c8e6f6c7b2a1670d2ed177d, main 4826d71. Next: validator (build-free), then publish.
