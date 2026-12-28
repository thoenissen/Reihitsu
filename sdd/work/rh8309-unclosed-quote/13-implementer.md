Role: implementer
Commit: 0b42d412a0f0cdf8de6e95bcf2746b0d37c4e668
Verdict: tests pass

Repair round 2, the code's part of finding 1 of 10-auditor.md. The production change is in the commit that adds this handover. The prompt named the auditor's suggestion as a suggestion only; the change below uses the same condition, checked against RH8309-010 and the tests.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` | `WouldMoveUnclosedAttributeValue` asks whether the opening quote token has a non-empty full span, no longer whether it is present, so a value opened by a typographic quote counts as opened. A value with no quote in front of it still does not | RH8309-010, SHARED-FIX-003 |
| same | The documentation comment of the method states the typographic quote, and that a prefixed `cref` value is text only behind a `"` or `'` | RH8309-010 |

That the full span is empty exactly when no quote stands in front of the value rests on the auditor's sweeps (10-auditor.md) and the test rows; no sweep was repeated here.

## Policy owners

- Unclosed quotes: `rg -n "StartQuoteToken|EndQuoteToken" src` finds, besides this provider, only `DocumentationText`, which reads a value.
- The order and the sort of the blocks are unchanged (04-implementer.md).

## Production diff size

`git diff --shortstat origin/main -- src`: 1 file changed, 44 insertions(+), 6 deletions(-). This round: 1 file changed, 6 insertions(+), 4 deletions(-). No new type or public member.

## Deleted special cases

_N/A._

## Tests run

All in Debug.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8309"`: before the change 12 failed, 177 passed, the number 12-test-implementer.md gives; with it 189 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8309"`: 3 passed, 0 failed (Analyzer project; the filter matches nothing in the Formatter project).
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/apply-fix.sh RH8309`, LF and CRLF: the auditor's counterexample gives `no-fix-offered`; the same input with `x=“1"` is sorted.

`scripts/format.sh` changed nothing in the file; afterwards one word of the documentation comment was removed. The Release build was not run.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
