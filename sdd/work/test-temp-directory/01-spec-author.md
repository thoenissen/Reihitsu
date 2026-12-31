Role: spec author
Commit: 2e9b1b5
Verdict: shape question

No change doc and no spec are written yet. The three questions below decide the shape of every requirement of the new rule; the full draft follows on the answers. The draft uses the rule ID RH2011, the next free one of the RH20 range on `main` (f3add54).

## Changed requirements

_None yet._ Planned: a new spec for RH2011 and a change doc.

## Examples for the tests

_None yet._

## Examples checked

- The C# inputs of questions 1 and 2, with their `using` directives, compile in a scratch MSTest 4.5.3 project on net11.0 (the wrapper row's `fileSystem` is only named, not compiled). The rule does not exist, so no diagnostic was run; "Before" is "not reported" because no rule covers these calls.
- Every member under "reported" in option 2A, called on Linux, returned a path below the system's temporary directory; with `TMPDIR` set to another directory, `Path.GetTempPath()` returned that one. `Path.GetRandomFileName()` returned a bare name.
- Directories, read inside a running test (`dotnet test`, VSTest, net11.0): see *Facts* below.

## Output questions

Given in all three, open to correction in the same answer: the rule is new, titled "Tests should not use the system's temporary directory", category Design, severity Warning, enabled by default, without a code fix, with a rule page and a row in the package README. The marked span is the method as written (`Path.GetTempPath`, without the argument list), so a call and a method passed as a delegate are marked alike, once per use.

**1 · RH2011 · Tests should not use the system's temporary directory — which code is judged**

Input, in a test project:
```csharp
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class SettingsTests
{
    [TestMethod]
    public void SaveWritesFile()
    {
        var directory = Path.GetTempPath();
    }
}

internal class DirectoryFixture
{
    public string Directory { get; } = Path.GetTempPath();
}
```

Before (`main`): not reported.

After, A (recommended), all code of a test project:
```csharp
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class SettingsTests
{
    [TestMethod]
    public void SaveWritesFile()
    {
        var directory = {|RH2011:Path.GetTempPath|}();
    }
}

internal class DirectoryFixture
{
    public string Directory { get; } = {|RH2011:Path.GetTempPath|}();
}
```

After, B, only types that are test classes of MSTest, NUnit, or xUnit:
```csharp
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class SettingsTests
{
    [TestMethod]
    public void SaveWritesFile()
    {
        var directory = {|RH2011:Path.GetTempPath|}();
    }
}

internal class DirectoryFixture
{
    public string Directory { get; } = Path.GetTempPath();
}
```

The boundary, for the same call:

| Where the call stands | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| Test class in a test project | not reported | reported | reported |
| Helper, fixture, or other class in a test project | not reported | reported | not reported |
| Test base class in a shared library that is not a test project | not reported | not reported | reported |
| Helper class in such a library | not reported | not reported | not reported |
| Production project | not reported | not reported | not reported |

A test project is one that the build marks as such, exactly as RH2008 and RH2111 (the line limits) already decide it. The rows are complete.

Why A: tests usually create their directories in a shared fixture or helper, which B would never report.

**2 · RH2011 · Tests should not use the system's temporary directory — which uses are reported**

Input: each row is one use in judged code. Before (`main`): none is reported.

| Use | After, A (recommended) | After, B | After, C |
|---|---|---|---|
| `Path.GetTempPath()`, also through `using static` or an alias | reported | reported | reported |
| `Func<string> get = Path.GetTempPath;` | reported | reported | reported |
| `Path.GetTempFileName()` | reported | reported | not reported |
| `Directory.CreateTempSubdirectory()`, with or without a prefix | reported | reported | not reported |
| `Microsoft.VisualBasic.FileIO.FileSystem.GetTempFileName()` | reported | reported | not reported |
| `Environment.GetEnvironmentVariable("TEMP")`, also `"TMP"` and `"TMPDIR"` | not reported | reported | not reported |
| `nameof(Path.GetTempPath)` | not reported | not reported | not reported |
| `Path.GetRandomFileName()` | not reported | not reported | not reported |
| `fileSystem.Path.GetTempPath()` of a file system wrapper or mock | not reported | not reported | not reported |
| A path written as text, such as `"/tmp/x"` | not reported | not reported | not reported |

