Role: test implementer
Commit: 600d37649caccaafb0b3116ec13c528812ad9b24
Verdict: reproduced

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Scope follows `00-lead.md` decisions 1 and 4: RH3103 only, LF and CRLF, single fix and Fix All; no tests for the other candidates.

All new tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3103UseShorthandForNullableTypesTriviaTests.cs`, a new class deriving from `BatchCodeFixTestsBase` (the same base as the existing RH3103 class). Each expected output is the input with only `Nullable<T>` replaced by `T?`, in the input's line ending. These values come from SHARED-FIX-006 and SHARED-FIX-008, not from any patched code.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten`, rows "Name on the next line" LF/CRLF | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-003 (the no-trivia side) | `VerifyCodeFixWithEndOfLine` | pass (boundary: the misindented name alone is kept today) |
| same test, rows indented `#pragma`, indented `#if false` with disabled text, off-depth `//` line, off-depth `/* */` line, off-depth `/** */` line, whitespace-only line; each LF/CRLF (12 rows) | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-004, FC-019, FC-020, FC-021 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesBehindAReturnTypeThatEndsItsLineAsWritten` (LF, CRLF): the skeptic's fixture | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-020 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesBehindAParameterTypeThatEndsItsLineAsWritten` (LF, CRLF) | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-021 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsAConditionalDirectiveBehindALocalTypeThatEndsItsLineAsWritten` (LF, CRLF): `#if DEBUG`/`#else`/`#endif` at column 4 | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-020 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesBehindAPropertyTypeThatEndsItsLineAsWritten` (LF, CRLF) | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-021 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesBehindTheTypeOfAnAsWithAWrappedCoalesceAsWritten`, row "Nothing between" LF/CRLF | SHARED-FIX-006, SHARED-FIX-008; FC-003 | `VerifyCodeFixWithEndOfLine` | pass |
| same test, rows off-depth comment line and indented `#pragma`, LF/CRLF (4 rows) | SHARED-FIX-006, SHARED-FIX-008; FC-030, FC-019 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesBehindATypeInTypeofThatEndsItsLineAsWritten` (LF, CRLF): `)` on a later line | SHARED-FIX-006, SHARED-FIX-008; FC-030 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixKeepsTheLinesInFrontOfAFieldTypeThatStartsItsLineAsWritten` (LF, CRLF): modifier line, then a misindented type line | SHARED-FIX-006, SHARED-FIX-008; matrix *Both sides of a removed token* (leading side) | `VerifyCodeFixWithEndOfLine` | pass |
| `FixAllKeepsTheLinesBehindSeveralTypesThatEndTheirLinesAsWritten` (LF, CRLF): three fields, a column-0 `#pragma`, an off-depth comment and a blank line, an indented `#pragma` | SHARED-FIX-002, SHARED-FIX-006, SHARED-FIX-008; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `FixAllCorrectsEveryDiagnostic` (base class, through `GetFixAllScenario`: two fields whose types end their lines) | FC-008 | `BatchCodeFixTestsBase` | fail |
| `FixWritesOneSpaceBetweenTheShorthandAndTheNameOnItsLine`, gaps of none / one space / two spaces, LF/CRLF (6 rows) | SHARED-FIX-007, SHARED-FIX-008; matrix *Tokens that touch once elastic trivia is removed* | `VerifyCodeFixWithEndOfLine` | pass (pins today's `int? _n`, decision 1) |
| `FixKeepsTheShorthandApartFromATouchingCoalesce` (LF, CRLF): `o as Nullable<int>?? 0` → `o as int? ?? 0` | SHARED-FIX-003, SHARED-FIX-008; FC-006 (two operators that combine into another token, one side built) | `VerifyCodeFixWithEndOfLine` | pass (pins today's output) |

Run on 600d376: 29 failed, 15 passed, out of 44. Every failure is a column change in the gap behind the created `?`, observed in LF and CRLF alike:
- a directive moves to column 0 (`#pragma`, `#if false`/`#endif`, `#if DEBUG`/`#else`/`#endif`);
- a comment line, `//`, `/* */`, or `/** */`, is re-indented, for example from column 2 to column 20 in front of `value)`, or from column 10 to column 6 in front of `Value`;
- a whitespace-only line is emptied.

No failure is a compile error or a markup problem.

`VerifyCodeFixWithEndOfLine` also asserts the raw text with its line endings. Where the cleanup writes `\n` into a CRLF document, the same tests fail on that difference too.

`FixAllCorrectsEveryDiagnostic` stays red until the fix lands, because its scenario is itself a reproduction. On review the implementer must not change the scenario.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Field type ending its line, directive / comment / whitespace-only line in between | LF, CRLF | code fix (code action with cleanup) | reproduced | directive at column 0, comment re-indented, whitespace-only line emptied; expected: as written |
| Return type, parameter, local, property, `typeof(`, `as … ??` | LF, CRLF | code fix | reproduced | same kind of re-lay in the gap behind `?` |
| Two and three such fields | LF, CRLF | Fix All | reproduced | same |
| Name, `??`, or nothing but the misindented next token on the next line | LF, CRLF | code fix | holds | — |
| Same-line gap of 0, 1, or 2 spaces; `?? ` touching | LF, CRLF | code fix | holds | today's outputs pinned |

## Not covered, and why

- **The formatter or CLI surface.** The CLI runs no code fix, and RH3103's fix calls no formatter entry point (skeptic's *Surfaces*), so the formatter has no counterpart for this mechanism.
- **Other candidates: RH2001, RH3005, attribute merge, ExpressionBody, RH3101, RH7104, and the casing fixes.** Out of scope (decisions 1–4). RH2001 is pinned by `RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests.VerifyFixKeepsTheLinesBehindThePropertyAsWritten` and its siblings. The attribute merge's `[A, B]` is pinned by the existing RH5524, RH5529, and RH5531 tests.
- **The gap in front of `?` (inside the type).** Pinned by `FixWritesTheShorthandAndKeepsTheCommentsAroundTheTypeArgument` and `NullableGenericInTypeofNormalizesWrapperWhitespace`.
- **Positions where the next token is `>`, `,`, `[`, or `;` on the same line.** Pinned by `NullableGenericInEveryListedTypePositionIsReportedOverTheWholeName` and `NullableGenericInIsAsAndCastIsReportedAndFixed`. The proof that the arms share one call site:
  - `rg -n "ReplaceNode\(typeSyntax" src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs` finds a single `ApplyCodeFixAsync`.
  - Every position builds the same `SyntaxFactory.NullableType(...).WithTrailingTrivia(...)`.
  - The lines-behind cells still get one test per position, because the cleanup's re-lay depends on the parent: column 0, the parameter's alignment, and continuation indent all came out differently.
- **A `//` comment behind the type, and a `//` comment line in front of a type that starts its line.**
  - The fix is withheld for both today: `ContainsUnsupportedComment` reads the type's whole `DescendantTrivia`, its leading and trailing trivia included.
  - RH3103-005 withholds the fix for "a single-line comment" that the reported name *contains*, and whether that covers trivia outside the name's span is unclear.
  - This is unrelated to elastic trivia, so I wrote no test (see *Follow-up candidates*).
- **A `/* */` behind the type: not covered. This is a finding, see below.**
- **FC-007 (convergence).** RH3103 is the only diagnostic the verifier runs, and its fixed source carries none. `Verify` re-analyzes the result.
- **FC-009, FC-018, FC-022–FC-029, FC-036, FC-038–FC-046.** These cannot reach the change:
  - there is no new guard;
  - there is no rename;
  - there are no literals, expression bodies, or paired layouts;
  - no unsupported shape is declared;
  - there is no per-node walk.

## Finding for the lead: a block comment behind the type is duplicated (exists on HEAD, independent of elastic trivia)

A cell of the matrix *Both sides of a removed token* has a block comment in the trailing trivia of the removed `>`. That cell fails on HEAD in a way unrelated to the cleanup:

- `private {|RH3103:Nullable<int>|} /* c */ _n;` becomes `private int /* c */? /* c */ _n;` (LF; observed with a probe test that I then removed).
- With the name on the next line, `private Nullable<int> /* c */` becomes `private int /* c */? /* c */`.

The cause is in `NormalizeTypeArgumentTrivia`. It collects every block comment of `typeArgumentList.DescendantTrivia` that ends behind the type argument, and that includes the `>`'s trailing trivia. `ApplyCodeFixAsync` then appends the type's trailing trivia again with `WithTrailingTrivia(typeSyntax.GetTrailingTrivia())`.

The comment's text is duplicated, which SHARED-FIX-003 forbids, so this is safety rail 2 in `squad/maintainer.md`. The expected output is not decided:
- one reading of RH3103-005 ("a comment outside the angle brackets") withholds the fix;
- otherwise the fix writes `int? /* c */ _n;`.

I wrote no test for it. The lead decides between three options:
- route it into this run, which touches the same method;
- decide the output (withholding a fix for a rare class puts nothing in question);
- file it as a follow-up.

To reproduce, add a `VerifyCodeFixWithEndOfLine` case with the input above and expected `private int? /* c */ _n;`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypesTriviaTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypes"
```

## Follow-up candidates

- **A block comment behind the RH3103 type is duplicated by the fix.** See the finding above, unless the lead takes it into the run.
- **RH3103 withholds its fix for a `//` comment, or an own-line comment, in the leading or trailing trivia of the reported type, that is, outside the name's span.**
  - Examples: `private` / `// c` / `Nullable<int> _n;`, and `Nullable<int> // c` / `_n;`.
  - RH3103-005 speaks of a comment the reported name *contains*. Whether trivia around the name counts is a reading of the spec that changes whether the fix is offered, so it is a visible output.
  - Observed on HEAD: no fix offered in both cases.
