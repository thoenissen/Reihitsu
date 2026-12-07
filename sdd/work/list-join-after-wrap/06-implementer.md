Role: implementer
Commit: a022c7d
Verdict: #2060: tests pass; #2061: tests pass (no production change needed)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue bodies' `Cause` sections are suspected causes; I did not use them. The design follows decision 8 of `00-lead.md`.

## thoenissen/Reihitsu#2060

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | New `IsMultiLineAfterChainLayout(element)`: the one judgment of the chain joins, made by the rewriter's existing `_chainFormatter` (`ChainLineBreakRewriter`). It returns false for an element written on one line, because the chain layout never wraps an unwrapped chain. | FMT-BREAK-061, FMT-BREAK-058 |
| same | `IsMultiLineAfterLaterIndexerParameterJoins` renamed to `IsMultiLineAfterLaterJoins`. Its body is unchanged except that it calls `IsMultiLineAfterChainLayout` after attribute formatting instead of its own copy of the chain visit. | FMT-BREAK-058 (unchanged behavior) |
| same | `CanSafelyCollapseBracketedArguments` (index lists) judges its elements with `IsMultiLineAfterLaterJoins` instead of `IsMultiLineAfterAttributeFormatting`, so a member access joined inside an index element no longer blocks the join in the first pass. | FMT-BREAK-014, FMT-BREAK-061, FMT-PIPE-004 |
| same | `HasElementSplitSignal` (argument, attribute-argument, and parameter lists): a written multi-line element counts only when it still spans lines after `IsMultiLineAfterChainLayout`. An element with attribute lists also counts when it spans lines after `IsMultiLineAfterLaterJoins`, so attribute formatting that opens lines still splits the list. The chain check runs on the element as written, so a line break that attribute formatting would join still counts (FMT-BREAK-027 join unchanged, decision 8). | FMT-BREAK-012, FMT-BREAK-061 |
| same | Summaries of the `_chainFormatter` field, both judgment methods, and `HasElementSplitSignal` rewritten for the new code (FC-031). | — |

Decision 8 is met this way: the member-access judgment has one owner, `IsMultiLineAfterChainLayout`. The FMT-BREAK-012 lists, the index lists (FMT-BREAK-014), and the indexer parameter lists (FMT-BREAK-058) all reach it, and none of them holds a copy. The attribute-list join keeps its output on `main`. The angle-bracket lists (`CollapseDelimitedListToSingleLine`) still use `IsMultiLineAfterAttributeFormatting`, which is out of this run's scope. That remaining judgment and the spec's repeated "judged once … joined" statement are the lead's follow-up candidate from decision 8.

### Policy owners

- `rg -n "new ChainLineBreakRewriter|_chainFormatter\.Visit|_attributeFormatter\.Visit|IsMultiLineAfter" src --type cs`
  - The chain judgment has one owner, `LineBreakListRewriter.IsMultiLineAfterChainLayout`, which holds the only `_chainFormatter.Visit`.
  - The pipeline's own `ChainLineBreakRewriter` sits in `LineBreakPhase.cs:57`, and it is the component whose result is read.
  - The attribute judgment is `IsMultiLineAfterLaterJoins` (FMT-BREAK-058 and FMT-BREAK-014 lists, and attributed elements of FMT-BREAK-012 lists).
  - `IsMultiLineAfterAttributeFormatting` is now used only by the angle-bracket lists.
- No private copy of the chain layout was written. The judgment runs the real `ChainLineBreakRewriter` on the detached element, as FMT-BREAK-058 already did.

### Production diff size

`git diff --shortstat origin/main -- src`: 1 file changed, 42 insertions(+), 18 deletions(-). No new type, no new public member.

### Deleted special cases

_N/A._

### Tests run

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~MemberAccessInsideListElementTests"`
  - Before the change: Failed 32, Passed 19, Total 51, as the test handover states.
  - After the change: Passed 51, Total 51.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~WhenTheFirstArgumentSplitAMemberAccess|FullyQualifiedName~WhenAnArgumentSplitAMemberAccess"`: Passed 10, Total 10.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~CollectionWrappedOnlyBehindTheDotOfAnInvokedMember|FullyQualifiedName~ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperator|FullyQualifiedName~IndexerParameterListJoinTests"`: Passed 41, Total 41.

### Disputed tests or scope

_None._

### Architecture findings

_None new._ The skeptic's finding is handled as decision 8 directs.

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## thoenissen/Reihitsu#2061

No production change. Answer B is today's behavior, and the change keeps it: FMT-BREAK-022 is not decided by `LineBreakListRewriter`. Both new tests pass (see the third command above). No disputed tests, no architecture findings, no follow-up candidates.

## Whole run

- `scripts/format.sh src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs`: Formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project formatter`: Passed 9058, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13958, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 482, Skipped 1, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- No Release build and no warning check; those belong to the cleaner.
