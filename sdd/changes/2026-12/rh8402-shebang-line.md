# RH8402 expects the header behind a `#!` line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8402-008 (new), RH8402-002, RH8402-003, RH8402-005, RH8402-006 |

## What

In a file that starts with a `#!` line, the configured header stands on the line behind it. The analyzer accepts it there, and the code fix writes it there. The text behind the `#!` line is treated as the text of any other file, so an old header there is replaced, another comment is kept, and a blank line in front of the header is reported. RH8402-008 states this once; the other requirements refer to it.

The diagnostic stays at the start of the file. `#!` is the only line the header moves behind.

## Why

A file-based program can start with `#!/usr/bin/env dotnet`, and `#!` has to be the first characters of the file. The fix wrote the header in front of it, which turns code that compiles into the compile error CS9378. The analyzer accepted the header only in front of `#!`, so no such file could compile and satisfy the rule.

## Visible output changes

"Before" is the output on `main`. The configured header is `// Copyright (c) Example.`. Every input starts with `#!` and compiles as a file-based program.

### 1. A file without a header

```csharp
#!/usr/bin/env dotnet
System.Console.WriteLine();
```

Reported at the start of the file, before and after. Fix before, which does not compile:

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
System.Console.WriteLine();
```

Fix after:

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
System.Console.WriteLine();
```

### 2. A file with the header behind `#!`

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
System.Console.WriteLine();
```

Before: reported, with a fix that writes a second header in front of `#!`. After: not reported.

### 3. An old header behind `#!`

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Old Corp.
System.Console.WriteLine();
```

Reported before and after. Fix before:

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
// Copyright (c) Old Corp.
System.Console.WriteLine();
```

Fix after:

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
System.Console.WriteLine();
```

### 4. Another comment and a `#:` line behind `#!`

```csharp
#!/usr/bin/env dotnet
// Prints a line
#:property X=1
System.Console.WriteLine();
```

Reported before and after. Fix before:

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
// Prints a line
#:property X=1
System.Console.WriteLine();
```

Fix after:

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
// Prints a line
#:property X=1
System.Console.WriteLine();
```

### 5. A blank line between `#!` and the header

```csharp
#!/usr/bin/env dotnet

// Copyright (c) Example.
System.Console.WriteLine();
```

Reported before and after. Fix before:

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet

// Copyright (c) Example.
System.Console.WriteLine();
```

Fix after:

```csharp
#!/usr/bin/env dotnet
// Copyright (c) Example.
System.Console.WriteLine();
```

### 6. An old header on the line of the code behind `#!`

```csharp
#!/usr/bin/env dotnet
/* Copyright (c) Old Corp. */ System.Console.WriteLine();
```

Reported before and after. Fix before, which does not compile:

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
/* Copyright (c) Old Corp. */ System.Console.WriteLine();
```

After: no fix offered. Replacing the old header would change a line on which a comment and code stand together (SHARED-FIX-017). The same line at the start of a file without `#!` has no fix today either.

### Unchanged: another directive starts the file

A file that starts with `#:property X=1` still gets the header in front of that line, which compiles.

## Decisions

### The header stands behind the `#!` line (maintainer, answer 1A)

The maintainer chose this for changes 1 to 5 and the unchanged case: it is the only reading under which such a file carries the header, is checked for it, and compiles. The line behind `#!` is treated as the first line of any other file is, and `#!` is the only line the header moves behind.

### An old header on the line of the code gets no fix (covered by the maintainer's answer 1A)

Change 6 was not shown in the question. The answer's reason decides it: the line behind `#!` is treated as the first line of any other file is, and there SHARED-FIX-017 withholds the fix that would replace an old header on a line of code.

### The comparison uses the first line break behind the `#!` line

The fix leaves the `#!` line as it is, its line break included, and writes the header in the line ending detected for the file. Where the two differ, comparing with the file's very first line break would report a header of several lines that the fix has just written.

### The characters of the file decide, not the project

`#!` at the start of a file is read as the same directive with and without the compiler's support for file-based programs, and in a project without it the file does not compile anyway (CS9314). Asking for that support would add a condition that changes no result that compiles.

### The rule page stays as it is

The page describes the normal case; a file that starts with `#!` is an exception to it.

## Alternatives considered

- **Report such a file and offer no fix** — rejected: the file could never satisfy the rule, so the warning could only be suppressed.
- **Do not check such a file** — rejected: a file that can carry the header would go without it unnoticed.
- **Repeat the condition in RH8402-003, RH8402-005, and RH8402-006** — rejected: it is one decision with one reason, and three statements of it could drift apart.
