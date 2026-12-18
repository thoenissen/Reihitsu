Role: auditor
Commit: c258d23
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It pointed at decisions #13 and #14 of `00-lead.md` for how finding #3 was decided, and I read those decisions from the file. I worked from `00-lead.md`, audits 10 and 15, handovers 16 to 18, and the repair diff 0baac96..c258d23.

## Scope

This audit covers only the repair delta against 0baac96.
- **Head.** `c258d2364b89a0da20b66b9ec8d2facbea5b15df` is checked out on `claude/relaxed-einstein-jsghoc`, and the tree is clean.
- **Base.** `origin/main` is `d6bc83d492bbc451ef43578fd5d094c01c6149a6`. That equals `git ls-remote origin refs/heads/main`, and it is an ancestor of the head.
- **Lane check.** `scripts/lane-check.sh behavior-change` reports `confirmed — claimed behavior-change, diff needs behavior-change`.

Outside `sdd/work/`, the repair touches only `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs` (+48/−46). The changes are:
- narrowed XML summaries;
- one renamed test (`NoBuildCommandSwitchesTheUnusedUsingDirectiveCheckOff` → `NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck`);
- two tests rebuilt on the shared reader `LoadBuildPropertySettings`;
- two new helpers, `IsOwnedByTheSharedBuildFiles` and `IsInDirectory`;
- `IsMSBuildFile` removed.

This matches handover 16. No production file, build file, spec, change doc, or rule page changed, so the scope did not grow. I reuse the evidence of audits 10 and 15 for everything outside the test file.

Previous findings:
- **#1 closed** (closed in 15, unchanged).
- **#2 closed** (closed in 15, unchanged).
- **#3 closed.** Decision #13 refuses the class by its cause (FC-044). No summary or test name in the class now claims that a build reports IDE0005, or that IDE0005 cannot be switched off:
  - The class summary says the checks read files, build nothing, and cannot show that a build reports IDE0005. It also says an unlisted setting can still switch IDE0005 off.
  - `NoEditorConfigBelow…` names `generated_code` as not checked (member g).
  - `NoRuleSetOverrides…` says included rulesets are not followed (member i).
  - The renamed `NoBuildCommandNamesAListedSwitch…` says other command-line switches are not checked (member h).
  - The summaries of `RootBuildEnforcesCodeStyle…`, `ProjectBuildFilesLeave…`, and `RootEditorConfigMakes…` no longer claim build behavior (members e and f).

  The behavioral proof rests on the one-time planted-directive check recorded in 05 (its table at lines 39 to 47). The change doc names no test, so it claims nothing the narrowing withdrew.
