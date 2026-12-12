# Lead — change-doc-edit-lane

- Issue: thoenissen/Reihitsu#2218 — "squad: a text-only edit of an existing change doc has a lane that admits it". Labels `maintenance`, `agent-filed`: its goals are proposals. Triage comment (agent text): milestone 1.8.0, own run.
- Branch: `claude/great-bohr-pjdkfs` (session-designated). Draft PR: thoenissen/Reihitsu#2259.
- Slug: `change-doc-edit-lane`.

## Intake check

Run on `main` (c20d397): appending a blank line to `sdd/changes/2026-10/doc-comment-move-owner.md` and running `scripts/lane-check.sh docs --head worktree` prints `TEXT-ONLY PROOF: PASS` and `LANE CHECK: mismatch — claimed docs, diff needs behavior-change`. The goal does not hold yet; the run goes on.

## Lane

**Tooling.** The issue changes the lane-check classifier in `src/Reihitsu.Tooling/` with its tests in `tests/Reihitsu.Tooling.Test/`, and its statement in `scripts/README.md` and `squad/lanes.md` — all tooling, test, or text paths.

Roles: test implementer (the tool has tests) → implementer → cleaner (C# changes) → spec checker → auditor → validator. Skipped: spec author and skeptic — the tooling lane runs neither; no spec under `sdd/specs/` covers the lane check.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Which lane does a text-only edit of an existing change doc need (the issue's open choice)? | The `docs` lane admits it: a change doc the diff **modifies** — present at the base and at the head — is classified as text. A change doc the diff **adds** or **deletes** (a rename counts as both, as today) keeps the change-doc category and its current rules, so a new change doc still needs `behavior-change`, and a `behavior-change` claim still needs an added or deleted change doc in its diff (see decision 3). `scripts/README.md` (the lane-check table and rules) and `squad/lanes.md` state this one rule, and the classifier and its tests agree with it. | Change docs are history and are not edited after merge to record later decisions (`sdd/README.md`, *Change docs*); a modification of a merged one is a record correction, which the docs lane (spec author writes, spec checker checks) fits. A change doc a run writes is new against `main`, so a run that records a decision always adds one. | Lanes and tooling are internal (`squad/maintainer.md`). | — |
| 3 | Test implementer | Decision 1 read two ways for a `behavior-change` claim whose only change doc is deleted (01-test-implementer.md). | Decision 1 is corrected: added and deleted change docs keep today's category and rules unchanged, so that claim passes as it does on `main`. Only a modified change doc changes category. | One rule with one exception (modified) is simpler to state and test; deleting a change doc is rare and stays as it is. | Lanes are internal. | — |
| 4 | Implementer | `ClassifyChange` public on `LaneClassifier` without a direct unit test (02-implementer.md) | Keep as is. | The classifier owns the categories; the status rule beside `ClassifyPath` keeps one owner. `LaneCheckCommandTests` reach it through `Execute`, which is the only caller. | Internal tooling API. | 9290ac6 |
| 5 | Implementer | Status `T` (type change) treated as modified, untested | Keep, no test. | A type change of a Markdown change doc (file ↔ symlink) is a shape no run produces; it exists at base and head, which is the rule. | Internal. | 9290ac6 |
| 6 | Auditor (05) | Repair round 1 worklist | Findings 1 (claim-check message, PR-introduced) and 2 (FC-031 doc comments) go to one fresh implementer; the `paths` naming nit is included. No new test assertion for the message line: the existing test pins the mismatch verdict, and a message wording is no lane outcome. Hint on `T`: decision 5 stands. Hint that no check tells a record correction from a new decision in a merged change doc: accepted — `sdd/README.md` already forbids editing merged change docs to record later decisions, and the spec checker reads every docs-lane diff. | Smallest repair that closes both findings. | Internal tooling text. | — |
| 7 | Validator (10) | `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed its cost-ratio bound once (CRLF processor ratio 31.2) | A failure that also exists on `main`: the diff touches nothing under `src/Reihitsu.Formatter` or `tests/Reihitsu.Formatter.Test`, and three focused reruns of `LongExpressionCostTests` passed 17/17. Follow-up candidate; re-run the validator fresh for the full default set, which stopped at the formatter project. | Timing-ratio assertion sensitive to machine load, independent of this diff. | Test infrastructure only. | — |
| 2 | Claim | Change doc for this run? | None. | The run touches no spec; `sdd/README.md`, *When a change doc is required*. The rule lives in the lane-check table and `squad/lanes.md`. | Process-only. | — |

## Follow-up candidates

- `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` fails its cost-ratio bound intermittently under load (seen: LF processor ratio 14.2, wall 8.2; CRLF processor 31.2, wall 16.2; assertion at `LongExpressionCostTests.cs:548`, `Math.Min(processorTimeRatio, elapsedRatio) <= MaximumCostRatio`); passes on reruns; independent of this run's diff. Source: 10-validator.md.

## Worklist / next step

- Done: test implementer (01, ef3a073, tests written; 10 new tests fail on their lane verdicts).
- Done: implementer (02, 9290ac6 + 0b8d758, tests pass, 351/351 tooling).
- Done: cleaner (03, 08f9b78, clean).
- Done: spec checker (04, 43240e5, consistent).
- Done: merge of origin/main (9ef1b15, build green); auditor (05, 234ddb1, findings: 2 low).
- Done: repair round 1 implementer (06, 4660632), cleaner (07, e463ada), spec checker (08, 0b80b59, consistent).
- Done: auditor on repair (09, dd885bf, pass). Audited SHA: 0ed57a3.
- Done: validator (10, a380c5c, fail: flaky timing test, decision 7).
- Done: validator (11, 4fa4ad4, pass).
- Next: issue manager for the follow-up, then note, cleanup, publish.
