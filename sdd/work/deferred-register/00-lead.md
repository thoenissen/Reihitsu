# Lead — deferred-register

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2311 (`agent-filed`, `maintenance`) |
| Slug | deferred-register |
| Branch | claude/cool-euler-yqafbn (designated by the session) |
| PR | #2312 (draft) |
| Lane | tooling |

## Issue and intake

#2311 carries `agent-filed`, so its goals are proposals (`squad/README.md`, *Issues are hypotheses*). Its body heads them "Decisions (maintainer)"; the label is still on the issue, so they stay proposals, but the run follows them unless the work shows one does not make sense and nothing visible is in question. No comments on the issue.

Summary of the issue's proposals:

1. A filter before filing: a follow-up candidate about code behavior becomes an issue only when it damages user code (or a fix result does not compile), or the role names a corpus file (this repository's `src/` or `thoenissen/Scruffy`) that holds the shape, or the maintainer asked for it. Process, tooling, and script follow-ups are exempt.
2. A deferred register `squad/deferred/`, one Markdown file per shape or cleanup (slug name), holding kind (rare shape | cleanup), component or rule, minimal input, today's output (observed by running the code), and sightings (date, run, PR). A repeated meeting adds a sighting line. At note evaluation the register is reviewed: a corpus hit, a repeated sighting from an independent run, or a maintainer request promotes an entry to an issue and deletes the file. Nothing is dropped without the maintainer. No spec, source, or role file references an entry by name. Who writes entries is to be decided (issue proposes: the lead, with the run note).
3. Output questions about a shape that fails the filter are decided by the lead (recommended option), recorded under *Decisions taken*, named in the PR's `Review notes`, never filed. Still asked: corpus-hit questions, questions changing output of commonly written code, and escalation 10.
4. Cleanups (duplicates, private copies, a rule stated twice) go to the register as cleanups, not issues; a later run touching that code does it as an adjacent fix and deletes the entry; an issue only when the copies already diverge into a defect.
5. Milestone `Backlog` is no longer the target for rare cases; the register replaces it for new finds. Migration of existing issues is out of scope (the issue's "Session 3" text is a separate session, not this run).

Files the issue names: `sdd/policy.md` (*Supported inputs*, *Formatter completeness*), `squad/findings.md` (*Scope*, *Architecture findings*), `squad/maintainer.md`, `squad/roles/issue-manager.md`, `squad/lead.md`, skeptic and auditor role files, `squad/notes/README.md`, new `squad/deferred/README.md`, `.claude/commands/coordinator.md`, and a process change doc under `sdd/changes/`.

Intake check: text goal. On `main` (b2309f6) `squad/deferred/` does not exist and `squad/findings.md`, *Scope*, still sends every other find to a follow-up — the goal does not hold yet. The run goes on.

## Lane

Tooling: the diff changes `squad/**`, `.claude/**`, `sdd/policy.md` (all tooling), a new change doc, and — by decision 1 below — `src/Reihitsu.Tooling/**` and `tests/**`. Tooling admits a change doc.

Roles: test implementer (the lane classifier and the architecture test have tests) → implementer → cleaner (C# changes) → spec checker → auditor → validator. Skipped by the lane: spec author, skeptic.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Where are register entries written, and how does the lane check see them? | The lead writes register entries, from what the handovers carry, in the same commit as the run's note, in a run of any lane. So `squad/deferred/**` must be admitted by every lane, as `squad/notes/**` is (the lane-check table in `scripts/README.md` and its classifier). | The issue's proposal; a run of any lane meets candidates, and the issue manager does not touch the repository. An entry that only a tooling lane admits would make every bug-fix run fail its lane check. | Process and tooling only | — |
| 2 | Lane | Is "no file references a register entry by name" enforced? | Yes, like the notes rule (`SquadNoteReferenceTests`), in this run. | The issue states the rule "like notes", and the notes rule is enforced; an unenforced twin rule drifts. The test implementer runs anyway for decision 1. | Tests only | — |
| 3 | Scope | The issue's migration of existing issues ("Session 3") | Out of the run. | The issue names it as a separate later session. | Nothing changes | — |
| 4 | Implementer | Do process, tooling, and script cleanups go to the register? | No, they stay follow-up issues. | The issue exempts process/tooling/script follow-ups from the filter; the register serves code shapes. | Process only | 55b7f64 |
| 5 | Implementer | Copies that already diverged into a defect | The defect is a follow-up candidate and passes through the filter like any other. | The filter applies to every candidate about code behavior; a damaging defect passes it anyway. | Process only | 55b7f64 |
| 6 | Implementer | What is an independent sighting? | A sighting from a run of another issue. | A run sighting its own shape twice is no evidence of frequency. | Process only | 55b7f64 |
| 7 | Implementer | Accept the change doc | Accepted (lane runs no skeptic). | Matches the issue's proposals and decisions above. | Process only | — |
| 8 | Audit | Route the auditor's four text findings (pass, text cleanup) | One fresh implementer agent for the whole worklist (findings 1–4 and the hint on dropped vs registered rare candidates); proof by `verify-text-only.sh --base c1e0b57`, no second audit if it passes. | The files are tooling-lane Markdown the implementer wrote; the first implementer agent is large. | Process text only | — |
| 9 | Text repair | The repair widened `lead.md` section 5's rare-shape rule from "before you send a batch" to every output question, batched or at once | Keep it. | The rule in `maintainer.md` is not limited to batches; the narrower text left escalation 1 and the auditor route outside it. | Process text only | ed536f4 |
| 10 | Text repair | Second audit after the text repair? | None: text-only proof passes against c1e0b57. | `lead.md` section 7. | Process text only | ed536f4 |

## Follow-up candidates

| Candidate | Source |
|---|---|
| `sdd/work/kept-part-leading-comments/` is tracked on `main` (left by the merged #2277); it should be deleted. Process follow-up, exempt from the filter. `issue` (process, exempt from the filter). | Lead, at the claim |

## Worklist

- [x] Claim (b2309f6 base), draft PR #2312, prepare.sh
- [x] Test implementer (01, fcd653a): 11 tooling rows red as expected; architecture project needs `DeferredRegister` helper
- [x] Implementer (02, 55b7f64/785242d): tests pass; change doc Accepted via status follow-up
- [x] Cleaner (03, 99095ba): clean, 0 warnings
- [x] Spec checker (04, 51331c2): consistent, no findings
- [x] Auditor (05, 8343e7c): pass, text cleanup; audited SHA c1e0b57; 4 text findings routed to implementer
- [x] Validator (07, 70df486): pass, full default set + line-count rows
- [ ] Issue manager, note, publish

Text repair done (06, ed536f4/36f7f76), proof PASS vs c1e0b57. LANE CHECK: confirmed — claimed tooling, diff needs tooling. Next step: issue manager, then note + delete sdd/work, trigger, PR.
