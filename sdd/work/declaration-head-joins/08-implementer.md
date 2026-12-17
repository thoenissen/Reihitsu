Role: implementer
Commit: e066354
Verdict: #2117: tests pass; #2118: tests pass

Follow-up pass for `00-lead.md`, *Decisions taken*, row 18. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the row itself. Inputs: `00-lead.md`, `06-implementer.md` (item 3 of *Disputed tests or scope*), `03-skeptic.md` (16 `ReihitsuFormatter.Format*` call sites, none passes a bare `RefTypeSyntax`/`ScopedTypeSyntax` root), and `07-test-implementer.md`. I did not touch `sdd/` beyond this file. The change doc is unstaged in the working tree because another role is editing it.

## thoenissen/Reihitsu#2117

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | `IsJoinedGap`: `RefTypeKeyword` moved from the `StatementSemicolon` arm, which is guarded by `WouldJoinAcrossUnjoinableTrivia`, to the unconditional arm. The `StatementSemicolon` arm is back to its `main` form. The method summary loses the sentence about a root inside a `ref`/`scoped` type. The class remarks go back to the `main` wording ("except the gap in front of a statement's `;`"), with FMT-UNSUP-024 added to the list of refusals. The clause "and the precheck has then seen the whole gap" is dropped, because a bare `RefTypeSyntax` root is outside *Supported inputs* and the precheck does not refuse it (FC-031) | FMT-BREAK-066, FMT-UNSUP-024 |

This change is not behavior that any caller can see. Per row 18 and `03-skeptic.md`, the removed guard only served a node-level root inside the type. For every reachable owner, FMT-UNSUP-024 refuses a comment, directive, or disabled text in these gaps before the join runs.

### Tests run

`scripts/format.sh` over the changed file: 0 of 1 changed.

No new test pins the removed guard, and none needs one (row 18).

### Disputed tests or scope

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

No change. The `PatternDesignation` arm is untouched. The project runs below cover it.

## Whole run

### Policy owners

- `rg -n "RefTypeKeyword|WouldJoinAcrossUnjoinableTrivia" src`: `JoinedGapUtilities.GetKeywordGapBehind` states `RefTypeKeyword`, and `ContinuationJoinRewriter.IsJoinedGap` joins it. `WouldJoinAcrossUnjoinableTrivia` keeps its other owners: `LineBreakTriviaUtilities`, `AccessorListLayout`, `GenericConstraintLineBreakRewriter`, the `StatementSemicolon` arm, and the analyzer's `TargetAttributePlacementAnalyzerBase`. None of them changed.

### Production diff size

- `git diff --shortstat origin/main...HEAD -- src`, before this round: 5 files changed, 130 insertions(+), 23 deletions(-).
- This round: 1 file changed, 8 insertions(+), 11 deletions(-).
- No new type.

### Deleted special cases

_N/A._ The run declares a shape unsupported (escalation 10), but this round deletes no change-doc *Special cases* entry. The guard removed here was this run's own addition from 91282cd, not a pre-existing special case.

### Tests run (whole projects, Debug)

- `scripts/test.sh --configuration Debug --project formatter`: Passed 9728, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 16510, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 501, Skipped 1.
- `scripts/test.sh --configuration Debug --project core`: Passed 1007.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302.

The Release build still fails on RH2009 in `JoinedGapUtilities.cs:259` (`07-test-implementer.md`). This round did not touch that file. The lead routes it to the cleaner.

### Architecture findings

_None._
