Role: test implementer
Commit: d597c41
Verdict: #2023: tests written; #2025: nothing to do

Repair round 1, for audit finding #1 of `10-auditor.md` (decision 14 of `00-lead.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Expected values come from the unchanged requirements the finding cites: FMT-BREAK-001 (the line break goes in front of the moved token, so a comment that trailed the previous token stays on its line), FMT-BREAK-003 (a comment behind an opening brace stays on its line), FMT-BREAK-021 (the closing brace starts its own line), and FMT-INDENT-023 (elements one level deeper than the brace, the closing brace under it). For the trailing-comma cells, the comma handling comes from today's non-assigned counterparts: an object initializer keeps its trailing comma, and a collection initializer loses it (FMT-STRUCT). No production code was touched or patched (FC-035).

## thoenissen/Reihitsu#2023

### Tests

Every formatter test uses `AssertRuleResult(input, expected, parseOptions)`, which checks the first pass, a second pass, and phase stability under LF and CRLF. "Docs modes" means a `DataRow` per `DocumentationMode` (`Parse`, `Diagnose`, `None`, FC-040).

The formatter tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AssignedInitializerBraceJoinTests.cs`, new region *Comments in front of the closing brace*. They use a new helper, `CreateEntryFixture`, which declares `Map` and `Headers` without changing the fixture the existing tests use, and `CreateParseOptions`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AssignedInitializerBraceJoinTests.DocumentationCommentBehindTheMemberOfAMemberSettingInitializerStaysOnItsLine` (`Inner = { X = 1 /** d */ }` on one line, and with the brace below `=`); docs modes | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose: `X = 1` ⏎ blank ⏎ `/** d */ }`; pass on None |
| `…DocumentationCommentBehindTheTrailingCommaOfAMemberSettingInitializerStaysBehindIt` (`X = 1, /** d */ }`); docs modes | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose: `X = 1,` ⏎ blank ⏎ `/** d */ }`; pass on None |
| `…DocumentationCommentInsideAnEmptyInitializerStaysBehindItsOpeningBrace` (`Items = { /** d */ }` gives `Items = { /** d */` ⏎ `}`); docs modes | FMT-BREAK-003, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose: `Items = {` ⏎ `/** d */ }`; pass on None |
| `…DocumentationCommentBehindTheEntryOfADictionaryInitializerStaysOnItsLine` (`Headers = { ["a"] = "b" /** d */ }`); docs modes | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose: the comment leaves its line; pass on None |
| `…DocumentationCommentBehindTheMemberOfAnInitializerAssignedToAnIndexStaysOnItsLine` (`Map = { [0] = { X = 1 /** d */ } }`); docs modes | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-027, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose: the comment leaves its line; pass on None |
| `…DocumentationCommentBehindTheElementOfACollectionInitializerStaysOnItsLine` (`Items = { 1 /** d */ }`, and `Items = { 1, /** d */ }`, whose comma is removed); docs modes | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021, FC-040 | `AssertRuleResult` | fail on Parse and Diagnose (also on `origin/main`, per the audit): the comment leaves its line; pass on None |
| `…BlockAndEndOfLineCommentBehindTheMemberOfAMemberSettingInitializerStayOnItsLine` (`/* c */` and `// c`, the members that hold) | FMT-BREAK-001, FMT-BREAK-021, FMT-INDENT-023; FC-021 | `AssertRuleResult` | pass |
| `…DocumentationCommentInFrontOfTheClosingBraceOfACreationsInitializerStaysOnItsLine` (the paths that are not assigned: `new D { X = 1 /** d */ }`, with a trailing comma, empty; `new List<int>` with the same three; a `Dictionary` with an index entry); docs modes | FMT-BREAK-001, FMT-BREAK-003, FMT-BREAK-021; FC-021, FC-040 | `AssertRuleResult` | pass (the counterpart the assigned branch must match) |

