Role: test implementer
Commit: d1810a8b6b (code at 0aabc44 on `main`; no source changed since)
Verdict: tests written

103 cases are red, 11 are green. The issue's reported input is red for `{`, the extern alias `;`, and the file-scoped namespace `;`, in the formatter and in the RH7207 fix. No production code is touched. The prompt carried no intended fix or cause.

## Tests

Formatter: `tests/Reihitsu.Formatter.Test/Regression/UsingDirectives/UsingDirectiveCommentLineStartTests.cs`, helper `AssertRuleResult(input, expected)` (LF and CRLF, second pass, stability of each phase alone, FMT-PIPE-021 round trip of each phase). 56 red, 4 green.

| Test (cases) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentStartsItsLineBehindAnOpeningBrace` (4) | FMT-USING-013, FMT-USING-008; FC-021 | `AssertRuleResult` | red |
| `CommentStartsItsLineBehindAFileScopedNamespace` (4) | FMT-USING-013 | same | red |
| `CommentStartsItsLineBehindAnExternAlias` (4) | FMT-USING-013 | same | red |
| `CommentStartsItsLineBehindAnExternAliasInsideANamespace` | FMT-USING-013 | same | red |
| `CommentStartsItsLineBehindAHeaderOnTheLineOfTheFirstDirective` (8) | FMT-USING-013, FMT-USING-009 | same | red |
| `CommentStartsItsLineBehindAHeaderBelowANullableDirective` | FMT-USING-013, FMT-USING-012; FC-005 | same | red |
| `CommentStartsItsLineBehindACommentThatTrailsASemicolon` (6) | FMT-USING-013 | same | red |
| `CommentStartsItsLineBehindACommentThatTrailsAnOpeningBrace` (5, one with a blank line) | FMT-USING-013 | same | red |
| `OneBlankLineStaysAboveTheCommentBehindAHeader` (3) | FMT-USING-013; FC-003 | same | red |
| `NoBlankLineStaysBelowAnOpeningBrace` | FMT-USING-013 | same | red |
| `BlankLineStaysBelowAHeaderOnTheLineBelowAnOpeningBrace` | FMT-USING-013; FC-003 | same | red |
| `CommentThatEndsOnTheDirectivesLineStartsItBehindAnOpeningBrace` (4) | FMT-USING-013 | same | red |
| `CommentThatEndsOnTheDirectivesLineStartsItBehindASemicolonOrAHeader` (10) | FMT-USING-013 | same | red |
| `BlankLineStaysAboveACommentThatEndsOnTheDirectivesLine` (2) | FMT-USING-013 | same | red |
| `SeveralCommentsKeepTheirLinesBehindAnOpeningBrace` | FMT-USING-013, FMT-USING-008 | same | red |
| `CommentStartsItsLineInNestedNamespaces` | FMT-USING-013; FC-027 | same | red |
| `CommentBehindTheDirectiveInFrontTrailsThatDirective` | FMT-USING-013; FC-003 | same | green |
| `DirectiveWithoutACommentStaysBehindTheHeader` | FMT-USING-013; FC-003 | same | green |
| `CommentBehindTheOpeningBraceThatEndsItsLineStays` | FMT-USING-013; FC-003 | same | green |
| `CommentBelowTheHeadersBlankLineMovesWithTheFirstDirective` | FMT-USING-009, FMT-USING-013 | same | green |

Code fix: `tests/Reihitsu.Analyzer.Test/Formatting/RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCommentLineStartTests.cs`, base `BatchCodeFixTestsBase`. The private helper `VerifyUnderBothLineEndings` runs `Verify` and compares the raw result of one `ApplyCodeFixAsync`, under LF and CRLF. 47 red, 7 green.

| Test (cases) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixStartsTheLineOfTheCommentBehindAnOpeningBrace` (4) | FMT-USING-013, FMT-USING-011, RH7207-004; FC-007, FC-013 | `VerifyUnderBothLineEndings`, `AssertFormattingChangesNothing` | red |
| `FixStartsTheLineOfTheCommentBehindASemicolon` (8) | FMT-USING-013, RH7207-004 | `VerifyUnderBothLineEndings` | red |
| `FixLeavesNoWhitespaceBehindTheTokenInFrontOfTheBlock` (3) | FMT-USING-013, FMT-PIPE-030, FMT-CLEAN-010 | same | red |
| `FixLeavesNoWhitespaceBehindAnOpeningBrace` (3) | FMT-USING-013, FMT-PIPE-030, FMT-CLEAN-010 | same | red |
| `FixPlacesTheDirectiveOfTheBracesLineInTheColumnOfTheComment` (columns 0, 2, 8) | FMT-USING-011; FC-003 | same | red |
| `FixPlacesTheDirectiveThatSharedTheLineOfTheMovedOneInTheColumnOfTheComment` | FMT-USING-011, SHARED-USING-010 | same | red |
| `FixPlacesSeveralDirectivesOfTheBracesLineInTheColumnOfTheComment` (four directives) | FMT-USING-011, SHARED-USING-010; FC-003 | same | red |
| `FixPlacesTheDirectiveOfAFileScopedNamespacesLineInTheColumnOfTheComment` | FMT-USING-011 | same | red |
| `FixPlacesTheDirectiveOfAnExternAliasLineInTheColumnOfTheComment` | FMT-USING-011 | same | red |
| `FixTakesTheColumnOfTheFirstOfSeveralComments` | FMT-USING-011, FMT-USING-013 | same | red |
| `FixKeepsOneBlankLineAboveTheCommentBehindASemicolon` (5) | FMT-USING-013, FMT-PIPE-030 | same | red |
| `FixKeepsNoBlankLineAboveTheCommentBelowAnOpeningBrace` (2) | FMT-USING-013 | same | red |
| `FixIsOfferedForACommentThatEndsOnTheDirectivesLineBehindAnOpeningBrace` (5) | FMT-USING-013, RH7207-004 | same | red |
| `FixIsOfferedForACommentThatEndsOnTheDirectivesLineBehindASemicolon` (6) | FMT-USING-013, RH7207-004 | same | red |
| `FixesOfNestedNamespacesChangeOnlyTheirOwnBlock` (LF, CRLF) | FMT-USING-013, FMT-PIPE-030; FC-008, FC-030 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `FixAllCorrectsEveryDiagnostic` (inherited, `GetFixAllScenario`) | FC-008 | `FixAllScenario` | red |
| `CommentOnTheLineOfTheFirstDirectiveWithholdsTheFix` (4) | SHARED-FIX-017; FC-009 | `VerifyNoCodeFixIsOffered` | green |
| `FixKeepsADirectiveWithoutACommentBehindTheOpeningBrace` | FMT-USING-011, FMT-USING-013; FC-003 | `VerifyUnderBothLineEndings` | green |
| `FixKeepsADirectiveThatStaysFirstBehindTheOpeningBrace` | FMT-USING-013; FC-003 | same | green |
| The seventh green case is the other test inherited from the base class | - | - | green |

