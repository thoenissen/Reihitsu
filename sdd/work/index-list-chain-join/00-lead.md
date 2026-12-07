# Run index-list-chain-join

- Issue: thoenissen/Reihitsu#2142 — `agent-filed` (goals are proposals), labels `bug`, `formatter`; milestone 1.7.0.
- Slug: `index-list-chain-join`
- Branch: `claude/upbeat-hawking-khy678` (session-designated); draft PR thoenissen/Reihitsu#2151.
- Lane: **bug-fix**. Reason: the issue reports an observed-versus-expected difference against unchanged requirements (FMT-BREAK-014 one-line join of an index list, FMT-PIPE-004 one-pass idempotency); the expected output is the one those requirements already demand.
- Roles: spec author (clarification only: the issue's "Done when" asks that FMT-BREAK-014's wording state the one-pass judgment of when an element spans lines), skeptic (premise and reachability), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator. None skipped.
- Maintainer clarifications: the triage comment on the issue is agent text (it carries the agent footer). In summary: milestone 1.7.0, an own run because the defect is in a join 1.7.0 ships; the shared judgment behind it (list joins predicting later in-phase rewriters) gets one owner later in thoenissen/Reihitsu#2149. So the structural single-owner change is out of scope here.

## Maintainer answers

- Escalation 4 (not reproduced): the maintainer chose A — accept today's behavior (fixed by thoenissen/Reihitsu#2147); publish the spec clarification and the tests with no production change — and asked for the PR to link the issue with `Closes #2142` instead of `Refs`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | The 51fa350 FMT-BREAK-014 wording ("keeps or writes" counts for every element) contradicts two existing tests in `ListElementAttributeLayoutSinglePassTests` | Amend: the general join rule stays; "a break the phase keeps or writes counts" applies only to elements written over several lines; an element written on one line counts as one line. Also fix the idempotency/one-pass slip and drop rewriter names and run order from the requirement | Matches the code and the pinned tests; skeptic's recommendation | Wording follows today's output; no expected value changes | 90fb8fc |
| 1a | Spec author (03) | Decision 1's "an element written on one line counts as one line" is false (nested conditional, initializers, switch expression, later chain link are written into one-line elements and count) | Accept the spec author's wording instead: breaks the phase joins do not count, breaks it keeps or writes count, the single exception is the break written behind a lambda's attribute list; keep that exception in the text rather than deferring it to thoenissen/Reihitsu#2149 | The spec states today's pinned behavior; leaving a pinned case undecided is worse than stating it | Wording follows today's output; every case checked with format.sh twice | 90fb8fc |
| 2 | Skeptic | Follow-up candidate: lambda-attribute-in-cast element in an index list gets a different list layout depending on whether the author already wrote the break | Dropped | A rare input class (attributed lambda inside a cast inside an index list); `sdd/policy.md`, *Code-fix coverage* | Not filed, nothing changes | — |

## Follow-up candidates

None yet.

## State

- Spec author (01, commit 51fa350): spec written — FMT-BREAK-014 clarified, no change doc, no output questions. Reports the issue's input already formats in one pass on main since 0bbb05c (thoenissen/Reihitsu#2147). Lane check: confirmed.
- Skeptic (02, 2ea165d): proceed narrower — reachable via CLI; not reproduced at 51fa350 (real before 0bbb05c, fixed by thoenissen/Reihitsu#2147); spec wording too broad (decision 1).
- Spec author (03, 90fb8fc): spec amended (decision 1a).
- Test implementer (04, c33b60b): **not reproduced** at 6e0dca9 — 13 tests added (12 in `IndexListElementJudgedAsThePhaseLeavesItTests`, 1 RH5307 formatter test), all green; the reproduction fails at 1bdd5c1 (before thoenissen/Reihitsu#2147) on exactly the issue's difference. Kept as characterization tests. PR changed to `Refs #2142`. Remaining roles skipped except spec checker and validator.
- Escalation 4 answered (A, with Closes). PR back to `Closes #2142`.
- Next after the answer: spec checker (05), validator (06), then publish. Old next: then test implementer (reproduction). If not reproduced: Refs #2142, escalation 4.
