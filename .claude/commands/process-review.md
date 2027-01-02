# Process Review

Evaluate the squad's run notes under `squad/notes/` and the [deferred register](../../squad/deferred/README.md), and derive proposals that make the process faster and cheaper: the roles, their models and effort levels, the process files under `squad/` and `sdd/`, the scripts, and the test and build times the runs wait on. **$ARGUMENTS** is empty or a short focus the maintainer adds for this review (for example `runtime`).

You analyze and propose; the maintainer decides. You never change a process file, a role, a script, or code: an accepted proposal becomes an issue, and the change is made by the run that takes the issue. The only change you make on `main` is deleting the notes a review has evaluated, through a pull request.

## 1. Branch and state

The review works on one long-lived branch, `process-review`, which never goes into a pull request to `main`. Its only own content is `sdd/work/process-review/`:

- `state.md` — the state between reviews (layout below);
- `reviews/<yyyy-mm-dd>.md` — one file per review, the history: the figures, the findings, the proposals, and what the maintainer decided.

Begin with:

```shell
git fetch origin main process-review
git checkout process-review          # git checkout -b process-review origin/main when it does not exist yet
git merge --no-edit origin/main
```

`main` never touches `sdd/work/process-review/`, so the merge only brings in the new notes and the current process files. Then read `state.md`. When it names an open review — proposals asked but not answered — continue that review at the step its `Next` line names instead of starting a new one.

**The state is persisted before any answer is shown.** Every step that writes `state.md` or a review file ends with a commit whose message ends in `[skip ci]` and a push of `process-review`, so the maintainer can end the session at any point and continue with `/process-review` in a new one without being asked anything.

### `state.md` layout

1. **Header** — the date and the `origin/main` commit of the last finished review; `Open review: <date>` while one is open.
2. **Prices** — the price table per tier (section 3), with the date it was taken and its source.
3. **Kept notes** — one line per note the maintainer chose to keep after a review: the note, the reason, and when it is looked at again.
4. **Open expectations** — one line per accepted proposal: the issue, the measure, the baseline, the expected value. A line is checked by the first review after its issue merged, and removed once checked.
5. **Status** — one line per step, newest first: `Status <date>: …`.
6. **Next** — the exact next step.

## 2. Scope

The notes to evaluate are every file under `squad/notes/` on `origin/main` except `README.md`: whatever a review evaluates is deleted from `main` afterwards (section 7), so what is still there is new, apart from the kept notes. A kept note is read again only for the reason `state.md` records for it.

Run notes carry `Usage` and `Time`; topic notes — written by other sessions about the process — carry only text. Both count.

When no note is new and no open expectation can be checked, say so in one line and stop.

## 3. Figures

Delegate the extraction to one `general-purpose` agent: read-only on the repository and GitHub, it writes the figures into the review file's *Figures* section and returns at most 25 lines. Figures are approximate on purpose — they show orders of magnitude and trends, not invoices.

**Per run** — one row per run note, oldest first:

- date, pull request, number of issues;
- **runtime**: the run's span from the pull request's creation (the lead opens it as a draft at the start) to its `ready_for_review` event, from `gh api repos/thoenissen/Reihitsu/issues/<N>/timeline`; the span from `ready_for_review` to the merge; and the summed `Duration` of all spawns from `Usage`;
- the longest spawns, and the summed build and test seconds per role from `Time`;
- the CI duration of the pull request's final commit, from `gh api "repos/thoenissen/Reihitsu/actions/runs?head_sha=<sha>"`;
- spawns per role, and how many of them were re-spawns or repair rounds;
- stops (output-question batches and escalations), questions asked, how many were answered as recommended, and, where the standing offer was accepted, how many it decided;
- tokens per tier, and the estimated cost.

**Per role and per tier** — over all runs: spawns, summed duration, estimated cost, its share of the run's total, and the median context growth.

**Trend** — the runtime, the cost, and the CI duration of the default test run over time. For the CI trend, also read the durations of the workflow runs on `main` since the previous review (`actions/runs?branch=main&event=push`), so a slower test suite shows even where no note names it.

**Prices.** The notes name tiers, never models. The tier of a role on a note's date is the one `.claude/agents/README.md` assigned then (`git log -p -- .claude/agents/`). Take the current public API prices per million tokens for the model each tier names — input, output, cache read, cache write 5 minutes, cache write 1 hour — from Anthropic's pricing page, record them in `state.md` with the date and the source, and apply them to every note, whatever its date. Name tiers and the aliases `.claude/agents/README.md` uses, never a full model identifier: the branch is pushed.

