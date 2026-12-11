Role: test implementer
Commit: 0c9acbaf9a055234b82617601a96788257a7bf99 (base; the tests and this handover are in the commit that adds this file)
Verdict: tests written

Repair round 1, finding #1 of `10-auditor.md` (FC-003, FC-001): RH5113-006's checked span was pinned on its leading-trivia edge only. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the finding; the auditor's suggested inputs were re-derived from RH5113-006 ("from its first token through its semicolon, both included"; "the trivia behind its semicolon [is] not part of that span") and lead decision 9, and both match them. Expected values come from RH5113-006 and answer 2A (error inside the declaration withholds; error outside it does not), not from the code. No production code touched.

## Tests
All in `tests/Reihitsu.Analyzer.Test/Formatting/RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens` (`[A int _a` / `;`, CS1003 missing `]`; `(int) _a` / `;`, CS8124; each LF and CRLF, 4 cases) | RH5113-006 (far edge of the span, withheld side); FC-003 | `AssertEverySyntaxErrorLiesInFrontOfTheIdentifier` (new premise check: an error exists and every error ends in front of `_a`, so none is at or next to the gap), then `VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError` | pass |
| `FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia` (`int _a` / `; )` gives `int _a; )`, LF and CRLF, 2 cases) | RH5113-006 (trailing-trivia edge, offered side); FC-003 | `AssertTheSemicolonOfTheFieldHoldsASkippedTokenInItsTrailingTrivia` (new premise check), then `VerifyCodeFixInAFileWithASyntaxError` (verifier plus raw apply, exact text) | pass |

Discrimination, measured with scratch edits of `CanApplyCodeFix` (reverted; `git diff src` empty):
- Mutant A, guard checks only errors intersecting the token in front of the gap through `;`: the 4 cases of `NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens` fail; the other 80 RH5113 tests pass (this is the hole the auditor named).
- Mutant B, guard strips only the leading trivia (trailing trivia of `;` counted): the 2 cases of `FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia` fail; the other 82 pass.
- HEAD: 84/84 RH5113 tests pass.

## Scenarios (bug fix)
_Not a bug fix._

## Not covered, and why
- The leading-trivia edge: already pinned on both sides by `SpecExampleFixIsOfferedForADeclarationBelowAMergeConflictMarker`, `FixIsOfferedBelowAMalformedDocumentationCommentInAFileWithASyntaxError` (offered) and the gap-side withheld tests (auditor, finding #1 "members that hold").
- The `;` end of the span from inside (error on the `;` itself, or in the gap): pinned by `SpecExampleNoFixIsOfferedForADeclarationWhoseGapHoldsASkippedToken`, `…TriviaOfAMissingToken`, `NoFixIsOfferedForADeclarationWhoseGapHoldsAMergeConflictMarker`.
- Other declaration kinds at the far edge: the guard is one call, `SyntaxNodeUtilities.InteriorContainsSyntaxError(declarationNode)` in `CanApplyCodeFix` (`rg -n "InteriorContainsSyntaxError" src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5113*`), reached by every kind with the owning declaration node; one field shape per edge suffices.
- Auditor hint (RH5113-006 `Why:` wording) is decision 10, left as is; no test.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens|FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests"
```

## Follow-up candidates
_None._
