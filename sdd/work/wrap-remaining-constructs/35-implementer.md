Role: implementer
Commit: 597479b
Verdict: tests pass

Repair round 2, findings 2 and 3 of `32-auditor.md` (decisions 25 and 26), for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together. The prompt named the requirements to implement, and no fix, suspected cause, or hoped-for verdict. The 43 red tests were red as `34-test-implementer.md` says (33 analyzer, 10 formatter) and pass now.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `ReihitsuFormatter.cs` | `FormatContext` gives the phases `CaptureRootConstruct(contextNode)`, so a context gets every construct fact a target gets. A local used once is inlined, because RH2111 reported the type at 501 of 500 lines | FMT-PIPE-024, RH5111-004, RH5111-006 |
| `ReihitsuFormatterHelpers.cs`, `FormattingContext.cs` | Comments only: the facts are also those of a context | FMT-PIPE-024 |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider.cs` | `IsParenthesizedBranchInJoinedConstruct` withholds the fix: the outermost conditional is, through its parentheses, the `true` or `false` branch of another one, and the joined-construct fact holds for it | RH5308-007 |

No code of the RH5111 fix changed. RH5308's check is a walk over the parentheses; the facts are read only when it finds such a branch.

## Policy owners

- Facts about the construct a root stands in: `rg "CaptureRootConstruct"` finds one owner, `ReihitsuFormatterHelpers`, now with three callers: target, context, and RH5308's check, which reads the fact instead of a copy of it.
- What a nested branch is: `rg "is ParenthesizedExpressionSyntax"` in the formatter and the code fixes finds `TernaryLineBreakRewriter.GetNestedConditional` (private, from the outer conditional down) and the new check (from the inner one up). Both look through parentheses alone.

## Production diff size

- Run (`git diff --shortstat origin/main...HEAD -- src`): 369 files changed, 6800 insertions(+), 2116 deletions(-)
- This round: 4 files changed, 35 insertions(+), 9 deletions(-). No new type, public member, or dependency.

## Deleted special cases

_N/A._

## Whole-document output

The only production change on a formatter path is in `FormatContext`, which only `FormatNodeInDocumentWithContextAsync` reaches. Checked with the command-line tool built before and after the change, on copies of all 2,444 tracked `.cs` files:

| Maximum line length | Files changed, before and after | Difference between the two outputs |
|---|---|---|
| 150 | 0 and 0 | none |
| 60 | 2,052 and 2,052 | none |

Seven files with syntax errors are skipped in every run. The run at 60 makes the wrap work on most files; at 150 alone the comparison would show little.

## Tests run

Release builds, no warning. The whole formatter project was run because the lead's prompt asks for it, which the role file otherwise leaves to the validator.

| Command | Result |
|---|---|
| `scripts/test.sh --no-build --project formatter` | 13,113 passed |
| `scripts/test.sh --no-build --project analyzer --filter` RH5308, RH5111, and every other fix that passes a context: RH5112, RH5201, RH5115, RH5116, RH3208, RH7101 | 1,232 passed |
| `scripts/test.sh --no-build --project architecture` | 367 passed |

Not run: the cost tests (`TestCategory=Cost`), which `scripts/test.sh` leaves out of these runs, those of the formatter project included; the other analyzer tests; and the Core, CLI, tooling, playground, and self-hosting projects. The formatter and architecture runs shared the machine with the output comparison.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

## Processes and files

The two tool builds and the formatted copies are in `/tmp/impl35`.
