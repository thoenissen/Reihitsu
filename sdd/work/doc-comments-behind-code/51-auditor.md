Role: auditor
Commit: b2e18023e05a337b551cfb037b1108746fb3315a
Verdict: findings

One finding, a test gap in the condition that finding 12 is about. No defect was found in the code or the specs. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Whole run

thoenissen/Reihitsu#962, #1533, and #2111 share the tested code, so there is one section. The step adds nothing to the issues' own requirements.

## Scope

Head `b2e18023e05a337b551cfb037b1108746fb3315a`, `origin/main` `487bdf74d1a9c8d5ae7716af2b7ea3f3f0f7954c` (equal to `git ls-remote`, an ancestor of the head). Repair delta against `a76d5a91911d6f2b1e9dfe79157ea689b6c390bd`: outside `sdd/work` one test file with 91 added lines and none removed, commit c1d58c1. Scope did not grow.

- Built and tested only in a copy of the head, `/tmp/aud51.20Kq`, with `JoinDocumentationComments` and `ContinuesDocumentationComment` made switchable. Nothing ran in the repository, and `timing.log` has no line of these runs.
- Taken from others: the green Release build and architecture tests (`50-test-implementer.md`).

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 12 | closed | The three places it lists, a blank line, a `//` line, and a directive, each have a case. With "nothing stands in front" in place of `EndsLine`, exactly these three cases of 2,227 fail; without the change all pass. With only `EndOfLineTrivia` accepted, the `#pragma` row fails, so that row is not a copy of the `// c` row |

10 and 11 stay closed; what they cover did not change.

The expected values follow from the requirements: one comment (FMT-USING-010, first bullet), laid out as one summary (FMT-DOC-004, FMT-DOC-008), the header kept at the top (FMT-USING-009, FMT-USING-012), the comment of the new last directive below its lead (FMT-USING-006), and the groups (FMT-USING-002). Names, summaries, and tags fit what the tests do.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 13 | medium | `UsingDirectiveAdjacentDocumentationCommentTests`; the two whitespace skips in `UsingDirectiveOrderingRewriter.JoinDocumentationComments` | FC-003, FC-017 | #12 | PR-introduced | No test joins two `///` comments in an indented block. See *Finding 13* | Owner: test implementer. Pin the join with an XML element that spans both comments in a namespace with braces, with nothing, a blank line, and a `//` line in front of the first comment |

### Finding 13

`JoinDocumentationComments` skips whitespace twice: in front of the first comment (`SkipWhile`) and between the two (`FindLastIndex`). All join tests stand in column 0, where neither skip does anything. The indented rows of the class pin only comments that are not joined.

```csharp
namespace N
{
    /// <summary>h
    using Microsoft.Win32;
    /// v</summary>
    using System;

    class C
    {
        int x;
    }
}
```

| Build | First run for `using System;` | Second run |
|---|---|---|
| Head | `/// <summary>`, `/// h`, `/// v`, `/// </summary>` | unchanged |
| Either skip removed | `/// <summary>h`, `/// v</summary>` | writes the head's output |

So a change that breaks FMT-PIPE-004, FMT-PIPE-021, and FMT-USING-010 in every indented block stays green. With either skip removed, these pass: 2,227 formatter tests on using directives, documentation comments, and the round trip, 5,524 further formatter tests (both removed at once), and the 492 RH720x analyzer tests. The rest did not run.

The members, each run through `AssertRuleResult` in the copy:

| Case | Head | First skip removed | Second skip removed | Pinned today |
|---|---|---|---|---|
| Namespace with braces, nothing in front | right | fails | fails | no |
| The same, blank line in front | right | fails | fails | no |
| The same, `// c` in front | right | fails | fails | no |
| Block indented at the top of a file, `// c` in front | right | fails | fails | no |
| Indented, the first comment behind a `/* */` or `/** */` comment: not joined | right | – | – | yes, 8 rows |
| Indented, the first comment behind a directive: a blank line (`ContinuesDocumentationComment`) | right | – | – | yes, a Fix All scenario of RH720x |

Medium because it is a missing test for code this run adds; the output is right in every case. It repeats #12 as `squad/roles/auditor.md` defines it: the same decision, on a member #12 did not name.

## Guard scope

_N/A — no guard changed; the table of `48-auditor.md` holds._

## Policy ownership

_N/A — no policy changed; the table of `48-auditor.md` holds._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` | one comment where the first stands below a blank line | the two lines as written, or two comments in a phase's tree | `AssertRuleResult`: exact text, second run, every phase, LF and CRLF | adequate; column 0 only (finding 13) |
| `HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment`, 2 rows | the same below a `//` line and a directive | the same | `AssertRuleResult` | adequate; column 0 only (finding 13) |

Joining always, the other wrong condition, fails 12 older cases.

`undecided output`: none.

## Failure classes dismissed

- FC-031, FC-034, FC-035: the summaries describe the tests, the inputs have the shape of finding 12, and the values come from the requirements above.
- FC-010, FC-033: the helper covers the second run, LF and CRLF, and every phase.
- Every other class: no compiled production code changed, so the dismissals of `48-auditor.md` hold.

## Architecture findings

_None._ Finding 13 is local to the tests: one component owns the decision and decides it right.

## Hints

_None._

## Follow-up candidates

_None._
