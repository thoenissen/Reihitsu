Role: implementer
Commit: fa1f91e
Verdict: tests pass

The prompt carried no intended fix and no hoped-for verdict. Before the change, the handed-over filter gave 69 failed and 137 passed of 206, as the test implementer states.

## thoenissen/Reihitsu#2252

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | New `EndsHeaderElement`: the token is the `;` of an extern alias directive, a using directive, or a file-scoped namespace head | RH5114-001, SHARED-ATTR-031, FMT-BREAK-064 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/MemberLineStartRewriter.cs` | `FollowsHeaderSemicolon` calls it instead of its private list of kinds; same decision | FMT-BREAK-064 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.cs` | Every directive, the first one included, is compared with the token in front of it | RH5114-001, RH5114-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` | Rewrites the gap behind that token, found through the analyzer's method | RH5114-003, SHARED-USING-010 |

A using directive behind another one whose semicolon is missing is still compared (decision 4 of `00-lead.md`). This rests on reading the code: no test covers it, and `apply-fix.sh` skips a file with a syntax error.

## thoenissen/Reihitsu#2251

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Base/TargetAttributePlacementAnalyzerBase.cs` | The comparison with the token behind the list is `HasViolationBehindList`; new `HasViolationInFrontOfList` for a list of the compilation unit | SHARED-ATTR-004, SHARED-ATTR-005, SHARED-ATTR-031 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | Asks these two methods which gaps to rewrite, and rewrites only those, in one application | SHARED-ATTR-032 |

- The fix is withheld when the gap in front of the list holds anything but whitespace. For comments this repeats what SHARED-FIX-017 decides; it also covers text the parser skipped, which the rewrite would delete.
- The fix now rewrites the gap behind the list only when that gap breaks the rule. This applies to all rules that share the base; the diagnostics they report did not change.

## Whole run

### Policy owners

- Which token ends a header element: `rg -n "ExternAliasDirectiveSyntax" src -g '*.cs'` finds `EndsHeaderElement` as the one owner, now also used by `MemberLineStartRewriter`. The other hits, `JoinedGapUtilities`, `RegionDirectiveUtilities`, and `SyntaxIndentationUtilities`, decide other questions.
- Which gap of a list breaks the placement: `rg -n "HasViolationBehindList|HasViolationInFrontOfList" src -g '*.cs'` finds the analyzer base as owner and the code-fix base as its only other caller.
- Where a split-off directive is indented: `UsingDirectiveOrderingUtilities.GetLineIndentation`, unchanged.

### Production diff size

`6 files changed, 160 insertions(+), 116 deletions(-)`; no new type.

### Deleted special cases

_N/A._

### Tests run

All in Debug, on the committed code.

- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --no-build --configuration Debug --project analyzer --filter "FullyQualifiedName~MustFollowPlacementRules|FullyQualifiedName~RH5114"`: 569 passed, 0 failed.
- `scripts/test.sh --no-build --configuration Debug --project formatter --filter "FullyQualifiedName~LineStartTests|FullyQualifiedName~UsingDirective|FullyQualifiedName~AttributeList"`: 1050 passed, 0 failed.
- `scripts/test.sh --no-build --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --no-build --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed, 0 failed.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

### Disputed tests or scope

- No test is disputed.
- Scope: `SyntaxTokenPositionUtilities.EndsHeaderElement` is a new public member of `Reihitsu.Core`, and `MemberLineStartRewriter` of the formatter changed to use it, although the change doc changes no formatter output. The alternative is a second copy of the list of kinds in the analyzers. It has no Core test of its own; the RH5114, RH5501, RH5503, and FMT-BREAK-064 tests exercise it.

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond those in `00-lead.md`.
