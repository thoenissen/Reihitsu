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

- Recorded as agent text under the maintainer's account, so asked again for confirmation as question 1 of batch 1; linked by thoenissen/Reihitsu#1155 (thoenissen/Reihitsu#1120, comment 6271881707): under P11, a nested assignment is RH5111's own construct, so the missing report is the rule's own gap. The spec author checks the comment itself.
- thoenissen/Reihitsu#1649: no answer yet; whether compound assignments are reported is question 2 of batch 1, the message wording question 3.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The harness did not register the agent definitions under `.claude/agents/`, because the repository was attached during the session | Spawn every role as a general-purpose agent that reads its wrapper and role file, with the wrapper's model tier and effort passed as arguments | Role separation and tiers stay as defined; only the tool allow-list is stated in the prompt instead of enforced | Process only | - |
| 2 | Spec author | Does RH5111-001 list positions or name the construct? | It names every assignment expression, wherever it stands, within what the maintainer answers | A list misses members; the analyzer already reports the unlisted positions | Writes down today's reports beyond question 1 | - |
| 3 | Spec author | One diagnostic or two when an outer and an inner assignment are both wrapped? | One each | RH5111-003; `y =⏎x⏎= 4;` does so today | Unchanged requirement decides it | - |
| 4 | Later roles | Role agents are registered since the spec author's hand-back | Spawn later roles by their `subagent_type` | Ends decision 1 | Process only | - |

## Follow-up candidates

- `register`: a wrapped `=` of an attribute's named argument is not reported (01-spec-author.md); no damage, no corpus hit; a sighting for `squad/deferred/anonymous-member-and-let-equals-on-own-line.md`.

## State

- Audited SHA: none. Open worklist: none.
- Last step: spec author, shape questions (01). Next step: wait for the maintainer's answers to batch 1 (questions 1 to 3 as in 01), then the spec author's full draft.
