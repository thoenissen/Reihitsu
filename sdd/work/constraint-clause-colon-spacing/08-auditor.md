Role: auditor
Commit: 31e8c1cb9a4a1bd8231bc5b5b6468e07d0040c94
Verdict: findings

## Scope
Full audit, first of the run. Head `31e8c1cb9a4a1bd8231bc5b5b6468e07d0040c94`, base `origin/main` `bbc7731bd7876b3b1576a17854f0cdbb229ba3f2` (confirmed with `git ls-remote`, merged into the head). The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

Run in a throwaway worktree, since removed: a probe test over 14 RH6028 and 4 RH6021 inputs, most of them incomplete code ("probe" below), `scripts/apply-fix.sh` for RH6028 and RH6021, and `scripts/format.sh` twice.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `CommentSafeSpanReplacementCodeFixProviderBase.TryGetAdjacentGapSpacing`, `RH6028…Analyzer.OnSyntaxNode`; the side is decided in `AdjacentTokenSpacingUtilities.IsSpacedBehind` | FC-007, FC-003 | – | PR-introduced | The colon is the last token of the file and no line break follows it, as while a clause is typed at the end of a file. The side behind the colon has no token, but counts as a missing space. The fix writes trailing whitespace, which RH5602 reports; the RH5602 fix deletes it, and RH6028 is reported again. Details below. | Refuse the class: withhold the fix when no token follows the reported token (`GetNextToken` gives `default`), a cheap check in `TryGetAdjacentGapSpacing`, with a test and a sentence in RH6028-004. Not reporting the side at all is the alternative, and that is an output question. |

Finding 1, input without a final line break:

```csharp
class C<T> where T :
```

RH6028 is reported on the colon, and its fix gives `class C<T> where T : ` with a space at the end of the file, where RH5602 is reported.

Members of the class, run with the probe unless stated otherwise:

| End of the file behind the colon | Result |
|---|---|
| `where T:` | fails: the fix writes `where T : `, then RH5602 |
| `where T :` | fails: the same; the absent space behind the colon is the only reason for the report |
| `where T :` and two or more spaces | fails: one trailing space remains. Derived; run for RH6021 as `class D :` and two spaces |
| `where T : ` with one space | holds for RH6028, not reported; RH5602 reports its own space |
| `where T :` and a line break | holds, not reported |
| `where T:` and a line break with further code | holds, the fix gives `where T :` |
| `where T:/* c` | holds, no fix offered |
| colon missing (`where T`, `where`) | holds, not reported |
| a token behind the colon, also where the constraint is missing (`where T:{}`, `where T: where U:class`) | holds |

Nothing decides the output. RH6028-001 speaks of "the gap between it and the token on that side", RH6028-002 lists one space, a line break, and a comment, and the page says "where the neighbouring code is on the same line"; answer 4A covers a missing constraint with code behind it. Caller: the analyzer and the code fix in an IDE. Medium, not high: the code does not compile yet, no user code is damaged, and the RH6028 fix on its own converges.

