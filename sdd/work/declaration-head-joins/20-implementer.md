Role: implementer
Commit: see the commit that adds this file (the production change and this handover are one commit)
Verdict: #2117: tests pass; #2118: tests pass

Repair round 2, auditor finding 1 (`16-auditor.md`), as redirected by the maintainer's answer to escalation 10 (row 22, "A yes, unsupported") and decisions 21–25. The prompt itself named no fix. However, `00-lead.md`'s worklist says how the implementer should carry out the change ("widens the precheck, no guard on the `ref`-type gap"). I treated that as an intended fix and set it aside. I took the behavior from FMT-UNSUP-024 at c22fe53 and from the tests at 0bcc701. The implementation they need turns out to be the same thing.

## thoenissen/Reihitsu#2117

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.DeclarationType.cs` | `FindTriviaInsideDeclarationType`: a `RefTypeSyntax` or `ScopedTypeSyntax` node owns itself. Its inside is read with the existing `FindTriviaBetweenTokensOfType`, wherever the node stands, and nested types are included. The method still runs once per descendant from `AddLastCandidates`, so a `ref` type in a type argument, `typeof`, `default`, `sizeof`, a cast, `as`, `stackalloc`, a using alias, a base type, a constraint, or a nameless `catch` is refused with the existing reason and location. An input that holds only a part of the `ref` type holds no owner (FMT-UNSUP-003). I rewrote the summary, which had said "No type of one owner lies inside the type of another". A declaration's `ref` type is now looked at by both owners. `SelectFirst` keeps the earliest trivia, so the answer does not change. The file summary is widened too. | FMT-UNSUP-024, FMT-UNSUP-003 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | Doc comments only: the summary of `DeclarationTypeCommentReason` and the shape list in the summary of `AddLastCandidates` now name the `ref` or `scoped` type. The reason text is unchanged (decision 25). | FMT-UNSUP-024 |

No change in `ContinuationJoinRewriter` or `JoinedGapUtilities`. The `RefTypeKeyword` arm stays unconditional, as the change doc's *Special cases* / *Deleted* entry requires; that guard was not in HEAD (removed in 6a6ba92). The auditor called two comments stale. With the widened refusal, both are now true as written:
- `ContinuationJoinRewriter`'s remarks: "No gap it joins holds a comment … (FMT-UNSUP-011, FMT-UNSUP-017, FMT-UNSUP-024)".
- `JoinedGapUtilities`' summary: "the gaps inside a `ref` or `scoped` type as the inside of a declaration's type (FMT-UNSUP-024)".

## thoenissen/Reihitsu#2118

No change. The project runs below cover it.

## Whole run

### Policy owners

- `rg -n "RefTypeSyntax|ScopedTypeSyntax" src --type cs`:
  - `JoinedGapUtilities.GetKeywordGapBehind` states the gap.
  - `PrefixKeywordSpacingRule` handles the spacing of a lambda's `ref`. That is a different decision.
  - `PrecheckPhase.FindTriviaInsideDeclarationType` is the new owner of the refusal.
- The refusal of trivia inside a type still has one owner: `FindTriviaInsideDeclarationType` / `FindTriviaBetweenTokensOfType`. I added no private copy.

### Production diff size

- `git diff --shortstat origin/main...HEAD -- src` before this round: 5 files changed, 136 insertions(+), 22 deletions(-).
- This round: 2 files changed, 14 insertions(+), 7 deletions(-).
- No new type.

### Deleted special cases

The change doc's *Deleted* entry is the `WouldJoinAcrossUnjoinableTrivia` check in the `JoinedGap.RefTypeKeyword` arm. It is fulfilled: HEAD's `ContinuationJoinRewriter.IsJoinedGap` has no such check, because 6a6ba92 removed it and this round does not restore it. I found no further special case.

### Tests run

- Before the change, `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~UnsupportedRefTypeCommentTests"`: Failed 457, Passed 23, as handed over.
- After the change, `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~UnsupportedRefTypeCommentTests|FullyQualifiedName~DeclarationKeywordJoinTests|FullyQualifiedName~UnsupportedDeclarationTypeCommentTests"`: Passed 601, Failed 0.
- `scripts/format.sh` over both changed files: 0 of 2 changed.
- `scripts/build.sh` (Release): 0 warnings, 0 errors.
- `scripts/test.sh` (default set, Release), all passing:

| Project | Passed | Skipped |
|---|---|---|
| Analyzer | 16657 | 0 |
| Formatter | 10279 | 0 |
| Core | 1007 | 0 |
| CLI | 509 | 1 |
| Architecture | 302 | 0 |
| Tooling | 365 | 0 |
| Playground | 175 | 0 |

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._
