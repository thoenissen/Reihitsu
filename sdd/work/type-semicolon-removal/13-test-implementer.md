Role: test implementer
Commit: see the commit that adds this file ("Repair-round tests for FMT-STRUCT-031 line breaks and the brace condition of RH5110-005")
Verdict: tests written

Repair round 1, test side of audit findings #1, #2, and #3 (`11-auditor.md`; `00-lead.md` decisions 12–14). The prompt named the worklist and held no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-STRUCT-031 as of 0e20de9 (its *A line that ends at a line break* and *The end of the file* bullets and its two new examples), FMT-CLEAN-005/-007, and RH5110-003/-005. For the RH5110 cases without braces, the expected fix output is the formatter's whole-document output (RH5110-003). I checked it two ways: against `scripts/apply-fix.sh RH5110` on `main` (6c62eb8, in a temporary worktree, since removed), and against `scripts/format.sh` on head. Both give the same text. No production code was touched.

## Tests

### `tests/Reihitsu.Formatter.Test/Regression/Structural/EmptyTypeDeclarationTrailingSemicolonTests.cs` (finding #1, expected values changed)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`: expected now ends `#endif⏎` | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` (LF/CRLF, second pass, phase stability) | fail (`#endif` without line break) |
| `DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`: expected now ends `#endif⏎` | FMT-STRUCT-018, FMT-STRUCT-031 | same | fail (same) |

