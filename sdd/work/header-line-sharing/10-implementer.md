Role: implementer
Commit: 4420a5f
Verdict: tests pass

Repair round 1. The worklist names the decided behavior (decision 14 of `00-lead.md`: the fix is withheld); it carried no other fix or hoped-for verdict.

## thoenissen/Reihitsu#2252

Nothing to do: the worklist names no finding for it.

## thoenissen/Reihitsu#2251

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | The separate-line fix is withheld when a gap it would replace, in front of the list or behind it, holds anything but whitespace. New private `HoldsOnlyWhitespace` replaces the inline check of the gap in front | SHARED-ATTR-008, SHARED-ATTR-032, SHARED-FIX-003 |
| `tests/Reihitsu.Analyzer.Test/Formatting/RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzerTests.cs` | Tag SHARED-ATTR-008 on `SkippedTextBehindTheListWithholdsTheFix`; nothing else | SHARED-ATTR-008 |

- The gap behind the list is checked only when the fix would replace it, so a syntax error below the list withholds nothing. A comment, directive, or disabled text behind the list is already no violation there (SHARED-ATTR-005), so in that gap the new check withholds the fix only for text the parser skipped.
- The check applies to every separate-line rule of the base, on `main`'s defect as well. The placement on the line of the token behind (RH5523) is unchanged: 09-test-implementer found no input that loses text there.
- No diagnostic changes; the analyzer was not touched.

## Whole run

### Policy owners

- Which gap breaks the placement: `rg -n "HasViolationBehindList|HasViolationInFrontOfList" src -g '*.cs'`: the analyzer base owns it, the code-fix base is the only other caller.
- What the separate-line fix refuses in a gap it replaces: `TryGetFixableAttributeList` through `HoldsOnlyWhitespace`, one check for both gaps.

### Production diff size

Run: 6 files changed, 173 insertions(+), 117 deletions(-). This round: 1 file, 23 insertions, 11 deletions; no new type.

### Deleted special cases

_N/A._

### Tests run

All in Debug, on the committed code.

- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --no-build --configuration Debug --project analyzer --filter "FullyQualifiedName~MustFollowPlacementRules|FullyQualifiedName~RH5114"`: 574 passed, 0 failed; the filter matches the test class of all 15 rules on the base.
- The cost tests of the base (`TargetAttributePlacementCodeFixProviderBaseCostTests`) were not run: the default run leaves them out, so they are not part of a local run.
- `scripts/test.sh --no-build --configuration Debug --project architecture`: 368 passed, 0 failed. It ran while the spec author may still have been editing `sdd/`; it does not confirm that edit.

The two failing cases were not run again before the change; their failure is recorded in 09-test-implementer.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._
