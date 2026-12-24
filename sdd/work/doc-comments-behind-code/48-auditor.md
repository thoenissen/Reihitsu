Role: auditor
Commit: a76d5a91911d6f2b1e9dfe79157ea689b6c390bd
Verdict: findings

One finding: a test gap. No defect was found in the code or the specs. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Whole run

thoenissen/Reihitsu#962, #1533, and #2111 share the changed code, so there is one section. The step adds nothing to the issues' own requirements.

## Scope

Head `a76d5a91911d6f2b1e9dfe79157ea689b6c390bd`, `origin/main` `487bdf74d1a9c8d5ae7716af2b7ea3f3f0f7954c` (equal to `git ls-remote`, an ancestor of the head). Repair delta against `64e1431391ddc00d47a0868b4bc83ac6c3255fce`: 637d18a, 859022e, 73493ab. `scripts/lane-check.sh behavior-change`: confirmed.

- Scope did not grow. The merge 6fa73c4 brings scripts, a squad note, and a tooling test; in `src`, the delta is one condition and its comments.
- Taken from others: the green Release build and the test results of 45 to 47. Not read: `49-spec-checker.md`.
- Own inputs in `/tmp/aud48.N3S7`: 22,000 generated using blocks from a new generator (15 surroundings, 26 leads, 14 trailing comments, every line in a column of its own). Each was formatted twice, in LF and CRLF, with the tree of every phase compared to its text. 12,000 of them also ran on 64e1431 and on `main` (62a9563, the build of the third audit).
- `scripts/apply-fix.sh` for RH7201 to RH7207 on seven inputs: every reported one was fixed in one iteration, in LF and CRLF.
- **Not in `timing.log`:** three `scripts/test.sh` runs, and a fourth that hit my time limit, in a copy of the tree under `/tmp/aud48.N3S7/mut` (finding 12). I started them without the timing prefix the prompt asks for. In the repository itself I ran no `scripts/build.sh` or `scripts/test.sh`.

Result besides the finding: no exception, no unstable output, no lost comment, no LF/CRLF difference, no whitespace at a line end.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 10 | closed | Every member it listed holds. In 12,000 blocks, 835 outputs of 64e1431 have a `///` line in another column than the block, and 7 of the head; those 7 are the case in *Hints*, which joins nothing. Behind a `/* */` comment that spans lines, behind `/* */ /** */`, and in a nested namespace it holds too. RH7201 and RH7207 place the comment at its directive |
| 11 | closed | The repeated text is rejected and the two allowed trees are accepted, each pinned by a row. Of the 1,129 blocks whose two comments the helper accepts in the using phase, the first comment stands behind `{` or a comment, or above a blank line, in every one. The shape of decision 34 is still rejected, which is the safe side |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 12 | medium | `UsingDirectiveAdjacentDocumentationCommentTests`; the condition in `UsingDirectiveOrderingRewriter.JoinDocumentationComments` | FC-003, FC-017 | – | PR-introduced | No test joins two `///` comments where the first one starts its line below something else. See *Finding 12* | Owner: test implementer. Pin the join below a blank line, a `//` line, and a directive, each with an XML element that spans both comments |

### Finding 12

The condition has three cases in front of the first comment: nothing, something that ends its line, something that does not. Tests cover the first and the last. All existing join tests have the header on the first line of the file.

I replaced `.All(SyntaxTriviaUtilities.EndsLine)` with "nothing stands in front" in a copy of the tree. Every test I ran there passes: 2,224 formatter tests on using directives, documentation comments, and the round trip, 10,278 further formatter tests, and 2,055 analyzer tests with RH720x, RH5114, and RH50xx in the name. The rest did not run.

The middle case is the common one, because a directive that starts a new group has a blank line in front of its lead:

```csharp
using System;
/// <summary>m
using Zeta; /// t</summary>
using Beta;

class C
{
    int x;
}
```

| Build | First run for `using Zeta;` | Second run |
|---|---|---|
| Head | `/// <summary>`, `/// m`, `/// t`, `/// </summary>` | unchanged |
| Changed copy | `/// <summary>m`, `/// t</summary>` | writes the head's output |

So a change that breaks FMT-PIPE-004, FMT-PIPE-021, and FMT-USING-010 there stays green. The same holds with `// c` or `#pragma warning disable CS1` above a header `/// <summary>h`. The head is right in all three. Of 3,000 generated blocks, the changed copy leaves two comments in 144 where the head joins them.

