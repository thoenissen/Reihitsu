Role: test implementer
Commit: ebc6b3e
Verdict: tests written

This is repair round 1, for decisions 15 to 17 of `00-lead.md`, findings #1 to #3 of `12-auditor.md`, and the examples in `13-spec-author.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from SHARED-EMPTY-006, -009, -010, and -011 and their examples. None come from code. `⏎` is a line break below.

On head `bfa9b44` plus the test commit, the RH5412 class runs 143 tests: **12 red, 131 green**. Each red test fails for the reason the decision names:

- Finding #1 (decision 15): the cells `O` (`; /** x */ }`) and `P` (`; /// x⏎}`) of SHARED-EMPTY-009 fail under Parse and Diagnose, LF and CRLF, which is 8 runs. In each run the verifier's iterative fix application leaves the input unchanged because no fix is offered. Under None, both pass, which shows the mode dependence the auditor reported. Cell `N` (`; /* x */ }`) passes in all six runs.
- Finding #3 (decision 17): the two SHARED-EMPTY-011 withholding tests fail under LF and CRLF, which is 4 runs. Each fails with `Assert.IsEmpty(actions)` because a fix is still offered.

Every other new or retagged test passes on this head, as expected: the output of SHARED-EMPTY-010 equals `main`, and the -011 positive side is the fix that is already offered. `scripts/test.sh --project architecture` passes 282/282, so SHARED-EMPTY-010 and -011 are now covered.

## Tests

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix` (**retagged**: SHARED-FIX-010 → SHARED-EMPTY-010; now the verbatim negative example, with cell `C`, `#endregion` in the gap and `#region` in front of the declaration, added) | SHARED-EMPTY-010 | `VerifyNoCodeFixIsOffered` | pass |
| `VerifySpecificationExampleOfRegionAroundTheDeclarationAndItsSemicolonKeepsTheFix` (positive example `D`) | SHARED-EMPTY-010 | `VerifyCodeFixWithEndOfLine`, LF/CRLF | pass |
| `VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell `N`, auditor `s01`) | SHARED-EMPTY-006, SHARED-EMPTY-009 | new private `VerifyCodeFixWithEndOfLineAndDocumentationMode`, None/Parse/Diagnose × LF/CRLF | pass (6) |
| `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell `O`, `s02`) | SHARED-EMPTY-006, SHARED-EMPTY-009 | same | fail under Parse and Diagnose (4, no fix offered); pass under None (2) |
| `VerifySingleLineDocumentationCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode` (cell `P`, `s03`) | SHARED-EMPTY-006, SHARED-EMPTY-009 | same | fail under Parse and Diagnose (4, no fix offered); pass under None (2) |
| `VerifySpecificationExampleOfDeclarationBehindANamespacesOpeningBraceOnItsLineWithholdsTheFix` (negative example, `class E;` and `// tail`) | SHARED-EMPTY-011 | `VerifyNoCodeFixIsOffered`, LF/CRLF | fail (fix offered) |
| `VerifyNestedClassBehindItsContainingClassesOpeningBraceOnItsLineWithholdsTheFix` (`class O { class A⏎{⏎} // note⏎; class E;⏎}`: a type header instead of a namespace, the other construct that the *Why* of -011 names) | SHARED-EMPTY-011 | `VerifyNoCodeFixIsOffered`, LF/CRLF | fail (fix offered) |
| `VerifySpecificationExampleOfDeclarationWhoseRemovalPutsNothingAtALineStartOrWhoseLineBeginsWithAnAttributeKeepsTheFix` (positive example, verbatim) | SHARED-EMPTY-011 | `VerifyEachCodeFixWithEndOfLine`, LF/CRLF | pass |
| `VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix` (`    class X; class A⏎    {⏎    } // note⏎    ; class E;` → `    class X;⏎    class A; // note⏎    class E;`) | SHARED-EMPTY-011 (the "or of a member in front of it in the same member list" side, FC-003) | `VerifyCodeFixWithEndOfLine`, LF/CRLF | pass |

The expected value of the last test comes from three sources. SHARED-EMPTY-011 says the line begins with a member through `class X`, so the fix is offered. SHARED-EMPTY-006, *Behind the semicolon*, puts `class E` at the whitespace of the declaration's line, which is 4 spaces. SHARED-FIX-007 separates the member in front onto a line of its own, which `VerifyFixGivesAClassThatSharesItsLineWithAFieldInFrontALineOfItsOwn` already pins for this fix. The test guards against a guard that reads -011 as "the line's first token is the declaration's own first token".

The helper `VerifyCodeFixWithEndOfLineAndDocumentationMode` is private in this class. It runs `Verify` with `ApplyDocumentationModeToTestProject`, and in Parse mode it also checks the raw application. The base's `ApplyCodeFixAsync` parses in Parse mode only, so the exact-text check for None and Diagnose comes from the verifier's comparison alone.

Existing tests changed: only the retag and extension of the region test, which decision 16 directs. The SHARED-EMPTY-009 withholding tests (`A`/`B`/`C`, `; }`) are unchanged.

## Not covered, and why

- **The documentation-mode axis for the SHARED-EMPTY-009 withholding cells `A`/`B`/`C`.** Only whitespace stands between `;` and `}` there, and the gap holds a `//` comment, a `/* */` comment, or a conditional pair. The documentation mode moves only `///` and `/** */` trivia (12-auditor.md, trivia dump), so these inputs parse the same in every mode. They stay Parse-only, and I did not change a test the implementer already worked against.
- **SHARED-FIX-010 coverage after the retag.** 120 other tests carry the tag (`rg 'SHARED-FIX-010"\)' tests`), and the architecture tests pass.
- **SHARED-EMPTY-011 with a comment in front of the declaration on its line** (`    /* c */ class A …; class E;`). The line begins with a member there, so the fix is offered. But the column of SHARED-EMPTY-006 ("the whitespace in front of that line's first token") does not settle whether the comment counts. That cell is unchanged behavior that no decision of this round touches, so I wrote no test.
- **Per-kind cells (RH5413 to RH5416, RH5418) for -009 to -011.** All three guards are decided in the shared fix path that decisions 15 to 17 name, and each kind already reaches the shared conversion through its gap cell from 05-test-implementer.md. If the implementer puts a guard in a per-kind override, the lead should ask for per-kind cells.
- **Formatter, idempotency, combined pipeline.** The formatter does not change in this round.
- **Fix All.** Withheld declarations register no action. `VerifyNoCodeFixIsOffered` checks every diagnostic. The -011 positive example runs the verifier's Fix All over two diagnostics.

## Commands

```shell
C=FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests
scripts/test.sh --project analyzer --filter "$C.VerifyRegionDirectivesBetween|$C.VerifySpecificationExampleOfRegionAround|$C.VerifyBlockCommentBetweenTheSemicolon|$C.VerifyDelimitedDocumentationComment|$C.VerifySingleLineDocumentationCommentBehind|$C.VerifySpecificationExampleOfDeclarationBehindANamespaces|$C.VerifyNestedClassBehindItsContaining|$C.VerifySpecificationExampleOfDeclarationWhoseRemoval|$C.VerifyDeclarationWhoseLineBeginsWith"
scripts/test.sh --project analyzer --filter "$C"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
