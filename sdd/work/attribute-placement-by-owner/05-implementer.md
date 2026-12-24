Role: implementer
Commit: f47a271
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | `TryResolveLayoutTarget` gives a `param:`/`typevar:` list on another node that node's own target. `IsAttributeListOnSingleLinePropertyAccessor` had no caller left outside the class and is folded into `IsAttributeListOnInlineAutoPropertyAccessor` | SHARED-ATTR-028, SHARED-ATTR-006 |
| `src/Reihitsu.Formatter/.../AttributeTargetFormattingShared.cs` | summary only | – |
| `src/Reihitsu.Analyzer/Base/AttributeTargetRuleAnalyzerBase.cs` | `IsAttributeListInScope` resolves the target itself and is `protected internal`, so the code fix calls it | SHARED-ATTR-027, SHARED-ATTR-028 |
| `src/Reihitsu.Analyzer/Base/TargetAttributePlacementAnalyzerBase.cs` | the inline auto-property exemption is part of the scope; `PlacementMode` replaces the two mode methods | SHARED-ATTR-006 |
| `src/Reihitsu.Analyzer/Base/TargetAttributeListShapeAnalyzerBase.cs` | the split exemption is part of the scope; `GetMergeGroup` is the one statement of which lists are merged | SHARED-ATTR-014, SHARED-ATTR-015 |
| RH5530 analyzer | own mode override removed; the base exemption applies | RH5530-001 |
| RH5531 analyzer | every target in scope on an inline auto-property, merged there, split elsewhere | RH5531-001, RH5531-002 |
| RH5513, RH5514 analyzers | signature only | – |
| both `TargetAttribute…CodeFixProviderBase.cs` | scope, mode, and merge group come from the rule's analyzer; no copy left | decision 9 |
| `TargetAttributeListShapeCodeFixProviderBase.cs` | the single fix and Fix All share `ApplyCodeFixesAsync`, one pass over the owners; the merges of one owner run one after another | SHARED-FIX-002, SHARED-ATTR-018 |
| the 31 rule providers of both bases | `Analyzer` instead of target, mode, and overrides | decision 9 |
| `squad/deferred/attribute-list-in-scope-check-three-copies.md` | deleted | decision 9 |

## Policy owners

- `rg "IsAttributeListInScope\(|ResolveListShapeMode\(|GetMergeGroup\(|PlacementMode \{" src`: declared in the three analyzer bases, overridden in the analyzers of RH5513, RH5514, RH5530, RH5531; the code-fix bases only call them. The formatter keeps its own `AttributeTargetFormattingShared.ResolvePlacementMode`/`ResolveListShapeMode`, as before.
- `rg "IsAttributeListOnInlineAutoPropertyAccessor\(" src`: declared in Core, called by the two analyzer bases and RH5531's analyzer, by no code fix.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 42 files, 302 insertions, 565 deletions. No new type, no new public member; one public Core method removed.

## Deleted special cases

_N/A._

## Fix All cost

Fix All in document scope, Release build, time from `GetFixAsync` to the changed text, the analysis before it not counted. "Before" is the batch Fix All of `main`. The range is that of three alternating process runs, except RH5531 (one process run per state, the 1,000-row the better of two applications). Members are methods or records of 5 to 6 lines.

| Case | Diagnostics | Lines | Before | After | Left before / after |
|---|---|---|---|---|---|
| RH5514 split | 1,000 | 6,011 | 3.7–4.3 s | 0.2–0.6 s | 0 / 0 |
| RH5514 split | 2,000 | 12,011 | 12.6–15.6 s | 0.5–0.6 s | 0 / 0 |
| RH5524 merge, two lists | 1,000 | 5,011 | 2.0–2.5 s | 1.9–2.6 s | 0 / 0 |
| RH5524 merge, two lists | 2,000 | 10,011 | 5.3–6.4 s | 6.9–8.5 s | 0 / 0 |
| RH5524 alternating targets | 2,000 | 5,011 | 4.1–5.5 s | 4.2–4.6 s | 1,000 / 0 |
| RH5524 alternating targets | 4,000 | 10,011 | 15.5–17.7 s | 13.9–19.2 s | 2,000 / 0 |
| RH5531 merge | 1,000 | 6,011 | 2.3 s | 1.2 s | 0 / 0 |
| RH5531 merge | 2,000 | 12,011 | 7.9 s | 4.2 s | 0 / 0 |

- The two-list merge at 2,000 diagnostics is slower than before in every one of the three pairs.
- The merge still grows faster than the document. On 2,000 merges the tree rewrite took 0.3 s; one run of Roslyn's elastic formatting on its result, called directly, took 3.2 s of the 8.4 s. The rest was not broken down.
- `DocumentOrderFixAllProvider`, which the skeptic named, was built and measured first: 16.7 s and 68.9 s for the split, 4.6 s and 16.5 s for the two-list merge, at 1,000 and 2,000 diagnostics (one process run). It converged as well and was dropped for its cost.
- No committed test measures any of this.

Fix All was also compared with the single fixes applied one after another from the top, on six fixtures under LF and CRLF (nested local functions, several lists on one line, comments in the gaps, three alternating targets, unknown and `type:` targets): the text is equal in all twelve. One fixture is an input where every fix is withheld.

## Tests run

Before the change, the handed-over classes: 69 failed, 847 passed (the test handover counts 820 rows in total, this filter ran 916; the 69 red agree).

After, all in Debug:

- `scripts/test.sh --project analyzer`, filter `.RH550`, `.RH551`, `.RH552`, `.RH5530`, `.RH5531`, `TargetAttribute` (the placement cost tests included): 971 passed.
- `scripts/test.sh --project core --filter "FullyQualifiedName~AttributeTargetUtilities"`: 33 passed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Attribute|FullyQualifiedName~Typevar"`: 672 passed.
- `scripts/test.sh --project architecture`: 368 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed.

The Debug build of the solution has no warning.

## Disputed tests or scope

- **Limit of decision 9.** The shared owner needs no new type, but it was built without reporting back first, although its inserted lines exceed 100: about 165 of the 302, 62 of them the two changed lines in each of the 31 providers. It was judged by growth: the production code shrinks by 263 lines. If the limit means inserted lines, the lead's decision is still open; the commit is not pushed.
- **Fix All went beyond a provider swap.** Decision 5 is met by a pass of its own in the shape base (`CreateFixAllProvider`, as RH3002 and RH7101 use it), because of the cost above.
- **Two further deferred entries describe behavior this run changes**: `accessor-attribute-on-one-line-owner-with-accessor-body.md` and `param-typevar-list-sharing-a-declaration-line-unreported.md`. Decision 9 names neither, so both are untouched.

## Architecture findings

_None._ The one of the skeptic is resolved by decision 9.

## Follow-up candidates

_None._
