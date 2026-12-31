Role: skeptic
Commit: 24782cc
Verdict: output question

One question, with a recommendation that keeps the draft's output. Everything else: proceed.

## Premise

Real, as a new rule. The maintainer has decided its shape (`00-lead.md`, answers 1 to 5), and the draft follows the answers.

- **Reached by a caller:** the analyzer runs on every compilation of a test project. `LineCountAnalyzerBase.IsTestCode` already decides test code; no other analyzer calls it today.
- **No conflict:** no spec, `shared/` policy, or formatter phase judges the choice of a directory (FC-013 and FC-014 do not apply).
- **Motivation holds in part:** of this repository's 8 uses, 3 never write anything and only need an absolute path (`RepositoryRootTests`, `BuildOutputDirectoriesTests`, `AnalyzerViolationReportTests`), and a fourth is a working directory for `git --version` (`TriviaFreeCommandArgumentTests`). Answer 2 covers them: a call is reported whatever it is used for.
- **This repository can follow the rule almost everywhere.** I set `TMPDIR` to a directory below `tests/<project>/bin/Release/net11.0` and ran the unchanged tests on Linux:

| Project | Result with the temporary directory below the test directory |
|---|---|
| cli | 933 passed, 4 skipped, 1 failed: `PipelineTraceCommandTests.ExecuteAsyncReportsChangedPhasesAndLeavesInputUntouched` |
| tooling | 642 passed |
| architecture | 372 passed, 3 failed: the three spec checks handover 02 names, which wait for the analyzer |
| selfhosting, the three affected test classes | 60 passed |

  The one CLI test expects `--- <full path>`, which the diff header has only for a file outside the working directory; below it the header is `--- a/<relative path>`. The other CLI tests pass although a `reihitsu.json` and an `.editorconfig` of this repository then lie above their files, so handover 01's concern that they "cannot simply move" is not confirmed. They would, however, read those two files from then on, so a later edit of either can change their result. Not checked: Windows (path length, `git` with long paths).

## Mechanism and candidates

_N/A._ (new rule)

What the compiler gives for each use, from a scratch Roslyn 5.13.0 program (`GetSymbolInfo` on the name, `GetOperation` on the call or the method group). Neither source alone covers RH2011-002:

| Use | `GetSymbolInfo` | `GetOperation` |
|---|---|---|
| Any plain call; method group converted to `Func<string>`; `var f = Path.GetTempPath;` | the method | `Invocation` / `MethodReference` |
| `object o = Path.GetTempPath;`, `Delegate d = Path.GetTempPath;`, `return Path.GetTempPath;` as `object`, and as an argument of type `object` | **no symbol**, one candidate, `OverloadResolutionFailure` (it compiles) | `MethodReference` with the method |
| `Directory.CreateTempSubdirectory(d)` with a `dynamic d` | the method, `LateBound` | **`DynamicInvocation`**, no `Invocation` |
| `delegate*<string> p = &Path.GetTempPath;` | the method | `MethodReference` |
| `nameof(Path.GetTempPath)` | no symbol, one candidate, `MemberGroup` | none |
| `<see cref="Path.GetTempPath"/>` | the method | none |

`_ = Path.GetTempPath;` does not compile (CS8183).

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-015, FC-016, FC-023, FC-027, FC-046. No code fix and no formatter phase, so the trivia, rewrite, and stability classes do not apply. "None found" holds for every row unless named: the rule is new.

Reported (RH2011-002, -005), each a use the draft decides but shows no example of, unless marked:

