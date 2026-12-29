Role: auditor
Commit: 1b50bc63b7d9e9af0c456838abf726dfe0b5f176
Verdict: state mismatch

## Scope

Meant as the repair delta against `1a6cd7a1085fea81826d6c1e118f90fb8496db7c`. **Nothing was audited**: the state check failed, and `squad/roles/auditor.md` (*Inputs*) then forbids the audit. This verdict says nothing about the quality of the repair, for or against it.

| State check | Expected | Found | Result |
|---|---|---|---|
| Checkout | 1b50bc63 | 1b50bc63, clean working tree | ok |
| `git ls-remote origin refs/heads/main` | 1aeac344 | 41a21e61e21f0751de6aa684ffde706f876cdca1, in two calls, at about 19:35 UTC | **mismatch** |
| `main` merged | the head of `main` | 1aeac344 is merged, 41a21e61 is not | **mismatch** |
| The diff is what the handovers describe | 8dbce0e, 63cc508, 52498db | `git diff --stat 1a6cd7a1 52498db` outside `sdd/work`: 11 files, 32 insertions, 34 deletions, the 3 files of `11-implementer.md` and the 8 test files of `12-test-implementer.md` | file list ok, content not audited |

### What moved

One commit, a fast-forward: 41a21e6 "RH5103: report statements on their predecessor's last line and top-level statements (#2538)", 20 files.

For the lead's decision:

- Paths changed by both that commit and this branch (`1aeac344..41a21e61` against `1aeac344...1b50bc63`): none.
- `git merge-tree --write-tree` of the head and 41a21e61: exit 0, no conflict. It was a trial; no ref and no file of the checkout was changed, and `refs/remotes/origin/main` still names 1aeac344.
- No line the commit adds under `src`, `tests`, `documentation`, or `sdd` holds a query expression or names the query rewriters, by a text search. It does add formatter tests on line breaks and changes `sdd/specs/formatter/line-breaks-statements.md` and `line-breaks-declarations.md`. The merged tree was not built and no test was run on it.

### What is needed

Merge 41a21e61, run the cleaner on the merged tree as after every merge, and spawn the auditor on the new head with a fresh `ls-remote` SHA. The repair delta to audit stays the one above.

## Findings

_N/A — not audited. Findings 1 and 2 of `10-auditor.md` are neither confirmed closed nor open; their repairs are 8dbce0e and 63cc508._

## Guard scope

_N/A — not audited._

## Policy ownership

_N/A — not audited._

## Assertion adequacy

_N/A — not audited._

## Failure classes dismissed

_N/A — not audited; no class was dismissed._

## Architecture findings

_N/A — not audited._

## Hints

_None._

## Follow-up candidates

_None._
