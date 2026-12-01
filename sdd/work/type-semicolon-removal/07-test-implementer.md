Role: test implementer
Commit: see the commit that adds this file ("Tests for the withheld RH5110 and RH5404 fixes")
Verdict: tests written

The prompt held no intended fix, suspected cause, or hoped-for verdict. It named the changes to make, and those rest on `00-lead.md` (decisions 5, 6, 7, 9). Expected values come from the examples of RH5110-005, RH5404-004, and FMT-STRUCT-031's *Inside the formatted node* condition. Where I wrapped a one-line spec example in a namespace (D1), the expected output is that example's output indented one level, and the test confirms it on the current tree. No production code was touched.

## Tests

### `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass` (D1: input wrapped in `namespace N { … }`, so the CRLF row has a line break) | RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyNoFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon` (was `VerifyFixRemovesTheSemicolonBehindACommentAndKeepsTheComment`; the change doc's two-class example, both withheld; this also settles D2 for this test) | RH5110-005 | `VerifyNoCodeFixIsOffered`, LF/CRLF | fail (fix offered) |
| `VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix` (was `VerifyFixOfOneClassRemovesTheSemicolonBehindAnOwnLineComment`; example `C`) | RH5110-005 | same | fail |
| `VerifySpecificationExampleOfLineCommentBehindTheBraceIsReportedWithoutCodeFix` (example `D`, `} // c⏎;`) | RH5110-005 | same | fail |
| `VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix` (example `E`, `} /* c */;`) | RH5110-005 | same | fail |
| `VerifySpecificationExampleOfDirectiveInFrontOfTheSemicolonIsReportedWithoutCodeFix` (example `F`, `#if X⏎#endif⏎;`) | RH5110-005 | same | fail |
| `VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix` (`#if X⏎class G { }⏎#endif⏎;`, the third trivia kind the requirement names) | RH5110-005 | same | fail |
| `VerifySpecificationExampleOfCommentBehindTheSemicolonIsFixed` (`}; // c` → `} // c`; other side, FC-003) | RH5110-003, RH5110-005 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` (`O<T>` holding `I` with an own-line `// c⏎;`; output with a blank line above `// c`; other side) | RH5110-003, RH5110-005 | same | pass |

### `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers` (D1: input wrapped in `namespace N { … }`) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyFixRemovesTheSemicolonBehindAOneLineEnum` (D2: first enum of the old two-enum test, one diagnostic) | RH5404-003, FMT-STRUCT-031 | same | pass |
| `VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed` (D2: second enum, `}; // note`; also RH5404-004's first offered example) | RH5404-003, RH5404-004, FMT-STRUCT-031 | same | pass |
| `VerifyFixAllRemovesTheSemicolonBehindOneLineEnums` (D2: the change doc's two-enum document, verifier only, so iterative and Fix All, with both texts converted to LF/CRLF) | RH5404-003, FMT-STRUCT-031 | `Verify(source, fixed)` | pass |
| `VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix` (`enum E { A, B } /* c */;`, preceded by `namespace N;` and a blank line so the CRLF row has a line break) | RH5404-004 | `VerifyNoCodeFixIsOffered`, LF/CRLF | fail |
| `VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix` | RH5404-004 | same | fail |
| `VerifyDirectiveInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix` (`#if X⏎    int _x;⏎#endif` between `}` and `;`: a directive and disabled text) | RH5404-004 | same | fail |
| `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` (`class H { class I { int _x; } /* c */; }` in `namespace N`; other side) | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | pass |

The old `VerifyFixRemovesTheSemicolonBehindOneLineEnums` is replaced by the three D2 tests above.

### `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeClosingBraceSemicolonTests.cs`

I reviewed this file against FMT-STRUCT-031's *Inside the formatted node* condition:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NestedClassTargetLosesItsSemicolon` (kept: only whitespace in the gap, so the requirement still decides it) | FMT-STRUCT-031 | `FormatNodeInDocumentAsync` (2 passes) + `FormatNode`, LF/CRLF | pass |
| `NestedClassTargetLosesTheSemicolonOnItsBraceLine` (kept, same reason) | FMT-STRUCT-031 | same | pass |
| `LineCommentBehindTheBraceOfANestedClassInsideTheTargetStaysWhenTheSemicolonGoes` (replaces `LineCommentBehindTheBraceOfATargetStaysWhenTheSemicolonGoes`, see below; target `O` in `namespace N`, nested `I` with `} // c⏎;`) | FMT-STRUCT-031 | same | pass |
| `OwnLineCommentInFrontOfTheSemicolonOfANestedClassInsideTheTargetStaysWhenTheSemicolonGoes` (new; target `O`, nested `I` with own-line `// c⏎;`; blank line above `// c` at both entry points) | FMT-STRUCT-031 | same | pass |

- Dropped `OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes`, as decision 9 says.
- Dropped `LineCommentBehindTheBraceOfATargetStaysWhenTheSemicolonGoes` too. Its target `I` ends in its own `;` with `// c` in the brace's trailing trivia. That is exactly the case the new condition leaves undecided, and no caller reaches it. RH5110-005 withholds `} // c⏎;` explicitly. Keeping the test would pin an output the spec no longer decides, and it could break when the implementer removes the `WriteBackTrailingTrivia` special case (decision 7).
- The two replacement tests cover the decided side of the same condition: a token of the target follows the `;`.
- The helpers now take the target class's name. The unused `CountOccurrences` helper and `using System;` are removed.

## Not covered, and why

- **The withheld side at the node-level formatter entry points.** FMT-STRUCT-031 states that it does not decide this case, so there is no expected value. The code-fix tests cover the withholding.
- **RH5404 on a class, struct, interface, record, or union that owns a `;`.** The analyzer does not report these declarations (RH5404-004), and `VerifyClassSemicolonBodyDoesNotProduceDiagnostics` and its siblings pin that. The `H`/`I` test covers a nested class's gap.
- **Directive and disabled text, other side.** The nested-type side is tested with comments only, because the requirement's "inside" condition does not depend on the trivia kind: the fix's check reads the formatted declaration's own brace and `;`. I did not add a nested-directive offered case.
- **`/** */` and `///` in the gap (FC-040).** Both are comments and fall under "a comment". The doc-mode axis of the formatter output stays covered by `DeclarationClosingBraceSemicolonRemovalTests` from round 04. The withheld tests run under the default Parse mode only.
- **Fix All with withheld diagnostics.** `VerifyNoCodeFixIsOffered` asserts that no action is registered for any reported diagnostic, so Fix All has nothing to apply.
- **FC-010 / FC-033.** Every new or changed test runs LF and CRLF, and every input now holds a line break.
- **The remaining catalog entries.** They stand as `04-test-implementer.md` describes. This round adds no new code path beyond the withholding condition, and the tests above cover both of its sides.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests|FullyQualifiedName~StructuralTransformRequirementTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"
scripts/test.sh --project architecture
```

Results on this tree (production code of 97a070f):
- analyzer: 18 failed, 116 passed. The 18 failures are the 9 withheld-side tests × LF/CRLF, and each one fails with `Expected collection to be empty`: the diagnostic verification passes, and a fix is still offered. All D1 and D2 rows and all offered-side rows pass.
- formatter: 83 of 83 passed.
- architecture: 282 of 282 passed, so RH5110-005 and RH5404-004 now count as covered.

## Follow-up candidates

_None._