Medium because it is a missing test for one side of a condition this step adds; nothing is wrong in the output.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The first comment starts its line (`JoinDocumentationComments`) | the leading trivia in front of it, last item that is no whitespace | `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`, which `KeptDocumentationComments` reads | Agree: an end of line, a `///` comment, and a directive end a line, a `/* */` comment that spans lines does not. The span leaves out the token in front, where a comment on that token's line is settled and trails the token | ok |
| Two comments where the first one trails a token | trailing trivia in front, leading trivia behind | the bullet of FMT-USING-010 | Agree, unchanged | ok |
| `StandsBehindBraceOrComment` (test helper) | the text in front of the comment on its line | the condition above | Agree; a comment that trails a `;` is rejected | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What becomes of two `///` comments that the reorder brings together | `JoinOrSeparateDocumentationComments`; the seven code fixes reach it through `OrganizeUsingDirectivesInDocumentAsync` | one owner |
| What ends a line | `SyntaxTriviaUtilities.EndsLine` in `Reihitsu.Core`, reused | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CommentMovedBelow…StandsInTheColumnOfTheBlock`, `LeadOfTwoLines…`, 10 rows | column of the second comment | any other column | `AssertRuleResult` | adequate; written left and right of the block |
| `CommentBelowOneBehindADelimitedCommentStaysOnItsOwnInEveryPhase` | two comments in the tree | one | `ObservedPipeline` | adequate |
| `HeaderAndLead…BecomeOneComment` | one comment where the first starts its line | two | `AssertRuleResult` | first line of the file only (finding 12) |
| `RH7207…FixPutsACommentBelowALead…` | column and order in the fix | another line | `Verify` | adequate |
| `PhaseTreeRoundTripTests`, 6 new rows | the exception and nothing else | a wrong answer | `FindDifference` | adequate |
| `TwoCommentsThatLoseWhatStoodBetweenThem…`, 1 new row | two comments in the tree | one | `ObservedPipeline` | adequate |

`undecided output`: none. Every changed expected value follows from FMT-USING-006, FMT-USING-010, and FMT-DOC-003.

## Failure classes dismissed

- FC-001, FC-002, FC-015: guard scope and policy ownership above. FC-016: the members of finding 10 were generated anew.
- FC-004, FC-005, FC-019 to FC-021: every generated comment and directive is in the output.
- FC-006, FC-022 to FC-027, FC-029: the step changes trivia in front of using directives only.
- FC-007 to FC-009, FC-012, FC-030: RH7201 to RH7207 converge in one action; the blank line between two comments of one lead behaves as on 7252c77 (from `43-auditor.md`).
- FC-010, FC-011: second pass in every input; no new loop.
- FC-028, FC-033: the fixes cover the path that runs no other phase.
- FC-031: the changed summaries and the spec text describe the code. FC-032: 47 measured this code. FC-035: 45 takes the values from the requirements.
- FC-046: head and 64e1431 take the same time. The new walk runs only when two `///` comments meet, a few times per directive. See *Hints*.
- FC-013, FC-014, FC-018, FC-034, FC-036 to FC-045: out of reach of this change.

## Architecture findings

_None._ Finding 12 is local to the tests.

## Hints

- **A run that moves onto another line's start.** The hint of `43-auditor.md` about `/* a */ using Alpha;` has two more members: a block that starts on the line of `{`, and one on the line of an extern alias. `{ using Zeta;`, `  /// v`, `  /// w`, `  using Beta;` becomes `{ /// v` with `/// w` left in column 2. No comments are joined; `/// v` and `/// w` are one comment in the source, and FMT-DOC-003 keeps its later lines. `main` writes the same in its first run and repairs it in its second; the head keeps it. The same inputs show that a `///` comment, not only an ordinary one, leaves its directive in the `{ using Alpha;` candidate of `00-lead.md`.
- **97 of the 22,000 blocks fail the tree comparison,** in the 12,000 the same 49 as on 64e1431: 48 are ordinary comments of that candidate, one is the shape of decision 34.
- **Cost of thousands of separate comments.** 2,000 pairs of `/// m` and `// n` in front of one directive take 7.1 s on the head and 2.4 s on `main`; both grow about quadratically. 64e1431 equals the head, so it is not this step. In a method body the ratio is the same (4,000 pairs: 23 s and 7 s). One measurement each, on a busy machine.

## Follow-up candidates

- `issue` candidate already in `00-lead.md` (`{ using Alpha;`): extend it by the `;` of an extern alias and by `///` comments (first hint). It relocates a comment; also on `main` in the first run; no corpus file checked.
