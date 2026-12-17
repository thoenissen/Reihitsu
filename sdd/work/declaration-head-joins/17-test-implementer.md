Role: test implementer
Commit: 2c88b6f
Verdict: #2117: tests written; #2118: nothing to do

Repair round 2, auditor finding 1 (`16-auditor.md`), decisions 21–22 and the maintainer's answer to escalation 10 (row 22, `00-lead.md`, *Maintainer answers*): a comment, a directive, or disabled text inside a `ref` type that is no declaration's type is declared unsupported, widening FMT-UNSUP-024. The first prompt named a guard to restore. That is an intended fix, so I set it aside. The answer then superseded it. A first pass of this handover (d716460) wrote "kept as written" tests with `main`'s output as expected values. This pass replaces those tests with refusal tests, written at the level of `UnsupportedDeclarationTypeCommentTests`. Production code is unchanged between 377b508 and 2c88b6f.

## thoenissen/Reihitsu#2117

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UnsupportedRefTypeCommentTests.SpecExampleTriviaInsideARefTypeThatIsNoDeclarationsTypeIsUnsupported` | FMT-UNSUP-024 | `AssertUnsupportedFor` (input unchanged, reason, span of `// c1`, LF and CRLF) | fail |
| `…EveryCommentAndDirectiveInAGapOfARefTypeIsUnsupportedInEveryPosition`, 336 cases | FMT-UNSUP-024 | `AssertUnsupportedFor` | fail, all |
| `…DocumentationCommentInARefTypeIsUnsupportedInEveryDocumentationMode`, 84 cases | FMT-UNSUP-024; FC-040 | `AssertUnsupportedFor` with documentation mode | fail, all |
| `…ConditionalGroupInARefTypeIsUnsupportedInEveryBuild`, 28 cases | FMT-UNSUP-024 | `AssertUnsupportedFor` with and without `X` | fail, all |
| `…RefTypeWithoutTriviaIsSupportedInEveryPosition`, 14 cases | FMT-UNSUP-024 | `AssertSupported` (not refused, second pass stable): `ref readonly int` on one line, and `ref⏎int` | pass |
| `…CommentInFrontOfOrBehindTheRefTypeIsSupported`, 4 cases | FMT-UNSUP-024 | `AssertSupported` | pass |
| `…RefTypeIsCheckedWhereverItStands`, 3 cases: inside the type the `ref` type holds, a `ref` type nested in a type argument, a lambda in a field's initializer | FMT-UNSUP-024; FC-039 | `AssertUnsupportedFor` | fail, all |
| `…RefTypeInDisabledTextIsNotChecked`, X not defined / X defined | FMT-UNSUP-024 | `AssertSupported` / `AssertUnsupportedFor` | pass / fail |
| `…FormatDocumentAsyncRefusesTheShape` | FMT-UNSUP-024 | `FormatDocumentAsync`: unchanged and reported | fail |
| `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | FMT-UNSUP-024 | `FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`; the method beside it is formatted | fail |
| `…NodeThatHoldsOnlyAPartOfTheRefTypeDoesNotHoldTheShape` | FMT-UNSUP-003, FMT-UNSUP-024 | `FindUnsupportedSyntax` on the `RefTypeSyntax` and on its parent (refused), and on the type behind `ref` (not refused); `FormatNode` on that part | fail |
| `…FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-024; FC-043 | `FindUnsupportedSyntax` on `SyntaxFactory.ParseExpression` nodes: `typeof`, cast, and invocation with a type argument, each with and without the comment | fail |
| `…OutputOfTheFormatterIsNotUnsupported`, 4 cases | FMT-UNSUP-005, FMT-UNSUP-024; FC-038 | two `FormatSyntaxTree` passes, LF and CRLF | pass |
| `CliDeclarationKeywordAndDesignationCommentEndToEndTests.TriviaInsideARefTypeOutsideADeclarationIsReportedAsUnsupported`, 2 cases: a using alias `// c` at 1,15, and a `typeof` `#if X` with disabled text at 6,1 | FMT-UNSUP-024 | `Program.Main`: exit code 2, the reason line, file unchanged | fail (exit 0) |
| `RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyTriviaInsideARefTypeInTheFormattedExpressionWithholdsFix`, 3 cases (end-of-line `//`, `#if` with disabled text, one-line `/* */`), each LF and CRLF | SHARED-FIX-010, FMT-UNSUP-024 | `VerifyNoCodeFixIsOffered` (CS1073 and RH5302 marked) | fail (fix offered) |
| `DeclarationKeywordJoinTests.KeywordsOfARefTypeOutsideADeclarationsTypeJoinTheTokenBehindThem` (moved from the deleted file) | FMT-BREAK-066 | `AssertRuleResult` | pass |

The class axes in `EveryCommentAndDirectiveInAGapOfARefTypeIsUnsupportedInEveryPosition`:

