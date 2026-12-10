Role: skeptic
Commit: ef13bf15056ef551232d7874a6525a6b6ea6348f
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside.

## Premise

The premise is real, and so is the issue's claim about `CodeFixResources.cs` (both properties exist, at lines 212–224).

- `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx` lines 234–242 define `RH4116Title` and `RH4118Title` ("Fix casing"). `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.cs` lines 212–214 and 222–224 expose them as `internal static string RH4116Title => GetString(nameof(RH4116Title));` and the same for RH4118.
- No code-fix provider exists for either rule. `src/Reihitsu.Analyzer.CodeFixes/Rules/Naming/` has RH4110–RH4115 and RH4117, but no RH4116 or RH4118 file. The specs `sdd/specs/analyzer/RH4116.md` and `RH4118.md` say `Code fix | None`. The rule pages `documentation/rules/RH4116.md` (line 20) and `RH4118.md` (line 22) explain that no fix is offered on purpose: renaming a tuple element changes every place the value is read. So the entries are not being kept for a planned fix.
- **References.** For each of the 235 `CodeFixResources` properties I ran `rg "CodeFixResources\.<Name>\b" src tests`, leaving out `CodeFixResources.cs` itself. Only `RH4116Title` and `RH4118Title` have no reference. Every other title is referenced only from files whose names start with its own rule ID.
- **`nameof`.** The only `nameof` uses are inside each property's own getter.
- **Reflection.** The only reflection consumer is `tests/Reihitsu.Analyzer.Test/Resources/CodeFixResourcesTests.cs` (`AllPropertiesShouldNotBeNullOrEmpty`). It loops over all properties of the class without naming any, so it does not depend on these two.
- **Resource-manager lookups.** The `ResourceManager` is private (`_resourceManagerInstance`, read only by the private `GetString`), and no other code looks up code-fix resources by key.
- **Analyzer-side resources.** `AnalyzerResources.resx` 474/486 hold `RH4116Title` and `RH4118Title` too. Those are separate entries, looked up by ID in `src/Reihitsu.Analyzer/Base/DiagnosticAnalyzerBase.cs:50`. They stay.
- **Visibility.** A `CodeFixResources` string reaches a user only as a code-action title that a provider registers. No provider uses these two, so neither text can ever be shown. Removing them changes no visible output.
- **Reachability (*Supported inputs*).** The issue is about dead source, not about an input a component mishandles. The claim to check is "nothing reads these entries", and it holds.
- **Compiler check.** I deleted both entries from both files in a scratch worktree (`git worktree add --detach /tmp/skeptic-wt HEAD`, now removed) and ran `scripts/build.sh` (Release):
  - First attempt: build FAILED. The deletion left two blank lines in a row, and RH5023 reports that as an error in Release: `CodeFixResources.cs(211,1): error RH5023: Code must not contain multiple blank lines in a row` (and the same at 217,1). This is a fact about how the deletion must look, not a defect of the premise.
  - After collapsing the doubled blank lines: `Build succeeded. 0 Warning(s) 0 Error(s)`.
  - Then `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Resources|FullyQualifiedName~RH4116|FullyQualifiedName~RH4118|FullyQualifiedName~AnalyzerPackageMetadataTests"`: `Passed! - Failed: 0, Passed: 54`.

The clone is shallow (52 commits), so history cannot show when or why the entries were added. The issue does not claim a regression, so history is not needed as evidence.

## Mechanism and candidates

Mechanism: `CodeFixResources.resx` and `CodeFixResources.cs` hold a `<ID>Title` entry for every rule ID that had a title entry added. Whether a code-fix provider for that ID exists is never checked. So an entry whose rule has no provider stays in the assembly, and no code reads it.

What decides membership is the set of `<ID>Title` keys in `CodeFixResources.resx` compared with the set of rule IDs that have a code-fix provider under `src/Reihitsu.Analyzer.CodeFixes/Rules/`. Enumeration at `ef13bf1`:

- resx `<data>` keys outside the template comment (lines 3–61, which hold `Name1`, `Color1`, `Bitmap1`, `Icon1`): 235. Properties: 235. The two key sets are equal.
- All 235 keys have the form `RH####Title`. None has a suffix letter, and there is no non-title key.
- Rule IDs with a provider file: 233. IDs with a title but no provider: exactly `RH4116` and `RH4118`. IDs with a provider but no title: none.

## Breaking inputs

These are failure classes that can reach this change:

- **FC-016 (sibling instances).** I enumerated the whole class above. It has exactly two failing members, `RH4116Title` and `RH4118Title`. The other 233 title entries hold, because each is referenced by its own provider.
- **FC-036 (reach through `nameof` or reflection).** Checked. The only reflection consumer is `CodeFixResourcesTests`, which loops over the properties generically, and `nameof` is used only inside each property.

No matrix under *Matrices for every change* applies. The change removes no token in a rewrite, handles no Roslyn node type, touches no code fix or formatter phase, and adds no walk on the analyzer path. The other failure classes cannot reach a change that only removes two unreferenced resource entries.

Candidate inputs for the test implementer (`coverage-first.md`):

