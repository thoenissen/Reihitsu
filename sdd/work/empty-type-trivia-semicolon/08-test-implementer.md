Role: test implementer
Commit: 61c9443
Verdict: tests written

Repair round for decision 12 (SHARED-EMPTY-009). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the SHARED-EMPTY-009 text and examples, and from SHARED-EMPTY-006 for the fix side. None come from code. `⏎` is a line break below.

On this head, the three withholding tests fail for the right reason under both LF and CRLF (6 runs): `Assert.IsEmpty(actions)`, because a fix is still offered. The two fix-side tests pass under LF and CRLF (4 runs). `scripts/test.sh --project architecture` passes 282/282, so SHARED-EMPTY-009 is now covered.

## Tests

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs`. The tests are placed after `VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyContainingNamespaceClosingBraceBehindALineCommentOfTheGapWithholdsTheFix` (spec example A, decision 12's input) | SHARED-EMPTY-009 | `VerifyNoCodeFixIsOffered(source.ReplaceLineEndings(endOfLine))`, LF/CRLF | fail (fix offered) |
| `VerifyContainingClassClosingBraceBehindABlockCommentOfTheGapWithholdsTheFix` (spec example B) | SHARED-EMPTY-009 | same | fail |
| `VerifyContainingClassClosingBraceBehindADirectiveOfTheGapWithholdsTheFix` (spec example C, `#if X⏎#endif`, X undefined) | SHARED-EMPTY-009 | same | fail |
| `VerifySpecificationExampleOfContainingClosingBraceOnALineOfItsOwnKeepsTheFix` (the other-side example, verbatim) | SHARED-EMPTY-009 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyContainingClosingBraceThatStaysBehindABlockCommentOnItsLineKeepsTheFix` (`    } /* note */; }` → `    class A; /* note */ }`) | SHARED-EMPTY-009 (the "puts it at the start of a line" condition, its other side, FC-003) | `VerifyCodeFixWithEndOfLine` | pass |

The expected value of the last test comes from two parts of SHARED-EMPTY-006. *On the brace's line* puts ` /* note */` behind the new semicolon. *Behind the semicolon*, "Otherwise it stays behind what precedes it on its line", keeps ` }` behind the comment with its single space. It also matches 07-spec-author.md, *Internal choices* 3.

Existing tests changed: none. No existing test asserts an output that SHARED-EMPTY-009 changes. The SHARED-EMPTY-006 fixtures always put the containing `}` on a line of its own, or a member or comment behind the semicolon.

## Not covered, and why

- **The other side, "a member or a comment that the removal puts at the start of a line".** `VerifySpecificationExampleOfCodeBehindTheSemicolonStartsInTheDeclarationsColumn` (namespace B, C, D, H) already pins it, behind a `//` comment, a block comment, and a directive. No new test.
- **The other side in a containing class.** `VerifyNestedClassWithCommentBetweenClosingBraceAndSemicolonIsFixed` (class O, `} // note⏎    ;⏎}`) already pins it. The new verbatim spec example covers the namespace.
- **Per-kind cells (RH5413 to RH5416, RH5418).** Decision 12 places one guard in the shared fix path. Each kind already has a gap cell from 05-test-implementer.md, which reaches the shared conversion. Nothing shows that the withholding runs through one call site for every kind. If the implementer places the guard in a per-kind override, the lead should ask for per-kind cells.
- **Formatter, idempotency, combined pipeline.** The formatter does not change (FMT-STRUCT-031 Why). The CLI conversion of these inputs, with the brace one level out, is unchanged behavior that no requirement of this run changes.
- **Fix All.** A declaration whose fix is withheld adds no action, and `VerifyNoCodeFixIsOffered` checks that no action is registered for any diagnostic.
- **Documentation modes and CRLF of the comment kinds.** The cells run under LF and CRLF. SHARED-EMPTY-008 already withholds documentation comments in the gap, before SHARED-EMPTY-009 applies.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContaining|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifySpecificationExampleOfContainingClosingBrace"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
