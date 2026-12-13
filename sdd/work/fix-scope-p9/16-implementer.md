Role: implementer
Commit: a50951e
Verdict: tests pass

Repair round 1, decisions 23, 25 and 26. My prompt named the change it wanted: the production side of decisions 23, 25 and 26, and no production change for decision 24 unless a test needed one. None did. It carried no suspected cause and no hoped-for verdict. I worked from `00-lead.md`, `13-auditor.md`, `14-spec-author.md`, `15-test-implementer.md`, `09-implementer.md`, and RH5110-003, RH5417-003 and FMT-PIPE-038 as amended in eeebd57.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | `RegisterCodeFixesCoreAsync` also withholds the fix where `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, declaration, GetParts, keepsLinesAboveParts: false)` holds. This is the existing shared check; the `false` matches the `keepsLinesAboveParts: false` that `ApplyCodeFixAsync` passes. | RH5110-003 (decision 23), SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider.cs` | For a property or indexer with an accessor list, `GetParts` adds the token run behind the accessor list's `}` as one more part (`GetTokenRunPart(member, accessorList.CloseBraceToken, default)`). That run is a property's initializer, `=` through `;`. Where nothing is behind `}`, the run is empty and adds no part. I updated the summary to match. | RH5417-003 (decision 25) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | The `KeepsLineBreaksIn` guard in `IsMultiLineAfterChainLayout` and its summary sentence are removed. The file is back to `origin/main`. | FMT-PIPE-038 (decision 26) |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | `KeepsLineBreaksIn` is removed. The guard was its only reader. `_keepsLineBreaks` stays, because `KeepAfterLineBreakRewriter` still reads it. | FMT-PIPE-038 (decision 26) |

FC-031: I re-read the summaries of RH5417's `GetParts` (updated) and `IsMultiLineAfterChainLayout` (back to main's text). `RegisterCodeFixesCoreAsync` of RH5110 is `<inheritdoc/>`, and its body has no comment.

## Policy owners
- Tab withholding for parts: `rg -n "HoldsTabInFrontOfALineOfAPart" src --glob '*.cs'` finds one owner, `ConstructPartsCodeFixUtilities`. Its callers are RH3005, RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417, the parameter-list helper, and now RH5110. I wrote no private copy.
- Token-run parts: `rg -n "GetTokenRunPart" src --glob '*.cs'` finds one owner, `ConstructPartsCodeFixUtilities`. RH5417 reuses it.
- Kept-part predicates: `rg -n "KeepsLineBreaksIn|_keepsLineBreaks" src --glob '*.cs'` now finds only `KeptParts._keepsLineBreaks`, which is set in `Mark` and read in `KeepAfterLineBreakRewriter`.

## Production diff size
- `git diff --shortstat origin/main -- src`: 13 files changed, 290 insertions(+), 66 deletions(-). The file count is unchanged, because `LineBreakListRewriter.cs` now matches main and `KeptParts.cs` is still changed.
- This round: 4 files changed, 10 insertions(+), 20 deletions(-). No new type and no new member. One member is removed: `KeptParts.KeepsLineBreaksIn`.

## Deleted special cases
_N/A._

## Tests run
All runs are Debug.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraints|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces"`: `Passed! - Failed: 0, Passed: 404, Total: 404`. This includes the 4 tests from `15-test-implementer.md` that were failing, each under LF and CRLF.
- formatter: `Passed! - Failed: 0, Passed: 9603, Total: 9603`. That is one fewer than round 0's 9604, because the decision-26 test was deleted.
- architecture: `Passed! - Failed: 0, Passed: 302, Total: 302`.
- core: `Passed! - Failed: 0, Passed: 1007, Total: 1007`.
- analyzer: `Passed! - Failed: 0, Passed: 16482, Total: 16482`.
- `scripts/format.sh` over the three edited source files: `Formatted 0 of 3 file(s).`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
