Role: auditor
Commit: 1bd87cb97cbd916d35a39281beb2477a1e7da66d
Verdict: pass, text cleanup

The launch prompt held state facts only: no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Scope
Full audit. Head `1bd87cb97cbd916d35a39281beb2477a1e7da66d`, checked out and clean. `origin/main` is `7de0d6443dcd0b87db69534a736acad85c126382` (fetched), and it is an ancestor of the head. The diff (`git diff origin/main...HEAD`) matches `01-implementer.md`: 17 process files plus `sdd/work/gh-api-route/`, with no file under `src/` or `tests/` and no C# or build file. `scripts/lane-check.sh tooling` printed `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. I read thoenissen/Reihitsu#2156, its one comment, and its `Refs` issue thoenissen/Reihitsu#1982 through `gh api`.

Issue requirements (all goals are proposals, because the issue is `agent-filed`):
- Done when 1: `rg` over `squad/`, `.claude/`, `CLAUDE.md`, `AGENTS.md`, and `sdd/` (excluding `sdd/work/`) finds no `mcp__github` tool, no MCP tool name, and no `curl` read of `api.github.com`. The only remaining MCP mentions say that sessions have no GitHub MCP tools. The table names the less obvious calls (sub-issues with `id` rather than number, search, milestones). Two calls the process uses are missing (#2). Holds apart from #2.
- Done when 2: every wrapper's `tools:` is `Bash, Read, [Edit,] Write, Glob, Grep`. The `.claude/agents/README.md` table and its **GitHub** bullet match. Holds.
- Done when 3: `squad/lead.md:189` no longer forbids `gh api` and names GraphQL, porcelain `gh`, and branch deletion. Holds, but the bullet is now worded as exclusive (#3).

Calls I exercised read-only, in addition to the implementer's list: `releases/tags/v1.7.0`, `pulls` with `state=closed` and `base=main`, `search/issues`, `issues` with `milestone=none`, and `commits/<sha>/check-runs` with the `--jq` as it renders. All worked. `gh api --help` (2.89.0) confirms the parameter semantics the section states: `-f`/`-F`, `null` conversion, `@file`, `key[]=` arrays, and POST as the default once parameters are given. I did not call `ccr/ready_for_review` because it changes the PR. A read in the same proxy namespace, `pulls/2161/ccr/review_threads`, returned `[]`, so the namespace exists.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `squad/README.md:106` (*Reaching GitHub*, row "Read the checks of a commit") | – (documentation) | – | PR-introduced | GFM needs the pipe escaped as `\|` inside the table cell, but agents read the raw Markdown. Copied as written, the call `gh api repos/thoenissen/Reihitsu/commits/<sha>/check-runs --jq '.check_runs[] \| "\(.name)"'` fails with `failed to parse jq expression (line 1, column 15) … unexpected token "\\"`. I ran it. The lead uses this call in section 9 when CI has already finished. | Put this call in a fenced block below the table and refer to it from the row, or write a jq expression that needs no pipe character. |
| 2 | low | `squad/README.md:99` and the table; `squad/lead.md:18`; `.claude/commands/coordinator.md:86` | – (documentation) | – | same requirement | The table has no call for two GitHub steps the process takes. Done when 1 asks for the call where it is not obvious. (a) The claim check looks for "a linked or open draft PR" of an issue, but the table only finds PRs by branch. (b) Coordinator `triage` closes issues "with `state_reason`", but the PATCH row names only body, milestone, and labels. | Extend the PATCH row with `-f state=closed -f state_reason=completed` (or `not_planned`). Add a row that finds PRs linking an issue, for example `search/issues` with `is:pr` and the issue number, or `issues/<N>/timeline`. |
| 3 | low | `squad/lead.md:189`; `squad/README.md:86` | – (documentation) | – | PR-introduced | The old *Never* bullet forbade specific routes. The new one forbids reaching GitHub "other than through `gh api` REST calls", and README says "Every GitHub read and write … goes through `gh api`". Read literally, both now exclude the PR-activity subscription that `lead.md:156` (section 9) and `CLAUDE.md` require (`subscribe_pr_activity`), as well as `git push` and `git fetch`. | Scope both sentences to issue and pull-request API calls, or name `git` and the PR-activity subscription as outside the rule. |
| 4 | low | `CLAUDE.md:9` | – (documentation; one rule in several places) | – | PR-introduced | `CLAUDE.md` restates the proxy's refusals as "GraphQL and the porcelain `gh` commands" and leaves out the branch deletion that `squad/README.md:86` and `lead.md:189` name. That is three statements of one list, and one has already drifted. | Make `CLAUDE.md` say only that GitHub is reached through `gh api` (REST), and link *Reaching GitHub* for the rest. |
| 5 | low | `squad/README.md:84-110` | – (design) | – | PR-introduced | README calls itself "the core of the process: every role reads it". Role-specific material is meant for the *Parts* files. The new section adds a 17-row call table (README goes from 82 to 110 lines), and every spawn reads it, including the cleaner, spec checker, validator, and test implementer, which never reach GitHub. thoenissen/Reihitsu#1982 names "a split of `squad/README.md` per role" as the next context reduction. This section works against that. | Keep a two-sentence route statement in README. Move the table to a part, for example `squad/github.md`, listed under *Parts* and linked from the lead, the issue manager, the issue-reading roles, and the commands. |

All five findings are confined to Markdown process files. They cannot reach compiled behavior, diagnostics, or rule metadata, because the diff changes no C# or build file. That is why the verdict is `pass, text cleanup`.

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption in code. The one rule-like scope change, the *Never* bullet, is #3._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Route and call list for GitHub | `squad/README.md` *Reaching GitHub* (the table). These link to it: `CLAUDE.md:9`, `.claude/agents/README.md:25`, `squad/lead.md:17,150,189`, `squad/roles/implementer.md:20`, `spec-author.md:29`, `issue-manager.md:18`, `.claude/commands/triage.md:9`, `coordinator.md:51-52`, `generate-release-notes.md:32`, `bump-version.md:65`. Inline calls in the commands (`triage.md:12,18,87`, `coordinator.md:52`, `generate-release-notes.md:32,42`) agree with the table. | One owner of the table. The refusal list is restated in `CLAUDE.md:9` (partial: #4) and in `lead.md:189` (which Done when 3 demands). |
| Marking ready for review | `squad/README.md:110`, `squad/lead.md:150` | Same endpoint and fallback in both; agree. |
| Milestone create, close, and clear stay with the maintainer | `.claude/commands/coordinator.md:52`, `triage.md:63,86` | Agree, as lead decision 3 records. |

## Assertion adequacy
_N/A — no test was added or changed. The existing `MarkdownLinkTests` cover the new `#reaching-github` anchors; the implementer reported 12/12 passed._

## Failure classes dismissed
- FC-001 to FC-014, FC-016, FC-018 to FC-030, FC-032 to FC-036, FC-038 to FC-044: these cannot reach the change. The diff changes no C# file, no build file, and no test (`git diff --stat origin/main...HEAD` lists only Markdown under `.claude/`, `squad/`, `sdd/work/`, and `CLAUDE.md`), so no analyzer, code fix, formatter phase, or CLI path is touched.
- FC-017: no assertion was added or changed.
- FC-037: no `.cs` file changed, so no text-only proof is needed.
- FC-015 (one owner per policy) was applied to the documentation; see *Policy ownership* and #4.
- FC-031 (stale description) was applied to the documentation. No remaining text describes the MCP route: the removed sentences are the MCP footer stripping, "no milestone listing", "a listed MCP tool is loaded", and "the GitHub tools" in the kept list.

## Architecture findings
_None._

## Hints
- Change doc. Lead decision 1 takes no change doc. Two texts point the other way: `squad/lead.md:174` says the maintainer, or a session the maintainer starts for it, "turns a pattern into a rule, records the reason in a process change doc under `sdd/changes/`", and `squad/notes/README.md` says "A rule that comes out of notes states its reason itself, in a process change doc". thoenissen/Reihitsu#2156 derives the rule from nine run notes, which `db607ed` (thoenissen/Reihitsu#2160) already deleted. The README section now states the reason inline, which serves part of that purpose. Whether a change doc is required is the lead's decision; I note the conflict so it is taken knowingly.
- `coordinator.md:52` keeps "clearing a milestone" with the maintainer, while the README table documents `-F milestone=null` as the call that clears an issue's milestone. Under decision 3 they do not conflict, but "clearing a milestone" can be read either as clearing an issue's milestone or as acting on the milestone itself.
- The issue's 2026-12-07 comment says "decided by the maintainer" but carries the agent footer. The lead treats it as a proposal, as `sdd/policy.md` (*Issue intake*) prescribes.
- `ccr/ready_for_review` was not exercised (that would change the PR). Only the proxy's `ccr/` namespace was confirmed, by a read.

## Follow-up candidates
_None._
