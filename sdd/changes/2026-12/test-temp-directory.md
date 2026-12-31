# Report the system's temporary directory in tests

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | new spec: RH2011 (RH2011-001 to RH2011-005) |

## What

A new Design rule, **RH2011 — Tests should not use the system's temporary directory** (Design, Warning, enabled, no fix), reports the use of four .NET methods that return the system's temporary directory or create something in it, in the code of a test project.

- **Code judged** (RH2011-001) — all code of a test project, decided as RH2008 and RH2111 decide it (SHARED-LINES-003), and nothing outside one.
- **Uses reported** (RH2011-002) — `Path.GetTempPath`, `Path.GetTempFileName`, `Directory.CreateTempSubdirectory`, and `Microsoft.VisualBasic.FileIO.FileSystem.GetTempFileName`, as a call or as a method group, however the name is written.
- **Not reported** (RH2011-003, RH2011-004) — every other way to the directory, such as an environment variable or Visual Basic's `SpecialDirectories.Temp`, and a mention that is no use, such as `nameof`.
- **Diagnostic** (RH2011-005) — one per use, on the method as written.

This repository's own tests are changed to follow the rule.

## Why

The temporary directory is shared with every other program of the user. Files that a failed or aborted test leaves there pile up on developer machines and build agents, do not lie with the output of the test project, and can collide with the files of another run.

The test directory of a framework is not always one per run: read inside a running test, it was the build output directory for NUnit 4 (`TestContext.CurrentContext.WorkDirectory`), for xUnit 2 (`AppContext.BaseDirectory`), and for MSTest 4.5.3 without deployment (`TestContext.TestRunDirectory`); with that version, only a `[DeploymentItem]` made the MSTest directory one of the run's own. MSTest 4.0.2 differs: there it was a directory per run without any `[DeploymentItem]`. The rule therefore keeps files out of the shared system directory, but does not by itself separate two runs of one build; the rule page recommends a uniquely named directory per test for that.

## Visible output changes

In every example, "before" is `main`, where no rule reports these uses.

**1. A new diagnostic in the code of a test project.** Before: not reported. After:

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

| Where the use stands | Before | After |
|---|---|---|
| Test class in a test project | not reported | reported |
| Helper, fixture, or other class in a test project | not reported | reported |
| Test base class or helper in a shared library that is not a test project | not reported | not reported |
| Production project | not reported | not reported |

**2. Which uses are reported.** Each row is one use in the code of a test project:

| Use | Before | After |
|---|---|---|
| `Path.GetTempPath()`, also through `using static` or an alias | not reported | reported |
| `Func<string> get = Path.GetTempPath;`, also converted to another type, as in `object get = Path.GetTempPath;` | not reported | reported |
| `Path.GetTempFileName()` | not reported | reported |
| `Directory.CreateTempSubdirectory()`, with or without a prefix, also a `dynamic` one | not reported | reported |
| `Microsoft.VisualBasic.FileIO.FileSystem.GetTempFileName()` | not reported | reported |
| `Environment.GetEnvironmentVariable("TEMP")`, also `"TMP"` and `"TMPDIR"` | not reported | not reported |
| `nameof(Path.GetTempPath)`, and `<see cref="Path.GetTempPath"/>` | not reported | not reported |
| `nameof(Path.GetTempPath)` where `nameof` is a method the code declares itself | not reported | reported |
| `Microsoft.VisualBasic.FileIO.SpecialDirectories.Temp`, and the members of `new Computer().FileSystem` in a Windows Forms project | not reported | not reported |
| `Path.GetRandomFileName()` | not reported | not reported |
| `fileSystem.Path.GetTempPath()` of a file system wrapper or mock | not reported | not reported |
| A path written as text, such as `"/tmp/x"` | not reported | not reported |

**3. The message.** It is the same for every use and every test framework: "Tests should not use the system's temporary directory. Use the test directory instead."

**4. A new rule page, `documentation/rules/RH2011.md`,** which names the test directory of MSTest, NUnit, and xUnit, and a row for the rule in the package's README.

## Decisions

### The rule's basics

The maintainer decided the title, "Tests should not use the system's temporary directory", the category Design, the severity Warning, that the rule is enabled by default and has no code fix, and that each use is marked once, on the method as written, so a call and a method passed as a delegate are marked alike.

### All code of a test project is judged

The maintainer decided that the rule judges all code of a test project, as RH2008 and RH2111 tell it from production code, and nothing outside one. Tests usually create their directories in a shared fixture or helper. The cost is that a test base class in a library that is not a test project is not judged.

### Four methods, and the list is complete

The maintainer decided the four methods, as a call or a method group, also through `using static` or an alias. They are the common .NET methods that return the temporary directory or create something in it, not all of them: the list is closed by decision, and any other way to the directory is not reported. That leaves out Visual Basic's `SpecialDirectories.Temp` and the file system members of `Computer` in a Windows Forms project. Environment variables, `nameof`, `Path.GetRandomFileName`, wrappers and mocks, and paths written as text are not reported. A `cref` in a documentation comment is neither a call nor a method group and is not reported either.

Every call and every method group of the four is a use, so a method group converted to `object`, a call with a `dynamic` argument, and a method group passed to a method that the code itself names `nameof` are reported.

### One message for every framework

The maintainer decided the message, which names the test directory without a property. Which property fits depends on where the use stands: a helper class has no `TestContext` of MSTest of its own. The rule page names the directory of each of the three frameworks.

### This repository's own tests follow the rule

The maintainer decided that this repository's own uses, 8 in 8 test files, are changed together with the rule. A suppression with its reason is allowed at a single use, and only where a test cannot work below the test directory, for example because it must not lie below the repository's own `reihitsu.json` or repository root. The rule is not exempted for the repository, and its severity is not changed.

### The rule recognizes the method, not its name

A use is recognized by the method the compiler resolves the name to. A check of the text would miss `using static` and an alias, and would report the method of a wrapper or a mock that shares the name.

## Alternatives considered

- **Judge only the test classes of MSTest, NUnit, and xUnit** — rejected by the maintainer: the fixtures and helpers in which tests create their directories would never be reported.
- **Report reading `TEMP`, `TMP`, and `TMPDIR` too** — rejected by the maintainer: tests that check or set up the environment of another process read them as well.
- **Report only `Path.GetTempPath`** — rejected by the maintainer: the other three methods create files and directories in the same place.
- **Name the framework's property, or `AppContext.BaseDirectory`, in the message** — rejected by the maintainer: which one fits depends on where the use stands.
- **Exempt this repository's own tests**, as RH2010 did at first — rejected by the maintainer.
- **Offer a code fix** — rejected: which directory fits, and how the code reaches it, depends on the test.
