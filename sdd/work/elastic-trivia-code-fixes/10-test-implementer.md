Role: test implementer
Commit: 1578d81009693f9a418ca9368304eb28a7fdae01
Verdict: tests written

Repair round 1 (decision 9 of `00-lead.md`): the tests for RH3103-005 as restated in 5fd906e (audit finding #1, cells a–d), and audit finding #2. My prompt carried no intended fix, suspected cause, or hoped-for verdict. All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3103UseShorthandForNullableTypesTriviaTests.cs`, which now also imports `Microsoft.CodeAnalysis` for `DocumentationMode`. The expected values come from the RH3103-005 text and its examples.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentBehindTheTypeIsReportedWithoutACodeFix` (LF, CRLF): now the restated withheld example exactly as written, fields `_a` to `_e` | RH3103-005 | `VerifyNoCodeFixIsOffered` + `ConvertEndOfLine` | fail (fix offered for `_c`/`_d`/`_e`) |
| `EachCommentBehindTheTypeIsReportedWithoutACodeFix`, new rows, each LF/CRLF: `/** c */` with the name on the same line (cell a); `/** c */` touching type and name; `/** c */` with the name on the next line (cell b); `/// c` with the name on the next line (cell c); `/** c */`, then an indented `#pragma` and an off-depth `//` line, then the name (cell d) | RH3103-005; FC-001, FC-002, FC-040 | `VerifyNoCodeFixIsOffered` (`Parse` mode) | fail (fix offered), 10 rows |
| `DocumentationCommentBehindTheTypeWithholdsTheFixInEveryDocumentationMode`, new test. Mode `None`: cells a, b, c, each LF/CRLF. Mode `Diagnose`: cells a and c, each LF/CRLF | RH3103-005 ("does not depend on the documentation mode"); FC-040 | `VerifyNoCodeFixIsOffered(source, documentationMode)` | `None`: pass (6 rows; there the comment is trailing trivia of `>`, which the current guard already catches). `Diagnose`: fail (4 rows) |
| `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten`: finding #2, the `behindType` parameter is removed from the signature, the summary, and all rows. New row: off-depth `///` line between the type and the name, LF/CRLF. Now tagged RH3103-005 (the other side of "on the line the type ends on": a comment that starts on a later line keeps the fix; the `/* */`, `/** */`, `//`, and `///` own-line rows pin it) | RH3103-005, SHARED-FIX-006, SHARED-FIX-008; FC-003 | `VerifyCodeFixWithEndOfLine` | pass (all 16 rows) |

Run on 1578d81: 16 of 80 tests in the class fail. Every failure is `Assert.IsEmpty(actions)` ("Expected collection to be empty"), meaning a fix is offered. None is a compile error, a markup problem, or a compiler diagnostic: CS1587 for `///` in `Diagnose` mode did not show up, because the verifier checks compiler errors only.

The new `///` own-line row matters for the implementer's guard. A `///` comment is structured trivia that carries its own line break. The row confirms that a guard reading the next token's leading trivia must stop once `>`'s trailing trivia ends the line.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| a: `Nullable<int> /** c */ _n` (`Parse`, `Diagnose`) | LF, CRLF | code fix | reproduced | fix offered; expected: withheld, diagnostic kept |
| b: `/** c */`, name on the next line (`Parse`) | LF, CRLF | code fix | reproduced | same |
| c: `/// c`, name on the next line (`Parse`, `Diagnose`) | LF, CRLF | code fix | reproduced | same |
| d: cell b with a `#pragma` and an off-depth `//` line before the name | LF, CRLF | code fix | reproduced | same |
| a–c in mode `None` | LF, CRLF | code fix | holds | — |
| `///` on its own line between the type and the name | LF, CRLF | code fix | holds | fix offered, lines kept |

## Not covered, and why

- **Positions other than a field, such as `typeof(Nullable<int> /** c */)`.** Every position reaches one gate. `rg -n "CanApplyCodeFix\(" src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs` finds only its declaration (line 83) and one call site (line 241, `RegisterCodeFixesAsync`). The gate takes only the reported `TypeSyntax`, and RH3103-005 states the boundary by trivia, not by parent. One position covers it.
- **Fix All with a documentation comment behind one type.** Fix All only applies actions that `RegisterCodeFixesAsync` registered, and that is the same single call site. `FixAllLeavesATypeWithACommentBehindItAndFixesTheOthers` pins Fix All skipping a withheld type, so a documentation-comment variant would exercise no new path.
- **`Diagnose` mode for cells b and d.** Cell b uses the same lexer path as cell a (a `/** */` comment, whose position relative to the line break makes no difference). Cell d differs from b only behind the comment. `Diagnose` lexes like `Parse` (`08-auditor.md`).
- **The hint about trailing whitespace behind a type that ends its line.** It goes to the review notes (decision 9) and gets no test. Pinning that output would first need a decision.
- **Other failure classes.** No rename, no formatter phase, and no shape declared unsupported. FC-007 is covered: the withheld diagnostic is verified as still reported.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypesTriviaTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypes"
```

## Follow-up candidates

_None._
