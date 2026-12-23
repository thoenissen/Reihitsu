Role: implementer
Commit: 58d5f9d
Verdict: tests pass

The prompt carried no intended fix; decision 12 of `00-lead.md` is carried out here.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | New list `DocumentationEntryKinds` (`SummaryDocumentationKinds` and the extension block) | SHARED-DOC-020 |
| same | New `GetDescribableParameterNames`: the names `<param>` elements are paired with; `__arglist` and an unnamed receiver keep a position without a name; the `value` of a `set` or `init` accessor comes last | SHARED-DOC-015, SHARED-DOC-021 |
| same | New `GetMismatchedElements` (the pairing loop) and `GetUnnamedElements` (the name filter), one owner each (decision 12) | SHARED-DOC-015, SHARED-DOC-016 |
| same | Summaries of `ParameterOwnerKinds` and `TypeParameterOwnerKinds` name what the remaining rules use them for; the lists are unchanged | - |
| `RH8102…Analyzer.cs`, `RH8109…Analyzer.cs` | Use the shared kinds and pairing helper; the early return for a declaration without parameters or type parameters is gone | RH8102-001, RH8109-001 |
| `RH8103…Analyzer.cs`, `RH8110…Analyzer.cs` | Use the shared kinds and name filter | RH8103-001, RH8110-001 |
| `RH8202…Analyzer.cs` | Uses the shared kinds; explicit interface implementations are no longer skipped | RH8202-001 |

`GetParameters` and the three existing kind lists return what they returned before, so RH8101, RH8104, RH8108, RH8111, RH8030, and RH8203 are unaffected. The code fix of RH8202 is unchanged.

## Policy owners
- Pairing and name filter: `rg -n 'GetNameAttributeValue\(|GetMismatchedElements|GetUnnamedElements' src -g '*.cs'` — both decisions only in `DocumentationAnalysisUtilities`; the four rules call it. The analyzers no longer read the `name` attribute themselves.
- Checked declarations: `rg -n 'DocumentationEntryKinds' src -g '*.cs'` — one definition, five registrations.
- `value` of a setter: `rg -n 'SetAccessorDeclaration' src/Reihitsu.Analyzer src/Reihitsu.Core -g '*.cs'` — the other hits concern accessor bodies, accessor order, modifiers, and auto-properties; none decides about parameters.

All new members are `internal` members of a type that SHARED-DOC already names under `Code owners`; no spec row changes.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 95 insertions(+), 81 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.
- Before the change, the filter of `05-test-implementer.md`: 73 failed, 200 passed of 273, as handed over.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation.RH81|FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation.RH82|FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation.RH80"`: 926 passed, 0 failed. This includes the ten classes of the handover and the fixed-source half of the RH8202 tests.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None_ new. The one of `03-skeptic.md` is resolved (decision 12).

## Follow-up candidates
_None._