Checked:

- Every red case fails on its missing line break, blank line, column, or missing fix, read from the failure messages, with one group that fails elsewhere. For `//` and `/* */` directly behind a `{` or a `;`, the formatter tests fail in the FMT-PIPE-021 round-trip check: the output of `UsingDirectiveOrderingPhase` puts the comment on the token's line, where the reparsed text gives it to that token. The formatter's end result for these kinds behind a `;` already matches, as `04` says, so these cases are red for the phase, not for the final text.
- Every expected formatter output is unchanged by the formatter on this head, and passes the same phase checks (all 60 cases, run on a temporary copy). RH7207 reports none of the expected fix outputs (same way, 48 cases; the Fix All scenario was not part of that check). Expected values come from the specs, not from changed code.
- Existing outputs: a search of all test projects for a first directive that shares its line with the text in front and a comment-led directive below it found no test that asserts a changed output. None was changed. All other RH7207 tests and all other tests with `UsingDirective` in their name pass.
- `scripts/test.sh --project architecture`: 368 passed, so FMT-USING-013 is covered.

## Scenarios (bug fix)

Not a bug-fix run; the reported inputs are the first three formatter tests and the first two fix tests.

## Not covered, and why

- RH7201 to RH7206 fixes: static proof. `rg -n "UsingDirectiveCodeFixUtilities\." src` gives two callers, `UsingDirectiveOrderingCodeFixProviderBase` (RH7201 to RH7206) and the RH7207 provider, both calling `OrganizeScopeUsingsAsync`, the only caller of `OrganizeUsingDirectivesInDocumentAsync`. No tag for RH7201-004 to RH7206-004 is added; the existing tests hold them.
- A tab between the token and the directive: no fix is offered in a file with such a tab (SHARED-FIX-015), and the formatter replaces tabs first.
- `#pragma` or `#if` between the directives: not reordered, pinned by the SHARED-USING-009 tests (`PragmaDirectiveSkipsReordering`, `ConditionalDirectiveSkipsReordering`, and the RH7207 tests without a code fix).
- A header behind `#region`: the same FMT-USING-012 path as the `#nullable` test, by requirement; not run.
- `/// w` behind the first directive with `/// v` below it: one comment that trails it, pinned by `FixKeepsTheLinesOfOneCommentBehindADirectiveTogether`; not repeated behind a `{`.
- `{ /// t` with the directive on the next line: pinned by `FixWritesNoBlankLineBelowANamespaceBrace`.
- A blank line, or the columns, where the first directive starts its own line: left out of the specs (decision 11 and the register candidates).
- FMT-BREAK-064: the change only adds a pointer; its own tests stay.
- FC-006, FC-022 to FC-026, FC-028, FC-029, FC-036, FC-038 to FC-046: no token, name, literal, declared shape, node-level entry point, type, or cost path changes.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UsingDirectiveCommentLineStartTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~CommentLineStartTests"
```

The timing log also holds runs on temporary copies of the two files (the fixpoint check above) and one failed build of such a copy.

## Open questions

_None._

## Follow-up candidates

_None._
