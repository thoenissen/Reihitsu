Role: test implementer
Commit: 7228983
Verdict: tests written

This round carries out decisions 23 and 24 of `00-lead.md` (audit finding #5 of `20-auditor.md`), using the examples of SHARED-EMPTY-012 that `21-spec-author.md` lists. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value comes from SHARED-EMPTY-005, -006, -009, and -012 and their examples. None comes from code. `⏎` is a line break below.

On head `bd070ee` plus the test commit `7228983`, the RH5412 class runs 203 tests: **42 red, 161 green**. The red tests are exactly the 7 withholding tests below, each in all 6 cells (None, Parse, Diagnose × LF, CRLF). Every one of them fails with `Assert.IsEmpty(actions)`, "No code fix may be offered for the diagnostic at …", because no guard exists yet and the head still offers the fix. The analyzer half of `VerifyNoCodeFixIsOffered` passes, so each declaration is reported as the requirement states. Every positive test and every retagged test passes on the head. `scripts/test.sh --project architecture` passes 282/282, so SHARED-EMPTY-012 is now covered.

## Tests

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs`. Every test below runs None, Parse, and Diagnose under LF and CRLF. Withholding tests call `VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode)`, which applies the documentation mode to both the analyzer run and the document the fix is asked for. Fix tests call the private `VerifyCodeFixWithEndOfLineAndDocumentationMode` from `14-test-implementer.md`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell N, **retagged**: -012 added) | SHARED-EMPTY-006, SHARED-EMPTY-009, SHARED-EMPTY-012 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |
| `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndTheContainingClosingBraceWithholdsTheFixInEveryDocumentationMode` (cell O, **renamed** from `…KeepsTheFix…`, **rewritten** to no fix, **retagged** -006/-009 → -012) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifySingleLineDocumentationCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineWithholdsTheFixInEveryDocumentationMode` (cell P, **renamed**, **rewritten** to no fix, **retagged** -006/-009 → -012) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndAMemberWithholdsTheFixInEveryDocumentationMode` (cell R: `} // note⏎    ; /** x */ class E;`) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifySingleLineDocumentationCommentBehindTheSemicolonThatStaysOnTheDeclarationsLineWithholdsTheFixInEveryDocumentationMode` (cell K: `} /* note */; /// x`) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndAMemberThatStaysOnTheDeclarationsLineWithholdsTheFixInEveryDocumentationMode` (cell L: `} /* note */; /** x */ class E;`, the SHARED-FIX-007 separation path) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifySingleLineDocumentationCommentBehindTheSemicolonAtTheEndOfTheFileWithholdsTheFixInEveryDocumentationMode` (auditor `e1`, no line break after `/// x`) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifyDelimitedDocumentationCommentBehindTheSemicolonAtTheEndOfTheFileWithholdsTheFixInEveryDocumentationMode` (auditor `e2`, no line break after `/** x */`) | SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | fail (6, fix offered) |
| `VerifyLineCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode` (cell H, `; // tail` → `class H; // note⏎    // tail`) | SHARED-EMPTY-012 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |
| `VerifyLineCommentBehindTheSemicolonAtTheEndOfTheFileKeepsTheFixInEveryDocumentationMode` (auditor `e3`, `; // x` → `    class D; // note⏎    // x`) | SHARED-EMPTY-012 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |
| `VerifyLineCommentWithFourSlashesBehindTheSemicolonKeepsTheFixInEveryDocumentationMode` (`; //// x` with `}` on the next line → `class C; // note⏎    //// x`) | SHARED-EMPTY-012 (the "exactly three slashes" side, FC-003) | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |
| `VerifyEmptyBlockCommentBetweenTheSemicolonAndAMemberKeepsTheFixInEveryDocumentationMode` (`; /**/ class E;` → `class G; // note⏎    /**/ class E;`) | SHARED-EMPTY-012 (the "not `/**/`" side, FC-003) | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |
| `VerifyDocumentationCommentBehindTheSemicolonWithAWhitespaceOnlyGapKeepsTheFixInEveryDocumentationMode` (`}; /** x */⏎    class E;` → `class A; /** x */⏎    class E;`) | SHARED-EMPTY-012 (its last sentence: a whitespace-only gap stays SHARED-EMPTY-005's, FC-003) | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | pass (6) |

Expected values of the three tests beyond the spec examples:

- The `////` and `/**/` tests use SHARED-EMPTY-006, *Behind the semicolon*. The comment that the removal puts at a line start, behind the gap's `//` comment, starts in the converted declaration's column (4 spaces), and the member stays behind it. The ordinary-comment list of -012 names both texts.
- The whitespace-only gap test uses SHARED-EMPTY-005: "A comment that followed that semicolon on its line MUST follow the new semicolon." It passes in all three modes on the head, which confirms the spec author's claim that `main`'s output there is unchanged. It guards against a guard that drops the gap condition of -012.

In Diagnose mode, P, K, `e1`, and `e2` carry compiler warning CS1587, as `21-spec-author.md` foresaw. The verifiers compare compiler errors only, so the warning does not affect the result.

## Not covered, and why

- **Per-kind cells (RH5413 to RH5416, RH5418).** The guard sits in the shared fix path that decision 23 names, and each kind already reaches the shared conversion through its gap cell from `05-test-implementer.md`. If the implementer puts the guard in a per-kind override, the lead should ask for per-kind cells. This is the same reasoning as in `14-test-implementer.md`.
- **A directive or disabled text in the gap together with a documentation comment behind the semicolon.** -012's gap condition is "a comment, a directive, or disabled text". All of the spec's examples use a comment. The gap-kind dimension feeds the same "gap holds non-whitespace trivia" predicate that -006 already uses. That is not a proof by a single call site, though, so the lead may want one `#if X⏎#endif` cell if the implementer adds a separate gap check.
- **Formatter, idempotency, combined pipeline.** The formatter does not change. FMT-STRUCT-031 still converts these declarations, and `21-spec-author.md` checked that with `scripts/format.sh`.
- **Fix All.** Withheld declarations register no action. `VerifyNoCodeFixIsOffered` checks every diagnostic in the document.
- **Existing tests asserting a changed output.** I searched the analyzer tests for `; /** x */` and `; /// x` behind a gap. The only hits are O and P, which are rewritten above. The SHARED-EMPTY-008 tests (`} /** d */;`, `} //// note`, `/**/`) put the comment in the gap, not behind the semicolon, so they are unchanged.

## Commands

```shell
C=FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests
scripts/test.sh --project analyzer --filter "$C.VerifyBlockCommentBetweenTheSemicolon|$C.VerifyDelimitedDocumentationComment|$C.VerifySingleLineDocumentationCommentBehind|$C.VerifyLineCommentBehindTheSemicolon|$C.VerifyLineCommentWithFourSlashes|$C.VerifyEmptyBlockCommentBetweenTheSemicolon|$C.VerifyDocumentationCommentBehindTheSemicolonWithAWhitespaceOnlyGap"
scripts/test.sh --project analyzer --filter "$C"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
