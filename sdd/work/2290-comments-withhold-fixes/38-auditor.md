Role: auditor
Commit: 87f0aa392cd4c930d98281a6e87488eadbea57b0
Verdict: pass, text cleanup

The prompt carried no suspected cause, intended fix, or hoped-for verdict.

## Scope

Repair delta against 5fbd7d9: `tests/Reihitsu.Analyzer.Test/Base/CommentOnChangedLineCheckCostTests.cs` only, no production code and no spec. Base `origin/main` da0ea35, confirmed with `git ls-remote` and merged. The diff is what `37-test-implementer.md` describes.

Reads only, as the prompt asks: no build and no test was run. Every measured number below is taken from `37`, not repeated. I traced the inputs, the measuring helper, and the check, and compared the numbers with each other.

Earlier findings: 1 to 6 stay `closed` (`31`, `33`, `36`); the delta touches none of them. Finding 3, the one these tests guard, is still guarded (*Assertion adequacy*). The failure in `34` is repaired in its cause, not by raising the bound.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | low | summaries of `RegisteringARenameGrowsLinearlyWithTheChangedLines` and `RenameBaseCount`; second sentence of the class summary | FC-017, FC-046 | – | PR-introduced | The class says that its tests show a check that looks up each line from the start of the document. The rename test does not: `37` measured that form at 3.9 to 9.1, below the bound of 16, because the rename costs far more than the check. Only the handover says so, and it is deleted before the PR is published | Say it in the summary of the test: it bounds the registration as a whole, such as a rename applied once per use; the Fix All test bounds the check over many changed lines |
| 8 | low | summary of `CreateAttributeListInputAsync` | FC-031 | – | PR-introduced | It still says "a document of a class with the given number of fields"; the fields now stand in classes of `GroupSize` | "a document with the given number of fields with two attributes in one list" |

Both are confined to documentation comments of a test class and cannot reach compiled behavior, diagnostics, or rule metadata. Finding 7 needs no other test: a registration and a joint Fix All both decide through `ChangesCommentLineAsync` and `ReportedCommentLineUtilities.ChangesBlock`, and the Fix All test fails on the lookup form over a wide changed range (27.8 and 36.0). The weakness existed at the old base of 250 too. `19` called the class adequate for one registration, which did not hold for this form: by `37`, no test of the class failed on it before this repair.

## Guard scope

_N/A — the delta changes no predicate, guard, or exemption._

## Policy ownership

_N/A — the delta changes no policy; the bound and `LinearCostVerifier` are unchanged._

## Assertion adequacy

Helper of all four: `LinearCostVerifier`, bound 16, LF and CRLF, smallest of at least 3 rounds. A linear cost gives about 8. "Highest" is the highest ratio of 20 runs, 10 of them with three cores busy.

| Test | Invariant | Falsifying observation | Highest | Regression form | Verdict |
|---|---|---|---|---|---|
| Joint Fix All | Decision 20: the joint fix is applied once when it changes no line of a reported comment; every list is corrected | each diagnostic compared, or a line looked up from the start | 12.9 | 24.1 to 29.5; 27.8 and 36.0 | adequate |
| Registering | the fix is offered, and the check is linear in the comments | a line looked up from the start | 7.6 | 40.9 and 60.3 | adequate, new with this repair |
| Withholding | the fix is withheld, and the check is linear | the same | 9.2 | 47.0 and 47.6 | adequate, new with this repair |
| Rename | the rename is offered, and registering it is linear in the uses | a rename applied once per use | 10.0 | lookup form passes | adequate for the registration as a whole, not for the check (finding 7) |

**What decision 20 needs.** The new input still takes the path of decision 20: every comment stands on a line the fix leaves as it is, so the joint result is returned at once. The old comment stood above the first change, where `ChangesBlock` returns before it compares a block. Now a comment stands below every changed line, so the comparison itself is measured too. The exact expected text is still asserted in every sample.

**Bounding the siblings.** This hides no cost of the change. `ChangesBlock` works on lines and does not see classes or blocks. The growth that is taken out comes from `GetPreviousToken` and `ReplaceNodes` in `TargetAttributeListShapeCodeFixProviderBase`, which this run did not make grow: `origin/main` shows it too. All sizes are multiples of 25, so every group is full in both sizes.

**The distance to the bound is argued from evidence.**

- The cause fits the failure: 22 to 61 microseconds per list from 200 to 1600 lists gives a ratio of 22, and `origin/main` with 24 to 48 gives 16. The failing run had 16.7.
- The check alone stays at 0.6 to 0.8 microseconds per list up to 12800 lists, so the production code is linear.
- The Fix All has the smallest margin: 12.9 under load against 16, and 9.7 idle. A run above 16 after three rounds still gets two more, which can only lower each measured time.

## Failure classes dismissed

- FC-046 for production code — none changed; the size row of its matrix is judged above.
- FC-016, FC-033 to FC-035 — the expected text and action counts are unchanged in kind and follow from SHARED-FIX-017.
- FC-037 — no text-only claim is made.
- All others — the delta holds no production code, spec, or script.

Check 8: no `TODO`, no tracker number; the other changed summaries match the code. Checks 9 and 11: nothing found. Check 10: no visible output is changed.

## Architecture findings

_None._

## Hints

- No regression form was measured under CRLF, because a failure ends the test at LF. The registering test reaches only 1.6 there, so the CRLF half may be less sensitive. The check does the same work per line under both endings, so the LF half guards it.
- The margins come from one machine with four cores; the CI runner was not measured.

## Follow-up candidates

_None beyond the one in `37`, which names the register itself._
