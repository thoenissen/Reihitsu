Role: auditor
Commit: 18663dad6a6426386efb0f2213a69d1a2db64c58
Verdict: findings

Finding 13 is closed. One new finding, a test gap in the method beside the five that `54-test-implementer.md` broke. No defect was found in the code or the specs. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Whole run

thoenissen/Reihitsu#962, #1533, and #2111 share the tested code, so there is one section. The step adds nothing to the issues' own requirements.

## Scope

Head `18663dad6a6426386efb0f2213a69d1a2db64c58`, `origin/main` `a957f4a0e3e1f8742b7f13e68f853665b469e08b` (equal to `git ls-remote`, merged). Repair delta against `b2e18023e05a337b551cfb037b1108746fb3315a`.

- **Shape:** outside `sdd/work`, `b2e1802..4c083a8` is two test files with 397 added lines and none removed. Scope did not grow.
- **Merge:** the 17 paths of thoenissen/Reihitsu#2478 and the paths of the run have none in common. The run's patch has the same `git patch-id` before and after the merge.
- **Copy:** built and tested only in a copy of the head outside the repository, with 29 conditions switchable, 15 of them from the table in `54-test-implementer.md`. `timing.log` has no line of these runs.
- **Taken from others:** the green Release build and default test run on this head (`56-validator.md`).

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 13 | closed | With either whitespace skip removed (B2, B6), exactly the three new indented cases fail. They are the three the finding suggested: nothing, a `// c` line, and a blank line in front. The fourth member, a block indented at the top of a file, has no test; it reaches the same two skips, which are now pinned |

10, 11, and 12 stay closed; what they cover did not change.

**Mutant table of `54-test-implementer.md`.** I repeated B2, B4, B5, B6, B14, C1, C3, C4, D4, D7, D8, D10, and E1. Each fails exactly the tests its row names, and nothing else of the 360 tests with `UsingDirective` in the name. D6 and E5 survive as stated, also in the 492 RH720x tests, and change no output of the ten inputs I built.

**Decision 38.** Nothing here speaks against it.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 14 | medium | `ReihitsuFormatterUsingDirectivesTests`; `UsingDirectiveOrderingRewriter.LeadLastDirectiveWithItsDocumentationComments`, the condition `isLedByInsertedLine \|\| directivesWithBlankLineAboveComment.Contains(last)` | FC-003, FC-017 | – | PR-introduced | No test pins, on the path of the RH7201 to RH7207 fixes, the blank line above a comment that already leads the directive a moved comment joins. See *Finding 14* | Owner: test implementer. Pin the first two members below with `AssertOrganizes`; the third fits in the same step |

### Finding 14

FMT-USING-006 leaves this blank line to FMT-USING-010: it stays where one stood in the source, and none is written where none stood. Whole-document formatting writes it in the blank-line phase in any case, so only the fix path shows a mistake here. The spec example is pinned by `CommentPlacedAboveItsDirectiveGoesBelowTheCommentThatLeadsTheDirective`, which formats the whole document.

```csharp
using System.Linq;

// About Text
using System.Text; /// a
using System.IO;

class C
{
    int x;
}
```

On the head, the fix path writes the right output:

```csharp
using System.IO;
using System.Linq;

// About Text
/// a
using System.Text;

class C
{
    int x;
}
```

Without the second half of the condition, the blank line above `// About Text` is lost, against FMT-USING-010. All 14,289 formatter tests outside the cost category and the 492 RH720x analyzer tests still pass.

The members, all right on the head. "Tests" means those two sets:

| Case on the fix path | Change that breaks it | Tests |
|---|---|---|
| A comment leads the directive, blank line above it in the source (also with a `/// m` lead in a namespace, and with a lead below a file header) | second half of the condition removed: the line is lost | pass |
| The same without the blank line in the source | condition always true: a line is added | pass |
| The directive has another indentation than the block's first one (`  using System.Text; /// t` in a block indented by four) | `directivesStartingTheirLine.Add(ledDirective)` removed: `/// t` stands in column 4, its directive in column 2 | pass |
| No comment leads the directive | D7, D8 | fail, as they should |

