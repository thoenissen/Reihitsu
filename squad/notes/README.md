# Notes

Notes are the squad's feedback loop: what a run cost, which questions reached the maintainer, and what in the process got in the way. They are input for improving the squad, never a record of intended behavior — the specs and change docs hold that — and never a source another document depends on.

## Rules

- **Every run's note carries its time.** Under `Time`, the lead records where the run's wall-clock time went: each spawn's duration from `scripts/usage.sh`, and the builds and test runs from the timing log the roles write to `sdd/work/<slug>/timing.log`, full and focused runs counted apart per role ([`../../scripts/README.md`](../../scripts/README.md#the-timing-log)).
- **Every run's note carries its usage.** The lead pastes the output of `scripts/usage.sh` under `Usage`, so tokens are recorded per spawn and per model tier. The script names tiers (large, medium, small, as `.claude/agents/README.md` assigns them), never a model identifier, so its output can be pushed from every session unchanged. Prices are not recorded; a process review applies current prices per tier when it evaluates the notes.
- **One note per run**, `yyyy-mm-dd-<slug>.md`, dated by the day the run publishes its pull request. The lead writes it before publishing ([`../lead.md`](../lead.md), *Publish*) and commits it with the PR, so it survives the deletion of `sdd/work/`. One file per run keeps parallel PRs from conflicting.
- **Other sessions may add one.** A session that works on the agent process, or that hits a process problem worth keeping, may write a note in the same form, named after its topic.
- **Evaluated by a process review.** The maintainer evaluates the notes with `/process-review` ([`../../.claude/commands/process-review.md`](../../.claude/commands/process-review.md)), which keeps its history on the branch `process-review`. Its accepted proposals become issues; the change itself is made by the run that takes the issue.
- **Temporary.** A note is deleted from `main` once a process review has evaluated it, unless the maintainer keeps it for a further evaluation. The pull request that deletes notes deletes nothing else.
- **Never referenced.** No file outside `squad/notes/` names a note: not a spec, change doc, role file, playbook, script, or source file. A rule that comes out of notes states its reason itself, in a process change doc under `sdd/changes/` (`Affected requirements: none — process change`). The one exception is a run's temporary working docs under `sdd/work/`, which may name the run's note because the folder is deleted before the pull request is merged. `SquadNoteReferenceTests` in `Reihitsu.ArchitectureTests` enforces this, and skips `sdd/work/` for that reason.
- **The register is reviewed with them.** A session that evaluates the notes also reviews the [deferred register](../deferred/README.md), as its README states: it promotes the entries that now pass, and keeps the rest.
- **The squad never tunes itself.** A note may suggest a rule; only the maintainer, through a process review, turns a suggestion into an issue that changes the rule.

## Form

```markdown
# <run slug or topic>

| | |
|---|---|
| Date | yyyy-mm-dd |
| Run | issue #<N> (several: issues #<a>, #<b>), or the topic |
| Pull request | #<N> |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

Standing offer: <`not accepted`, or `accepted` with the # of the question whose answer accepted it, then the number of questions decided under it, per `Kind`>

## Cost

<stops (output-question batches and escalations), repair rounds, roles spawned more than once and why, and where the run got expensive. For every repair round a validator failure caused: the failing project and test, and whether the implementer's or the test implementer's focused runs would have been expected to catch it>

## Usage

<the output of `scripts/usage.sh`, pasted unchanged: one row per spawn, then the totals per model tier. It covers the run up to the note; the CI watch after publishing is not in it>

## Time

<the duration of every spawn, from the `Duration` column of `scripts/usage.sh`, which sums each prompt's span and leaves out the waits between a continued spawn's prompts; then, from the run's timing log, the number of full and of focused runs per test project and role, and the summed duration of builds and of test runs per role. A run continued in a fresh session has only the log lines written since, and says so>

## Decisions taken

<how many the lead took, and any it would have liked the maintainer to see>

## Suggestions

<what in the process should change, with the evidence from this run; or _None._>
```

`Kind` is `output question` or the escalation's number from [`../maintainer.md`](../maintainer.md#escalations). The table holds only the questions the maintainer answered; a question decided under the [standing offer](../maintainer.md#the-standing-offer) counts in the line below it.
