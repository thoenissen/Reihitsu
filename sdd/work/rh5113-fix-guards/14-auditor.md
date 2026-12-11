Role: auditor
Commit: 56b7a22f7144278367486db0b17256164de9bbae
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, `10-auditor.md` to `13-spec-checker.md`, RH5113-006, and the repair diff.

## Scope

- Head: `56b7a22f7144278367486db0b17256164de9bbae`. The checkout is that commit.
- Base: `origin/main` is `962b68507a97ccf02a999346765886985fb5e46e`, as in the prompt. It is an ancestor of the head, so it is merged.
- `scripts/lane-check.sh behavior-change`: confirmed.
- This is the repair delta against `6388908aa4cef013cf56e7ddf2665bbc02e3f2cf`. The diff is what handovers 11 to 13 describe:
  - two tests and two premise helpers in `tests/Reihitsu.Analyzer.Test/Formatting/RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs`;
  - handovers under `sdd/work/`.
- No production, spec, ledger, or change-doc file changed (`git diff 6388908..HEAD -- src sdd/specs sdd/changes` is empty). The scope did not grow, so the evidence of `10-auditor.md` on production code still applies byte for byte.

Previous findings:
- **#1** (medium, missing RH5113-006 edge tests): **closed**. Both members it named are now pinned. (a) The far edge, withheld side: `NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens` covers `[A int _a` ⏎ `;` and `(int) _a` ⏎ `;`. (b) The trailing-trivia edge, offered side: `FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia` covers `int _a` ⏎ `; )`, which gives `int _a; )`. Each test runs under LF and CRLF. Both expected outputs match what I measured on the unchanged production code in round 0.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. The production guards are unchanged since `10-auditor.md`, whose Guard scope table stands._

## Policy ownership
_N/A — the repair changes no policy. The production code is unchanged since `10-auditor.md`, whose Policy ownership table stands._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens` (4 cases) | RH5113-006: the checked span starts at the declaration's first token, attribute list included. An error there withholds the fix even when it lies far from the gap. | A fix is registered for the reported `;` | `AssertEverySyntaxErrorLiesInFrontOfTheIdentifier` checks the premise: errors exist and each one ends at or before `_a`, so none lies at or next to the gap. A gap-local guard therefore cannot pass by accident. Then `VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError` asserts an error inside `declaration.SpanStart` through the last token, which includes the `[`, and that no action is registered (FC-009). The test implementer measured that a gap-local mutant fails all 4 cases. | adequate |
| `FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia` (2 cases) | RH5113-006: the `;`'s trailing trivia is outside the checked span. The fix is offered and keeps the skipped token. | The fix is withheld, or the `)` is lost or moved | `AssertTheSemicolonOfTheFieldHoldsASkippedTokenInItsTrailingTrivia` checks the premise that the skipped token is trailing trivia of the `;`, not a sibling member. Then `VerifyCodeFixInAFileWithASyntaxError` runs the verifier and a raw apply, compared exactly. The test implementer measured that a mutant counting the trailing trivia fails both cases. | adequate |

## Failure classes dismissed
Only the delta is assessed here. `10-auditor.md` holds the full walk, and production code is unchanged since it.

- FC-001, FC-003: the repair closes the test gap on these classes for RH5113-006, and production code still holds (round 0 evidence).
- FC-017: both new tests check their own premise and compare exactly or assert that no action is registered (see Assertion adequacy).
- FC-033, FC-034: both tests use the shapes the spec and the finding named, under LF and CRLF.
- FC-031: the summaries of the new tests and helpers describe what they check. The repair diff holds no `TODO` and no tracker number.

Every other class cannot reach a test-only delta.

Check 10, visible output: the two new expected values are decided by RH5113-006, a requirement the accepted change doc introduced under maintainer answer 2A. The span runs from the first token through the `;`, and trailing trivia is excluded. Lead decision 9 records the same. Neither value is in question.

## Architecture findings
_None._

## Hints
_None._ The `Why:` wording hint of `10-auditor.md` was settled by lead decision 10.

## Follow-up candidates
_None._
