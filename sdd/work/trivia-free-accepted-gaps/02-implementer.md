Role: implementer
Commit: 85dc1be
Verdict: tests pass

Inputs: thoenissen/Reihitsu#2231 (read through `gh api`), `00-lead.md`, `01-test-implementer.md`. Tooling lane: no spec and no requirement IDs. My prompt carried no intended fix or suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/TriviaFreeMeasurement.cs` | Each differing gap is classified as accepted or not. `break-missing` is accepted when A's line at the left token, A's line at the right token, and B's line holding the joined gap each have at most `LineLimit` = 150 characters (`TextLine.Span.Length`, so indentation counts and the line ending does not). `blank-missing` is accepted when `IsBetweenStatementsArmsOrElements` holds: the owner is a `Block` and both children are statements, or the left child is a comma and the owner is a `SwitchExpression` with an arm on the right, a `CollectionExpression` with an element on the right, or a `CollectionInitializerExpression` / `ArrayInitializerExpression` with an expression on the right. The file passes when every differing gap is accepted and A, written with B's trivia in the accepted gaps (`WriteWithAcceptedGaps`), equals B after `Normalize`. Without accepted gaps this is the old text comparison. | #2231 (tooling, no ID) |
| `src/Reihitsu.Tooling/TriviaFreeGapDifference.cs` | New `IsAccepted` property and constructor parameter. | #2231 |
| `src/Reihitsu.Tooling/TriviaFreeFileResult.cs` | XML doc of `Differences`: a passed file can now hold accepted gaps. | #2231 |
| `src/Reihitsu.Tooling/TriviaFreeCommand.cs` | `AddGapClasses` takes a label and a filter. The corpus block lists `differing gap classes: <n>` (gaps that are not accepted) and then `accepted gap classes: <n>`, both in the same form (files, example). The quotable line adds `, <G> accepted gaps`, where `<G>` counts every accepted occurrence in every file, whether the file passed or failed. | #2231 |
| `scripts/README.md` | Trivia-free section: the pass condition now mentions accepted gaps. A new paragraph defines both accepted kinds and the 150 limit, and says the limit is fixed because the formatter has no line-length setting. Also covered: the two report lists and the new quotable line. | #2231 "Done when" 1 |
| `sdd/policy.md` | *Formatter completeness*, measurement bullet: what counts as an accepted gap, that a file with only accepted gaps passes, and the new quotable line. | #2231 "Done when" 1 |

I also updated the summaries of `TriviaFreeCommand` (class), `WriteCorpusReportAsync`, `AddGapClasses`, `Compare`, `GetGapDifferences`, and the class summary of `TriviaFreeMeasurement` (FC-031).

## Policy owners
- `rg -n "LineLimit|MaxLineLength|LineLength\b" src --glob '*.cs'` found only the new `TriviaFreeMeasurement.LineLimit` and the unrelated RH2111 type-line analyzer. `rg -n "maximumLineLength|MaximumLineLength" src` found nothing, and `rg -n "150" src/Reihitsu.Formatter --glob '*.cs'` found nothing. The formatter has no line-limit owner to reuse, and the `reihitsu.json` setting the issue mentions does not exist, so the limit is a constant.
- Gap classification has one owner, `TriviaFreeMeasurement`. The report only reads `IsAccepted`.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 146 insertions(+), 19 deletions(-). No new type. New members: `TriviaFreeGapDifference.IsAccepted`, plus the private `TriviaFreeMeasurement.LineLimit`, `FitsLineLimit`, `IsBetweenStatementsArmsOrElements`, and `WriteWithAcceptedGaps`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"`: Passed 48, Failed 0.
- `scripts/test.sh --configuration Debug --project tooling`: Passed 372, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 295, Failed 0.
- `scripts/build.sh --configuration Debug` gave one RH5029 warning on my new multi-line `var isAccepted` declaration. I added the blank line. I did not rebuild in Release; that is the cleaner's step. `scripts/format.sh` over the four files changed nothing.

### Run on the default corpora (`scripts/trivia-free.sh`, exit 0; the Scruffy clone worked)
- `src/`: `passed: 5 / 980 (0.5 %)`, differing gap classes 40, accepted gap classes 14.
- `https://github.com/thoenissen/Scruffy (42aefdfcf994)`: `passed: 5 / 885 (0.6 %)`, differing gap classes 39, accepted gap classes 18.
- `TRIVIA-FREE: 10 / 1865 passed (0.5 %), 5523 accepted gaps`
- Baseline on c6b8eb0 (before this change, same corpora and commit): `TRIVIA-FREE: 10 / 1865 passed (0.5 %)`, with 5 / 980 and 5 / 885. **The pass rate did not change.**
- Largest accepted classes: src/ has `blank-missing in Block` 609, `break-missing in LogicalAndExpression` 494, and `break-missing in ConditionalExpression` 418. Scruffy has `break-missing in SimpleMemberAccessExpression` 1396, `blank-missing in Block` 1282, `break-missing in ArgumentList` 249, and `blank-missing in SwitchExpression` 74.
- Why the rate stays the same: almost every file still holds a differing gap the issue does not accept. In src/ these are `blank-missing in ClassDeclaration` (4531 in 818 files), `blank-missing in FileScopedNamespaceDeclaration` (969 in 969 files), and `blank-missing in CompilationUnit` (940 in 938 files). Scruffy shows the same pattern: 2775 / 878 / 795.

## Disputed tests or scope
- The issue's premise that accepting these gaps lets the pass rate move does not hold on the default corpora (see above). The issue's purpose, counting these gaps as accepted, is met. Its expectation that the rate changes is not. That is the lead's call for `Closes` versus `Refs`.
- Interpretation I chose for "A's line holding the gap's construct": both A lines next to the gap (the left token's line and the right token's line) must fit. The test implementer found no input that tells this apart from other readings.
- `ArrayInitializerExpression` counts as "collection elements" for `blank-missing`. No test covers it, because the test implementer found such a gap unreachable today. `blank-missing in SwitchSection` (3 in src/) is not accepted, following the issue's literal "statements of a block" and decision 3 in `00-lead.md`.

## Architecture findings
_None._

## Follow-up candidates
- The trivia-free measurement cannot exceed about 1 % while authored blank lines between type members, and the ones that `FileScopedNamespaceDeclaration` / `CompilationUnit` own, count as failures. The first group: `sdd/specs/formatter/blank-lines.md` says the phase neither inserts nor removes blank lines between type members, which is the same kind of kept-not-derived blank line as the accepted ones. The second group: about one per file, probably the blank line between the usings / namespace / type, not checked further. Whether either group should be accepted or closed in the formatter is a question for the issue tracker, not for this run.