`main` has the same behavior for RH6021 (`class D:`, `class D :`, `class D { D() :`; run on this tree, whose edit there is the same). Both fixes now run through the helper this diff adds, so the check there covers both.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a side of the colon reported (`RH6028…Analyzer.OnSyntaxNode`) | the whitespace run next to the colon on its line, the line break to the neighboring token, a comment at the end of the run | `TryGetAdjacentGapSpacing` and RH6021 call the same `DetermineLineBreakTolerantSpacing`; the formatter's `SingleSpaceSpacingRule` (FMT-SPACE-009) | the same call; formatter output raised no RH6028 | holds, except the end of the file (finding 1) |
| Colon not written (`token.IsMissing`) | the colon token only | the fix needs none, it runs only for a reported colon | agrees with RH6028-002 and answer 4A; `where T::X` and `where T : : class` are not reported | holds |
| Comment or directive in the rewritten gap (`guardSpan` in `TryGetAdjacentGapSpacing`) | the reported gaps and the colon; for a one-sided edit, RH6021's guard did not hold the colon before | `SpanContainsCommentOrDirective` counts trivia that overlap the span, not trivia that only touch it | the colon adds no trivia. Run with the colon in column 0 directly behind `#pragma`, `#endif`, `///`, and (RH6021) `//`: fix offered, only the other side changed, RH6021 and RH6028, LF and CRLF | holds |
| Comment on the changed line (SHARED-FIX-017), tab in the file (SHARED-FIX-015) | `ReihitsuCodeFixProviderBase`, unchanged | – | compares lines of the result, so RH6021's wider replaced span changes nothing | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a side counts as spaced | `AdjacentTokenSpacingUtilities.IsSpacedInFront` and `IsSpacedBehind`; read by RH6005, RH6021, RH6026, RH6028, and the fixes | one owner |
| The edit that writes one space on the reported sides | `CommentSafeSpanReplacementCodeFixProviderBase.TryGetAdjacentGapSpacing`; RH6021's copy is removed. RH6005 and RH6026 edit one fixed side; `OperatorSpacingCodeFixProviderBase` follows SHARED-OPSPACE | one owner; the others decide something else |
| The gap the formatter writes | `SingleSpaceSpacingRule.IsSpacedColonToken` | unchanged |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleColonsOfEveryDeclaration…`, `…OfAUnionAndAnExtensionBlock…`, `SpecExampleTheFixPutsOneSpaceOnEachReportedSide` | one report per colon, one space per reported side, nothing else changed | a missing or second diagnostic, any other text, a second Fix All pass | `VerifyFixAllInOneIterationWithEndOfLine`: exact text, LF and CRLF | adequate |
| `ColonInFrontOfFurtherConstraintsIsReportedAndFixed` | the kind of constraint does not matter | no report or other text | `Verify` | adequate |
| `AGapOtherThanOneSpaceIsReportedAndBecomesOneSpace` | every whitespace width and character, both sides | no report or other text | `VerifyCodeFixWithEndOfLine`: exact text | adequate |
| `ATabAnywhereInAGap…`, `SpecExampleATabWithholds…` | a tab is reported and withholds the fix until it is replaced | an offered fix | `VerifyNoCodeFixIsOffered` | adequate |
| `SpecExampleOneSpaceALineBreakOrAComment…`, `ColonsOfOtherConstructs…`, `WhitespaceInFrontOfALineBreak…` | silence | any RH6028 | `Verify` | adequate |
| `AColonThatIsNotWrittenIsNotReported` | no report at a missing colon | any RH6028; the test implementer saw it fail without the check | `Verify`, compiler diagnostics off | adequate |
| `SpecExampleAWrittenColonWithoutAConstraint…`, `AWrittenColonWithoutATypeParameter…` | a written colon is reported in incomplete code | no report or other text | `Verify`, compiler diagnostics off | adequate for what they assert; the end of the file is missing (finding 1) |
| `SpecExampleACommentOrDirectiveOnAnotherLine…`, `TriviaInFrontOfAColon…`, `TriviaOnALaterLine…`, `AClauseInDisabledTextIsKept` | trivia of the other side is kept, the fix is offered | changed trivia or no fix | exact text, LF and CRLF | adequate |
| `SpecExampleACommentOnTheLineOfTheColon…`, `ACommentAnywhereOnTheLine…` | reported, no fix | an offered fix | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `GetFixAllScenario`, `FixesOfBothRulesSpaceABaseListColonAndConstraintColonsOnOneLine` | several colons on one line, each fixed by its own rule | a wrong colon changed | `BatchCodeFixTestsBase`, `VerifyFixes` | adequate |
| `VerifyFormatterWritesOneSpaceForEveryReportedGap` | formatter output raises no RH6028 | a remaining diagnostic or an unstable second pass | `VerifyFormatter`: two passes, LF and CRLF | adequate |
| RH6028 rows in `SpacingNextToCommentsTests` and `RuleSeverityTests` | SHARED-SPACING-001 and -002; severity warning | as the other rows | existing helpers | adequate |

Check 10: every expected value follows from answers 1A to 4A or a requirement; the rule page matches answer 3A. Check 9: no edit outside the scope. Check 11: no special case in the fix. Check 1: every requirement and the issue's goals are met or dropped with an answer, except as finding 1 states.

## Failure classes dismissed
- FC-001, FC-002, FC-005, FC-044 — see *Guard scope*; the guards read trivia and model nothing.
- FC-004, FC-019, FC-020, FC-021 — only a whitespace run without trivia of another kind is replaced. Every cell of *Trivia in a gap* holds on both sides, by the tests and the column-0 run.
- FC-015, FC-016 — see *Policy ownership*. *Parents of the handled node*: the rule registers the clause, so every owner is covered.
- FC-006, FC-018, FC-022, FC-024, FC-025, FC-029, FC-036, FC-045 — no token is changed, renamed, or converted, and no type is read.
- FC-008, FC-023, FC-026, FC-027 — `@class` and several colons on one line are tested; the replaced spans of two colons never overlap, because a token stands between them (`where T:where U:{}` run).
- FC-009 — the fix is offered only for an unspaced side, so it always changes text.
- FC-010, FC-011, FC-012, FC-028 — no formatter change.
- FC-013, FC-014 — FMT-SPACE-009 owns the gap; formatting twice was stable and raised no RH6028.
- FC-030 — only the gaps are written.
- FC-031 — the summaries describe the new code; RH6021's outdated inline comment is removed.
- FC-017 — see *Assertion adequacy*. FC-032 — the test results postdate the last compiled change of the run; the merge afterwards was built by the lead. FC-033, FC-034 — no reproduction. FC-035 — the expected values come from the spec and the answers. FC-037 — no text-only claim.
- FC-038 to FC-043 — no shape is declared and no precheck is changed.
- FC-046 — one node, constant work; token navigation goes by position.
- The matrices for removed tokens, documentation-comment ownership, built tokens, picking an element, converted types, anchor tokens, ordering fixes, and tab width do not apply.

## Architecture findings
_None._

## Hints
- In a wrapped clause whose later constraints align to the first one (`where T:class,` / `new()` below `class`), the fix moves the first constraint and leaves the later lines, so they are off by the added spaces until the formatter runs. No analyzer reports that column, and answer 1A says that the fix changes only the spaces, so it is decided. The PR can name it under `Review notes`.

## Follow-up candidates
- RH6021 at the end of the file, the pre-existing case of finding 1, only when the repair does not go through the shared helper: for `class D :` without a final line break, the fix writes trailing whitespace that RH5602 reports. It damages no code; `no corpus hit`, because the input does not compile. Caller: the code fix in an IDE.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
