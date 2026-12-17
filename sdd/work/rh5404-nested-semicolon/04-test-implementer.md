Role: test implementer
Commit: 8273448
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The run changes no production code (00-lead.md, Decisions taken rows 1 and 3), so every new test states existing behavior and passes on the unchanged tree. The two sides of each condition are separate tests, so a fix that followed the other reading of RH5404-003 (reading A: keep every nested type's semicolon) would fail the "removes" tests, and a fix that always removed the semicolon would fail the "keeps" tests.

Expected values come from RH5404-003, FMT-PIPE-035 (*Joins inside a part*, *A part that cannot keep its lines*), and FMT-STRUCT-031 (*What goes with it*, *What stays*, *Another build*). For the laid-out cells, RH5404-003 says "laid out as formatting the document lays it out". I checked those values against `scripts/format.sh` on copies of the inputs, the reference the requirement names. I did not take them from a patched copy of the code (FC-035).

## Tests

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.cs` (new class, `BatchCodeFixTestsBase`). Each test runs under LF and CRLF (`DataRow`). `VerifyCodeFixWithEndOfLine` and `VerifyEachCodeFixWithEndOfLine` check the diagnostics, one-pass convergence, re-analysis of the fixed state, Fix All, and the exact text of the raw fix result.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixRemovesTheSemicolonOnALineOfItsOwnBehindALaidOutNestedType` (the issue's input) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifySpecificationExampleOfNestedTypesThatLoseAndKeepTheirSemicolonIsFixed` (the new `H`/`J` example, verbatim) | RH5404-003 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `FixKeepsTheSemicolonOfANestedTypeThatKeepsItsCode` (`J` alone; other side, FC-003) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixKeepsTheSemicolonOfANestedTypeThatItDoesNotMove` (nested type on its own line, not moved) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOnTheClosingBraceLineOfALaidOutNestedType` (`};`) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixKeepsTheSemicolonOfANestedTypeWhoseLaterLinesStartInTheColumnOfTheDeclarationsLine` (column boundary, exactly column 0; FC-003) | RH5404-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfANestedTypeWhoseLaterLinesWouldStartOneColumnLeftOfTheDeclarationsLine` (column -1; FC-003) | RH5404-003, FMT-PIPE-035, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfANestedTypeWithALineBreakBehindAConditionalAccessOperator` (join case 3, lines right of the column) | RH5404-003, FMT-PIPE-035, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixKeepsTheSemicolonOfANestedTypeWithALineBreakBehindAMemberAccessDot` (minimal pair of the previous one: `.` instead of `?.`, a move across one token; FC-003) | RH5404-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixKeepsTheSemicolonOfALaidOutNestedTypeWithAConditionalDirectiveInside` (*Another build*) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindAnEndOfLineCommentBehindTheBraceOfALaidOutNestedType` (`} // c`, `;` next line) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindABlockCommentBehindTheBraceOfALaidOutNestedType` (`} /* c */`, `;` next line) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindABlockCommentOnItsLineBehindALaidOutNestedType` (`/* c */ ;`) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindABlockCommentOnALineOfItsOwnBehindALaidOutNestedType` | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindADocumentationBlockCommentBehindALaidOutNestedType` (`/** d */`) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonBehindAPragmaDirectiveBehindALaidOutNestedType` | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonInAConditionalGroupBehindALaidOutNestedType` (`#if !X⏎;⏎#endif`) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonInFrontOfAnEndOfLineCommentBehindALaidOutNestedType` (`; // c`) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonInFrontOfABlockCommentOnTheBraceLineOfALaidOutNestedType` (`}; /* t */`) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonAndTheBlankLineInFrontOfItBehindALaidOutNestedType` | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (the next member keeps `int  _y;`, and no blank line is inserted) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfEveryLaidOutNestedTypeKind` (struct, interface, record, record struct; four diagnostics) | RH5404-003, FMT-STRUCT-031 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfALaidOutNestedEnum` | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfALaidOutNestedUnion` | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfALaidOutExtensionBlock` | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixGivesALaidOutEmptyNestedClassWithASemicolonTheSemicolonDeclaration` (`{⏎}` + `;` becomes `class I;`) | RH5404-003, FMT-STRUCT-017, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonsOfALaidOutNestedTypeAndOfTheTypeNestedInIt` (two levels; FC-027) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRemovesTheSemicolonOfALaidOutNestedTypeInsideANamespace` (FC-027) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `GetFixAllScenario` (inherited Fix All test: two reported classes, each holding a laid-out nested class with `;`; FC-008) | — (FC-008) | `BatchCodeFixTestsBase` | pass |

Existing tests that assert a nested type's semicolon. The change doc changes no output, so none was changed:

- `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers`: a one-line nested type that keeps its code keeps `;`. Consistent with the amended RH5404-003. Left as is.
- `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`: RH5404-004's nested `I` keeps `/* c */;`. Consistent. Left as is.
- `RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyKeptSemicolonOfANestedClassStaysInTheFix`: a laid-out nested class keeps `;` behind disabled text. Consistent with the amended text, which the skeptic found the first spec draft contradicted. Left as is.
- `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`, `VerifyFixRemovesTheSemicolonBehindAOneLineEnum`, `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindAnEnum`: the reported declaration's own semicolon, or a one-line nested type. Untouched by the change.

Searched with `rg` over `tests/` for `RH5404`, `};`, and lines holding only `;` in RH5404 test files.

## Scenarios (bug fix)

_N/A._ The lane is behavior-change (spec wording), with no production change. The issue's input is the first test above, and it passes: it pins the output that RH5404-003 now states (reading B).

## Not covered, and why

- **Disabled text between a laid-out nested type's brace and its `;` (skeptic cell e3).** `RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyKeptSemicolonOfANestedClassStaysInTheFix` pins it (coverage-first).
- **One-line nested type that keeps its code, with `;`.** `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` pins it.
- **Comment between a kept nested type's brace and `;` (RH5404-004, other side).** `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` pins it.
- **Analyzer surface and formatter parity.** The analyzer does not change (skeptic, *Surfaces*). Formatter output is not in the run: FMT-STRUCT-031 and FMT-PIPE-035 are unchanged. `FormatterTestsBase` parity tests are not added. The laid-out expected values were cross-checked once against `scripts/format.sh` (all ten probes equal the fix's expected value).
- **FC-018 (rename), FC-022/023 (literals, identifiers), FC-025 (expression-bodied kinds), FC-029, FC-036, FC-045, FC-046 (cost), FC-038 to FC-043 (unsupported shapes), *Tokens that touch*, *Picking the last element*, *Documentation-comment ownership*, *Converted type*, *Ordering moves*.** The run changes no code and moves no condition in code. It changes only the spec statement of which nested member keeps its code and its semicolon. None of these classes reaches that statement.
- **Kinds were not crossed with every trivia cell.** The semicolon outcome for a laid-out part is FMT-STRUCT-031's single decision for every kind (`BaseTypeDeclarationSyntax.SemicolonToken`). The kind axis is covered once per kind and the trivia axis once on a nested class.
- **`/** */` parsed as documentation trivia vs. not (FC-040).** The fixture uses the default parse mode of the verifier. The `/** d */` sits in front of a semicolon, not a declaration, so it documents nothing in either mode.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests"
scripts/test.sh --project architecture
```

Results on this tree: 58 passed (28 tests × LF/CRLF, plus the two Fix All base tests); architecture: 302 passed.

## Follow-up candidates

_None._