- **Positions (14), from the auditor's measured list:** using alias, global using alias, type argument, `typeof`, `default`, `sizeof`, cast, `as`, `stackalloc`, a tuple element of an array creation, a nameless `catch`, a base type, a constraint, and `typeof` in an attribute.
- **Gaps (3):** behind `ref`, between `ref` and `readonly`, and behind `readonly`.
- **Trivia (8):** a one-line `/* */`, an end-of-line `/* */`, an own-line `/* */`, an end-of-line `//`, an own-line `//`, `#pragma`, `#if` with disabled text, and an empty `#if`.

Before running the tests, a throwaway probe test (since deleted) checked every generated input. Each one parses with no syntax error and holds a `RefTypeSyntax`, so a failing case can only fail because the shape is not refused. On 2c88b6f, every refusal case fails because the input is formatted (changed) or not reported. Every supported-side case passes.

**Tests that depend on the spec, to recheck once the spec author's pass lands:**

- **Reason text.** Every refusal test asserts `RefTypeCommentReason`. It is a constant in `UnsupportedRefTypeCommentTests` that is set to FMT-UNSUP-024's existing `DeclarationTypeCommentReason`. The CLI test has its own constant, `RefTypeReason` (same text). If the spec sets a new reason, change those two constants.
- **Scope beyond the gaps behind the keywords.** `RefTypeIsCheckedWhereverItStands` ("inside the type the ref type holds": `typeof(ref List<int /* c */>)`) follows the spec author's uncommitted draft ("unless it is a `ref` or `scoped` type or part of one").
- **The node that owns the shape.** `NodeThatHoldsOnlyAPartOfTheRefTypeDoesNotHoldTheShape` follows the same draft: the `ref` type holds the shape, and a part of it does not.
- **The spec example.** `SpecExampleTriviaInsideARefTypeThatIsNoDeclarationsTypeIsUnsupported` copies the draft's FMT-UNSUP-024 example and its reported location.
- **Report order.** In each position no other FMT-UNSUP reason was expected to win: no `=`, cast `)`, or comma stands next to the gap. If the spec orders another reason first, the case shows it.

Tests removed or replaced:

- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/RefTypeKeywordGapTriviaTests.cs` is deleted. Its 14 "kept as written" tests and its FMT-BREAK-066 spec-example test asserted the superseded output. Its no-trivia join test moved to `DeclarationKeywordJoinTests`, without the one-line `/* */` row, which is now refused.
- The two RH5302 "fix keeps the comment/directive" tests of d716460 became the withheld-fix test above.

No existing test asserts a ref type outside an owner with trivia as supported. I searched `tests/` with `rg` for `ref /*` and `ref //` next to `typeof`, `<`, `=`, `:`, `(`, and `,`. The only hits are modifiers and declaration types, and those keep their reasons.

### Not covered, and why

- `scoped`: no non-owner position parses a `ScopedTypeSyntax` (the auditor measured this). The owner cases are FMT-UNSUP-024's existing tests.
- `#region` in the gap: inside a member it hits FMT-UNSUP-023, and the order against FMT-UNSUP-024 for a `ref` type is the spec author's to state. Not asserted.
- Fix All: the fix is withheld, so there is nothing to apply.
- Other code fixes than RH5302: SHARED-FIX-010 is decided by `FindUnsupportedSyntax` on the formatted node, which `FindUnsupportedSyntaxAnswersForABuiltNode` and the node-level tests cover. RH5302 is the representative fix.
- Failure classes:
  - FC-004, FC-005, FC-019 to FC-021: the trivia axis.
  - FC-003: the supported-side tests.
  - FC-016 and FC-027: the position axis and the nested cases.
  - FC-028 and FC-041: the entry-point and partial-node tests.
  - FC-038: the closure test.
  - FC-040: documentation modes.
  - FC-042: a guard that serves only this shape would be the implementer's to delete. These tests pin the refusal, not a guard.
  - The rest (rename, literal, ordering, cost) do not reach a precheck refusal.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedRefTypeCommentTests|FullyQualifiedName~DeclarationKeywordJoinTests"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliDeclarationKeywordAndDesignationCommentEndToEndTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests"
scripts/test.sh --project architecture
```

Results on 2c88b6f (Release):

| Run | Passed | Failed | Failing tests |
|---|---|---|---|
| Formatter | 35 | 457 | exactly the refusal cases |
| CLI class | 6 | 2 | the new test |
| RH5302 class | 52 | 3 | the new test, both line endings in each case |
| Architecture | 302 | 0 | — |

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

Nothing to do: the auditor's verdict for #2118 is pass, and finding 1 and the answer concern #2117 alone.

## Whole run

Files:

- new `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedRefTypeCommentTests.cs`
- deleted `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/RefTypeKeywordGapTriviaTests.cs`
- changed `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationKeywordJoinTests.cs`, `tests/Reihitsu.Cli.Test/EndToEnd/CliDeclarationKeywordAndDesignationCommentEndToEndTests.cs`, and `tests/Reihitsu.Analyzer.Test/Formatting/RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs`

All are formatted with `scripts/format.sh`. The spec author's uncommitted `sdd/` edits were not staged.
