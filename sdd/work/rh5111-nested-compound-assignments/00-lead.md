# Run rh5111-nested-compound-assignments

- Branch: `claude/issues-1155-1649-rh5111-nested-compound-assignments`; draft PR: thoenissen/Reihitsu#2468; base at start: `dedcf313`.
- Lane: behavior change. Roles: all of the lane, plus the issue manager when a candidate is marked `issue`. Skipped: none.

## Issues

| Issue | `agent-filed` | Lane and reason | Intake check on `main` (`scripts/apply-fix.sh RH5111`, `scripts/format.sh`, LF and CRLF) |
|---|---|---|---|
| thoenissen/Reihitsu#1155 | yes | behavior change: RH5111 gains diagnostics | Goal does not hold: `var b = x =⏎4;` and `var c = x⏎= 5;` are not reported; the formatter joins both |
| thoenissen/Reihitsu#1649 | yes | behavior change: RH5111 gains diagnostics; its text asks an output question | Goal does not hold: `x⏎+= 1;` and `x +=⏎1;` are not reported; the formatter joins both |

The issues share one mechanism: which assignments RH5111 judges.

`squad/deferred/rh5111-nested-simple-assignment.md` records the shape of thoenissen/Reihitsu#1155; the entry is deleted by the run when the run resolves it.

## Maintainer answers

Batch 1 (questions as in 01-spec-author.md), answered in the chat on 2026-12-23:

- **1A** (thoenissen/Reihitsu#1155): a wrapped simple assignment that is the whole value of a declaration's `=` is reported, and the fix joins it.
- **2A** (thoenissen/Reihitsu#1649): every wrapped compound assignment is reported, for every compound operator and every place an assignment can stand, and the fix joins it; a comment or directive in the gap keeps the report without a fix.
- **3A** (thoenissen/Reihitsu#1649): the message says "assignment operator" instead of "equals operator", for every report of the rule.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The harness did not register the agent definitions under `.claude/agents/`, because the repository was attached during the session | Spawn every role as a general-purpose agent that reads its wrapper and role file, with the wrapper's model tier and effort passed as arguments | Role separation and tiers stay as defined; only the tool allow-list is stated in the prompt instead of enforced | Process only | - |
| 2 | Spec author | Does RH5111-001 list positions or name the construct? | It names every assignment expression, wherever it stands, within what the maintainer answers | A list misses members; the analyzer already reports the unlisted positions | Writes down today's reports beyond question 1 | - |
| 3 | Spec author | One diagnostic or two when an outer and an inner assignment are both wrapped? | One each | RH5111-003; `y =⏎x⏎= 4;` does so today | Unchanged requirement decides it | - |
| 4 | Later roles | Role agents are registered since the spec author's hand-back | Spawn later roles by their `subagent_type` | Ends decision 1 | Process only | - |
| 5 | Spec author | Is the change doc accepted? | Yes, with the skeptic's amendments; the spec author sets the status | Every visible output change follows from answers 1A, 2A, 3A | Each is covered by a recorded answer | - |
| 6 | Skeptic | Are the four wording findings of 03 taken? | All four | They correct statements about unchanged behavior and complete the list of affected requirements | Wording only | - |
| 7 | Audit 1 | Is finding #1 (RH5111 reads the kind list from RH6023's analyzer class) repaired in this run? | Yes, repair round 1: one neutral owner in `Reihitsu.Analyzer/Core` that both analyzers read. The implementer also lets the completeness test of RH6023 name the new owner, so the tree compiles in one step; its assertion, input, and expected value stay | PR-introduced coupling, small, no output changes; analysis-only code, so escalation 9 does not apply | No output changes | 45c3d8c |

## Follow-up candidates

- `register`: a wrapped `=` of an attribute's named argument is not reported (01-spec-author.md); no damage, no corpus hit; a sighting for `squad/deferred/anonymous-member-and-let-equals-on-own-line.md`.

## State

- Audited SHA: eb7a8ef5 (audit 1, one medium finding). Open worklist: #1 (repair round 1).
- Last step: spec checker (12), consistent; origin/main merged. Next step: auditor on the repair (13), then validator, then publishing.
- To do at publishing: delete `squad/deferred/rh5111-nested-simple-assignment.md`; add the sighting to `anonymous-member-and-let-equals-on-own-line.md` and correct its option of widening RH5111.
- Usage: the run was taken over by a second session on 2026-12-23. The usage of the first session (its lead and the first spec author pass) is missing from the usage table; the run's note says so.