### `tests/Reihitsu.Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted`: class `D`'s expected now ends `#endif⏎` (finding #1) | FMT-STRUCT-031 | `AssertRuleResult` | fail (same) |
| `SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective`: the new block example, verbatim (finding #3) | FMT-STRUCT-031 | same | pass |
| `ClassBehindTheSemicolonFollowsALineCommentOnTheNextLineInsideANamespace`: `// c⏎; class B`, one level deeper | FMT-STRUCT-031 | same | pass |
| `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon`, 9 rows: (1) blank line in front of `;` behind `//`; (2) the same behind `#endif`; (3) `// c⏎;   ⏎⏎class D` (spec author's cell, with whitespace behind the `;`); (4) `// c⏎;   ⏎class D`; (5) `#endif⏎;   ⏎class D`; (6) `#warning w⏎; class D`; (7) `#pragma …⏎; class D`; (8) disabled text + `#endif⏎; class D`; (9) `// c⏎; // d` | FMT-STRUCT-031 | same | rows 3 and 4 fail, the rest pass |
| `ClassBehindTheSemicolonFollowsASingleLineDocumentationCommentOnTheNextLine` (`/// <summary>c</summary>⏎; class D`, None / Parse / Diagnose) | FMT-STRUCT-031 | same | pass |
| `SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup`, 8 rows: `#endif⏎;` with and without a final line break; disabled text; `#pragma`; `#nullable` + `;   `; `// c⏎;` with and without a final line break; `// c⏎;   ` | FMT-STRUCT-031 | same | the 4 directive rows without a final line break (directive, disabled text, pragma, nullable) fail; the other 4 pass |
| `SemicolonOfDeclarationWithoutBodyStaysBehindACommentOrDirective`, 3 rows: already formatted, `// c`, `#if X⏎#endif`, disabled text in front of the `;` of a declaration without braces (other side of the brace condition, transform side of finding #2's shared owner) | FMT-STRUCT-031 | `AssertRuleResult(input)` (unchanged) | pass |

### `tests/Reihitsu.Core.Test/EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests.cs` (finding #2)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HasMeaningfulTriviaInFrontOfSemicolonReturnsTrueForTriviaBetweenClosingBraceAndSemicolon`, 7 rows: class with an own-line `//`, with `} // c⏎;`, with `} /* c */;`, with a directive, and with disabled text; a record with a body; an enum. Each row runs LF and CRLF | RH5110-005, RH5404-004 | direct call, `Assert.IsTrue` | pass |
| `HasMeaningfulTriviaInFrontOfSemicolonReturnsFalseWithoutTriviaBetweenAClosingBraceAndItsSemicolon`, 10 rows. Without braces: class `//`, class `/* */`, record directive, struct disabled text, interface `//`, record struct `//`, class with no trivia. With braces: only whitespace and blank lines in front of the `;`, a comment behind the `;`, no `;`. LF and CRLF | RH5110-005, RH5404-004 | direct call, `Assert.IsFalse` | the 6 rows without braces that have trivia fail; the other 4 pass |

The Core tests call the public `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon(BaseTypeDeclarationSyntax)` as it is on head. If the implementer gives "the declaration's own `;` behind its closing brace" a new Core owner (decision 13) and renames or moves this member, the call is the only thing to retarget. The asserted truth values stay.

### `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs` (finding #2)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon` (`class C<T> where T : class⏎// c⏎;` → constraint moved, blank line, `    // c⏎    ;`) | RH5110-003, RH5110-005 | `VerifyCodeFixWithEndOfLine`, LF/CRLF | fail (no fix applied) |
| `VerifyFixIsOfferedForANestedClassWithoutBracesWithACommentInFrontOfItsSemicolon` (same, in `namespace N`) | RH5110-003, RH5110-005 | same | fail |
| `VerifyFixIsOfferedForARecordWithoutBracesWithADirectiveInFrontOfItsSemicolon` (`record R<T>(T A) where T : class⏎#if X⏎#endif⏎;`) | RH5110-003, RH5110-005 | same | fail |
| `VerifyFixIsOfferedForAClassWithoutBracesWithDisabledTextInFrontOfItsSemicolon` | RH5110-003, RH5110-005 | same | fail |

Every failing test fails on the difference it names:
- Formatter: the missing `⏎` after the directive at the end of the file (finding #1), or the round-trip check (see below).
- Core: `Expected condition to be false`, on the rows without braces only.
- RH5110: `Iterative code fix application` shows the input unchanged, so no fix was offered.

## Observation for the implementer (new, not in the audit)

`LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` rows "blank line behind the semicolon's line" and "whitespace behind the semicolon behind a comment" fail under LF and CRLF. The input has a `// c` comment on its own line, then a line of `;` followed by whitespace (`;   `), then a line break. The failure comes from the per-phase round-trip check, not from a string mismatch:

```
The output of StructuralTransformPhase does not parse back to its tree (FMT-PIPE-021): the leading trivia of token ClassKeyword 'class' differ: [SingleLineCommentTrivia '// c'] in the tree, [SingleLineCommentTrivia '// c   '] in the reparsed text
```

The whitespace that stood behind the `;` ends up on the `//` comment's line. When the text is parsed again, that whitespace becomes part of the comment. The same input with a directive in front (row 5) and at the end of the file (`// c⏎;   `) passes. The spec author's cell k8 (`12-spec-author.md`) matched only the final `format.sh` output, which the cleanup phase trims.

## Not covered, and why

- **RH5404 with a type that has no braces.** The RH5404 analyzer does not report a type declaration that has a `;`, and an enum always has braces (auditor, finding #2), so no RH5404 diagnostic reaches the predicate's other side. The Core test covers the predicate itself.
- **RH5110 fix for a type without braces under Fix All.** Each document has one diagnostic. `VerifyCodeFixWithEndOfLine` already runs the iterative and Fix All paths. The Fix All scenario of the class is unchanged.
- **The three expected values of finding #1, with a final line break in the input.** The spec's end-of-file example covers this in the new DataRow test (rows "with a final line break"). The three existing tests keep their input without one.
- **Documentation mode for `///` in front of an end-of-file `;`.** A `///` comment, like `//`, runs to its line break, and the comment rows at the end of the file cover that path. Documentation mode only decides the trivia kind, and the mid-file `///` test runs all three modes.
- **Node-level entry points.** This round changes no node-level condition. `ReihitsuFormatterNodeClosingBraceSemicolonTests` stands, as `07-test-implementer.md` describes.
- **The remaining catalog entries** stand as `04-test-implementer.md` and `07-test-implementer.md` give them. This round's tests add the cells that findings #1–#3 name, with a CRLF row and a second pass for each.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests"
scripts/test.sh --project core --filter "FullyQualifiedName~EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests"
scripts/test.sh --project architecture
```

Results on this tree (production code as of head 7e23306):
- formatter: 9 failed, 75 passed.
- core: 6 failed, 24 passed.
- analyzer RH5110: 8 failed (4 tests × LF/CRLF), 68 passed.
- architecture: 282 of 282 passed.

`scripts/format.sh` changed none of the four test files.

## Follow-up candidates

_None._
