Role: implementer
Commit: a40a607caab7552d0f82161c7b534c47b2ee4867
Verdict: tests pass

Text repair of the audit at `1bd87cb` (`03-auditor.md`, findings 1–5 and the "clearing a milestone" hint), routed by `00-lead.md` decision 4. The launch prompt carried the lead's decision for finding 5 and called the auditor's changes suggestions; I re-derived each change. It carried no intended fix or suspected cause beyond that.

## Changes
| File | What changed | Finding |
|---|---|---|
| `squad/github.md` (new) | New part *Reaching GitHub*, which now holds the route, its reason, the refused routes, the parameter semantics, and the call table, moved out of `squad/README.md`. The route is scoped to "every call to GitHub's API" and names `git fetch`, `git push`, and the PR-activity subscription (`lead.md` section 9) as outside it. The PATCH row now also closes an issue with `state=closed` and `state_reason`. A new row finds the PRs that link an issue (timeline `cross-referenced` events). The calls whose `--jq` holds a pipe are fenced blocks under the table (linked PRs, checks of a commit), and so is the ready-for-review call. | 1, 2, 3, 5 |
| `squad/README.md` | *Reaching GitHub* is cut down to one route sentence with the two issue-read calls every issue-reading role needs, plus a link to `github.md`. `github.md` is listed under *Parts*. README goes from 110 back to 87 lines. | 3, 5 |
| `squad/lead.md` | *Required reads* lists `github.md` among the parts. The claim check (section 1 step 3) points to `github.md`, *Calls*. Section 8 step 7 points to `github.md`, *Ready for review*. The *Never* bullet now reads "Call GitHub's API other than through `gh api` REST calls" and names `git fetch`, `git push`, and the PR-activity subscription as not API calls. It keeps the refusal list, which Done when 3 asks for. | 2, 3, 5 |
| `CLAUDE.md` | *Environment* states only the route and links `squad/github.md` for the reason, the refusals, and the calls. The partial refusal list is gone. | 4 |
| `squad/roles/issue-manager.md` | New *Required reads* entry for `../github.md` at the start. *Inputs* links `../github.md`. | 5 |
| `.claude/agents/README.md`, `.claude/commands/{triage,coordinator,generate-release-notes,bump-version}.md` | The links to `squad/README.md#reaching-github` now point to `squad/github.md`. | 5 |
| `.claude/commands/coordinator.md` | "Creating or closing a milestone, and clearing an issue's milestone, stay with the maintainer". This settles the ambiguity the auditor raised, in favor of the reading on `main` (MCP could not clear an issue's milestone) and decision 3. Closing an issue with `state_reason` now points to `squad/github.md`, *Calls*. | hint, 2 |

The links in `squad/roles/implementer.md:20`, `squad/roles/spec-author.md:29`, and `squad/lead.md:17` still point to `README.md`, *Reaching GitHub*. The section still exists and carries the issue and comment read those lines need, so the roles do not have to read `github.md`. No link points to an anchor that no longer exists.

I ran these new or changed calls read-only, as written: the linked-PR timeline call for #2156 returned `2160 closed false` and `2161 open true`. The check-runs block for `1bd87cb` returned five `completed success` lines, so the unescaped `--jq` parses. I did not run the close-issue PATCH or `ccr/ready_for_review`, because both are writes.

## Policy owners
- `rg -n 'reaching-github|Reaching GitHub' --glob '*.md' --glob '!sdd/work/**'` finds the README route sentence, `squad/github.md`, and the three README links listed above. The call table has one owner, `squad/github.md`.
- The refusal list appears in `squad/github.md` and in `squad/lead.md:189`, which Done when 3 requires. `CLAUDE.md` no longer restates it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. This round, `1bd87cb..a40a607` without `sdd/work/`: 10 files, 1 of them new (`squad/github.md`). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/verify-text-only.sh --base 1bd87cb97cbd916d35a39281beb2477a1e7da66d --head worktree` (after the commit): `TEXT-ONLY PROOF: PASS — base=1bd87cb head=worktree — 12 changed file(s) (12 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh tooling --head worktree`: `Tooling    squad/github.md`, `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --configuration Debug --project architecture`, run with every change in the worktree, `squad/github.md` included: `Passed!  - Failed:     0, Passed:   282, Skipped:     0, Total:   282`

## Disputed tests or scope
- **For the lead (hint, decision 3):** I resolved the coordinator wording in favor of the restrictive reading: clearing an issue's milestone stays with the maintainer. `gh api -X PATCH … -F milestone=null` could do it, so the lead may choose to let the coordinator clear issue milestones itself. That is a process choice and puts no visible output in question.

## Architecture findings
_None._

## Follow-up candidates
_None._
