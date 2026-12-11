Role: implementer
Commit: ef48b68b8560df7fbc9b45a947e3c4c8e4752571
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the handovers, the change doc, and FMT-BREAK-064 / FMT-USING-003.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/MemberLineStartRewriter.cs` | The member loop is now a generic `EnsureElementsStartOnSeparateLines<TElement>` with a per-list predicate. `EnsureMembersStartOnSeparateLines` uses it with the old empty-global-statement predicate (behavior unchanged). New `EnsureHeaderDirectivesStartOnSeparateLines` (extern aliases and usings of a compilation unit, a namespace, and a file-scoped namespace) and `EnsureFileAttributeListsStartOnSeparateLines` (compilation unit attribute lists) move an element onto its own line when the token in front is the `;` of an extern alias, a file-scoped namespace head, or a using directive (`FollowsHeaderSemicolon`). A using behind a using is left to the using phase (FMT-USING-003); an element behind `{` is not touched (FMT-BREAK-002). The gap is placed by `TokenGapNormalizer.NormalizeGapBeforeToken`, as for members, so a comment behind the `;` stays on its line and no blank line is added. Class summary and the member method's remarks updated (FC-031). | FMT-BREAK-064 |

The RH7201–RH7207 fixes run the using phase alone, which I did not touch, so their output is unchanged (FMT-USING-003 / FMT-USING-007; `RFU` and `RH7203` tests pass).

The `]` cause of FMT-BREAK-064 (a file attribute list behind a file attribute list) is not decided in the new code: `AttributeTargetFormattingRewriter` already places the token behind every attribute list (FMT-BREAK-027), and `AttributeListBehindAnAttributeListStartsItsOwnLine` passes. Adding it here would have been a second owner of that gap (FC-015).

## Policy owners
- `rg -n "NormalizeGapBeforeToken\(" src/Reihitsu.Formatter src/Reihitsu.Core` — `BracePlacer`, `LineBreakBlockRewriter` (statements), `LineBreakInitializerRewriter`, `MemberLineStartRewriter` (members, now also header elements). The header line start reuses the member path; no private copy.
- `rg -n "\.Externs|\.WithExterns" src/Reihitsu.Formatter src/Reihitsu.Core` — only `MemberLineStartRewriter` (new). No other component decides the gap in front of an extern alias.
- The gap between two usings: `UsingDirectiveOrderingPhase` (FMT-USING-003), excluded by `FollowsHeaderSemicolon`.
- The token behind an attribute list: `AttributeTargetFormattingRewriter` (FMT-BREAK-027), reused, not copied.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 139 insertions(+), 26 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.HeaderElementLineStartTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterUsingDirectivesTests"` — Passed: 71, Failed: 0 (before: 23 failed).
- `scripts/test.sh --configuration Debug --project formatter` — Passed: 9219, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer` — Passed: 15325, Failed: 0 (includes RH7203).
- `scripts/test.sh --configuration Debug --project architecture` — Passed: 282, Failed: 0.
- `scripts/test.sh --configuration Debug --project cli` — Passed: 482, Skipped: 1, Failed: 0.
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s)`.

## Disputed tests or scope
- Documentation gap, not a test dispute: the `LineBreakPhase` row of `sdd/formatter-architecture.md` and the `LineBreakPhase` class summary say "one member per line in member declaration lists" and do not mention header elements. I left both unchanged (neither method body nor doc is part of the handed-over scope); the lead may route a one-line addition to the spec author or the cleaner.

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond the three in `00-lead.md`.
