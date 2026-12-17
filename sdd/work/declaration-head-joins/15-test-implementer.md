Role: test implementer
Commit: 56f6151
Verdict: tests written

Merge-conflict resolution for `git merge origin/main` (merge commit 56f6151). No test was written or changed in substance; both sides' tests are kept unchanged, the run's tests first, then `origin/main`'s.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5110…AnalyzerTests.VerifyFixKeepsTheLineBreakBehindTheClassKeyword (this run) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| RH5110…AnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceOnALineTheFixDoesNotEditALineOfItsOwn (main) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |
| RH5111…AnalyzerTests.VerifyFixKeepsTheLineBreakBehindTheUsingOfAUsingDeclaration (this run) | — | `VerifyCodeFixWithEndOfLine` | pass |
| RH5111…AnalyzerTests.FixKeepsTheMemberBehindADeclaratorAndSeparatesTheMemberBehindAProperty, FixGivesTheClosingBraceOfTheTypeBehindAPropertyALineOfItsOwn, FixKeepsTheClosingBraceOfTheTypeBehindAFieldsDeclarator (main) | SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | pass |
| RH5412…AnalyzerTests.VerifyFixJoinsTheLineBreakBehindTheClassKeyword (this run) | FMT-BREAK-066 | `VerifyCodeFixWithEndOfLine` | pass |
| RH5412…AnalyzerTests.VerifyCommentBetweenTheKeywordAndTheNameWithholdsFix (this run) | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | pass |
| RH5412…AnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceBehindTheConvertedClassALineOfItsOwn (main) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |
| RH7101…AnalyzerTests.VerifyFixJoinsTheLineBreakInsideARefReadonlyFieldType (this run) | FMT-BREAK-066 | `VerifyCodeFixWithEndOfLine` | pass |
| RH7101…AnalyzerTests.FixSeparatesTheFieldsAndKeepsTheClosingBraceBehindTheLastMember (main) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |

Resolution notes: every conflict was two sides appending tests at the end of the `Tests` region. In RH5111 the conflict also held the summary line of `VerifyUnderBothLineEndings`, which `origin/main` still keeps at the end of `Tests` while this branch had moved it into the `Methods` region (auto-merged); the resolution keeps the branch's placement, so the helper exists once. `scripts/format.sh` on the four files changed nothing.

Results: the four classes (Debug) 598 passed, 0 failed; `scripts/test.sh --project architecture` 302 passed, 0 failed.

## Scenarios (bug fix)
_None — behavior-change run, merge resolution only._

## Not covered, and why
No new coverage: the task is a merge resolution. `origin/main`'s new tests use inputs with no line break inside a declaration head or before a designation, so this run's joins do not reach them; they pass on the merged tree.

## Commands
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests|FullyQualifiedName~RH7101DoNotCombineFieldsAnalyzerTests"
scripts/test.sh --project architecture

## Follow-up candidates
_None._
