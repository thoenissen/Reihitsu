# Reaching GitHub

Every call to GitHub's API — by the lead, by a role, and by the slash commands under `.claude/commands/` — goes through `gh api`, the REST API, from `Bash`. It is the one route every session has: a cloud session reaches GitHub through a proxy that passes `gh api` REST calls but exposes no GitHub MCP tools, and a local session has it with an authenticated `gh`. The proxy refuses GraphQL (`gh api graphql`), the porcelain commands (`gh issue`, `gh pr`), and branch deletion; never use them, so a workflow written for one session works in every other. `git fetch` and `git push`, and the subscription to a pull request's activity ([`lead.md`](lead.md), section 9), are not API calls and are outside this rule.

## Parameters

`gh api` sends a request with parameters as a `POST` unless `-X` names another method; reads with parameters therefore pass `-X GET`. `-f key=value` sends a string, `-F key=value` a number, boolean, or `null`, and `-F body=@<file>` the contents of a file, which keeps a Markdown body free of shell quoting. `--paginate` reads every page; `--jq` trims the output to what the step needs.

## Calls

| Purpose | Call |
|---|---|
| Read an issue, its labels and milestone | `gh api repos/thoenissen/Reihitsu/issues/<N>` |
| Read its comments | `gh api --paginate repos/thoenissen/Reihitsu/issues/<N>/comments` |
| Read its parent and sub-issues | `gh api repos/thoenissen/Reihitsu/issues/<N>/parent`, `gh api repos/thoenissen/Reihitsu/issues/<N>/sub_issues` |
| Search open and closed issues | `gh api -X GET search/issues -f q='repo:thoenissen/Reihitsu is:issue <words>'` |
| List issues of a milestone, or without one | `gh api --paginate -X GET repos/thoenissen/Reihitsu/issues -f state=open -f milestone=<number or none>`; the list also holds pull requests, which carry a `pull_request` key |
| List milestones | `gh api -X GET repos/thoenissen/Reihitsu/milestones -f state=open -F per_page=100` |
| Create an issue | `gh api repos/thoenissen/Reihitsu/issues -f title='<title>' -F body=@<file> -f 'labels[]=agent-filed' -f 'labels[]=<label>'` |
| Change an issue's body, milestone, labels, or state | `gh api -X PATCH repos/thoenissen/Reihitsu/issues/<N>` with `-F body=@<file>`, `-F milestone=<number>` (`-F milestone=null` clears it), the full label list as `-f 'labels[]=<label>'`, one per label, or `-f state=closed -f state_reason=completed` (or `state_reason=not_planned`) to close it |
| Comment on an issue or a pull request | `gh api repos/thoenissen/Reihitsu/issues/<N>/comments -F body=@<file>` |
| Attach a sub-issue | `gh api repos/thoenissen/Reihitsu/issues/<parent>/sub_issues -F sub_issue_id=<id>`, where `<id>` is the `id` field of the child issue, not its number |
| Find pull requests that link an issue | [Linked pull requests](#linked-pull-requests) below |
| Find pull requests for a branch | `gh api -X GET repos/thoenissen/Reihitsu/pulls -f state=all -f head=thoenissen:<branch>` |
| Open a draft pull request | `gh api repos/thoenissen/Reihitsu/pulls -f title='<title>' -f head=<branch> -f base=main -F draft=true -F body=@<file>` |
| Read a pull request | `gh api repos/thoenissen/Reihitsu/pulls/<N>` |
| Change its title or body, or close it | `gh api -X PATCH repos/thoenissen/Reihitsu/pulls/<N> -f title='<title>' -F body=@<file>`, or `-f state=closed` to close it |
| Mark a draft pull request ready for review | [Ready for review](#ready-for-review) below |
| Read the checks of a commit | [Checks of a commit](#checks-of-a-commit) below |
| List merged pull requests | `gh api --paginate -X GET repos/thoenissen/Reihitsu/pulls -f state=closed -f base=main`, keeping those with `merged_at` set |
| Read a release | `gh api repos/thoenissen/Reihitsu/releases/tags/<tag>` |

The calls whose `--jq` expression holds a pipe character are written as blocks below, because a table cell would need the pipe escaped and the escaped call does not run.

### Linked pull requests

The pull requests that reference an issue, with their number, state, and whether they are drafts — the claim check of [`lead.md`](lead.md), section 1, looks here:

```shell
gh api --paginate repos/thoenissen/Reihitsu/issues/<N>/timeline --jq '.[] | select(.event == "cross-referenced" and .source.issue.pull_request) | "\(.source.issue.number) \(.source.issue.state) \(.source.issue.draft)"'
```

### Checks of a commit

```shell
gh api repos/thoenissen/Reihitsu/commits/<sha>/check-runs --jq '.check_runs[] | "\(.name) \(.status) \(.conclusion)"'
```

### Ready for review

Marking a draft pull request ready for review has no call in GitHub's REST API; it is a GraphQL mutation. A cloud session's proxy offers it as a REST endpoint of its own:

```shell
gh api -X POST repos/thoenissen/Reihitsu/pulls/<N>/ccr/ready_for_review
```

Where that endpoint is unavailable, as in a local session, the lead's final message asks the maintainer to mark the pull request ready ([`lead.md`](lead.md), section 8).
