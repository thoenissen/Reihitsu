Role: spec checker
Commit: be003d1c
Verdict: #1291: consistent; #2099: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. Diff against origin/main: `sdd/specs/formatter/line-breaks.md`, `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LineBreakRequirementTests.cs`, and this run's `sdd/work/` files. `scripts/lane-check.sh tests`: confirmed.

## thoenissen/Reihitsu#1291

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

### Checked
1. ok: no change doc; the output is unchanged (FMT-BREAK-018 and FMT-BREAK-021 are clarifications, lead decision 7).
2. ok: only the FMT-BREAK-018 and FMT-BREAK-021 text and one new example changed, and the format is kept.
3. ok: no ID added, renumbered, or retired; `requirement-ids.txt` is untouched.
4. ok: no owner changed, and the architecture run below passes.
5. ok: no rule page is affected.
6. ok: every output question is answered in `00-lead.md` (batch 2, 4A); the RH5308-001 wording and the unchecked "reports the same shape" lines are under Follow-up candidates.
7. ok: no new requirement. Architecture: "Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282".
8. ok: the FMT-BREAK-018 and FMT-BREAK-021 tests carry their tags and are listed in the table in 04.
9. ok: `sdd/work/` holds only this run's directory.

## thoenissen/Reihitsu#2099

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

### Checked
1. ok: no change doc. Answers 1A, 3A, and 4A keep today's output. Answer 2A (FMT-BREAK-056 join inside a collection) is a bug against the already required one element per line, a follow-up (decision 7).
2. ok: FMT-BREAK-022, -039, -040, -041, -053, and -056 text now agree; FMT-BREAK-022 owns the statement and the others refer to it. Note for the lead: FMT-BREAK-022 states the 2A behavior that the code does not meet yet. It is recorded as a follow-up bug and has no covering test, which is by decision, not a miss.
3. ok: no ID change.
4. ok: no owner change.
5. ok: no rule page change.
6. ok: batch 1 (A) and batch 2 (1A, 2A, 3A, 4A) are answered in `00-lead.md`. The FMT-BREAK-056 bug, the FMT-PIPE-004 nested-conditional bug, and the thoenissen/Reihitsu#2061 note are under Follow-up candidates. None is written into the spec as a question.
7. ok: no new requirement; the architecture result is in the #1291 section.
8. ok: the FMT-BREAK-022 tests (examples a and b, the further joins) and the FMT-BREAK-056 test carry their tags, and the table in 04 names them. The spec's "Examples for the tests" are all tagged on at least one new test.
9. ok.

## Whole run
- `scripts/test.sh --project architecture`: Passed 282, Failed 0.
- Lane check: confirmed, claimed tests, diff needs tests.
