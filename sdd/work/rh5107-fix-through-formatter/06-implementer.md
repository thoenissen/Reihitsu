Role: implementer
Commit: a10ba14 (base; the production change and this handover are in the commit that adds this file)
Verdict: tests pass

My prompt named the issue, slug, lane, branch, head, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs` | The hand-written text edit (comma-line removal, `anchorColumn` from the first parameter) is gone. The fix now lays out the whole `ParameterListSyntax` through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, with the parameters as parts, the way the RH5109 fix does. `FormatsThroughFormatter` is `true`, so the base withholds the fix in a document with a syntax error. | RH5107-003, SHARED-FIX-011, SHARED-FIX-013, FC-030 |
| same | The guard is now list-wide. `HasCommentBehindCommaOnItsLine` and the gap-only check are replaced by the same three checks RH5109 uses: `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(list)`, `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`, and `ReihitsuFormatter.FindUnsupportedSyntax(list)`. | RH5107-004, SHARED-FIX-013 |
| same | The guard's verdict is memoized once per list (`ConditionalWeakTable<ParameterListSyntax, StrongBox<bool>>`), following the per-tree verdict caches in `ReihitsuCodeFixProviderBase`. Every reported comma of a list shares that verdict. Without the memo, Fix All was quadratic: `DocumentOrderFixAllProvider` registers the fix once per reported comma, and each registration ran three O(n) walks of the list. | *Cost on the analyzer path*, FC-046 |
| same | The Fix All provider changed from `WellKnownFixAllProviders.BatchFixer` to `DocumentOrderFixAllProvider.Create(new RH5107…Analyzer())`, the provider used by the other formatter-delegating list fixes (RH5101, RH5109). | Decision 11, SHARED-FIX-002 |
| same | The class summary and method summaries were rewritten to describe the new code (FC-031). `SkipHorizontalWhitespace` was removed because nothing uses it now. | FC-031 |

No new type and no new public member.

## Policy owners
- `rg -n "LeadingAndInteriorContainsCommentOrDirective|HoldsTabInFrontOfALineOfAPart|FindUnsupportedSyntax\(" src --type cs`. Each check has one owner: `SyntaxNodeUtilities` (Core), `ConstructPartsCodeFixUtilities` (CodeFixes/Core), and `ReihitsuFormatter`/`PrecheckPhase`. RH5107 calls these owners and keeps no private copy of them. The same three-check composition also appears in RH5109 (same `ParameterListSyntax`), RH5101, RH5102, and others. See *Disputed tests or scope*.
- Layout: `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` → `ReihitsuFormatter`. The provider has no column or line-break computation of its own. It has no "never a single line" check either (decision 9).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` gives `1 file changed, 54 insertions(+), 122 deletions(-)`, measured as the working-tree diff before the commit, because the earlier commits of the run touch no `src`. No new type.

## Deleted special cases
_N/A._ No shape is declared unsupported (escalation 10 answered A).

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5107|FullyQualifiedName~RuleDocumentation|FullyQualifiedName~AnalyzerPackageMetadata"`:
  - before the memo: 141 passed, 1 failed (`ApplyingFixAllGrowsLinearlyWithTheNumberOfParameters`, ratio 47.1 against bound 20);
  - after the memo, the cost tests alone (`~RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests`): 2 passed.
- `scripts/test.sh --configuration Debug --project analyzer`: 15397 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 282 passed.

## Disputed tests or scope
- No test is disputed.
- Adjacent note, scope only: RH5107 and RH5109 now carry the same `GetParts` and the same three-check guard for the same `ParameterListSyntax`. These are the same policy written twice: two call sites of shared owners, not two copies of an owner. Putting them in one shared helper would touch RH5109, which is outside this run's files. I left it. The lead decides whether it is a follow-up.

## Architecture findings
_None._ The finding the run was started for (the RH5107 fix and the line-break phase both owned the list's layout) is resolved by this change.

## Follow-up candidates
- Possibly: extract the parameter-list guard and parts that RH5107 and RH5109 share into one helper (see above). Small, about 20 lines.
- Other formatter-delegating fixes whose analyzer can report several diagnostics in one construct, and that use `DocumentOrderFixAllProvider` without a memoized guard, would pay the same quadratic cost under Fix All. I did not check which ones report more than one diagnostic per construct.
