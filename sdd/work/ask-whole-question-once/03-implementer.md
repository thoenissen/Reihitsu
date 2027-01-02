Role: implementer
Commit: 39d570f (the base of this repair; the repair is the commit that holds this handover)
Verdict: tests pass

Repair round 1: findings 1 to 5 of `02-spec-checker.md` and decision 8. The prompt carried no intended fix or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| sdd/README.md, *Change docs* and *Open questions* | A listed change, and an open question in a squad run, may also be decided in a way `squad/maintainer.md`, *Ask unless an example decides it*, names; `Decisions` records which; `Accepted` follows from that. The separate sentence on answered patterns is gone, since the linked paragraph states it | finding 1 |
| squad/roles/spec-checker.md, check 1 and *Required reads* | Same condition; `maintainer.md` is read before check 1 | finding 1 |
| squad/roles/spec-author.md, *Job*, step 1, and the open-question case within the run's issues | Only changes and questions not resolved yet are asked; `Decisions` records what decides each change | finding 1 |
| squad/roles/test-implementer.md, *Required reads* | A row under `Decisions taken` decides an expected value too | finding 1 |
| squad/maintainer.md, *What reaches the maintainer* | "In question" excludes what a sister rule or an accepted offer resolves; the same for the texts of the wording lane | finding 1 |
| squad/lead.md, section 4 (table row on the change doc) and section 5 (batch before the tests) | Only what is not resolved yet is asked | finding 1 |
| squad/maintainer.md, *The standing offer*, last paragraph | One general statement: where a file says the lead asks or the maintainer decides a covered question, that holds until the offer is accepted | finding 2 |
| squad/lead.md, section 3 (close questions), section 4 (sentence above the verdict table, two rows, *Not reproduced*), *Numbers from the coordinator*, *Never* | Each names the accepted offer | finding 2 |
| sdd/policy.md, *Code-fix coverage* (code people commonly write) and *Issue intake* (goals; last bullet) | In a squad run, each points to the place that states how it is decided | finding 2 |
| squad/several-issues.md, *An escalation stops the whole run* | Only a question that is asked stops the run | finding 2 |
| squad/maintainer.md, the offer's text | Names a report without a testable scenario, a goal that contradicts an accepted change doc, and, as still asked, a run still blocked after its last narrowing; closes no issue | finding 3, decision 8 |
| squad/maintainer.md, *It closes no issue* | The one statement of decision 8 | finding 3, decision 8 |
| squad/lead.md, sections 3, 4, and 8 (step 6); squad/several-issues.md, *One link per issue*; sdd/policy.md, *Issue intake*, last bullet | Follow decision 8 | finding 3, decision 8 |
| squad/lanes.md (order); squad/lead.md, section 5; squad/roles/spec-author.md, *Before the full draft* | The table check is tied to a lane that runs the skeptic | finding 4 |
| sdd/asking-the-maintainer.md, *A batch asks the whole question at once*; squad/maintainer.md, batching paragraph; squad/lead.md, section 5 | When a batch ends with the offer is stated only in *The standing offer* | finding 5 |
| sdd/changes/2027-01/squad-asks-the-whole-question-once.md | *What*: table check per lane, offer until accepted, offer closes no issue, when a change doc is accepted; new decision *The standing offer closes no issue* | findings 1, 3, 4, 5, decision 8 |
| sdd/policy.md, *Code-fix coverage*, last bullet | Escalation 9 for a withheld fix or an unformatted construct, escalation 10 for a refused file | finding 1 of `04-spec-checker.md` |
| squad/maintainer.md, the offer's text | "Refusing code" could be read as refusing a file, which is escalation 10 and still asked; the text now names the two refusals of escalation 9 | finding 1 of `04-spec-checker.md`, same mix-up |

The last two rows are the correction after `04-spec-checker.md`, on top of 812de5f. Every other line of the diff that names escalation 9 or 10, or a refusal, was checked and keeps the two apart.

## Policy owners
Searched with `rg` in squad/, sdd/, .claude/commands/, .claude/agents/, AGENTS.md, and CLAUDE.md, without notes and earlier change docs, for `maintainer`, `escalat`, `clos(e|ing)`, `renumber`, `standing offer`, `shape question`, and `table check`:
- when an output question is resolved: squad/maintainer.md, *Ask unless an example decides it*
- what the offer covers, when it is made, and that it closes no issue: squad/maintainer.md, *The standing offer*
- when a change doc is `Accepted`: sdd/README.md, *Change docs*
- the table check: squad/roles/skeptic.md, *When you run*

`.claude/`, `AGENTS.md`, `CLAUDE.md`, `squad/findings.md`, `squad/repairs.md`, and the remaining role files needed no change. `.claude/commands/coordinator.md` already closes an issue only when the maintainer decided it.

## Production diff size
None; no path under src changes.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 375, Skipped: 0, Total: 375.
- `scripts/lane-check.sh tooling --head worktree`: LANE CHECK: confirmed — claimed tooling, diff needs tooling

## Disputed tests or scope
Decision 8 does not say what happens when a recommended close leaves the run with nothing to publish. The text has the lead close the draft PR and name the recommended close in its final message, as section 3 of `squad/lead.md` already does after the maintainer's close answer.

## Architecture findings
_None._

## Follow-up candidates
_None._
