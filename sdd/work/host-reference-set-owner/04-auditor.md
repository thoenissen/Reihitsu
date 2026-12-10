Role: auditor
Commit: 647e9ed794a89edaebf4b715234217b05e03ec2a
Verdict: pass, text cleanup

No intended fix, suspected cause, or hoped-for verdict was in my prompt.

## Scope
Full audit of thoenissen/Reihitsu#2082 (lane tooling). Head 647e9ed (checked out, clean tree); base `origin/main` 29cc7289901d2a032ab268ec7ecadc47e109711d, equal to `git ls-remote origin refs/heads/main` and an ancestor of the head. The code diff (17 files, 7b76004) is what `01-implementer.md` describes; the commits after it change only `sdd/work/`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Tooling/FixtureRunner.cs:592-593` | FC-031 (a comment states a wrong fact; check 8) | – | PR-introduced | The new comment explains the kept copy with "this shipped tool must not reference a test project". `Reihitsu.Tooling` is not shipped: its csproj sets `<IsPackable>false</IsPackable>`, and `scripts/README.md` calls it "a non-packable project inside `Reihitsu.sln`" that the repository scripts run. The decision to keep the copy holds; only the stated reason is wrong. Comment-only: `scripts/verify-text-only.sh` (all other changed C# files excluded) reports FixtureRunner.cs as 2260 identical tokens with only comment and layout trivia changed, so the fix cannot reach compiled behavior | State the real reason, for example that this production tool under `src/`, which the repository scripts run, must not reference a test project |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Skip an empty path entry | `HostMetadataReferences.GetPaths`: `Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)` over the whole `TRUSTED_PLATFORM_ASSEMBLIES` string; `null` gives `[]` | `FixtureRunner.cs:595` `Where(path => string.IsNullOrEmpty(path) == false)`; `RewriteBindingUtilitiesTests.cs:777` `RemoveEmptyEntries` | Same set of entries kept in all three (an empty entry is dropped, a whitespace entry is kept in all three). The Core.Test copy casts with `(string)` and so throws on a host without the variable where the owner returns `[]`; see Hints | ok |
| `SelfHostingSolution.AddTrustedPlatformAssemblyReferences` early return | Removed `string.IsNullOrWhiteSpace` guard; `GetPaths()` now decides | — | Differs only for a variable that is whitespace only, which no .NET test host produces | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Host reference set (`rg -n TRUSTED_PLATFORM_ASSEMBLIES`, `rg -n MetadataReference.CreateFromFile` over `*.cs`) | Owner `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs` (`GetPaths`, `Create`), called from 10 Analyzer.Test files, `PipelineInvariantTests.Compile`, `AnalyzerViolationReportTests.CreateCompilation`, `SelfHostingSolution.AddTrustedPlatformAssemblyReferences`. Kept copies: `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:777` (`CompileRoot`) and `src/Reihitsu.Tooling/FixtureRunner.cs:594` (`CreateProject` area), each with a comment naming the owner and why it stays. `SelfHostingSolution.cs:314` builds references from its own path set, which takes the owner's paths. No other site | Two copies justified by project boundaries (Core.Test references only `Reihitsu.Core`; Tooling must not reference a test project) and aligned on the empty-entry policy, as the issue's "Done when" allows. ok (apart from finding #1's wording) |

## Assertion adequacy
_N/A — the diff adds and changes no test or assertion; the moved helper is exercised by its callers' existing tests (implementer ran the default set and the self-hosting tests that use `CreateCompilation` and `SelfHostingSolution`)._

## Failure classes dismissed
- FC-001 to FC-003, FC-044 — the only predicate is the empty-entry filter, checked above; no requirement qualifier and no boundary beyond empty/non-empty, which no test host varies.
- FC-004, FC-005, FC-019 to FC-021, FC-038 to FC-043 — no trivia edit, no formatter phase, no code fix, no unsupported shape.
- FC-006, FC-022 to FC-030, FC-036, FC-045 — no rewrite, rename of a user symbol, or type reading; the type move is test code, and every caller compiles (cleaner's Release build: 0 warnings, 0 errors).
- FC-007 to FC-009, FC-018 — no code fix changed.
- FC-010 to FC-014 — no formatter or analyzer behavior changed.
- FC-015, FC-016 — checked under Policy ownership: one owner, two documented copies with the same filter.
- FC-017, FC-033 to FC-035 — no test added or changed.
- FC-031 — every changed method's summary checked (`Compile`, `CreateCompilation`, `AddTrustedPlatformAssemblyReferences`, `CompileRoot`, the moved helper's summaries): they describe the new code; the one wrong statement is finding #1.
- FC-032 — no project result reused across a compiled change that could flip it; the change is test plumbing.
- FC-037 — the FixtureRunner change is proven text-only by `scripts/verify-text-only.sh`, not by grep.
- FC-046 — `Create()` is called per compilation as before; it now materializes an array where `PipelineInvariantTests` passed a lazy sequence, same cost order.

Checks 9 to 12: no path outside the issue's files and the moved helper's callers (`scripts/lane-check.sh tooling` confirmed by the spec checker on 60c50f3; later commits touch only `sdd/work/`); no visible output; no special case for a rare input; no structural cause. Check 8: no `TODO`, no commented-out code, no tracker number in the diff. The `RequirementAttribute` name exists in `Reihitsu.Formatter.Test.Helpers`, `Reihitsu.Analyzer.Test.Base`, and `Reihitsu.SelfHosting.Test`; the Analyzer.Test files use a type alias (CS0104 otherwise), and in the two SelfHosting.Test files the enclosing namespace's own `RequirementAttribute` wins over the namespace import, so no attribute resolves to a different type.

## Architecture findings
_None._

## Hints
- `RewriteBindingUtilitiesTests.CompileRoot` (pre-existing) casts `(string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")` and would throw on a host that does not set the variable, where the owner returns an empty set. Every .NET test host sets it, so no caller reaches the difference; not a finding.

## Follow-up candidates
_None._
