# Lead — net11-reference-assemblies

- Issue: thoenissen/Reihitsu#2016 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance. No comments.
- Slug: `net11-reference-assemblies`
- Branch: `claude/serene-darwin-9uz1mn` (session-designated); draft PR #2032.
- Lane: **tooling**. The issue's `Lane: tests` line is a proposal; the diff it asks for changes test paths (`tests/Reihitsu.Analyzer.Test/**`) and `scripts/README.md`, which the lane-check table classifies as tooling, and possibly `Directory.Packages.props` / a test `*.csproj` (tooling). Tests + tooling without production or wording is the tooling lane (rule 3).
- Roles: implementer → cleaner → spec checker → auditor → validator. Skipped: spec author and skeptic (the tooling lane runs neither); test implementer (the "tool" here is the analyzer test infrastructure itself, which has no tests of its own; the existing analyzer tests running on the new reference set are its test, and the validator runs them).
- Maintainer clarifications (summarized from the issue body, which states them): the maintainer chose moving the analyzer tests to .NET 11 over narrowing the fixture tooling to .NET 9. A test that passes on .NET 9 and fails on .NET 11 is a finding of the run, not a reason to keep .NET 9.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | tooling, not the issue's `tests` | `scripts/README.md` is a tooling path | Lane is internal | claim |
| 2 | Claim | Test implementer in the tooling lane | Skipped; the implementer makes the whole change, and a test whose expectation changes on .NET 11 goes back to the lead as a disputed test | The changed code is test infrastructure with no tests of its own; the default test run is its check | Test infrastructure is internal | claim |
| 3 | Implementer | Union-type cleanup the .NET 11 set makes possible (`Base/UnionSupport.cs`, about 60 users; the four `CompilerDiagnostics.None` comments in RH7101 and RH5404 tests that name the .NET 9 gap) | Follow-up, not an adjacent fix | About 60 files and re-enabling compiler checks is not a few lines; the tests pass as they are, since the framework's own union types win | Test configuration only | 3628e91 |
| 4 | Spec check | Cleaner after repair round 1 | Skipped when the repair changes no C# or build file | The tooling-lane rule in `lanes.md`: nothing to format or build | Internal | - |
| 5 | Audit 1 | Finding 1 (stale union / IsClosedTypeAttribute reasons) | Repair round 2: (a) four union tests re-enable compiler diagnostics, (c) RH7105's in-source `IsClosedTypeAttribute` workaround and its false summaries, (b) `UnionSupport`'s false summary is corrected; removing `UnionSupport` itself (62 files) stays the follow-up of decision 3 | PR-introduced, small, verified green by the auditor; full removal is not a few lines | Test configuration only | - |
| 6 | Audit 1 | Auditor hint: RH2001 spec says `int` in .NET 9 | No change | Still true for its own example; outside the lane | Spec text unchanged | - |
| 7 | Audit 2 | Finding 2 (unused `using Microsoft.CodeAnalysis.Testing;` in RH5404 tests) | Repair round 3, routed to the cleaner | PR-introduced, a directive left unused by the repair; the cleaner owns such cleanup | Compiled behavior unchanged | - |
| 8 | Audit 3 | Finding 3 repeats the class of finding 2 (directives the PR left unused, now in `CompiledAssemblyReference.cs`, RH5307, RH4102, `CodeFixInteractionTests.cs`) | Architecture finding under `findings.md`, *A repeated class*: refuse by the cause, not the cells. The cleaner removes every directive that IDE0005 reports as unused in any file the PR changes and that the PR made unused, checked across the whole PR diff; not a repair round. Enforcing IDE0005 in the test project is a follow-up | The class recurs because nothing enforces it; a whole-diff IDE0005 check ends the loop; project-wide enforcement touches ~183 lines in files outside the PR | Compiled behavior unchanged | - |

## Follow-up candidates

- Remove `tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs` and its 62 users now that the .NET 11 reference assemblies declare `UnionAttribute` and `IUnion` (the four union tests and the RH7105 workaround were already cleaned up in this run); also check whether the `CompilerDiagnostics.None` settings next to `UnionSupport` in the RH8030 and RH8108 tests are still needed. Source: `01-implementer.md`, `06-auditor.md`, `07-test-implementer.md`.
- Share the seven private copies of the trusted-platform-assemblies compilation helper in `tests/Reihitsu.Analyzer.Test` (one policy stated in seven places). Source: `06-auditor.md`.
- Enforce the unused-using rule (IDE0005) in the build of `tests/Reihitsu.Analyzer.Test`, which has about 183 unused-directive lines today; the class recurred twice in this run because nothing reports it. Enabling `EnforceCodeStyleInBuild` also fails on 7 pre-existing IDE0053 errors (RH8031, RH8032, RH8035, RH8203, RH7103, RH7106 tests), so either fix those or enable only IDE0005. Source: `13-auditor.md`, `16-auditor.md`.

## State

- Last step: spec checker (findings, d2c296a): `scripts/compile-fixture.sh` header lines 9-11 still name the .NET 9 set.
- Repair round 1 done; spec checker consistent (ef50ae4).
- Audit 1 at ef50ae4 against main 9be4ad2: findings (815ab77).
- Repair round 2 done; audit 2 at 963a1cd: finding 2 (d540347).
- Repair round 3 done; audit 3 at 77fec5e: finding 3, repeated class (71aa16e).
- Architecture-finding repair done (08e4265); audit 4 passed (292b5eb). **Audited SHA: 2f911a7734b70c4513b83efdb0c709ff5a9411d0.**
- Issue manager: #2037 (UnionSupport), #2038 (TPA helpers), #2039 (IDE0005). Next: validator result, note, publish.
