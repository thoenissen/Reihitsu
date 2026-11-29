Role: auditor
Commit: 77fec5e5fc1342713f7b89bbd58c97804e6fbbe2
Verdict: findings

## Scope
Repair delta of repair round 3 against `963a1cd0dffd2132cbfcead1ef53daea18a01f4b`, the commit of the second audit (`10-auditor.md`). Head `77fec5e5fc1342713f7b89bbd58c97804e6fbbe2` is checked out with a clean tree. `origin/main` `9be4ad2b9c65d558c1822536c309e10a1c84c310` (fetched) is an ancestor of the head. The repair diff matches `11-cleaner.md` and decision 7 of `00-lead.md`: it deletes one line, `using Microsoft.CodeAnalysis.Testing;`, from `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` (commit `afdc8b9`). Everything else in the delta is `sdd/work/` handovers. The scope did not grow. `scripts/lane-check.sh tooling`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:
- #1 (`06-auditor.md`): **closed**. It was closed in `10-auditor.md`, and this repair does not touch it.
- #2 (`10-auditor.md`): **closed**. The directive is gone. The cleaner's Release build reports 0 warnings and 0 errors, and the 48 RH5404 tests pass. An IDE0005 build of `Reihitsu.Analyzer.Test` (see #3) reports nothing in the RH5404 file.

To enumerate #2's class across the whole PR, I made a scratch worktree of the head. There I set `dotnet_diagnostic.IDE0005.severity = warning` and built the test project with `EnforceCodeStyleInBuild=true` and `GenerateDocumentationFile=true`. I then filtered the IDE0005 reports to the C# files that `origin/main...HEAD` changes. #2's enumeration covered only the files the round-2 repair touched. This build found four more members, created by the PR's first commit (`3628e91`). They are reported as #3.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `tests/Reihitsu.Analyzer.Test/Base/CompiledAssemblyReference.cs` line 9; `Formatting/RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests.cs` line 6; `Naming/RH4102EventNameCasingAnalyzerTests.cs` line 14; `Shared/CodeFixInteractionTests.cs` line 4. Each is `using Microsoft.CodeAnalysis.Testing;` | dead code left by the change (check 7). Same mechanism as #2: replacing the last use of a namespace's type leaves its using directive behind | #2 | PR-introduced | On `main`, each of these files names the type `ReferenceAssemblies` (from `Microsoft.CodeAnalysis.Testing`) only as `ReferenceAssemblies.Net.Net90`. In `CodeFixInteractionTests` this happens three times, and the right-hand side of an object initializer binds the simple name to the type. Commit `3628e91` replaced each of these with `TestReferenceAssemblies.Value`. The remaining `ReferenceAssemblies` tokens are property names (`ReferenceAssemblies = ...` in an initializer) or the instance call `.ResolveAsync`, and neither needs the directive. So the directive is now unused. Evidence: (1) IDE0005 build of the head reports exactly these four lines among the PR's changed files. (2) In a scratch worktree with the four lines deleted, `Reihitsu.Analyzer.Test` (Debug) builds with 0 warnings and 0 errors. The test project does not enforce code style, so no build reports it. Members that hold, because they still use the namespace: both `AnalyzerTestsBase` files (`DiagnosticResult`, `DefaultVerifier`, `TestFileMarkupParser`), `TestReferenceAssemblies.cs` (`ReferenceAssemblies`, `PackageIdentity`), RH5115 and `CodeFixWarningWaveCheckTests` (`CompilerDiagnostics`, and `DiagnosticResult`/`MarkupMode` in the latter), RH7101 (`CompilerDiagnostics`, `TestFileMarkupParser`), and RH7105 (`MarkupMode`). RH5404 is clean now (#2). RH1002 and `UnionSupport.cs` report nothing. IDE0005 also reports two lines in changed files that the PR did not cause: RH1001 line 3 (`using Microsoft.CodeAnalysis;`; the PR removed only a use of the repository's own `Net110ReferenceAssemblies`) and `CodeFixWarningWaveCheckTests` line 5 (`using System;`; the PR removed no `System` use there). See *Hints* | Delete the four directives. This is four one-line deletions that cannot reach compiled behavior, verified green as above. It is not a comment, so the verdict is not `pass, text cleanup` |

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. It deletes one using directive._

## Policy ownership
_N/A — the repair changes no policy. The reference-set ownership recorded in `06-auditor.md` and `10-auditor.md` is byte-identical: no C# line other than the deleted directive changed since `963a1cd`._

## Assertion adequacy
_N/A — the repair adds or changes no test assertion. Removing a using directive changes no test's invariant, and the RH5404 tests pass unchanged (`11-cleaner.md`)._

## Failure classes dismissed
- FC-001 to FC-003, FC-044: no guard or predicate changed.
- FC-004, FC-005, FC-019 to FC-021 and the trivia matrices: no rewrite, phase, or code fix changed.
- FC-006, FC-022 to FC-029, FC-036 and their matrices: no production change. Test inputs and expected outputs are unchanged by the repair.
- FC-007 to FC-009, FC-018, FC-030, FC-043: no code fix changed.
- FC-010 to FC-014: no formatter or analyzer change.
- FC-038 to FC-042: no unsupported shape declared or touched.
- FC-015: no policy changed.
- FC-016: covered by the whole-PR IDE0005 enumeration above, which found #3.
- FC-017: no assertion changed.
- FC-031: the deleted line is not a comment, and no summary describes it.
- FC-032: the cleaner's Release build and RH5404 test run are from `afdc8b9`, and the head carries the same C#. `77fec5e` changes only Markdown.
- FC-033 to FC-035: no reproduction and no new expected value.
- FC-037: the change is not claimed as text-only.
- Check 9: the only non-handover path is the RH5404 test file that #2 named. Check 10: no expected value of a visible surface changed. Check 11: no production special case.

## Architecture findings
_None._ #3 repeats #2's class (a using left behind when the PR replaced its last use), so the lead decides it under `findings.md`, *A repeated class*. None of the structural causes `findings.md` lists applies: no two components own a decision, nothing predicts another component, and no rule is stated twice. The reason the class keeps coming back is a tooling gap. `Reihitsu.Analyzer.Test` does not enforce IDE0005, so a build never reports a dead directive (see *Follow-up candidates*).

## Hints
- RH1001 line 3 (`using Microsoft.CodeAnalysis;`) and `CodeFixWarningWaveCheckTests` line 5 (`using System;`) are unused but not caused by the PR, because neither PR edit removed a use of those namespaces. The IDE0005 build reports 183 unused-directive lines in `Reihitsu.Analyzer.Test`. Almost all of them are in files the PR does not touch, so they are pre-existing.

## Follow-up candidates
- `Reihitsu.Analyzer.Test` (and possibly the other test projects) builds without IDE0005 enforcement, so dead using directives build silently. The test project has 183 now. Structural cause: no build step enforces the unused-directive rule, so no role's build can catch the class that #2 and #3 found one round apart.
