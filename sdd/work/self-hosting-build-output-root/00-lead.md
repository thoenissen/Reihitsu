# Lead

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2399 (`agent-filed`: its goals are proposals) |
| Slug | self-hosting-build-output-root |
| Branch | claude/affectionate-faraday-9gag0s |
| Pull request | #2400 (draft) |
| Lane | tests |

**Intake check.** None: the issue's input is a checkout below a `bin` or `obj` directory, which no repository script runs, and its goal is not text.

**Lane reason.** Every file the issue names lies under `tests/`, which the lane check classifies as test. No spec covers the helper and nothing a user sees changes.

**Roles run.** Skeptic, test implementer, cleaner, spec checker, validator.
**Roles skipped.** Spec author: the run adds no spec. Implementer and auditor: not in the tests lane; the test implementer owns every path under `tests/`, the shared test helper included.

**Maintainer clarifications.** None; the issue has no comments.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Goal "excludes nothing" | Adjusted: directories above the repository root exclude nothing; `bin` and `obj` below the root, directly below it included, stay excluded | Taken literally the goal would stop excluding real build output | Test code only | – |
| 2 | Skeptic | Where the decision lives | It stays in `RepositoryRoot`; no owner shared across test projects | A shared owner needs project references or touches 13 files of another project | Test code only | – |
| 3 | Skeptic | Signature | The helper takes the root and the file, for all seven callers | A path-only helper lets the next full-path caller bring the defect back | Test code only | – |
| 4 | Skeptic | Inline `.git` test in `FindNestedEditorConfigEntries` | Adjacent fix, with a test | Same mechanism, same method, one line | Test code only | – |
| 5 | Skeptic | Other copies the register entry names | Not taken in; the entry stays and its text is corrected | They fail *Scope*: another component, or not touched | Test code only | – |

## Follow-up candidates

_None._

## Next step

Test implementer done (857d3fb, lane check confirmed `tests`); cleaner, spec checker, validator follow. At publishing: correct `Output today` in the register entry `repository-scan-build-output-checks-in-test-projects.md` and add a sighting. `WorkingDocumentsDirectoryContainsNoFiles` fails until `sdd/work/` is deleted; that is expected.
