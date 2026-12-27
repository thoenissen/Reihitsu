Role: spec author
Commit: e77f2b8e
Verdict: shape question

The answer decides the whole draft (where the expected header stands and what the fix replaces, or only a withheld fix), so no spec, change doc, or rule page is written yet.

## Changed requirements

_None yet._ Expected after the answer:

- A: RH8402-003, RH8402-005, and RH8402-006 changed. RH8402-004 (diagnostic at the start of the file) stays.
- B: RH8402-005 changed; the fix is withheld.
- C: RH8402-003 changed; nothing is reported.
- Each needs a change doc.

## Examples for the tests

_None yet._

## Examples checked

The issue says its fix output was derived and never run. It has now been run, on a Release build of `e77f2b8e`, outside the repository, with `copyrightText` set to `// Copyright (c) Example.`:

- **Diagnostics are reachable.** `dotnet build <file>.cs` on a real file-based program, with the analyzer and `reihitsu.json` added by a `Directory.Build.props` and the compiler toolset 5.13.0, reports RH8402 at (1,1) for every file that starts with `#!`, also when the configured header stands directly behind `#!`. (The compiler of SDK 11.0.101 alone is 5.12 and refuses the locally built analyzer with CS9057.)
- **The fix breaks the code.** The analyzer and the code-fix provider were run in a workspace with the `FileBasedProgram` feature. The fix is offered and writes the header in front of `#!`; the input has no compile error, the result has CS9378. The same holds with a blank line, an old header, the correct header, or a note and `#:property` behind `#!`.
- **`#:` is not affected.** For a file that starts with `#:property`, the fix writes the header in front of it and the result compiles.
- **`#!` that is not at the start of the file** (a blank line above it) is CS9378 before any fix, so the input is already broken.
- **Without the `FileBasedProgram` feature**, a `#!` that starts the file is still parsed as the shebang directive and is CS9314 in the input already.
- The outputs of option A below are not built. The order `#!`, header, `#:property`, code was compiled with `dotnet build` and has no error.
- Not verified: `dotnet format` applying the fix to a file-based program. It accepts such a file, but its run changed nothing, and the analyzer had not loaded in it (compiler version above).

## Output questions

**1 · RH8402 · Files must start with configured copyright header — a file that starts with `#!`**

`#!` has to be the first characters of the file; anything in front of it is compile error CS9378. The configured header is `// Copyright (c) Example.`.

Input (compiles today):
```csharp
#!/usr/bin/env dotnet
Console.WriteLine();
```

Before (`main`): reported at the start of the file, and the fix writes code that does not compile:
```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
Console.WriteLine();
```

After, A (recommended): reported at the start of the file; the fix writes the header on the line behind `#!`:
```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
Console.WriteLine();
```
This result is then not reported. On `main` it is reported.

After, B: reported, no fix offered. The file with the header behind `#!` stays reported too, so such a file can never satisfy the rule.

After, C: a file that starts with `#!` is not checked: neither file is reported.

Under A, the lines behind `#!` are treated as the start of any other file is today. The neighbouring cases:

An old header behind `#!` is replaced:
```csharp
#!/usr/bin/env dotnet
// Copyright (c) Old Corp.
Console.WriteLine();
```
```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
Console.WriteLine();
```

Another comment is kept below the header, and so is a `#:` line:
```csharp
#!/usr/bin/env dotnet
// Prints a line
#:property X=1
Console.WriteLine();
```
```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
// Prints a line
#:property X=1
Console.WriteLine();
```

A blank line between `#!` and the header is reported, and the fix removes it, as it does for a blank line at the start of a file today:
```csharp
#!/usr/bin/env dotnet

// Copyright (c) Example.
Console.WriteLine();
```
```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
Console.WriteLine();
```

The other side of the boundary, unchanged under every option: a file that starts with `#:` and no `#!` still gets the header in front of it, which compiles:
```csharp
#:property X=1
Console.WriteLine();
```
```csharp
// Copyright (c) Example.
#:property X=1
Console.WriteLine();
```

`#!` is the only line the header moves behind.

Why A: it is the only option under which such a file carries the header, is checked for it, and compiles.

(For the lead, not part of the question.) Requirements touched: RH8402-003, RH8402-005, RH8402-006. SHARED-FIX-003 already forbids offering today's fix, because its result has a new compile error, while RH8402-005 demands it. So keeping today's output is no option. C is not in the issue; it is listed because it is the third reading that leaves no broken fix.

## Internal choices

- What decides the case is that the file's text starts with the `#!` directive, not whether the project is a file-based program: the parser reads the directive the same way with and without the feature. Alternative: ask the parse options for the feature, which adds a condition and changes no result that compiles.
- Under A, the change is stated as one principle, "behind a `#!` line that starts the file, everything RH8402 says about the start of the file holds for the line behind it", as one new requirement that RH8402-003, RH8402-005, and RH8402-006 refer to. Alternative: repeat the condition in each of the three.

## Follow-up candidates

_None._
