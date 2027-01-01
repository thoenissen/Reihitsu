Role: auditor
Commit: 7fd761d0c630e106637737dc53a372857fc22cec
Verdict: findings

No finding concerns production code, a spec, a rule page, or a visible output. Both findings are low and sit in the two new analyzer test classes. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `git diff origin/main...HEAD`. Head 7fd761d0c630e106637737dc53a372857fc22cec; base a185460b8fbb9b8406ef9f31f0cea0034bf71edc, confirmed with `git ls-remote` before and after the audit and merged into the head. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change` confirms the lane.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzerTests.cs`, lines 354, 358, 1598, 1602 | naming (check 7) | – | PR-introduced (#1739) | Four display names say "behind the name", taken over from the RH5124 tests. The gap under test is the one between the first argument and the comma (`Foo(1{gap},`), so the comment stands behind the argument. A failing case would point at the wrong place. Not reported as `pass, text cleanup`, because the names are string literals in compiled test code. | "behind the argument" in the four names |
| 2 | low | `VerifyIsCleanAsync<TOther>` in `RH5124…AnalyzerTests.cs` (line 2278) and `RH5125…AnalyzerTests.cs` (line 1694) | FC-015 | – | PR-introduced (both issues) | The run adds the same private helper twice. The two bodies agree today; nothing keeps them so. | One helper in the shared test base, or keep both and record them in the deferred register as a cleanup |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5124 reports | Trailing trivia of the token in front, leading trivia of the `(` (`AreSeparatedByEndOfLine`), for the owners of `OpensArgumentList` | `AttachedPartLineStartRewriter.CanJoin`: same predicate, same gap, same owners; `PrecheckPhase`: same gap, any trivia | Yes. Every reported gap is joined by the formatter or refused | ok |
| RH5124 fix withheld in front of the `(` | End of the token in front to start of the `(` (`SpanContainsCommentOrDirective`) | The precheck's gap of FMT-UNSUP-014 | Yes | ok |
| RH5124 fix withheld inside the list, outside a chain | `MayLayOutAroundArguments`: trivia around every direct child of the list, without the trailing trivia of the `)` | The same method for RH5118 and RH5125; moved from RH5118 without a change of meaning | Yes | ok |
| RH5124 lays out the chain | `FindChainNodeWithLinks`: parent of the list is a chain node or an object creation, and the outermost node has a link | `FluentChain.Create` / `GetOutermostChainNode`; RH5115 and RH5116 reach no object creation through it | Yes | ok |
| Base class accepts a token | `IsAttachedPartGap` instead of `StartsAttachedPart` | The three analyzers report only tokens both accept, plus the attribute's `(` | Yes; the additional `[` behind `?` is never reported | ok |
| RH5125 reports | Trailing trivia of the argument's last token, leading trivia of the comma | FMT-BREAK-012's comma move and FMT-UNSUP-009 | Yes | ok |
| RH5125 fix withheld | `MayLayOutAroundArguments`, once per list | As above | Yes | ok |
| Precheck refuses an attribute's gap | `IsAttachedPartGap`, token by token, skipped where the token in front lies outside the node | The join, which skips the same gap | Yes | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `(` opens an argument list | `AttachedPartGapUtilities.OpensArgumentList`; `TightTokenUtilities.OpensListOfTypeOrDeclaration` names the attribute's `(` for FMT-SPACE-043 (spaces on one line, unchanged) | one owner per decision |
| Who joins an attribute's gap | `AttachedPartLineStartRewriter`; `ListElementInteriorJoinRewriter.IsOwnedGap` now leaves it alone | one owner |
| Which chain an attached part belongs to | `FluentChainCodeFixHelper.FindChainNodeWithLinks`, moved, no copy left | one owner |
| Which trivia in a list withholds a fix around its arguments | `ConstructPartsCodeFixUtilities.MayLayOutAroundArguments`, moved, no copy left | one owner |
| Later lines of an argument that moves | The layout-only mode; the RH5124 fix only places the first argument so that the mode moves it | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5124 and RH5125 report tests, every owner, other constructs, syntax error | Exact set and place of diagnostics | A missing, extra, or misplaced mark | `Verify`, LF and CRLF | ok |
| Gap tests (15 kinds, 6 documentation comments in 3 modes, 10 on the other side) | Reported without a fix, or not reported | An offered fix, a changed report | `VerifyNoCodeFixIsOffered`, `VerifyInEveryDocumentationMode` | ok; names: finding 1 |
| Fix tests, both rules | Exact text after one Fix All iteration | Any other character, a second iteration | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | ok |
| Brace in the statement's column and one column left of it | FMT-PIPE-035's boundary | Code formatted or kept on the wrong side | as above | ok |
| `FixAllKeepsTheListsWhoseFixIsWithheld`, both | Withheld lists stay as written | A changed withheld list | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | ok |
| `FixLeavesNothingForTheOtherArgumentListRules`, both | No other list rule reports the result | A diagnostic of a named rule | `VerifyIsCleanAsync` | ok; copies: finding 2 |
| Formatter parity tests, both | Formatter output is clean of the rule | A diagnostic in the output | `VerifyFormatter` | ok |
| `AttributeArgumentListLineStartTests` | The join for every owner, stable output | Another text, a changed second pass | `AssertRuleResult` | ok |
| `UnsupportedAttributeArgumentListCommentTests` | Refusal, reason, and location; the other side; every entry point; output never refused | Another reason or span, a changed refused input | `AssertUnsupportedFor`, `AssertSupported`, two passes | ok |
| RH3202, RH3203, RH3208, RH5201, CLI row, RH5107, `OpeningBracketSpacingTests`, `UnsupportedAttachedPartCommentTests` | The outputs of 10A and RH5107-003 | An offered fix, another message or text | exact | ok |
| Cost tests, both | Linear growth with arguments, lists, commas, and nesting | A ratio above the bound | `LinearCostVerifier`, `AnalysisCostVerifier` | ok |

Check 10: every changed expected value follows from a recorded answer (1A, 2B, 3A to 7A, 8A, 10A), from SHARED-COMMENT-012, or from FMT-BREAK-099, FMT-BREAK-100, and FMT-PIPE-035. The two rule pages say nothing beyond 1A, 3A, 4A, and 6A.

## What was run

Fixtures of my own in a temporary directory outside the repository, now deleted:

- `scripts/apply-fix.sh RH5124` and `RH5125`, LF and CRLF, on seven fixture files with about 100 reported lists and commas: every owner; `for` header, tuple, index, switch arm, `else if`, label, embedded statement, query, initializer, interpolation, raw interpolated string, several declarators, top-level statements, cast and prefix operator in front of an object creation, chains in a base call, an index, and a base type. In the files without a comment, every diagnostic was corrected; no result failed to compile and no line ending drifted. Where two lists kept their diagnostic, a comment of their own withheld the fix.
- `scripts/apply-fix.sh --diagnostics-only` with RH5101, RH5102, RH5118, RH5201, RH5202, RH5203, RH5124, and RH5125 on two of the results: reports only for code the fixture had misplaced outside the corrected lists.
- `scripts/format.sh` on `origin/main` and on the head over about 35 attributes with a wrapped parenthesis, LF and CRLF: identical output, unchanged by a second pass. The move of the join to another rewriter changes no output there.

## Failure classes dismissed

Traced or run without a finding: FC-001 to FC-005, FC-007 to FC-009, FC-010, FC-012 to FC-016, FC-017, FC-019 to FC-022, FC-026 to FC-028, FC-030, FC-031, FC-038, FC-039, FC-041 to FC-043, FC-046. The matrices *Trivia in a gap*, *Parents of the handled node*, *Picking the last element*, and *Cost on the analyzer path* hold in every cell a caller reaches.

Cannot reach the change:

- FC-006, *Tokens that touch* — no token is built, and a name and a `(` never read as one token.
- FC-011 — no loop until stable is added.
- FC-018, FC-023, FC-024, FC-025, FC-036, FC-045 — no name, type, or member kind decides anything.
- FC-029 — no paired key and value layout.
- FC-032 — production code did not change after the cleaner's runs. Its CLI and cost runs came before its last edit, which moved test data of the analyzer and formatter tests into properties; those two projects ran again after it.
- FC-033, FC-034 — no bug reproduction; the tests use the shapes of the issues.
- FC-035 — the test handover derives every value from the specs, which agree with the recorded answers.
- FC-037 — no change is claimed to be text only.
- FC-040 — retired.
- FC-044 — no guard models a computed result.
- The documentation-comment, ordering, tab, and anchor-token matrices — the change moves no declaration, replaces no tab, and computes no column in two places.

## Architecture findings

_None._

## Hints

- Line 15 of `AttachedPartLineStartRewriter.cs` is a 194-character comment line, because the new half sentence was inserted without rewrapping. The file had two lines above 150 characters before.

## Follow-up candidates

None beyond the register entry `00-lead.md` already holds.
