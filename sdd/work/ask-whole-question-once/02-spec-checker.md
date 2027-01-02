Role: spec checker
Commit: 78889c7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/README.md`, *Change docs* (the bullets on `Visible output changes` and `Status`) and *Open questions* (opening paragraph); `squad/roles/spec-checker.md`, check 1 (last sentence) | They still say that each listed visible output change is the maintainer's to decide, that the doc is `Accepted` only once every listed change has the maintainer's answer, and that only the maintainer answers an open question. The diff lets the lead decide without an answer: by the sister rule (title form, message form, severity of a new rule) and under an accepted standing offer (`squad/maintainer.md`, *Ask unless an example decides it*, *The standing offer*). `squad/roles/spec-author.md`, *Job*, step 1, still lists every visible change of a new rule in the change doc, so a doc decided in either way can meet neither the `Accepted` condition nor check 1. | implementer |
| 2 | 2 | `squad/lead.md`, section 4 (*Not reproduced*: "Then ask the maintainer (escalation 4)"; table row "Test implementer: not reproduced"), *Numbers from the coordinator* (step 4; "ask the maintainer whether to wait or to renumber (escalation 11); never renumber on your own"), *Must not* ("build a structural change that escalation 9 covers without the maintainer's answer"); `sdd/policy.md`, *Issue intake*, last bullet ("the maintainer decides how to proceed") | Each states that the maintainer is asked or decides, without exception. `squad/maintainer.md`, *The standing offer*, has the lead take its own recommendation for escalations 4, 9, and 11 once the offer is accepted. The change doc and `01-implementer.md` say these sections apply the new rules. | implementer |
| 3 | 2 | `squad/maintainer.md`, *The standing offer*, the quoted offer text | The change doc says the text names in plain words what is still asked and what it covers beyond output questions. For escalation 4 it names a bug that does not reproduce and a goal that already holds, but not a report with no scenario concrete enough to test, nor a goal that contradicts an accepted change doc, both of which an acceptance covers. Of escalation 7, which is still asked, it names only the narrowing of an answer, not a run that still blocks after the narrowing. It also says "closing it included", while `squad/lead.md`, section 3, says "You never close an issue yourself" and states the close flow only for the maintainer's answer. | implementer |
| 4 | 2 | `squad/lanes.md`, the paragraph under the lane table | "When the spec author hands over a shape question, the skeptic first runs its table check alone" is unconditional, but the docs and wording lanes run a spec author and no skeptic; there the question is asked at once (`squad/maintainer.md`, `squad/lead.md`, section 4). | implementer |
| 5 | 2 | `sdd/asking-the-maintainer.md`, last line of *A batch asks the whole question at once*; change doc, *What*, "Every batch ends with a standing offer" | Both are unconditional; `squad/maintainer.md`, *The standing offer*, which is the one statement, ends a batch with it only until the maintainer has accepted it in the run. | implementer |

## Checked
1. Change doc: present, `Accepted`, has `Visible output changes` ("None") and no task list; see finding 1 for the rule it is checked against.
2. Text matches the diff and does not contradict itself: findings 1 to 5. The links and anchors of the changed files resolve.
3. IDs: ok, none added, changed, or retired.
4. Code owners: ok, no spec header touched.
5. User documentation: ok, no rule page affected.
6. Open questions: ok, none raised that concerns a visible output.
7. Requirements: ok, the diff touches no `sdd/specs/` file, so the architecture run is not required here. `scripts/lane-check.sh tooling`: "LANE CHECK: confirmed — claimed tooling, diff needs tooling".
8. Test tags: ok, the diff adds no test.
9. Leftovers: ok, `sdd/work/` holds only this run's files in the diff.
