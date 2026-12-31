Role: spec checker
Commit: 4b7d5dea
Verdict: findings

Check after repair round 2. The prompt carried no intended fix or hoped-for verdict. Diff checked against `origin/main`, the repair against `1557d03f`, `sdd/work/` excluded. The test for the example of SHARED-DIAG-010 (in progress, with uncommitted changes in the RH5020 and RH8303 test classes) is not judged and not counted as missing.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-010 | The new exception says that a comment in "a gap that holds text the parser skips" gets no blank line from the formatter because of that text (FMT-BLANK-026). FMT-BLANK-026 and FMT-BLANK-011 limit this to a gap in front of a member, a header element, or a switch section, and except the gap between two using directives: `using System;` / `#pragma foo` / `) // note` / `// c` / `using System.Text;` gets the blank line (run with `scripts/format.sh`). The sentence needs the limit of FMT-BLANK-026. | spec author |

## Checked
1. Change doc: ok. `Accepted`; SHARED-DIAG-010 and FMT-BLANK-011 are listed as affected; visible output change 15 agrees with FMT-BLANK-026 and names RH8303. No maintainer answer for change 15, as before (rare input class left as written).
2. Specs match the diff: finding 1. SHARED-HEADER-006 and `IsBlankLineMissing` agree (text behind a token without text silences the rule; a token without text alone does not). FMT-BLANK-011 and FMT-BLANK-026 agree with `StartsMemberHeaderElementOrSwitchSection`: only the first using directive of a block counts. The registered shape between two using directives (skipped text alone on its line, directive below the comment) stays a candidate under decision 23.
3. IDs: ok. The repair adds and removes none.
4. Code owners: ok. The repair adds and renames no type.
5. User documentation: ok. The repair changes no rule page.
6. Open questions: ok. None open in `26` to `28`; the candidate of `27` is in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. The tests of `27` carry the requirements of its table; both inputs of SHARED-HEADER-006 named in `26` are rows. SHARED-DIAG-010: in progress, not judged.
9. Left behind: ok. `sdd/work/` holds this run's folder only.

Also run: `scripts/lane-check.sh behavior-change` (confirmed).

## Follow-up candidates

_None._
