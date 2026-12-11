Role: test implementer
Commit: 29f33dfa0f1cb49a09f8500cd1e8f2a2970c5c77
Verdict: tests written

Follow-up pass for decision 6 of `00-lead.md`: tests for the clarified RH3103-005 (a17210f). My prompt carried no intended fix, suspected cause, or hoped-for verdict. All new tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3103UseShorthandForNullableTypesTriviaTests.cs`. Their expected values come from the RH3103-005 text and its new example, and from RH3103-004 for the other side. The file now also imports `Microsoft.CodeAnalysis.Testing` for `MarkupMode`.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentBehindTheTypeIsReportedWithoutACodeFix` (LF, CRLF): the new RH3103-005 example as written, `_a` with the name on the line of the type, `_b` with the name on the next line | RH3103-005 | `VerifyNoCodeFixIsOffered` + `ConvertEndOfLine` | fail (fix offered) |
| `EachCommentBehindTheTypeIsReportedWithoutACodeFix`, rows: block comment with the name on the same line; touching block comment (`Nullable<int>/* c */_n`); block comment with the name on the next line. Each LF/CRLF (6 rows) | RH3103-005; FC-003 (the side that refuses) | `VerifyNoCodeFixIsOffered` | fail (fix offered) |
| same test, row: `//` comment with the name on the next line, LF/CRLF (2 rows) | RH3103-005 | `VerifyNoCodeFixIsOffered` | pass (already withheld by the single-line clause; pins it) |
| `FixKeepsACommentInFrontOfTheClosingBracketOfATypeThatEndsItsLine` (LF, CRLF): `Nullable<int /* b */>` with the name on the next line, fixed to `int /* b */?` with the name kept on its line | RH3103-004, RH3103-005; FC-003 (the side that keeps the fix) | `VerifyCodeFixWithEndOfLine` | pass |
| `FixAllLeavesATypeWithACommentBehindItAndFixesTheOthers` (LF, CRLF): three fields, the middle one has `/* c */` behind its type; Fix All in one iteration fixes `_a` and `_c` and leaves `_b` as written, still reported (`MarkupMode.Allow` on the fixed state) | RH3103-005; FC-008 | `Verify` with `NumberOfFixAllIterations = 1` | fail |

Run on 29f33df: 39 of 101 RH3103 tests fail. That is the 29 reproductions from `02-test-implementer.md` plus the 10 new failures:
- 8 `VerifyNoCodeFixIsOffered` rows. Each fails on `Assert.IsEmpty(actions)`: a fix is offered.
- 2 Fix All rows. Each fails on `_b`, where `private Nullable<int> /* c */` is expected but `private int /* c */? /* c */` is produced. This is the duplication from the earlier finding.

All 4 other new rows pass. No failure is a compile error or a markup problem.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `/* c */` behind the type, name on the same line or the next line | LF, CRLF | code fix | reproduced | fix offered (and it duplicates the comment); expected: no fix offered, diagnostic kept |
| Same, among fixable types | LF, CRLF | Fix All | reproduced | `int /* c */? /* c */`; expected: left as written |
| `//` behind the type | LF, CRLF | code fix | holds | — |
| `/* b */` in front of `>`, the type ends its line | LF, CRLF | code fix | holds | — |

## Not covered, and why

- **Positions other than a field (return type, parameter, local, `typeof`, `as`).** Every position passes through one gate:
  - `rg -n "CanApplyCodeFix\(" src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs` finds a single call site, line 216, in `RegisterCodeFixesAsync`.
  - The gate takes only the reported `TypeSyntax`.
  - RH3103-005 states the boundary by trivia, not by position.
  - So one position tests it.
- **The other side, same line (`Nullable</* a */ int /* b */> _c`).** Pinned by `RH3103UseShorthandForNullableTypesAnalyzerTests.FixWritesTheShorthandAndKeepsTheCommentsAroundTheTypeArgument`.
- **Whitespace-only trailing trivia behind the type, and own-line comments in the next token's leading trivia** (the other side of "trailing trivia of `>`"). These are pinned by the existing trivia tests:
  - `FixWritesOneSpaceBetweenTheShorthandAndTheNameOnItsLine`;
  - the "Off-depth block comment line" and "Off-depth documentation comment line" rows of `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten`. These hold a comment on its own line between the type and the name, and the fix stays offered. They fail today only on the elastic-trivia re-lay.
- **A `/** */` behind the type on its line.** Not tested. It is a rare form of the block-comment rows, and I did not check whether Roslyn lexes it as a comment in trailing trivia.
- **Leading trivia of the type.** Decision 7 dropped it, and the spec leaves it unstated (`03-spec-author.md`).
- **FC-007.** Covered: the withheld diagnostic is verified as still reported, and the Fix All test re-analyzes the result.
- **Other failure classes.** None can reach a withhold condition beyond those named: there is no rename, no layout written by the condition, and no unsupported shape declared.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypesTriviaTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypes"
```

## Follow-up candidates

_None._
