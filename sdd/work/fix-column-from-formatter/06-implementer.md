Role: implementer
Commit: 193f331
Verdict: tests pass

The prompt carried no intended fix or hoped-for verdict beyond naming decisions 6, 7 and 9 of `00-lead.md`, which are recorded decisions and were followed as such.

Step 1: the focused run of the handed-over tests on 97165b5 (Debug) gave `Failed: 55, Passed: 346`, as `05-test-implementer.md` states.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | New `GetMovedStatementIndentation(SourceText, StatementSyntax)`, the one owner of the column. It takes the leading whitespace, as written, of the line of the block's `{` or of the first token of the section's first label, plus four spaces. A statement in neither gets no indentation. `TryInsertBlankLineBefore` became `InsertBlankLineBefore` (returns the root) and uses it. Deleted: `CanInsertBlankLineBefore`, `TryGetIndentation`, `TryGetListIndentation`, `GetPrecedingSiblingStatement`. The class summary names SHARED-STMT-007, and `StartsLineBehindComments` (now used only by `TryGetMemberColumn`) no longer cites SHARED-STMT-004 | SHARED-STMT-007, SHARED-STMT-004, SHARED-AFTERBRACE-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementShouldBePrecededByABlankLineCodeFixProviderBase.cs` | Registration no longer withholds for lack of a column. Fix All is `DocumentOrderFixAllProvider.Create(_analyzer)` instead of `BatchFixer`. The constructor takes the analyzer | SHARED-STMT-004, SHARED-STMT-007, SHARED-FIX-002 (decision 9) |
| 20 subclasses `RH5001`–`RH5010`, `RH5012`–`RH5019`, `RH5021`, `RH5029` `…CodeFixProvider.cs` | Pass `new RH50xx…Analyzer()` to the base (one line each) | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider.cs` | `GetIndentation` deleted; the fix calls the shared owner. Fix All is document order. The `HasEditableLeadingGap` summary now gives the RH5103-005 reason | RH5103-003, RH5103-005, SHARED-STMT-007, SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5011BreakStatementsShouldBeFollowedByABlankLineCodeFixProvider.cs` | A statement of a block or section moved off the `break` line takes the shared owner's column. Code that starts no such statement (a following `case`/`default` label) keeps the `break` line's indentation as before; see *Disputed tests or scope*. Fix All is document order | RH5011-005, SHARED-STMT-007, SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider.cs` | `CanRegisterCodeFix` keeps only the interpolation guard (RH3208-004). The moved-statement withholding is gone and its remark is rewritten. The apply step calls `InsertBlankLineBefore`. Unused `using Microsoft.CodeAnalysis.CSharp` removed | SHARED-AFTERBRACE-002, SHARED-STMT-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5030BlankLineAfterClosingBraceCodeFixProvider.cs` | Calls `InsertBlankLineBefore`. It never moves a statement, because RH5030-003 withholds that case, so its output is unchanged | SHARED-AFTERBRACE-001 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Deleted `IsWithinSwitchSectionLabelRegion` and `ComputeAnchorDerivedIndentation`, which no longer have callers (decision 7) | — |
| `tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs` | Deleted the six `IsWithinSwitchSectionLabelRegion…` tests, which test only the deleted helper. No other test was touched | — |

The Fix All switch covers the statement base, RH5103 and RH5011. The column of each reads a line an earlier fix of the same application can move, so `BatchFixer` would break SHARED-FIX-002. RH5011 has no Fix All test for it. Derived: `case 1: break; switch (b) { case 2: break; a++; }` on one line, where the first fix moves the inner `switch` line. RH3208 already used `DocumentOrderFixAllProvider`, and RH5030 moves nothing.

Every method whose body changed had its summary and comments re-read and rewritten (FC-031).

## Policy owners

- `rg -n "ComputeAnchorDerivedIndentation|IsWithinSwitchSectionLabelRegion|HasAnchorScopeAncestor|ComputeStatementIndentLevel|CanInsertBlankLineBefore|TryInsertBlankLineBefore" src tests` before the change found 3 owners of the moved-statement column:
  - `BlankLineCodeFixUtilities.TryGetIndentation`/`TryGetListIndentation`
  - `RH5103…CodeFixProvider.GetIndentation`
  - `RH5011…CodeFixProvider.ApplyCodeFixAsync` (`break` line whitespace)
- `rg -n "GetMovedStatementIndentation|ComputeAnchorDerivedIndentation|ComputeStatementIndentLevel\(" src` after the change: `BlankLineCodeFixUtilities.GetMovedStatementIndentation` is the only owner. Its callers are `InsertBlankLineBefore` (statement base, RH3208, RH5030), RH5103 and RH5011. `ComputeStatementIndentLevel` has no production caller left.
- `rg -n "GetLeadingWhitespace\(" src/Reihitsu.Analyzer.CodeFixes`: the other hits belong to other policies:
  - attribute placement and shape
  - RH8303 documentation header
  - RH5402 brace line
  - trailing comma
  - `TryGetMemberColumn`
  - the RH5011 label fallback described above

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 27 files changed, 105 insertions(+), 352 deletions(-). No new type. One new member on the internal `BlankLineCodeFixUtilities`: `GetMovedStatementIndentation`, plus the rename `TryInsertBlankLineBefore` → `InsertBlankLineBefore`. Two public members of `Reihitsu.Core.SyntaxIndentationUtilities` were removed.

## Deleted special cases

_N/A._ No shape is declared unsupported. For the record, the deleted refusal machinery is:
- the initializer and anonymous-object refusal (`CanInsertBlankLineBefore` and the two registration guards that call it);
- `TryGetListIndentation` with its label-continuation fallback;
- `ComputeAnchorDerivedIndentation`;
- `IsWithinSwitchSectionLabelRegion`.

## Tests run

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Formatting.RH5002I|FullyQualifiedName~Formatting.RH5010|FullyQualifiedName~Formatting.RH5011|FullyQualifiedName~Formatting.RH5029|FullyQualifiedName~Formatting.RH5103|FullyQualifiedName~Formatting.RH3208"
```
- before: `Failed: 55, Passed: 346, Total: 401`
- after: `Passed! - Failed: 0, Passed: 401, Total: 401`

