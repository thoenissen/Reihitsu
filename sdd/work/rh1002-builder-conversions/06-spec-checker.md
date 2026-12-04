Role: spec checker
Commit: cde019f5
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc exists, is `Accepted`, has `Visible output changes`, and has no task list. Its `Decisions` section records the maintainer's answer (option A) to the output question, as `00-lead.md` also does.
2. ok. RH1002-007 is added and RH1002-001 gets a pointer sentence. Both follow the format (normative sentence, `Why:`, example with `{|RH1002:...|}` markup). The diff changes only the two builder overloads, which RH1002-007 states.
3. ok. RH1002-007 is the next free number and is inserted at its sorted position in `requirement-ids.txt`. No other ID line is touched.
4. ok. The spec header owner is unchanged and `sdd/specs/README.md` still lists RH1002 with the same owner. The architecture run below includes `SpecConsistencyTests`.
5. ok. The rule page is unchanged on purpose: the change is an exception, and `create-rule-doc` keeps exceptions off the rule page. The diff adds no rule, so there is no diagnostic ID range or `helpLinkUri` question.
6. ok. The skeptic's output question 1 is answered under `Maintainer answers` in `00-lead.md`. The follow-up candidates are listed there.
7. ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. RH1002-007 is covered by the new `[Requirement("RH1002-007")]` tests.
8. ok. 13 tests carry RH1002-007, and the neighbour tests carry SHARED-EQUAL-001, SHARED-EQUAL-002, RH1002-001, and RH1002-002, as the `Tests` table lists. `VerifyBuilderConversionRequirementExample` is the spec example verbatim.
9. ok. Only this run's `sdd/work/rh1002-builder-conversions` exists. The lead deletes it before publishing.
