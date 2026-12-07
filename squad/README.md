# The squad

The squad is how agents work in this repository. The maintainer talks only to the **lead**; the lead delegates every stage to a role agent with a narrow job, decides every internal question itself, and asks the maintainer only when an output an end user sees is in question ([`maintainer.md`](maintainer.md)). [Introduce Spec Driven Development](../sdd/changes/2026-10/introduce-sdd.md) records why it is built this way.

This file is the core of the process: every role reads it. The lead's playbook is [`lead.md`](lead.md), each role's job is in [`roles/`](roles/), known failure classes are in [`failure-classes.md`](failure-classes.md), and run notes for improving the squad are in [`notes/`](notes/README.md). The intended behavior of the code is in [`sdd/specs/`](../sdd/specs/README.md), governed by [`sdd/README.md`](../sdd/README.md).

## Roles

| Role | Job | Must not |
|---|---|---|
| [Lead](lead.md) | Talks to the maintainer, claims the lane, spawns roles, routes findings, decides internal questions, asks output questions, manages the pull request and watches its CI | Write specs, tests, or production code, or write issues |
| [Spec author](roles/spec-author.md) | Writes the change doc (when required), the spec diff, and the documentation; writes every change of the docs and wording lanes and, in every lane, each changed diagnostic or code-fix text; lists the open questions it finds | Touch code or tests, beyond the changed resource texts of existing entries (in every lane) and the comment-only edits of the docs and wording lanes |
| [Skeptic](roles/skeptic.md) | Challenges the premise: is the issue real, is the spec wrong instead, does it conflict with other specs or `shared/`, which input breaks it, what refusing the input class would cost | Review code |
| [Test implementer](roles/test-implementer.md) | Derives tests from the spec examples and the failure-class catalog; for a bug, the first test is the reproduction | Touch production code |
| [Implementer](roles/implementer.md) | Makes the tests pass; builds in Debug | Change test assertions |
| [Cleaner](roles/cleaner.md) | Runs `reihitsu-format`, makes the Release build warning-free | Change behavior, add suppressions or ruleset changes, change assertions |
| [Spec checker](roles/spec-checker.md) | Verifies specs, change doc, user documentation, and the requirement tags of new tests against the diff | Change anything |
| [Auditor](roles/auditor.md) | Final quality check of the finished tree against specs and the failure-class catalog | Change anything |
| [Validator](roles/validator.md) | Builds the solution and runs the default test set ([`scripts/README.md`](../scripts/README.md#the-default-test-run)) | Diagnose or fix |
| [Issue manager](roles/issue-manager.md) | Manages issues: searches duplicates, creates and extends follow-up issues, labels them `agent-filed`, attaches sub-issues | Touch the repository or the pull request |

Roles are strictly separated. A role that has to re-read everything was given a poor handover; a lead that knows everything has done too much itself.

## Parts

The rest of the process is split into parts. Each role file names the parts it reads and when, under *Required reads*:

| Part | What it holds |
|---|---|
| [`lanes.md`](lanes.md) | The lanes, the roles each runs, the lane check, and how a lane widens |
| [`maintainer.md`](maintainer.md) | What reaches the maintainer, output questions and when they are asked, the escalations, and the decisions the lead takes |
| [`findings.md`](findings.md) | Scope and adjacent fixes, architecture findings, refusing a class by its cause, and failure classes rather than instances |
| [`coverage-first.md`](coverage-first.md) | When an existing test already pins a value, so no new test is written |
| [`repairs.md`](repairs.md) | Repair rounds, their limit, and narrowing |
| [`several-issues.md`](several-issues.md) | The lead's rules for a run of several issues: batching, the shared lane, change docs, escalations, scope, and links |

Words a handover uses and where they are defined: a **lane** and the lane check ([`lanes.md`](lanes.md)); a **visible output**, an **output question**, an **escalation** by its number, and the **decisions taken** ([`maintainer.md`](maintainer.md)); an **adjacent fix**, an **architecture finding**, and a **failure class** enumerated as a class ([`findings.md`](findings.md)); a **rare input class**, withholding a fix, and declaring a shape unsupported ([`sdd/policy.md`](../sdd/policy.md#code-fix-coverage)); a **repair round** ([`repairs.md`](repairs.md)).

## Handovers are files

Every role writes its result to `sdd/work/<slug>/<nn>-<role>.md`, where `<slug>` names the run and `<nn>` counts up from `01`. The next role reads that file plus the specs, nothing else from the conversation. The lead keeps only verdicts and summaries.

A handover starts with three lines — `Role`, `Commit` (the commit the role's statements were derived from), `Verdict` — followed by the sections its role file prescribes. It:

- carries facts: inputs, outputs, paths, test names, commands, and results;
- never carries an intended fix, a suspected cause, or what the next role should find — a role that receives one ignores it and says so;
- states what the role established and how, so the next role can try to break the claim instead of redoing the work;
- refers to issues and PRs by number (`thoenissen/Reihitsu#<N>`), never by a pasted copy;
- summarizes the maintainer's clarifications and answers in English when they matter, never quoting them verbatim; they override the issue text.

A run of several issues splits every handover by issue ([below](#several-issues-in-one-run)).

`sdd/work/` is committed to the branch, so a run can continue in a later session from its last push ([`lead.md`](lead.md#pushes)), and it is deleted before the PR is published.

## Several issues in one run

A run implements the issues the maintainer names in the prompt — usually one, or several (`/squad #a #b #c`) that become one run with one branch, one `sdd/work/<slug>/`, and one pull request. A single-issue run is the case the rest of this file and the role files describe; a run of several issues follows them too, with these additions for every role:

- **One agent per role for the whole run**, never one per issue. Wherever a role file says "the issue", it means each issue of the run; wherever it keys a duty to a lane, it means the run's lane, which every issue of the run shares.
- **One section per issue in every handover.** After the three header lines, the handover has one `## thoenissen/Reihitsu#<N>` section per issue, in the order the prompt names them, each holding the sections the role file prescribes one heading level down; an issue the role has nothing to do for gets one line saying so and why. A result that belongs to the whole tree rather than to one issue — a build, a full test run, a lane check — is written once, in a final `## Whole run` section. When the issues' verdicts differ, the `Verdict` line names one per issue (`#<a>: reproduced; #<b>: not reproduced`).

The lead's further rules for such a run are in [`several-issues.md`](several-issues.md).

## Issues are hypotheses

Most issues are written by agents, not by the maintainer. An issue an agent writes carries the label `agent-filed`, meaning its text is not reviewed by the maintainer; only the maintainer removes the label, and only from an issue whose text they wrote or reviewed.

- For an `agent-filed` issue, the premise, the goals, the "Done when" items, the target behavior, and any prescribed solution are proposals. The skeptic challenges them, and any role reports a goal that turns out not to make sense once the work shows more than the issue knew. The lead drops or adjusts such a goal on its own when no visible output is in question, records it under *Decisions taken*, and the PR states how the result differs from the issue: `Closes #<N>` when the issue's purpose is met, `Refs #<N>` otherwise. A goal whose change would put a visible output in question is an output question.
- For an issue without the label, the premise is still checked (`sdd/policy.md`, *Issue intake*), but its goals are binding: a departure from them is a question for the maintainer.
- For every issue, the premise includes whether one of the repository's own callers reaches the reported case (`sdd/policy.md`, [*Supported inputs*](../sdd/policy.md#supported-inputs)). The skeptic checks it before anything is built; an issue whose case no caller reaches is handled as that section states, and the lead reports it as the run's result ([`lead.md`](lead.md), section 4).

## Rules for every role

- Commit your own files and your handover with a subject ending in `[skip ci]`; stage only the files you wrote, never `git add -A`. Only the lead pushes, at the points [`lead.md`](lead.md#pushes) names, and manages the pull request; only the issue manager writes issues.
- Use the repository scripts (`scripts/README.md`), not hand-written `dotnet` commands; use focused `--filter` runs while working.
- Never silence, skip, or `[Ignore]` a test, and never change `TargetFramework` or add a `global.json`.
- Edit nothing outside the run's scope; an out-of-scope find goes into your handover as a follow-up candidate, unless no caller of the repository reaches it (`sdd/policy.md`, *Supported inputs*).
- Source carries no `TODO` and no reference to this repository's issue or PR numbers (`AGENTS.md`).
- Work frugally: `rg` instead of browsing, batch independent reads, read a file once, keep build and test output minimal, send large output to a file and quote the actionable tail, do not narrate unchanged state. Never trim a failing result.
- Never use `git stash` in the shared tree: another role's uncommitted work lands in your stash, or yours in its. Commit, or use a separate worktree.
- Write fixtures that carry escapes (`\u0053`, `\n`, `@"..."`, `$$`) byte-exact, with a quoted here-document or a file you copy, and check the written bytes with `rg`; tools decode escapes on the way.
- English only.

## Reaching GitHub

Every GitHub read and write — by the lead, by a role, and by the slash commands under `.claude/commands/` — goes through `gh api`, the REST API, from `Bash`. It is the one route every session has: a cloud session reaches GitHub through a proxy that passes `gh api` REST calls but exposes no GitHub MCP tools, and a local session has it with an authenticated `gh`. The proxy refuses GraphQL (`gh api graphql`), the porcelain commands (`gh issue`, `gh pr`), and branch deletion; never use them, so a workflow written for one session works in every other.

`gh api` sends a request with parameters as a `POST` unless `-X` names another method; reads with parameters therefore pass `-X GET`. `-f key=value` sends a string, `-F key=value` a number, boolean, or `null`, and `-F body=@<file>` the contents of a file, which keeps a Markdown body free of shell quoting. `--paginate` reads every page; `--jq` trims the output to what the step needs.

| Purpose | Call |
|---|---|
| Read an issue, its labels and milestone | `gh api repos/thoenissen/Reihitsu/issues/<N>` |
| Read its comments | `gh api --paginate repos/thoenissen/Reihitsu/issues/<N>/comments` |
| Read its parent and sub-issues | `gh api repos/thoenissen/Reihitsu/issues/<N>/parent`, `gh api repos/thoenissen/Reihitsu/issues/<N>/sub_issues` |
| Search open and closed issues | `gh api -X GET search/issues -f q='repo:thoenissen/Reihitsu is:issue <words>'` |
| List issues of a milestone, or without one | `gh api --paginate -X GET repos/thoenissen/Reihitsu/issues -f state=open -f milestone=<number or none>`; the list also holds pull requests, which carry a `pull_request` key |
| List milestones | `gh api -X GET repos/thoenissen/Reihitsu/milestones -f state=open -F per_page=100` |
| Create an issue | `gh api repos/thoenissen/Reihitsu/issues -f title='<title>' -F body=@<file> -f 'labels[]=agent-filed' -f 'labels[]=<label>'` |
| Change an issue's body, milestone, or labels | `gh api -X PATCH repos/thoenissen/Reihitsu/issues/<N>` with `-F body=@<file>`, `-F milestone=<number>` (`-F milestone=null` clears it), or the full label list as `-f 'labels[]=<label>'`, one per label |
| Comment on an issue or a pull request | `gh api repos/thoenissen/Reihitsu/issues/<N>/comments -F body=@<file>` |
| Attach a sub-issue | `gh api repos/thoenissen/Reihitsu/issues/<parent>/sub_issues -F sub_issue_id=<id>`, where `<id>` is the `id` field of the child issue, not its number |
| Find pull requests for a branch | `gh api -X GET repos/thoenissen/Reihitsu/pulls -f state=all -f head=thoenissen:<branch>` |
| Open a draft pull request | `gh api repos/thoenissen/Reihitsu/pulls -f title='<title>' -f head=<branch> -f base=main -F draft=true -F body=@<file>` |
| Read a pull request | `gh api repos/thoenissen/Reihitsu/pulls/<N>` |
| Change its title or body | `gh api -X PATCH repos/thoenissen/Reihitsu/pulls/<N> -f title='<title>' -F body=@<file>` |
| Read the checks of a commit | `gh api repos/thoenissen/Reihitsu/commits/<sha>/check-runs --jq '.check_runs[] \| "\(.name) \(.status) \(.conclusion)"'` |
| List merged pull requests | `gh api --paginate -X GET repos/thoenissen/Reihitsu/pulls -f state=closed -f base=main`, keeping those with `merged_at` set |
| Read a release | `gh api repos/thoenissen/Reihitsu/releases/tags/<tag>` |

Marking a draft pull request ready for review has no call in GitHub's REST API; it is a GraphQL mutation. A cloud session's proxy offers it as a REST endpoint of its own: `gh api -X POST repos/thoenissen/Reihitsu/pulls/<N>/ccr/ready_for_review`. Where that endpoint is unavailable, as in a local session, the lead's final message asks the maintainer to mark the pull request ready ([`lead.md`](lead.md), section 8).
