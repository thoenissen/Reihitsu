Role: spec checker
Commit: cd79ab2
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Diff checked: `git diff origin/main...HEAD`.

## thoenissen/Reihitsu#1827

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/shared/fluent-chain-layout.md`, introduction (line 10) and *Non-goals* (line 17) | The introduction names "the code fixes of RH5112, RH5201, RH5115, and RH5116" as those that lay a chain out by this spec. The RH5124 fix does so too (RH5124-005 lays a chain out as SHARED-CHAIN-008 and SHARED-CHAIN-009 specify). The non-goal on an attached part split from its element names RH5115 and RH5116 as the reporting rules, and not RH5124 for an argument list. | spec author |
| 2 | 2 | `sdd/specs/formatter/unsupported-syntax.md`, FMT-UNSUP-014, *Why* | "the joins of FMT-BREAK-039 and FMT-BREAK-040 carry only whitespace into it" stands for both gaps of the shape. The shape now includes the gap of an attribute's argument list, whose join is FMT-BREAK-107. | spec author |

## thoenissen/Reihitsu#1739

### Findings

None of its own. Finding 3 concerns both issues.

## Whole run

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 3 | 1 | `sdd/changes/2027-01/argument-list-tokens-start-line.md`, *Visible output changes* (*Texts*) and *Decisions* | The *Texts* table lists four new titles, messages, and code-fix titles as visible changes. No entry of *Decisions* records the maintainer's answer on them. The questions that showed these texts are questions 1 and 4 of the first batch (`01-spec-author.md`), answered 1A and 4A (`00-lead.md`). | spec author |

## Checked

1. Change doc: required and present, `Accepted`, has `Visible output changes`, no task list; finding 3.
2. Specs against the diff: findings 1 and 2. The other requirements agree with the production diff as read.
3. IDs: ok. RH5124-001 to -007, RH5125-001 to -005, FMT-BREAK-107 are added at their sorted positions; no ledger line is removed.
4. Code owners: ok. Architecture project: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`. Both specs have their index row.
5. User documentation: ok. Both rule pages have the footer, no formatter mention, and no corner case; the run of the analyzer tests filtered to `RuleDocumentation`, `RH5124`, `RH5125`, and `RH5107Comma` passed 392 of 392.
6. Open questions: ok. Questions 1 to 8 and 10 have recorded answers; question 9 is decided by SHARED-COMMENT-012, whose text gives the recorded output. The one open question outside the issues is under *Follow-up candidates* in `00-lead.md`.
7. Coverage: ok. Every new active requirement has a tagged test; the architecture result is quoted under 4. The lane is the widest.
8. Tags: ok. The added test methods carry the requirements the `Tests` tables of `05-test-implementer.md` list (the added cost tests carry none and are listed against a failure class only); every requirement named under the spec author's *Examples for the tests* is tagged on an added or newly tagged test.
9. Left behind: ok. `sdd/work/` holds this run's folder only.

Also run: `scripts/format.sh` on the change doc's `C.cs` and on a field, a region, and a multi-line-comment input gives the locations and reasons the change doc states; `scripts/apply-fix.sh RH5125` gives the lambda-offset output it shows; `scripts/apply-fix.sh RH3202` offers no fix on its attribute example.