## 4. Analysis

Delegate reading the text sections of the notes — *Cost*, *Questions to the maintainer*, *Decisions taken*, *Suggestions*, and the topic notes — to one `general-purpose` agent. It groups what recurs across notes, names the notes and pull requests behind each group, and writes the digest into the review file. Then review the register as its README states, *Reviewed with the notes*, with one agent when it has more than a few entries.

Write the findings into the review file, in these sections and this order:

1. **Runtime** — where a run's wall-clock time goes: waiting for builds and tests, sequential roles that could overlap, repair rounds, stops waiting for the maintainer, CI; and whether it grows over time and why.
2. **Cost** — which roles and tiers carry the cost, and why: context growth, re-spawns, the size of what a role reads.
3. **Roles and models** — per role, whether its tier and effort fit what the notes show it doing; a lower tier is proposed only with the evidence that the role's work would not get worse (repair rounds it caused or caught, findings of later roles).
4. **Stops and questions** — how often the maintainer was asked and how often the recommendation was taken; questions the lead could decide.
5. **Repairs** — the causes of repair rounds and re-spawns, grouped by cause.
6. **Recurring suggestions** — suggestions that several notes make.
7. **Register** — the entries that now pass the register's rule, and the ones that stay.
8. **Effects** — for every open expectation whose issue merged: the measure now against the baseline and the expected value, and whether the change worked.

A finding states its evidence: the figures, the runs, and the notes behind it. One run is an anecdote; a pattern needs several runs or a trend.

## 5. Proposals

Derive proposals from the findings. Each proposal states:

- **what** changes — the role file, the agent wrapper, the playbook section, the script, or the tests;
- **evidence** — the findings and figures it rests on;
- **expected effect** — one measure with its baseline and the expected value, so the next review can check it (for example "median run span 2:40 h → 2:00 h");
- **risk** — what could get worse, and how the next review would see it.

Rank them by expected effect on runtime first, then on cost. Propose a grouping: proposals that change the same file or the same mechanism become one issue.

Then ask the maintainer in **one** numbered message, as [`sdd/asking-the-maintainer.md`](../../sdd/asking-the-maintainer.md) describes, after recording the question in `state.md` (`Next`: apply the answer):

- one question per proposal: `A` accept, `B` reject, `C` keep open (the notes behind it are kept), with a recommendation;
- one question for the grouping into issues: `A` as proposed, `B` changed (`B: 3+5, 4 alone`);
- one question for the notes: `A` delete every evaluated note, `B` keep the listed ones, each with its reason.

Write the proposals, with their questions, into the review file before you post them.

## 6. Issues

For the accepted proposals, in the grouping the maintainer chose:

1. Search open and recently closed issues for a duplicate; extend an open one with a comment instead of creating a second.
2. Create one issue per group with `gh api repos/thoenissen/Reihitsu/issues -f title=… -F body=@<file>`, labeled `agent-filed` and `maintenance` (and `tests` when it is about test duration). The body is self-contained: the problem with its evidence (figures, not note names — the notes are deleted), the proposed change, and the expected effect with its measure and baseline. It ends with the footer below.

   ```markdown

   ---
   _Generated by [Claude Code](https://claude.ai/code)_
   ```

3. Have the register entries that passed filed as the register's README states, one issue each, labeled `agent-filed` and the label of their component.

Record every issue number in the review file and every expected effect under *Open expectations*.

## 7. Notes on `main`

Delete from `main`, through a pull request, the evaluated notes the maintainer did not keep, and the files of the register entries that became issues:

```shell
git fetch origin main
git checkout -b process-review-<yyyy-mm-dd> origin/main
git rm squad/notes/<note>.md …          # and squad/deferred/<entry>.md for the filed entries
git commit -m "Delete the squad notes evaluated by the process review of <yyyy-mm-dd>"
git push -u origin process-review-<yyyy-mm-dd>
```

Open the pull request with `gh api repos/thoenissen/Reihitsu/pulls`, using `.github/PULL_REQUEST_TEMPLATE.md` as it stands: the title above; `Summary` says that the notes were evaluated and which issues the review created; delete the sections that have nothing to say. The pull request deletes and changes nothing else. Return to `process-review`.

## 8. Close

Update `state.md`: the header to this review's date and `origin/main` commit, *Kept notes*, *Open expectations*, one `Status` line naming the review file, the issues, and the pull request, and `Next`: `/process-review` once new notes have merged. Commit and push.

Answer with the issues created, the pull request, and the expectations the next review checks — at most 15 lines; the review file holds the rest.