The third member is a rare shape; it is listed because the same step can pin it.

Medium because it is a missing test for code this run adds. It does not repeat 12 or 13: those are about joining two `///` comments, this one about the blank line above a lead, in another method. It is the same kind of gap, though. The table of `54-test-implementer.md` covers the five methods it names and leaves out `LeadLastDirectiveWithItsDocumentationComments` and `UsingTrailingTriviaBuilder.RemoveComments`. I broke their other conditions as well, so the enumeration is complete for these two:

- **Killed:** the declaration behind the block not checked, the detaching comment ignored, the detaching comment always asked for, nothing left to move not checked, the source index not kept, and the three branches of `RemoveComments`.
- **Survives without an effect:** the early return for a directive that stays last. No output changed in the ten inputs, five of which have that shape.
- **Not run:** the early return for a directive without a documentation comment. The later check for an empty list returns in the same cases.

## Guard scope

_N/A — no guard changed; the table of `48-auditor.md` holds._

## Policy ownership

_N/A — no policy changed; the table of `48-auditor.md` holds._

## Assertion adequacy

Every expected value follows from the requirement named in the row. Names, summaries, and tags fit what the tests do.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HeaderAndLeadWithACommonElementBecomeOneCommentInAnIndentedBlock`, 2 rows | one comment, laid out in the first run (FMT-USING-010, FMT-DOC-004) | B2, B6 | `AssertRuleResult`: exact text, second run, every phase, LF and CRLF | adequate |
| `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneCommentInAnIndentedBlock` | the same below a blank line (FMT-USING-006) | B2, B6 | `AssertRuleResult` | adequate |
| `EndRegionBelowACommentInTheHeaderStaysTheEndOfItsRegion` | the header stays whole and in order (FMT-USING-012); FMT-BLANK-013 frames the region | B4 | `AssertRuleResult` | adequate |
| `EndRegionAboveACommentInTheHeaderStaysTheEndOfItsRegion` | the same with the comment below | B5 | `AssertRuleResult` | adequate |
| `CommentPlacedAboveADirectiveBelowABlankLineGetsOneBlankLine` | exactly one blank line above the moved comment (FMT-USING-006) | D7, D8 | `AssertOrganizes`: exact text of the fix path, LF and CRLF | adequate |
| `CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope` | scope indentation (FMT-USING-003), no space left at the line's end (FMT-CLEAN-010) | D4, D10, E1 | `AssertOrganizes` | adequate |
| `HeaderAndLeadThatBecomeOneCommentKeepTheirIndentation` | both lines at the block's whitespace (FMT-USING-011), text as written | B14 | `AssertOrganizes` | adequate |
| `NoBlankLineIsWrittenBelowAnotherKindOfCommentBehindADirective`, 2 rows | no blank line for a `//` or `/** */` comment (FMT-USING-010) | C4, C3 | `AssertOrganizes` | adequate |
| `CommentsAroundABlockEndingWithWhitespaceAreSeparated` | the block's ending stays, the whitespace included, and one blank line follows (FMT-USING-007) | C1 | `AssertOrganizes` | adequate |

`undecided output`: none.

## Failure classes dismissed

- FC-031, FC-034, FC-035: the summaries describe the tests, and the expected values come from the requirements above.
- FC-010, FC-033: `AssertRuleResult` covers the second run and every phase, both helpers LF and CRLF. `AssertOrganizes` has no second run; `54-test-implementer.md` ran one for each of its tests.
- Every other class: no compiled production code of the run changed, so the dismissals of `48-auditor.md` hold.

## Architecture findings

_None._ Finding 14 is local to the tests: one component owns the decision and decides it right.

## Hints

_None._

## Follow-up candidates

_None._