- `object o = Path.GetTempPath;` and `Delegate d = Path.GetTempPath;` — the symbol of the name is missing here.
- `Directory.CreateTempSubdirectory(d)` with a `dynamic` argument — there is no plain call operation here.
- `&Path.GetTempPath` as a function pointer.
- A type's own method named `nameof`: with `string nameof(Func<string> f) => f();`, `nameof(Path.GetTempPath)` is a call that passes a method group, and is reported. It is the other side of RH2011-004; a check of the word `nameof` misses it.
- `class Der : FileSystem { string M() => GetTempFileName(); }` and `Der.GetTempFileName()`: the inherited static method. `FileSystem` of Visual Basic is not a static class; this compiles.
- Spelling (SHARED-DIAG-002): `Path . /* c */ @GetTempPath()`, `global::System.IO.Path.GetTempPath()`, a `global using static` in another file. In the draft already: `using static`, both aliases.
- Matrix *Parents of the handled node* — a call as: field and property initializer, local initializer, argument, `return`, arrow body, interpolation hole, receiver of a member access and of `?.`, tuple element, `switch` governing expression, argument of a primary constructor's base (`class Prim() : Base(Path.GetTempPath())`), lambda and expression tree, top-level statement. A method group as: initializer, argument, `return`, arrow body, in parentheses, cast, `!`, `+=`, a branch of `?:`, a collection element, `new Func<string>(...)`. Nesting: a use inside the argument of another use. Form: name and argument list on separate lines.
- One diagnostic per use: a call must not be marked once as a call and once more as a name.

Not reported:

- `Directory.CreateTempSubdirectory(1)` bound to an extension member on `Directory` (`extension(Directory) { public static DirectoryInfo CreateTempSubdirectory(int x) ... }`): the text of a listed method, a method of another type (RH2011-003).
- `nameof(GetTempPath)` through `using static`, and `nameof(...)` as a default parameter value (RH2011-004).
- A `cref` with the documentation mode on and off (RH2011-004).
- Generated code (SHARED-DIAG-001), which the base class handles for every rule.
- Boundary of RH2011-001: `IsTestProject` true; `IsTestingPlatformApplication` true with `IsTestProject` empty — read from an xUnit v3 3.2.0 project; both `false`; neither set; `TRUE` in another casing. The RH2008 tests pin this for the line rules only (`RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests`, the rows around line 770), so RH2011 needs only enough rows to show it uses the same decision.

Cost (FC-046): a long file and a deeply nested chain; outside a test project the rule should do no work per node.

Pinned already: message against title, title against rule page and package README (`AnalyzerPackageMetadataTests`); resources (`AnalyzerResourcesTests`); this repository's own files (the self-hosting scan).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer, resources, `.editorconfig`, `Reihitsu.sln` | Must change: new rule |
| `LineCountAnalyzerBase.IsTestCode` | Its decision must stay, with one owner; RH2008 and RH2111 keep their results |
| Rule page, package README | Drafted; one row of a table follows the output question |
| `RuleDocumentationExampleOptOuts` | Must change: the page's example is not in a test project |
| This repository's 8 uses in 8 test files | Must change (answer 4) |
| `src/Reihitsu.Tooling/TriviaFreeCommand.cs`, `scripts/benchmark/benchmark.cs` | Must stay: they use the directory, but are no test code |
| Code fix, Fix All, formatter, CLI, Playground, `Reihitsu.Core` | Not involved |

## Refuse option

- **No rule.** A user can already ban the four methods in a test project with `Microsoft.CodeAnalysis.BannedApiAnalyzers` and a list of symbols. That saves one analyzer and its tests, but has to be set up per project and knows no "test project". The maintainer has decided for the rule, so this is only stated, not recommended.
- **No unsupported shape** is an option: the formatter is not involved.
- **A simpler rule** that reads only calls, not method groups, contradicts answer 2.

## Output questions

**1 · RH2011 · Tests should not use the system's temporary directory — Visual Basic's property for the same directory** (`shape`)

For the lead: answer 2 says that the list of four is complete, which read by its words gives A. Its reason ("the .NET methods whose own job is to return or create something in the temporary directory") gives B, and question 2 of handover 01 did not show that such further members exist. If the lead reads answer 2 as deciding this, A follows, and only the draft's text changes (*Internal choices*, 1).

Input, in a test project:
```csharp
using System.IO;

using Microsoft.VisualBasic.FileIO;

internal class DirectoryFixture
{
    public string Directory { get; } = SpecialDirectories.Temp;

    public string File { get; } = FileSystem.GetTempFileName();
}
```

Before (`main`): not reported.

After, A (recommended):
```csharp
using System.IO;

using Microsoft.VisualBasic.FileIO;

internal class DirectoryFixture
{
    public string Directory { get; } = SpecialDirectories.Temp;

    public string File { get; } = {|RH2011:FileSystem.GetTempFileName|}();
}
```

