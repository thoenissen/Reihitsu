Role: test implementer
Commit: d66bcf8
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-SPACE-033's examples and conditions, the change doc's visible-output sections, and unchanged requirements (FC-035); none were taken from a patched build. Every new or changed test below that is marked "fails" fails on the head only on the gap behind `case` (checked on the assertion diff of each test, and for the full-document tests also with `scripts/format.sh` on extracted inputs diffed against the expected output).

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/Spacing/CaseKeywordSpacingTests.cs` (`AssertRuleResult` runs LF and CRLF, a second pass, and the phase stability check):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleEveryTokenBehindCaseGetsOneSpace` | FMT-SPACE-033 (main example) | `AssertRuleResult` | fails: `case"x":` kept, `case>9:` gives `case> 9:` |
| `SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` | FMT-SPACE-033 (comment example); FC-019, FC-021 | `AssertRuleResult` | fails: `case/*a*/"x":` kept tight |
| `RelationalOperatorsBehindCaseGetOneSpaceOnBothSides` (`<`, `<=`, `>=` with `and <`) | FMT-SPACE-033; FC-003 | `AssertRuleResult` | fails: `case< 5:` |
| `PrefixOperatorsCastsAndPatternsBehindCaseGetOneSpace` (`+10`, `(int)11L`, `!true`, `(1, 2)`, `[]`, `[_, ..]`) | FMT-SPACE-033 | `AssertRuleResult` | fails |
| `OtherLiteralFormsBehindCaseGetOneSpace` (`'\''`, `$@"a"`, `@$"b"`, `$"""c"""`) | FMT-SPACE-033; FC-022 | `AssertRuleResult` | fails |
| `TokensBehindGotoCaseGetOneSpace` (`goto case(@"a")`, `goto case@"x"`, `goto case'c'`) | FMT-SPACE-033; FC-016 | `AssertRuleResult` | fails |
| `BraceOfAPropertyPatternBehindCaseGetsOneSpace` (`case{ }:`) | FMT-SPACE-033 | `AssertRuleResult` | passes (FMT-SPACE-009 already decides) |
| `RunOfWhitespaceBehindCaseBecomesOneSpace` (double space before `null`, `int n`, `"x"`, `(1)`, `>9`, `-2`, `goto case  (1)`) | FMT-SPACE-033 | `AssertRuleResult` | passes (FMT-SPACE-002 collapse today) |
| `SpacedCaseAndDefaultLabelsStayUnchanged` (spaced labels, guard, `default:`, `goto default;`) | FMT-SPACE-033 (stable side; `default` side) | `AssertRuleResult(input)` | passes |
| `LineBreakBehindCaseIsKeptWithTheTriviaInTheGap` (5 rows: `// e` end-of-line comment, `/*f*/` before the break, `/*g*/"w"` behind it, `#pragma`, `#if DEBUG`/`#else`/`#endif` with disabled text) | FMT-SPACE-033 (line side); FC-019, FC-021 | `AssertLineBreakIsKept` | passes |
| `LinesAlignedToTheTokenBehindCaseFollowTheSpace` (change doc's column-shift example: raw strings behind a label and `goto case`, wrapped `and`, multi-line parenthesized pattern) | FMT-SPACE-033; FC-017, FC-022, FC-027 | `AssertRuleResult` | fails: columns of today's "Before" |
| `CaseInsideALambdaALocalFunctionAndANestedSwitchGetsOneSpace` | FMT-SPACE-033; *Parents* matrix, FC-016 | `AssertRuleResult` | fails |
| `FormatNodeOnADetachedNodeWritesTheSpace` (rows: `CaseSwitchLabel`, `CasePatternSwitchLabel`, `GotoCaseStatement`, LF and CRLF) | FMT-SPACE-033; FC-028 | `ReihitsuFormatter.FormatNode` | fails: `case"x":`, `case> 9:`, `goto case"x";` |

Changed existing tests:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HorizontalSpacingRequirementTests.OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel` — expected `case(1) or (2):` → `case (1) or (2):`; summary no longer says the gap behind `case` keeps what it has (FC-031); tag FMT-SPACE-033 added | FMT-SPACE-010, FMT-SPACE-033 | `AssertRuleResult` | fails |
| `VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap` — boundary moved from `case@"y":` to `case string t when@"y" == t:` (lead decision 2); `case @"y"` is now covered by the FMT-SPACE-033 main example | FMT-SPACE-031 | `AssertRuleResult(input)` | passes |

Code fix, `tests/Reihitsu.Analyzer.Test/Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixWritesTheSpaceBehindCaseInTheLambdaBody` (LF and CRLF; the change doc's RH5205 example) | FMT-SPACE-033 | `VerifyCodeFixWithEndOfLine` (one pass + `ApplyCodeFixAsync`) | fails: fix writes `case"x":` |

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

- `case@N.K.V`, `goto case@K.V`, `case var@t:` (skeptic row 8): pinned by `VerbatimIdentifierKeywordSpacingTests` (spec example, the `goto` test, the designation test); no new test.
- `case/** d */"x":` (skeptic row 14): the `/** */` form in the gap is moved onto its own line today (open class of thoenissen/Reihitsu#1077); lead says not to assert it in this run. A `/** */` cell of *Trivia in a gap* is therefore not covered.
- Directive on the same line as `case`: impossible, a directive always occupies its own line; covered by the line-break rows.
- Fix All: RH5205 Fix All is already pinned by `GetFixAllScenario`; the space adds no new co-occurrence behavior. No fix builds a `case` node (skeptic: `rg "CaseSwitchLabel\(|CasePatternSwitchLabel\(|GotoCaseStatement|SyntaxKind.CaseKeyword" src`), so FC-006 does not apply.
- Removed-token, documentation-comment ownership, elastic-trivia, picking-by-position matrices: no token is removed, no declaration moves, no node is built, no element is picked (skeptic).
- FC-013 (analyzer conflicts): skeptic ran every spacing/layout rule on the spaced output, no diagnostics; no analyzer test needed.
- Tab in the gap: tabs are replaced before spacing (FMT-TAB-001); a run of whitespace is covered by `RunOfWhitespaceBehindCaseBecomesOneSpace`.
- Whole-repository stability: `FormatterSelfHostingTests` in CI.
- Existing tests with a tight `case`: `rg '\bcase[("\x27$@\[{~!+\-<>]'` over `tests` (non-bin/obj) finds only the two tests changed above and `RH3001NotOperatorShouldNotBeUsedAnalyzerTests` (`case{|RH3001:!|}true:`, `goto case{|RH3001:!|}true;`), which are analyzer-only tests whose fix is withheld; no formatter runs there, left unchanged. No non-`.cs` fixture holds a tight `case`.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~CaseKeywordSpacingTests|FullyQualifiedName~VerbatimIdentifierKeywordSpacingTests|FullyQualifiedName~OneSpaceAroundACombinatorInASwitchArmAndInACaseLabel"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests"
scripts/test.sh --project architecture
```

On d66bcf8 plus these tests: formatter filter 12 failed / 44 passed (every failure on the gap behind `case`); analyzer filter 2 failed (the new test, LF and CRLF) / 24 passed; architecture 282 passed (FMT-SPACE-033 now covered).

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