The code-fix test is in `tests/Reihitsu.Analyzer.Test/Formatting/RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzerTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5301…AnalyzerTests.VerifyFixKeepsADocumentationCommentInFrontOfTheClosingBraceOfAMemberSettingInitializerOnTheMemberLine` (`new D⏎{⏎Inner = { X = 1 /** d */ }⏎}`, the auditor's code-fix input), `DataRow` `\n` and `\r\n` | RH5301-004, FMT-BREAK-001, FMT-BREAK-021; FC-021, FC-028 | `VerifyCodeFixWithEndOfLine` | fail on LF and CRLF: the fixed text has `X = 1` ⏎ blank ⏎ `/** d */ }` |

Every failure was read. Each fails only on the finding's own difference: the line break lands in front of the `/** d */` comment rather than in front of `}`, a blank line is put above the comment, and `}` stays behind the comment. No other line differs. Formatter: 12 failed of 38 in the class (6 tests × Parse and Diagnose), and the 26 that pass include every earlier test of the class. Analyzer: both line endings of the new test fail.

### Scenarios (repair)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Member setting, one line and brace below `=` | LF, CRLF | formatter | fails (Parse, Diagnose) | `X = 1`⏎⏎`/** d */ }` vs `X = 1 /** d */`⏎`}` |
| Member setting, trailing comma | LF, CRLF | formatter | fails (Parse, Diagnose) | `X = 1,`⏎⏎`/** d */ }` vs `X = 1, /** d */`⏎`}` |
| Empty | LF, CRLF | formatter | fails (Parse, Diagnose) | `Items = {`⏎`/** d */ }` vs `Items = { /** d */`⏎`}` |
| Dictionary entry | LF, CRLF | formatter | fails (Parse, Diagnose) | as for member setting |
| Index target, nested | LF, CRLF | formatter | fails (Parse, Diagnose) | as for member setting |
| Collection, with and without trailing comma | LF, CRLF | formatter | fails (Parse, Diagnose) | `1`⏎⏎`/** d */ }` vs `1 /** d */`⏎`}` |
| All of the above | LF, CRLF | formatter, `DocumentationMode.None` | holds | — |
| `/* c */`, `// c` | LF, CRLF | formatter | holds | — |
| Non-assigned creations | LF, CRLF | formatter, docs modes | holds | — |
| RH5301 fix | LF, CRLF | code fix | fails | as for member setting |

### Not covered, and why

- **A comment that starts the line of `}`** (`X = 1⏎/* c */ }`, audit hint 3): not written. Head and `main` agree on it, and the audit could not establish which requirement decides it. It is a follow-up candidate in `00-lead.md` (decision 15), so no expected value is decided.
- **Fix All and convergence of the RH5301 fix on this shape:** the shape adds no diagnostic of its own. RH5301's existing `GetFixAllScenario` covers Fix All. `VerifyCodeFixWithEndOfLine` runs `Verify`, which re-analyzes the fixed text, and so covers one-pass convergence.
- **Other fixes that format an enclosing node** (RH5303, RH5304, RH5111): they reach the same `FormatNodeInDocumentAsync` path as RH5301. The closing-brace step sits in `LineBreakInitializerRewriter.VisitInitializerExpression`, which every one of them runs. One code-fix test on the auditor's named surface stands for them. RH5111's fix is withheld anyway for an assignment that holds a comment (RH5111-005).
- **The counterpart analyzer surface:** no rule reports the comment placement. RH5301 does not report the misplaced output, because it is stable on a second pass. The formatter tests pin the output directly.
- **Matrices:** *Trivia in a gap* (the gap in front of `}`) is now covered for `/** */`, `/* */`, and `//`, in every documentation mode. Comments that lead the line of `}` are covered by the existing `CommentInFrontOfTheClosingBraceOfAMemberSettingInitializerFollowsTheJoinedBrace` test. A directive in front of `}` is unchanged by the finding and not in its class. The other matrices are dismissed as in `06-test-implementer.md`.

## thoenissen/Reihitsu#2025

Nothing to do: the audit has no finding for this issue.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AssignedInitializerBraceJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixKeepsADocumentationCommentInFrontOfTheClosingBraceOfAMemberSettingInitializerOnTheMemberLine"
```

`scripts/test.sh --project architecture`: 281 passed, so the requirement tags and test names are accepted. `scripts/format.sh` formatted 0 of the 2 changed test files.

## Follow-up candidates

_None_ beyond those already recorded in `00-lead.md`.