After, B:
```csharp
using System.IO;

using Microsoft.VisualBasic.FileIO;

internal class DirectoryFixture
{
    public string Directory { get; } = {|RH2011:SpecialDirectories.Temp|};

    public string File { get; } = {|RH2011:FileSystem.GetTempFileName|}();
}
```

The neighbours, all further .NET members found that return the directory or create something in it by their own purpose:

| Use | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `Path.GetTempPath()` and the other three methods | not reported | reported | reported |
| `SpecialDirectories.Temp`, in every .NET project | not reported | not reported | reported |
| `new Computer().FileSystem.GetTempFileName()`, only in a Windows Forms project | not reported | not reported | reported |
| `new Computer().FileSystem.SpecialDirectories.Temp`, only in a Windows Forms project | not reported | not reported | reported |
| `new TempFileCollection()` without a directory, from `System.CodeDom` | not reported | not reported | not reported |

Why A: hardly any C# test uses these members, and a list of four well-known methods is easy to remember.

Evidence: the names come from a search of the reference documentation of .NET 11, ASP.NET Core 11, Windows Desktop 10, and .NET Framework 4.8; other packages were not searched. `SpecialDirectories.Temp` compiled on net11.0 without a package and returned `/tmp` on Linux; both `Computer` rows compile on net10.0-windows; `new TempFileCollection().AddExtension("x")` returned a path below `/tmp`. No file of this repository holds any of them; Scruffy was not searched.

## Internal choices

1. **The reason in RH2011-002 claims too much.** "These are the .NET methods whose own job is to return the temporary directory or to create something in it" is not true as a complete statement (question 1). Under A, let the spec and the change doc say that the four are the common ones and that the list is closed by decision, and name `SpecialDirectories.Temp` under RH2011-003 as not reported. Alternative: leave the text; the next reader then takes the missing member for a bug.
2. **"Binds to" in RH2011-002.** Two uses that compile are missed by one of the two ways to read the binding (table above). Recommend one example each in the spec, `object o = Path.GetTempPath;` and the `dynamic` argument, so the requirement is pinned by its examples. Alternative: tests only.
3. **Boundaries stated as lists (question 12).** RH2011-001 and RH2011-003 are stated by their cause. RH2011-004 states the cause (named, neither called nor passed on) and then two members; those are the only two found. No change needed, except that a method of the user named `nameof` is a use.
4. **Owner of the test-code decision.** Call the existing `IsTestCode`, or move it into a type of its own that both use. Both are right; a second copy of the two property names is not (FC-015). Recommend the move only if it stays a pure move, with the code owners of `shared/line-count.md` updated as handover 02 says.
5. **Facts in the change doc depend on the MSTest version.** Its statement on MSTest is limited to 4.5.3, which I confirmed for VSTest and for Microsoft.Testing.Platform. With MSTest 4.0.2, `TestContext.TestRunDirectory` was a directory per run (`TestResults/Deploy_ <time>_<number>`) without any `[DeploymentItem]`, on both platforms. The sentence "only with a `[DeploymentItem]`" needs the version next to it. The rule page says "often the build output directory" and stays true.
6. **The page's correction under nullable reference types.** `Path.Combine(TestContext.TestRunDirectory, ...)` gives warning CS8604 there, because the property is declared nullable. Recommend leaving the example as it is, like the issue's; it is correct without nullable reference types and only a warning with them.

## Issue goals

- *Reported members*, *scope*, *category*, *no code fix*: kept, decided by the maintainer.
- *Alternative named by the message*: changed by answer 3 to "Use the test directory instead."; the page names the properties. Visible, and decided.
- `TestContext.DeploymentDirectory` as an alternative: dropped by the draft. With MSTest 4.5.3 it equals `TestRunDirectory` or the build output directory, so the page loses nothing.
- *Motivation, "not found next to the other test results" and "collide with files of another run"*: the replacement cures neither by itself; the draft says so already.
- *Own tests may need a justified suppression*: by the runs above, at most one CLI test needs a directory outside the test directory. A suppression in `tests/Reihitsu.Cli.Test/Helpers/TemporaryDirectoryFixture.cs` would excuse every CLI test for the sake of that one, which answer 4 does not allow.

## Architecture findings

_None._ The decision which code is test code has one owner today; see *Internal choices*, 4.

## Follow-up candidates

_None._