| Candidate | Expected | Existing test that pins it |
|---|---|---|
| A code-fix `<ID>Title` entry whose rule has no code-fix provider (today `RH4116Title`, `RH4118Title`) | must not exist | none found. `CodeFixResourcesTests.AllPropertiesShouldNotBeNullOrEmpty` checks only that each property is non-empty. The analyzer counterpart `AnalyzerResourcesTests.EveryRuleResourceBelongsToAShippedAnalyzer` covers `AnalyzerResources` only. |
| A code-fix `<ID>Title` entry whose rule has a provider (the other 233) | stays | covered as a side effect: each provider references its own title property, so removing one fails to compile |
| `AnalyzerResources` `RH4116Title` / `RH4118Title` and their `MessageFormat` entries | unchanged | `AnalyzerResourcesTests.EveryAnalyzerPublishesTheResourcesItsDiagnosticIdNames`, `AnalyzerPackageMetadataTests` (both pass with the two code-fix entries removed, see above) |
| RH4116 / RH4118 diagnostics | unchanged | `RH4116TupleElementCasingAnalyzerTests`, `RH4118TupleArgumentNameCasingAnalyzerTests` (pass with the entries removed) |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx` | must change: remove `RH4116Title` and `RH4118Title` |
| `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.cs` | must change: remove the two properties. The file must not be left with two blank lines in a row, or RH5023 fails the Release build. |
| Analyzers RH4116 / RH4118 and `AnalyzerResources.resx` | must stay |
| Code fixes and Fix All | not involved (no provider for either rule, and no other provider touched) |
| Formatter, `Reihitsu.Core`, CLI | not involved |
| Rule pages `documentation/rules/RH4116.md`, `RH4118.md` | must stay (they already say no code fix is offered) |
| Specs `sdd/specs/analyzer/RH4116.md`, `RH4118.md` | must stay. No spec mentions `CodeFixResources`; I searched `sdd/specs` for it. |
| `Release.ruleset` (RH4116/RH4118 entries at 177/179) | must stay (they configure the analyzer rules) |
| `binaries/Reihitsu.Analyzer.CodeFixes.dll` | must stay (it is rebuilt only by `/bump-version`) |
| Tests | `CodeFixResourcesTests` is the place a test of this class would belong. Whether one is written is under *Internal choices*. |

## Refuse option

- **Refuse, meaning keep the entries.** Cost: zero production lines. The two unreachable strings stay in the shipped CodeFixes assembly, and the next audit will report them again. There is no input class here, so "rare" does not apply.
- **Requested change.** Delete 6 lines from the resx and about 10 from `CodeFixResources.cs`. No new type or mechanism. It is smaller than keeping a standing exception.
- **Declaring a shape unsupported.** Not an option: the change involves no formatter or code-fix shape.
- **Other simpler option.** Remove the entries without a new test. This is the remaining choice and is weighed under *Internal choices*. No `Reihitsu.Core` helper is relevant: the change adds no guard.

## Output questions

_None._ Neither string can be displayed today, because no provider registers it.

## Internal choices

1. **Whether to add a test that fails while an orphan code-fix title exists.**
   - With a test, the test is a reproduction that fails at `ef13bf1` on exactly `RH4116Title` and `RH4118Title`. It matches the analyzer side, where `EveryRuleResourceBelongsToAShippedAnalyzer` already guards `AnalyzerResources`. It would also catch the next rule added with a code-fix title but no provider.
   - Without a test, the diff is only the deletion. This is a valid coverage-first outcome only if the lead treats this as cleanup, not as a defect needing a reproduction. No existing test would catch the class returning.
   - Recommendation: write the test. Whichever is chosen, no visible output changes.
2. **Lane.** No spec requirement is broken: no spec covers `CodeFixResources`. So by `sdd/README.md`'s definition this is dead-code cleanup rather than a code/spec difference. `bug-fix` is still the narrowest lane that admits a production `.cs` change without a change doc, and no change doc is needed because nothing visible changes. Recommendation: keep `bug-fix`.

## Issue goals

The issue is `agent-filed`. I would keep every goal; none needs to be dropped:

- **"Remove the two dead code-fix resource entries, or confirm they are kept on purpose."** Remove them. The rule pages state on purpose that no fix exists, so nothing is kept for one. No visible change.
- **Question "referenced anywhere, including through `nameof` or reflection?"** Answered: no. See *Premise*.
- **Question "are other entries also defined for rules that have no code-fix provider?"** Answered: no, the class has exactly these two members. See *Mechanism and candidates*.
- **"Release build stays warning-free and all tests pass."** Keep. It is generic but harmless. Note that the build fails if the deletion leaves two blank lines in a row (RH5023).
- **"No analyzer resource and no rule behavior changes."** Keep. It matches *Surfaces*.

## Architecture findings

_None._ The resx and the hand-written property list repeat the same key set, but they agree today (235 and 235), and the build plus `CodeFixResourcesTests` catch a mismatch between them. What has no guard is the link between a code-fix title and an existing provider. That is a coverage gap, weighed under *Internal choices* 1, not a structural defect of the kinds `findings.md` names.

## Follow-up candidates

_None._ `AnalyzerResources.resx` and `CodeFixResources.resx` are the only `.resx` files under `src/`. The analyzer one already has an orphan test (`EveryRuleResourceBelongsToAShippedAnalyzer`).
