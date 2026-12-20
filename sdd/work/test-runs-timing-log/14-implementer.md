Role: implementer
Commit: f30647e (base; this commit carries the repair and this handover)
Verdict: #2341: tests pass; #2345: tests pass (nothing to do)

Repair round 2: finding 1 of `13-spec-checker.md`, under `00-lead.md` *Decisions taken* row 9. The prompt carried no intended fix beyond the recorded decision; the wording is derived from row 9 and the files.

## thoenissen/Reihitsu#2341

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/validator.md` | *When you run* no longer decides by "compiled file": the validator is skipped only in a docs-lane run whose diff is build-free by *Run* and touches no rule page under `documentation/rules/`; it re-runs whenever a path changed since its last run that the build-free check of *Run* would print, or a rule page. Names the packed-README-under-`src/` docs-lane case as getting the full run. | Decision 9 (spec checker 13, finding 1) |
| `squad/lanes.md` | Docs-lane Validator cell: "unless the diff is build-free by `roles/validator.md#run` and touches no rule page", linking to *When you run*, instead of "only if a compiled file changed". | Decision 9 |
| `squad/lead.md` section 8 step 1 | The validator re-run trigger "any compiled change" now defers to `validator.md` *When you run*; the auditor re-run clause is unchanged. | Decision 9 (same condition, third place; see *Disputed tests or scope*) |

This also takes in the superseded docs-lane follow-up candidate: a docs-lane rule-page edit now gets the self-hosting run, and a packed-README edit under `src/` the full build and default run.

### Policy owners
- The validator's build-free case: owner `squad/roles/validator.md` *Run*. `rg -n -i "compiled file|compiled change" squad .claude scripts/README.md` now finds only `lead.md` line 155's auditor clause and FC-032 in `failure-classes.md` (an audit failure-class description, not a run condition).

### Production diff size
No `src` or script change: 3 Markdown lines in this round. No new type.

### Deleted special cases
_N/A._

### Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

### Disputed tests or scope
- `squad/lead.md` section 8 step 1 was not named by finding 1, but stated the same validator re-run condition by "compiled change"; I aligned it with a link so the condition is not restated. Revert if the lead wants the round limited to the two named places.
- Finding 2 (the `lanes.md` cleaner-skip list) left as is per decision 8.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2345

Nothing to do: decision 9 concerns #2341 only.