The four methods reported under A are the complete list: any other way to reach the directory is not reported.

Why A: these are the .NET methods whose own job is to return or create something in the temporary directory; reading a variable by name also happens in tests that check or set up an environment for another process.

**3 · RH2011 · Tests should not use the system's temporary directory — the message**

Input:
```csharp
var directory = {|RH2011:Path.GetTempPath|}();
```

Before (`main`): not reported.

After, one message per option:

| Project uses | After, A (recommended) | After, B | After, C |
|---|---|---|---|
| MSTest | "Tests should not use the system's temporary directory. Use the test directory instead." | "Tests should not use the system's temporary directory. Use the test directory instead, for example TestContext.TestRunDirectory." | "Tests should not use the system's temporary directory. Use a directory below AppContext.BaseDirectory instead." |
| NUnit | as above | "Tests should not use the system's temporary directory. Use the test directory instead, for example TestContext.CurrentContext.WorkDirectory." | as above |
| xUnit | as above | "Tests should not use the system's temporary directory. Use the test directory instead, for example AppContext.BaseDirectory." | as above |
| Another framework, or several at once | as above | "Tests should not use the system's temporary directory. Use the test directory instead, for example AppContext.BaseDirectory." | as above |

The rows are complete. Under every option, the rule page names the directory of each of the three frameworks.

Why A: which directory fits depends on where the call stands — a helper class has no MSTest `TestContext` of its own — so the message states the goal and the rule page shows the ways.

## Facts

What the three framework properties return, read inside a running test:

| Framework | Property | Value |
|---|---|---|
| MSTest 4.5.3, no deployment | `TestContext.TestRunDirectory`, `DeploymentDirectory`, `ResultsDirectory` | the build output directory, `bin/Debug/net11.0` |
| MSTest 4.5.3, with a `[DeploymentItem]` | `TestContext.TestRunDirectory` | `TestResults/Deploy_ <time>_<number>`, one per run |
| MSTest 4.5.3, with a `[DeploymentItem]` | `TestContext.DeploymentDirectory` | the build output directory |
| NUnit 4 | `TestContext.CurrentContext.WorkDirectory` | the build output directory |
| xUnit 2 | none; `AppContext.BaseDirectory` | the build output directory |

- The issue's motivation holds only in part: without deployment, the test directory is the build output directory, shared by every run of that build. It keeps files out of the system directory, but they do not lie next to the test results and do not separate two runs; the issue's own example adds a GUID for that. The change doc and the rule page will claim no more than this.
- Not checked: other test hosts (Microsoft.Testing.Platform, IDE runners), xUnit v3, and Windows.

## Internal choices

- Test code is decided by SHARED-LINES-003, referenced and not restated, if 1A is chosen. Alternative: a requirement of its own. The decision now lives in a type of the line-count rules (`LineCountAnalyzerBase`); which type carries it for both is the implementer's.
- The rule ID comes from the RH20 range (what members do), not RH21 (which types are declared).
- For the lead, not decided here: this repository's own tests. A text search finds 8 uses in the 8 files the issue lists; the two in `src/Reihitsu.Tooling/TriviaFreeCommand.cs` are not test code. A directory below `bin/` lies under the repository's own `reihitsu.json`, and the CLI does read a configuration file from a parent directory of the checked path (run: an invalid `reihitsu.json` two and more levels up stops `--check` with exit code 2), so the CLI tests that rely on no configuration cannot simply move there. If a use can only be kept by a suppression or a severity change, that is escalation 6; for RH2010 the maintainer chose an exemption and a follow-up issue.

## Follow-up candidates

_None._