- **#4 closed.** The `ResolveBuildFilePath` summary now reads "a path written in a build file — an item, an import, or a property value". The `buildFilePath` parameter now covers a script app.
- **#5 closed.** `ProjectBuildFilesLeave…` and `ScriptAppsLeave…` now both read `LoadBuildPropertySettings`, which builds on `FindRepositoryFiles(root, _buildFileExtensions)` and `ParsePropertyDirective`. The private enumeration, the `#:property` substring scan, and `IsMSBuildFile` are gone. `rg` finds no remaining use of `IsMSBuildFile` or of the old test name outside `sdd/work/`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A project build file sets an owned property (`ProjectBuildFilesLeave…`, rebuilt) | Every leaf element in each `*.csproj`/`*.props`/`*.targets` that `FindRepositoryFiles` returns and `IsInDirectory` places below `src/` or `tests/`. Both sides use `Path.GetFullPath`, with an ordinal prefix and a trailing separator, so a sibling such as `src2/` is not matched. The name is matched case-insensitively against the three owned properties | Before the repair: `PropertyGroup` children in the same file set (all directories below `src/` and `tests/`, outside `bin`/`obj`). After: MSBuild property names, which are case-insensitive | The file set is the same. The element set is a superset: any leaf element, not only a `PropertyGroup` child. That is stricter, and the clean tree has no false positive (class green in 16 and 17) | holds |
| A script app sets an owned property (`ScriptAppsLeave…`, rebuilt) | Every leaf element of every MSBuild file anywhere below an app directory (the old test read only `Directory.Build.props`). Also the `#:property` lines of the app's top-level `*.cs` files, parsed as `Name[=Value]` and matched case-insensitively by name | The SDK's `#:property` parser | Agree. The old scan matched a substring, so it also caught `#:property EnforceCodeStyleInBuild false` with no `=`, which the name parse does not catch. That form is not a member: SDK 11.0.101 refuses it with "The directive should contain a name … separated by '=' like '#:property Name=Value'" (probe below). A name-only `#:property EnforceCodeStyleInBuild` parses to that name and is caught. `scripts/CodeStyle.props` lies outside every app directory, by design (boundary in 16) | holds |
| Other guards (`NoWarn`, analyzer switches, rulesets, command tokens, `.editorconfig`) | Unchanged by the repair; only summary text changed | Same as 15 | Summaries now state their spans. Members (e) to (i) are refused by decision #13 | holds as narrowed |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Reading `#:property` lines | `LoadBuildPropertySettings` → `ParsePropertyDirective`. No other `#:property` read remains in the class (`rg '#:property'` hits only doc text, the reader, and `EveryScriptApp…`/`SharedScriptFile…`, which read imports) | one owner |
| Listing MSBuild files | `FindRepositoryFiles(root, _buildFileExtensions)`. `IsMSBuildFile` was removed, and `LoadScriptAppImports` reads only the app's `Directory.Build.props` for its imports, which is a different question | one owner |
| The three properties the shared build files own | `IsOwnedByTheSharedBuildFiles`. `FindProperties` callers on the root files and `scripts/CodeStyle.props` name the constants one at a time for owner checks, which need the `XElement` and its conditions | one owner for "is owned"; the owner checks are a different decision |
| IDE0005 severity, `EnforceCodeStyleInBuild`, documentation generation (production build files) | Unchanged since 10 | same as 10 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` | No MSBuild file below `src/` or `tests/` sets an owned property | An owned property in a project file or in the package's `buildTransitive` targets (mutations A and B of 16) | `LoadBuildPropertySettings`, `IsInDirectory`, `IsOwnedByTheSharedBuildFiles` | holds. `IsNotEmpty(projectSettings)` fails if `IsInDirectory` stops matching. The guard is satisfied by any leaf element, not only a property, which is as strong as the old `IsNotEmpty(buildFiles)` |
| `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile` | No MSBuild file or `#:property` line of a script app sets an owned property | Mutations C, D, and E of 16, among them `=` with surrounding spaces | same | holds; see *Hints* on its emptiness guard |
| `NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck` (renamed) | No command file names a listed token | A listed token in an rsp, a script, or a workflow (mutations 9 and 10 of 12) | text scan | holds. Name and summary now match the check |
| The other tests whose summaries changed | Unchanged checks | Same as 15 | – | holds; text only |

## Failure classes dismissed
- The repair changes one test file and nothing compiled into a shipped surface. So FC-004 to FC-014, FC-018 to FC-030, FC-036, and FC-038 to FC-046 cannot reach it. FC-044 is the exception: it is the class of #3, which decision #13 refuses, and the summaries now say so.
- FC-001/FC-002: see *Guard scope*. The two rebuilt predicates inspect the spans their summaries name.
- FC-003: handover 16 ran five one-sided mutations, and each failed exactly its named test. It also records the one no-op attempt as not evidence.
- FC-015: one reader per input now (*Policy ownership*).
- FC-016: the sibling channels are refused by decision #13 and named as not checked.
- FC-017: see *Assertion adequacy*.
- FC-031: every changed summary describes its check. The `IsInDirectory` and `IsOwnedByTheSharedBuildFiles` docs match their code. There is no `TODO` and no tracker number in the file (`rg` finds none).
- FC-032: the cleaner (17) built the solution with 0 warnings and ran the class 18 of 18 at f347f87. Later commits touch only `sdd/work/`.
- FC-033/FC-034: this is not a bug run.
- FC-035/FC-037: no visible output changed, and no text-only claim is made.
- Check 10: no visible surface changed.
- Check 11: no production code changed.

## Architecture findings
_None._ The architecture finding of audit 15 (#3) is resolved by refusal, decision #13. The repair adds no new copy or prediction.

## Hints
- `ScriptAppsLeave…` asserts only that app directories exist. It does not assert that the shared reader yields any setting inside them. A future path-form mismatch between `FindScriptAppDirectories` and `FindRepositoryFiles` would therefore pass the test vacuously. Today both use `Path.GetFullPath`, and mutations C to E fail it. The pre-repair test had the same shape, so this is not a regression. An `Assert.IsNotEmpty` over the settings in app directories would close it cheaply: every app's `Directory.Build.props` holds an `Import` leaf element.
- `NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic` is named more broadly than it checks. Its summary is precise: it checks `NoWarn` only. Decision #13 narrowed the summaries, not every name, so I report no finding.

## Follow-up candidates
_None._

## Commands
```shell
scripts/lane-check.sh behavior-change
# probe, in a temporary directory under /tmp, removed afterwards:
#   app.cs = "#:property EnforceCodeStyleInBuild false" + one statement
dotnet build app.cs   # error: The directive should contain a name without special characters and an optional value separated by '=' like '#:property Name=Value'.
```
I made no `scripts/build.sh` or `scripts/test.sh` run, so this audit adds no timing-log entry.
