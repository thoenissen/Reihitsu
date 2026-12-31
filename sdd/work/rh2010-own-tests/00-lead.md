# Run rh2010-own-tests

- Issue: thoenissen/Reihitsu#2558 (`agent-filed`), milestone 1.12.0
- Branch: `claude/issue-2558-own-tests-data-rows`; PR #2560 (draft, claim)
- Lane: `tooling` — the diff changes test files and `.editorconfig`, no production path
- Intake check: text goal in `.editorconfig` (`RH2010` is `none` on `main`), so the goal does not hold yet
- Roles run: test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (not in the lane); issue manager unless a candidate is marked `issue`

## Work slices of the test implementer

The scope is every test method under `tests/` with more than 10 data rows (a parser count on the base found 288 in 166 files). Each slice is one spawn in its own worktree and local branch; the slices share no file, and the lead merges them into the run's branch.

| Slice | Paths | Handover | Worktree, branch |
|---|---|---|---|
| A | `tests/Reihitsu.Formatter.Test/Regression/` | `01-test-implementer-a.md` | `/home/user/wt/a`, `slice/a` |
| B | `tests/Reihitsu.Analyzer.Test/Formatting/` | `02-test-implementer-b.md` | `/home/user/wt/b`, `slice/b` |
| C | `tests/Reihitsu.Formatter.Test/`, except `Regression/` | `03-test-implementer-c.md` | `/home/user/wt/c`, `slice/c` |
| D | `tests/Reihitsu.Analyzer.Test/`, except `Formatting/` | `04-test-implementer-d.md` | `/home/user/wt/d`, `slice/d` |
| E | every other project under `tests/`, and the removal of the exemption from the self-hosting tests | `05-test-implementer-e.md` | `/home/user/wt/e`, `slice/e` |

Requirements that hold for every slice:

- A method over the limit is split, or its cases are supplied with `[DynamicData]`, as the issue states. A split follows the behavior the cases cover, and each part's name says which; a list that covers one behavior is not cut into numbered parts.
- No case is lost, added, or changed: the arguments, the display names given by hand, the assertions, and the number of executed cases stay the same.
- Every part of a split method keeps the `[Requirement]` tags its cases verify, and every other attribute and the documentation that applies to them.
- The repository's other rules still hold, the line limits RH2008 and RH2111 among them, without a suppression.

## Maintainer answers

- Issue comment (agent text): the issue was moved into 1.12.0. No question asked yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | claim | One test implementer for 166 files, or several | Five spawns over disjoint paths, in worktrees, at most four at a time | One agent would exceed its context; the slices share no file and no design question | Tests only | – |
| 2 | claim | Remove the exemption mechanism too (optional in the issue) | Yes | With no exempted analyzer left it is dead code | Tests only | – |
| 3 | tests | "Done when" asks for a Release build without RH2010, but the build loads the analyzers of `binaries/` (1.11.0), which do not hold the rule | The self-hosting row for RH2010 is the proof; `binaries/` stays as it is, and the PR says so | Only a version bump rebuilds `binaries/`; the bump then applies the rule to a tree the scan already holds to it | Build tooling | – |
| 4 | tests | Slices A and C dropped requirement tags from split parts whose cases do not verify them | Accept, for the spec checker to confirm; a sibling part keeps each tag | `sdd/README.md`: a test tags what it verifies | Tests only | – |
| 5 | cleaner | Cleaner and spec checker one after the other, or together | Together, the spec checker's test runs in a worktree of its own | Every slice was formatted and built clean, so the cleaner is expected to change nothing; when it changes a file, the spec checker runs again on it | Order of the run | – |
| 6 | auditor | Validator after the auditor, or at the same time | At the same time, the auditor in a worktree of its own | The default run takes about half an hour and changes nothing; a compiled change after the audit re-runs both anyway | Order of the run | – |
| 7 | auditor | The cleaner names three more "every kind" wordings of split parts (a method name, `OperatorOfEveryKindDirectlyInAnIndexStays`, `KeywordStartingAClauseBehindAClosingBracketGetsOneSpace`) | Left as written | The audit did not list them, and the cases themselves are visible in the rows | Tests only | – |

## Follow-up candidates

- `register` (cleanup): `AssertFormattedOutputIsNotRefused` stands in 13 precheck test classes in two variants (13-auditor.md, hint)

## State

All slices, the implementer (06), and the three methods slice D missed (07) are done; the RH2010 scan row is green. Cleaner clean (08). Spec checker: three tag findings (09). Repair round 1 of 3 done (10 to 12), consistent and clean. Audit of 047542b1 passed with a text cleanup (13); summaries corrected and proven text-only (14). The first validator was stopped, because the cleanup changes test files. Running: validator (15). Then publish.