```shell
scripts/build.sh --configuration Debug
```
`0 Error(s)`, no warning lines.

```shell
scripts/test.sh --configuration Debug --project analyzer
```
`Passed! - Failed: 0, Passed: 15776, Total: 15776`

```shell
scripts/test.sh --configuration Debug --project core
```
`Passed! - Failed: 0, Passed: 1007, Total: 1007`

```shell
scripts/test.sh --configuration Debug --project architecture
```
`Passed! - Failed: 0, Passed: 295, Total: 295`

`scripts/format.sh --force <changed files>`: `Formatted 0 of 28 file(s).`

## Disputed tests or scope

- **Test deletion.** I deleted the six `SyntaxIndentationUtilitiesTests.IsWithinSwitchSectionLabelRegion…` tests in `Reihitsu.Core.Test` together with the helper they test (decision 7; `05-test-implementer.md`, *Not covered*, expected it). No assertion of a remaining test changed.
- **Scope growth (Fix All).** Decision 9 requires document-order Fix All. That changed the provider of 22 code fixes:
  - the statement base, which covers 20 rules;
  - RH5103;
  - RH5011.

  It also changed the statement base's constructor signature, with one line in each of 20 subclasses. That is more files than the handovers named, but no new logic. RH5011's switch is derived from the same reasoning and has no own Fix All test.
- **RH5011, a label moved off the `break` line** (`case 0: break; default: break;` on one line). RH5011-005 and SHARED-STMT-007 speak only of a moved *statement*, and the fix also moves a following `case`/`default` label. I kept today's output there (the `break` line's indentation). That keeps a separate column rule for labels that no spec states. The lead decides whether the spec author states it or it becomes a follow-up. No RH5011 test applies the fix to such a line: `rg "break; (case|default)"` over the RH5011 tests finds only the RH5011-009 interpolation tests.

## Architecture findings

_None._ The three owners of the moved-statement column (see *Policy owners*) are now one: `BlankLineCodeFixUtilities.GetMovedStatementIndentation`. No component predicts a formatter phase.

## Follow-up candidates

- `SyntaxIndentationUtilities.ComputeStatementIndentLevel` (`src/Reihitsu.Core/SyntaxIndentationUtilities.cs`) now has no production caller. It is a pass-through to `ComputeIndentLevel` covered by two Core tests, so I kept it. Its deletion, with those tests, is a small cleanup. The private `IsIndentingAncestor` summary still says the code fixes in `Reihitsu.Analyzer.CodeFixes` read the column from text when `HasAnchorScopeAncestor` holds. That is still true of the attribute-placement fix, but no longer of the statement fixes.
- The label case under *Disputed tests or scope*, if the lead does not take it into the run.
