Role: spec checker
Commit: 412c333
Verdict: consistent

The prompt described the lane as "a clarification of RH2005, no change doc". I did not take that as given; check 1 is judged from the files.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok, none. RH2005-006 records the fix withheld because SHARED-FIX-003 (unchanged) forbids the result, and the class left to manual correction (`sdd/policy.md`, *Code-fix coverage*). The harmless fields refused with it are a behavior `main` did not have; the lead decided this is a clarification (`00-lead.md`, decisions 3, 6, 7; `sdd/README.md`, *When a change doc is required*, last paragraph), so the PR has to state the reason.
2. Specs match the diff: ok. The three conditions of the code fix (own `required` modifier; conditional directive with the whole word in disabled text; conditional directive with an active token written `required`, interpolated string text left out) are the ones RH2005-006 states. No contradiction found with RH2005-001 to -005, SHARED-FIX-002, -003, or -012. Format ok.
3. IDs: ok. RH2005-006 is the next free number and sorted in the ledger; `origin/main` is not ahead of the branch.
4. Code owners: ok. Header owners unchanged, `Uses` gains SHARED-FIX-012, index unchanged; the architecture tests pass.
5. User documentation: ok. `documentation/rules/RH2005.md` is unchanged, as a withheld fix does not change the page.
6. Open questions: ok. The skeptic and the spec author hand over no output question; both candidates of `01-skeptic.md` are under `Follow-up candidates`; neither is written into the spec. The gap of decision 8 is the decided gap of SHARED-FIX-012.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375".
8. Tags: ok. All 33 test methods the diff adds carry `[Requirement("RH2005-006")]`; `VerifyFixAllSkipsTheRequiredField` also carries SHARED-FIX-002, as both tables list it.
9. Nothing left behind: ok. Only `sdd/work/rh2005-required-field/`.

## Wording remark (not a finding)
RH2005-006 says "because an excluded branch there opens a string or a comment"; the branch meant is excluded in the analyzed build and compiled "there". The referenced SHARED-FIX-012 states it without ambiguity.
