Role: auditor
Commit: 364425d10556299e30196e64c8b7a1e2a03f9a85
Verdict: pass, text cleanup

The prompt named the issue, the slug, the SHAs, and the handovers. It carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

- Repair delta `1542846..364425d` against the audit at `75bb4f0` (`11-auditor.md`). Base `origin/main` `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`.
- State checks:
  - The checkout is `364425d`, and the working tree is clean.
  - `origin/main` is `dc12bb4`, the SHA in the prompt. `git merge-base --is-ancestor` confirms it is merged.
  - The repair diff matches `12-test-implementer.md`, `13-cleaner.md`, and `14-spec-checker.md`. It changes five analyzer test files (RH3208, RH5008, RH5011, RH5029, RH5103) and `sdd/work`. It changes no production file, spec, change doc, or rule page, so the scope did not grow.
- `scripts/lane-check.sh behavior-change`: `confirmed — claimed behavior-change, diff needs behavior-change`.
- The old test names no longer appear anywhere outside `sdd/work`.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Added RH5011 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` (LF, CRLF). Its input is byte-identical to the counterexample of `11-auditor.md`: the outer `while` is in column 8 of `void M(int a)`. That audit measured this input failing under `BatchFixer` with the same helper, and `12-test-implementer.md` reports the same failure with a reverted provider: only `a++;`, at 12 instead of 16. I checked the expected text byte by byte: the inner `while` is in column 12, behind a blank line, and `a++;` is in column 16 behind another. This is SHARED-STMT-007 applied in document order (SHARED-FIX-002). |
| 2 | closed | Every member that `11-auditor.md` listed is reworded: RH5103 186–191, 296, 361, 486–494, 551–557; RH5029 269–276, 334–340, 400, 641–648, 707, 836–842, 851–857; RH5008 441–448; RH3208 2119–2125, 2197–2203, 2267–2273. I checked each new summary against its fixture, and each states the column the fixture asserts. Examples: the label in column 58 gives 62; a sibling-led or comment-led line under the label in column 16 gives 20, not 24; the tab line gives `\t\t\t\t` plus four spaces; for the RH3208 `{` lines in column 8, the result is 12. Three members that the enumeration of #2 did not name still fail. They are reported as #3. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | **RH5029 tests:** `VerifyMovedStatementTakesColumnOfSectionStatementLineStartingWithCommentWhenLabelSpansMultipleLines` (summary 2744–2747, name 2752) and `VerifyMovedStatementTakesNestingColumnWhenLabelSpansMultipleLinesInMethodBody` (summary 2038–2040, name 2044). **RH5103 tests:** `FixIsOfferedInABlockWhoseOpeningBraceIsOnAnEarlierLine` (summary 1607–1608). | FC-031 | #2 | PR-introduced | These unchanged tests stay green, but their text still states a column rule that the run deleted. The first says the moved declaration takes "the column of the line on which another statement of its section starts behind a comment", which was the old anchor-line rule. `05-test-implementer.md` listed this test as stale, but #2 did not name it. The second says "the column of its nesting depth", contrasting a method body with an initializer. That was the deleted depth computation (`ComputeStatementIndentLevel`). The third says the fix "moves the statement into the column of the preceding statement", which was RH5103's deleted rule of copying the preceding line. In each fixture the old rule's column happens to equal SHARED-STMT-007's column: `case 1 when` in column 16 gives 20, and `void N() {` in column 4 gives 8. The assertions hold, but a reader who trusts the summary misjudges the rule. With a misindented preceding statement or label, the stated rule predicts the wrong column. The members that hold are listed under *Hints*. | Reword the three summaries to the rule they now check: one level below the line on which the list opens (SHARED-STMT-007). The comment part is text-only, and renaming the methods is optional. |

**Why `pass, text cleanup`:** #3 is confined to test documentation comments (and optionally to test method names). It cannot reach compiled product behavior, diagnostics, or rule metadata. It repeats the class of #2, so the lead decides it under `findings.md`, *Architecture findings*.

## Guard scope

_N/A — the repair adds or changes no predicate, guard, or exemption; it changes only test files._

## Policy ownership

_N/A — the repair changes no policy owner. `11-auditor.md` records one owner each for the moved-statement column (`BlankLineCodeFixUtilities.GetMovedStatementIndentation`) and for document-order Fix All (`DocumentOrderFixAllProvider`). The repair touches neither, so that evidence is byte-identical._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5011 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` (LF, CRLF) | Fix All in one iteration equals the single fixes applied in document order, when the first fix moves the line on which the second statement's block opens (SHARED-FIX-002, SHARED-STMT-007, RH5011-005) | `a++;` in column 12 (batch fixer) instead of 16, or a foreign line break in an intermediate result | `VerifyFixAllInOneIterationWithEndOfLine`. It runs the Roslyn harness with exact text and one Fix All iteration in the document, the project, and the solution. It also applies each single fix to the raw text, checks the line ending after every step, and compares the result exactly. | adequate |
| The reworded and renamed RH5103, RH5029, RH5008, and RH3208 tests of #2 | Unchanged: each asserted text is byte-identical to before the repair. Only summaries, names, and `[Requirement]` tags changed | — | unchanged (`Verify`, exact text) | adequate. The added `SHARED-STMT-007` and `RH5103-003` tags match what each fixture pins. `14-spec-checker.md` confirms every tag is in `requirement-ids.txt` and the architecture run is green |

## Failure classes dismissed

- **FC-031:** reported as #3. The repair's own summaries are accurate (*Previous findings*, #2).
- **FC-008, FC-017, FC-033:** closed by the new RH5011 test (LF and CRLF, exact helper).
- **Every other class:** the repair changes no compiled production code, no guard, no spec, and no rule page. The evidence of `11-auditor.md` for each class therefore applies unchanged.

## Architecture findings

_None._ #3 repeats the class of #2, but that class is stale wording in test comments. It is not a decision shared between components.

## Hints

- **Members of #3's class that hold:** these summaries describe the output column through a statement that sits at SHARED-STMT-007's column in every fixture, and they state no deleted rule:
  - RH5029 923, 1460, 1549, 1630, 1711, 1794, 1877, 1956 ("the column of break"). I checked each fixture: `break;` is one level below the line on which the label starts.
  - RH5002 817.
  - RH3208 1941 ("the column of the section's statements").
  - RH5029 75 ("not the column of the preceding statement", which states the new rule's contrast).
- `tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs` still tests `ComputeStatementIndentLevel`. That is the follow-up already recorded in `00-lead.md` (decision 12).

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
