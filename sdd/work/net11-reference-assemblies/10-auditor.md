Role: auditor
Commit: 963a1cd0dffd2132cbfcead1ef53daea18a01f4b
Verdict: findings

## Scope
Repair delta of repair round 2 against `ef50ae409855af586b5a585db2fb6a351e153dba`, the commit of the first audit (`06-auditor.md`). Head `963a1cd0dffd2132cbfcead1ef53daea18a01f4b` is checked out with a clean tree. `origin/main` `9be4ad2b9c65d558c1822536c309e10a1c84c310` is an ancestor of the head. The repair diff matches `07-test-implementer.md`: the four comment + `CompilerDiagnostics.None` pairs in RH7101 (3) and RH5404 (1) are gone; RH7105's `IsClosedTypeAttributeSource`, `ClosedTypes`, `ClosedTypesInFix`, and their 11 call sites are gone; the `UnionSupport` summary is rewritten. Beyond that the diff holds only `sdd/work/` handovers. The scope did not grow: there is no production, spec, or script change. `scripts/lane-check.sh tooling`: confirmed. The scope was set by decisions 5 and 3 of `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:
- #1 (low, `06-auditor.md`): **closed**. Member (a): no `.NET 9` comment or `CompilerDiagnostics.None` is left at the four sites, and those tests now verify compiler diagnostics. Member (b): the `UnionSupport` summary now states what the class does and that the .NET 11 set declares both types; both statements are true. Member (c): RH7105 holds no `IsClosedType` text or helper (`rg -i "IsClosedType|reference assembl|\.NET 9|net9"` finds nothing in the file). The removal of `UnionSupport` itself stays the decision-3 follow-up.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` line 7, `using Microsoft.CodeAnalysis.Testing;` | dead code left by the repair (check 7) | – | PR-introduced | The repair removed `CompilerDiagnostics.None`, which was the file's only use of the `Microsoft.CodeAnalysis.Testing` namespace (at `ef50ae4` it was the only match). The using directive is now unused. Evidence: no identifier in the file outside `///` comments is a type of any installed `Microsoft.CodeAnalysis.*.Testing` package. A scratch worktree of the head with the line deleted builds `Reihitsu.Analyzer.Test` (Debug) with 0 warnings and 0 errors. The test project does not set `EnforceCodeStyleInBuild`, so no build reports it. Members that hold: RH7101 still uses the namespace (`CompilerDiagnostics.None` at lines 1184 and 1244, both syntax-error fixtures). RH7105 still uses it (`MarkupMode`), and its `System.Linq` and `Microsoft.CodeAnalysis.CSharp` usings are still used (`.First`, `SyntaxKind`, `CSharpParseOptions`). `UnionSupport.cs` is unchanged apart from its summary. | Delete the directive. This is one line and cannot reach compiled behavior. It is not a comment, so the verdict is not `pass, text cleanup`. |

## Guard scope
_N/A — the repair adds or changes no predicate, guard, or exemption. It removes test-side workarounds and corrects one summary._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which framework types the verifier tests can rely on, as opposed to declaring them in the test (`rg -n "namespace System"`, `rg -i "IsClosedType\|UnionAttribute\|IUnion\b"` in `tests/Reihitsu.Analyzer.Test`) | `Base/TestReferenceAssemblies.cs` (the .NET 11 set). `Base/UnionSupport.cs` still declares `IUnion` and `UnionAttribute` for its 62 users (decision-3 follow-up). Its summary now says the framework declares them too. RH8501's source-declared `UnconditionalSuppressMessageAttribute` is deliberate (it models an older-framework library). The in-source `IsClosedTypeAttribute` copy is gone | One owner of the reference set. The `UnionSupport` copy is a recorded follow-up, and its text no longer contradicts the owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH7101DoNotCombineFieldsAnalyzerTests.VerifyCombinedStaticFieldInAUnionIsSplit`, `...WithCarriageReturnLineFeed`, `VerifyCombinedFieldsInAUnionAreSplitTogether`; `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixLaysOutAUnionInsideTheFixedType` | The union source and the fixed output compile against .NET 11 without `UnionSupport`, and the diagnostics and fix output are unchanged | A fix output that does not compile, or a reference set without the union types, produces compiler errors. The verifier now reports these, because `CompilerDiagnostics` stays at its default | `Verify(source, fixed, ...)` → verifier; plus `ApplyCodeFixAsync` exact-string comparison in the CRLF test | Adequate, and stronger than before |
| The 11 RH7105 `closed` tests (`ClosedInFrontOfPartialOnAClassIsNotReported` … `SpecExampleClosedAndSafeAreFixed`) | `closed` declarations compile through the framework's `IsClosedTypeAttribute`, and the reported and fixed keywords are unchanged | Without the attribute in the reference set, the compiler reports a missing well-known type. None of these tests sets `CompilerDiagnostics.None`: their configurations only add `AllowUnsafe` or `PreviewLanguageVersion` and the matching solution transforms. So each test would fail | `Verify` via the RH7105 verifier | Adequate. The tests now pin that the shared reference set declares the attribute |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044: no guard or predicate changed.
- FC-004, FC-005, FC-019 to FC-021 and the trivia matrices: no rewrite, phase, or code fix changed.
- FC-006, FC-022 to FC-029, FC-036 and their matrices: no production change. Test inputs, expected diagnostics, and fixed outputs are byte-identical (the repair diff touches only configuration lambdas, helpers, and comments).
- FC-007 to FC-009, FC-018, FC-030, FC-043: no code fix changed.
- FC-010 to FC-014: no formatter or analyzer change.
- FC-038 to FC-042: no unsupported shape declared or touched.
- FC-015: see *Policy ownership*.
- FC-016: Finding 1's class was re-enumerated over `tests/` and `scripts/` (`rg -i "\.NET 9|net9|Net90|reference assembl|lack the|do(es)? not declare|IsClosedTypeAttribute|UnionAttribute"`), and every remaining `CompilerDiagnostics.None` site was read with its context. The RH8030 and RH8108 union tests keep `None` together with `UnionSupport` and state no framework reason. The two I read (RH8030 line 759, RH8108 line 437) document `<param>` elements on unions, which the compiler's documentation checks report, so their reason is not a framework gap. I did not read the other nine RH8108 sites one by one. They also belong to the decision-3 `UnionSupport` follow-up. The RH3002, RH6020, RH7203, and RH7101 (1184, 1244) sites concern syntax-error or ambiguous-shape fixtures. RH4109's `Lib(net9.0)` is a project label. No member of the class is left.
- FC-017: see *Assertion adequacy*.
- FC-031: the rewritten `UnionSupport` summary describes the class as it is now. RH7105 has no summary left that names the removed helpers.
- FC-032: the test implementer's suite result (12760 passed) is from `c8360a8`. Later commits change only `sdd/work/` Markdown. The cleaner's Release build (0 warnings, 0 errors) is from `32cb01a`, which has the same C# as the head.
- FC-033, FC-034, FC-035: no reproduction and no new expected value.
- FC-037: the C# change is not claimed as text-only.
- Check 10: no expected value of a visible surface changed. Check 11: no production special case. Check 9: every path is a test file named by Finding 1 or decision 5, or this run's `sdd/work/`.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
- The decision-3 follow-up (remove `Base/UnionSupport.cs` and its 62 users) should also consider the `CompilerDiagnostics.None` settings that sit next to `UnionSupport` in RH8030 (line 759) and RH8108 (lines 437 to 764). The two I read are not framework workarounds, but all of them are on the same tests. Whoever removes the reference should check whether each one is still needed.
