Role: spec checker
Commit: 6521e50
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I checked the whole diff against `origin/main` (c9a7d5d; the branch is not behind it), with attention to what changed since fcb5679: FMT-SPACE-030 (answers 16A, 17B, decisions 18, 19), the FMT-BREAK-015 postfix exception (decision 16), the RH5419 sentence (decision 17), the `QueryKeywordSpacingRule` owner line, the production rule, and the new tests.

Architecture run: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.

## thoenissen/Reihitsu#1927

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
- 1 ok: the change doc stays Accepted. Decisions 16 and 17 are entries 16 and 17 under `Decisions`; entry 17 records the standing-instruction decision on a comment between clauses.
- 2 ok: FMT-SPACE-030's rule (`QueryKeywordSpacingRule`: FMT-BREAK-048's gaps via `JoinedGapUtilities.IsQueryKeywordGap`, plus the keyword that starts a later clause; the first `from` excluded) matches its text and the order registered last in `SpacingPolicy`. FMT-BREAK-048 and FMT-SPACE-002 carry the matching clarifications. The requirement has the normative sentence, `Why:`, and three example pairs.
- 3 ok: FMT-SPACE-030 sits after FMT-SPACE-029 in `requirement-ids.txt`; no ID reused or removed.
- 4 ok: `QueryKeywordSpacingRule` exists and is listed in `horizontal-spacing.md` and `sdd/specs/README.md`, after `ForEachInSpacingRule`. `JoinedGapUtilities` stays owned by the line-break spec only.
- 5 ok: no rule page is affected (no documentation under `documentation/` shows a glued query keyword, and the diff touches none). The RH5403 `Code fixes` rows match the new tests.
- 6 ok: Q16 and Q17 are answered (answers 5 and 6); decisions 18 and 19 are under *Decisions taken* with the standing instruction (answer 7). The `/** */` comment case is under *Follow-up candidates* (item 9). No question is in the spec or only in the PR.
- 7 ok: every new active requirement is covered (`EveryRequirementOfAnEnforcedSpecIsCovered` passes in the 282).
- 8 ok: every added test method in `QueryKeywordSpacingTests`, the two RH5403 tests, and `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` carries the tags the test implementer's table lists; the tags on the existing `RangeWrappedBeforeRangeOperatorIsJoinedWithoutSpace` (FMT-BREAK-015) are named in the table too. Both FMT-SPACE-030 examples named under `Examples for the tests` (and the third) are tagged.
- 9 ok for this run: no other `sdd/work/` directory in the branch; the lead deletes this one before publishing.

Observation (not a finding): decision 19 (a postfix operator in front of a clause keyword, `arr[0]++ where`) is stated in FMT-SPACE-030's text and examples but not named in the change doc's entry 17; it follows from 17B, so no output differs from what the doc says.

## thoenissen/Reihitsu#1905

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
- 1–9 ok: nothing changed for this issue since fcb5679 beyond the RH5419 sentence of decision 17, which the change doc's `Code fixes` states and RH5419-004 covers (the tests `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` / `…AndItsDot` exist).

## thoenissen/Reihitsu#1875

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
- 1–9 ok: the FMT-BREAK-015 text names postfix wraps as owned by FMT-BREAK-016 to FMT-BREAK-020, matching the code (`main`'s output kept); `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` is tagged FMT-BREAK-015.

## thoenissen/Reihitsu#1876

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
- 1–9 ok: nothing changed for this issue since fcb5679.
