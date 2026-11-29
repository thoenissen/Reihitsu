Role: auditor
Commit: d66ebcf7b73d6d399245897a2bd705a4f92eaa51
Verdict: #2011: pass, text cleanup; #2013: pass

Repair round 1. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## thoenissen/Reihitsu#2011

### Scope
This is a repair-delta audit of head d66ebcf against 04e617e, which the first audit covered (`05-auditor.md`). The base is `origin/main` 774610030c5e7c4e859db357dd72508b359e6b96. The checkout is d66ebcf with a clean tree. `git ls-remote origin refs/heads/main` returns 7746100, and that commit is an ancestor of HEAD.

The repair diff (`git diff 04e617e d66ebcf`) is what `06`–`09` describe:
- `CompileFixtureCommandTests`: one test changed, one added, one summary edited.
- `CodeFixRunCommand.GetDirectoryFixtures`: new, with `ExecuteCoreAsync` and `RunFixturesAsync` now calling it.
- `CompileFixtureCommand`: now calls the helper.
- Summaries of `FixtureRunner` and `CodeFixRunCommand`.
- `scripts/README.md` *The fixture compiler* and the `scripts/compile-fixture.sh` header.
- Handovers.

The scope did not grow. Every path was already in the run, no spec changed, and the spec checker's lane check (`confirmed — claimed tooling, diff needs tooling`) covers this tree.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | **(a)** The five names `a, c, e, B, D` (created in that order) sort to `B, D, a, c, e` under `StringComparer.Ordinal`. InvariantCulture and OrdinalIgnoreCase both give `a, B, c, D, e`. Creation order is `a, c, e, B, D` and its reverse is `D, B, e, c, a`. The asserted `AreSequenceEqual` therefore fails under every comparer and enumeration mutation the first audit named, which I checked statically and which matches the mutation table in `06`. **(b)** `DeclarationErrorBeforeParseErrorSource` is byte-for-byte the source on which I observed in round 1 that `Compilation.GetDiagnostics()` returns CS1002 (5,19) ahead of CS0246 (3,13). The exact sequence `[D.cs(3,13), D.cs(5,19)]` therefore fails without the `OrderBy` on `SourceSpan.Start`. |
| 2 | closed | `rg -n "EnumerateFiles\|GetRelativePath" src/Reihitsu.Tooling` finds only `CodeFixRunCommand.GetDirectoryFixtures` (lines 101 and 103). Both callers use it: `CodeFixRunCommand.ExecuteCoreAsync` (line 189) and `CompileFixtureCommand.ExecuteCoreAsync` (line 94). The expression is the one both copies held before (`*.cs`, `AllDirectories`, ordinal on the full path, relative path with `\` replaced by `/`). `apply-fix`'s display path was computed in `RunFixturesAsync` from the same `fullDirectory` and is now computed once in the helper, so its output is unchanged. The empty-directory check and its message stay with each command, which is correct because the prefix (`apply-fix:` / `compile-fixture:`) differs. |
| 3 | closed | The README and the script header now name the reference set `CreateDocument` builds (`TRUSTED_PLATFORM_ASSEMBLIES` of the host: .NET 11, Roslyn, Reihitsu). They contrast it with `ReferenceAssemblies.Net.Net90`, which `AnalyzerTestsBase{TAnalyzer}.cs:113` uses. They also name the output-kind difference: `GetCompileErrorsAsync` passes `null`, `CreateDocument` sets no compilation options, and the implementer observed that the workspace default is `ConsoleApplication`. `rg "framework references"` finds no other statement of the old claim outside `sdd/work/`. |
| 4 | closed | Both members it listed are covered. The `FixtureRunner` summary names the standalone compile, and the `CodeFixRunCommand` summary names the parser and the fixture selection. The new summary wording overclaims, which is a new defect introduced by the repair's text (finding 5). |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `src/Reihitsu.Tooling/CodeFixRunCommand.cs` class summary (lines 9–10) | FC-031 (documentation) | – | PR-introduced | The summary says the class "owns the fixture selection and the `--lang-version` parser every command of this assembly uses". The assembly has a third command, `LaneCheckCommand`, which uses neither: it reads a change list and has no fixture or language-version argument. The two members are shared by the two fixture commands, `CodeFixRunCommand` and `CompileFixtureCommand`, and by no other command. This is not a repeat of #4. #4 was a summary that missed a member. This one states a false fact about other callers, and no compiled mechanism is involved. | Text only. For example: "…and owns the fixture selection and the `--lang-version` parser that it shares with `CompileFixtureCommand`". `scripts/verify-text-only.sh` can prove the change. |

Why `pass, text cleanup`: finding 5 is confined to an XML documentation comment. It cannot reach compiled behavior, diagnostics, or rule metadata.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which files of a directory are fixtures, their order, and their display path (`GetDirectoryFixtures`) | `*.cs` below the full directory, recursive; ordinal on the full path | None left: both commands call the helper | The sort key is the full path. Under one common directory prefix this equals ordinal order of the relative path on Linux and macOS, where the scripts run | holds |
| Empty directory (`fixtures.Count == 0`) | The helper's result | The same check in each command, each with its own message prefix | Agrees | holds |
| `RunFixturesAsync` display path | Was `Path.GetRelativePath(fullDirectory, fixture)` per fixture; now the tuple's `DisplayPath` | `CompileFixtureCommand`'s loop over the same tuple | Same expression, one place | holds |

The other rows of `05-auditor.md` *Guard scope* are byte-identical in this tree (`FixtureRunner.GetErrorDiagnosticsAsync`, the option parsers, and the wrapper did not change) and stand.

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Fixture selection, order, display path | `rg -n "EnumerateFiles\|GetRelativePath" src/Reihitsu.Tooling`: only `CodeFixRunCommand.GetDirectoryFixtures` | One owner (closes #2) |
| `--lang-version` parsing in `Reihitsu.Tooling` | `rg -n "TryParseLanguageVersion\(" src/Reihitsu.Tooling`: the definition (line 119) and two callers (lines 470 and 240 of the two commands) | One owner, as in round 1 |
| Error ordering | `FixtureRunner.GetErrorDiagnosticsAsync` | One owner, unchanged |
| Reference-set description | `scripts/README.md` *The fixture compiler*, `scripts/compile-fixture.sh` header; `rg "framework references"` finds no third statement | Two descriptions of one fact, in the README and the script's own header. That is the repository's pattern for every script, and the two agree |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` (changed) | Every error of a fixture is printed in source order, even when the compiler returns them in another order | Without the sort, CS1002 (5,19) is printed ahead of CS0246 (3,13), so `AreSequenceEqual` fails. A missing error changes the header count. A header separated from its first error fails the `Contains` that joins the two | `TemporaryDirectoryFixture`, `RunAsync` | adequate. The error-line filter `": error "` cannot match the header or the summary line |
| `ExecuteAsyncReportsTheFixturesOfADirectoryInOrdinalPathOrder` (new) | The fixtures of a directory are reported in ordinal path order | Any comparer other than ordinal, the enumeration order, or its reverse gives another header sequence (see #1 above) | same | adequate for the comparer and the source of the order. A sort keyed on the file name instead of the path is not falsified here or in the nested test (hint) |
| `ExecuteAsyncCompilesEveryFixtureBelowADirectory` (summary only) | Recursive selection, forward-slash relative paths, non-C# files ignored, summary, exit 1 | Unchanged from round 1 | same | adequate. The summary no longer claims an order. The body still asserts `A.cs` ahead of `nested/B.cs`, which is harmless because the new test owns the claim |

### Failure classes dismissed
The first audit's dismissals stand. The repair touches only fixture selection (moved, not changed), summaries, Markdown, a Bash comment, and tests. The classes it reaches:
- FC-015: closed by the shared helper (*Policy ownership*).
- FC-016: no sibling copy of the selection remains in `Reihitsu.Tooling`. `rg "EnumerateFiles"` over `src/` outside the tooling assembly belongs to the CLI's file walker, which skips `bin/`, `obj/`, and generated files, a different policy that the helper's summary contrasts.
- FC-017: closed for both members of #1; one residual key-axis member is a hint.
- FC-031: finding 5. Every other changed summary describes the new code: `RunFixturesAsync`'s `fixtures` parameter, the helper's summary and returns, `FixtureRunner`'s class summary, and the test summaries.
- FC-032: the cleaner's Release build and tooling run (288 passed, `08-cleaner.md`) came after 1bf1118, the last C# commit. Every later commit is a handover.
- FC-035: the expected order in (b) comes from Roslyn's raw order observed outside the repository in round 1, not from the command.
- FC-037: no text-only claim is made for this repair; finding 5's fix can be proven by `scripts/verify-text-only.sh`.

Every other class cannot reach a moved file-enumeration expression or a documentation change, for the reasons `05-auditor.md` records.

### Architecture findings
_None._ The structure behind #2 is removed. The remaining command-to-command dependency (`CompileFixtureCommand` calls into `CodeFixRunCommand`) is decision 6's accepted placement, which avoids a new type.

### Hints
- The ordering tests do not falsify a sort on the file name instead of the path. A pair such as `b.cs` and `a/z.cs` (path order `a/z.cs, b.cs`; name order `b.cs, z.cs`) would. Nothing in the diff moves toward such a key, so I do not report it as a finding.
- The sort key is the full path with the platform separator, and the README states the order of the forward-slash display path. On Windows, `\` (0x5C) sorts after upper-case letters where `/` (0x2F) sorts before them. The scripts are Bash for Linux and macOS only (`scripts/README.md`), so no caller reaches the difference.
- The round-1 hints stand: the wrapper's `--` / `--no-install` loop has no test of its own, and messages follow the current UI culture.

### Follow-up candidates
The candidates from round 1 stand, recorded in `00-lead.md`: three `--lang-version` owners in two assemblies, and the reference-set mismatch between `FixtureRunner.CreateDocument` and the test harness. The docs now state the mismatch; nothing new.

## thoenissen/Reihitsu#2013

The repair round did not touch this issue's files (`git diff 04e617e d66ebcf` changes none of them). The round-1 pass stands, and there are no previous findings to carry.

## Whole run

- State: checkout d66ebcf, clean; `origin/main` 7746100 merged; the repair diff matches `06`–`09`.
- Check 8: no `TODO` and no tracker reference in any added line of the repair (`grep` over the `+` lines of `src`, `scripts`, `tests`).
- Check 9: no path outside the run's scope; nothing new since the spec checker's lane check.
- Check 10: _N/A_. The repair changes no formatter output, diagnostic, code-fix result, rule page, or `reihitsu-format` behavior; repository tooling is internal.
- Check 11: _N/A_. No production code for a rare input class.
- Executed: nothing. Every claim above is static, or reuses round-1 evidence that this tree leaves byte-identical (the Roslyn raw diagnostic order for the exact source the changed test now uses). No repository file other than this handover was changed.
