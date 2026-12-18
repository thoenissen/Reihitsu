Role: spec checker
Commit: 29b45a5
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1549

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH5513.md` (new last sentence of the scope paragraph), `documentation/rules/RH5514.md` (new last sentence) | The pages gain a note about an exception: "Attributes of a lambda are not reported ..." / "Attribute lists of a lambda are not reported ...". Per `create-rule-doc`, a page note about an exception or corner case is a finding. Removing "lambdas" from the list of reported owners is enough; the added sentences should go. | spec author |

### Checked
All other checks: see Whole run.

## thoenissen/Reihitsu#2237

### Findings
Finding 1 above also belongs to this issue (the lambda exemption is #2237's). No other finding.

### Checked
See Whole run.

## Whole run

### Checked
1. Change doc: ok. Required (requirements added and changed), `Status: Accepted`, has `Visible output changes` (items 1-7), and `Decisions` records answers 1A and 2A as maintainer answers and the rest as lead rare-shape decisions per `maintainer.md`.
2. Specs match the diff: ok (spec text, rule specs, FMT-BREAK-027/062/068, FMT-STRUCT-028/029, SHARED-ATTR-027 read against the code diff and tests).
3. IDs: ok. FMT-BREAK-068 and SHARED-ATTR-027 are the next free numbers, inserted in sorted position; nothing removed or renumbered.
4. Code owners: ok. No owner changed; `sdd/specs/README.md` needs no edit. Covered by item 7's run.
5. User documentation: finding 1. Footers present, no `### Correction` affected.
6. Open questions: ok. No open output question; follow-up candidates (FMT-BREAK-011 wording, RH5205-004, blank line before `/** */`) are under `00-lead.md` *Follow-up candidates*.
7. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. FMT-BREAK-068 and SHARED-ATTR-027 have tagged tests (15 and 26 added tags).
8. Tags: ok. The added tags (FMT-BREAK-027/068/062/013/014/001/024/032/063/INDENT-028, FMT-STRUCT-028/029, SHARED-ATTR-027, RH5111-004, RH3202-002) match the test implementer's tables, including the renamed RH5513/RH5527/RH5514/RH5528 tests and the RH5307 test (`FMT-BREAK-027` added). Every requirement named under `Examples for the tests` has a tagged test.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.
