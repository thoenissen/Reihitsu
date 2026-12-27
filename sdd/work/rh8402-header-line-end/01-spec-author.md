Role: spec author
Commit: 7a5ba51
Verdict: change doc written

Files: `sdd/specs/analyzer/RH8402.md`, `sdd/changes/2026-12/rh8402-header-line-end.md` (Draft).

## Changed requirements

- RH8402-003 — A file that does not start with the header is reported — changed (the header must be followed by a line break or the end of the file)
- RH8402-006 — The fix replaces an old header and keeps the lines behind it — clarified (a run that also holds comments without the word `copyright` is replaced as a whole; today's output)

`Uses` gains SHARED-FIX-003 and SHARED-FIX-017. No new requirement ID, no resource text changed. The first non-goal now says "on the lines after the header".

## Examples for the tests

- RH8402-003: `// </copyright> extra` (reported, regression); the same text on the next line, and end of file directly behind the header (not reported); `/* Copyright (c) Example. */` followed by code (reported, no fix), by `// note` (reported), and by a line break (not reported). With a `copyrightText` that ends with a line break: ` extra` reported, a correct file with code on the next line **not** reported, end of file without a line break reported. Each line terminator the requirement lists.
- RH8402-006: note behind and in front of the old header, with a blank line between them. These pass on `main`.

## Examples checked

The new diagnostic was run with a throwaway prototype of the changed comparison in a separate worktree, deleted afterwards; nothing of it is in this branch. All runs were LF and CRLF, with `scripts/apply-fix.sh RH8402 <dir> --config <file>`; every fixture and result named here compiles (`scripts/compile-fixture.sh`: 13 of 13).

- RH8402-003, ` extra`: `main` `no-diagnostic` (lead's intake check); prototype `fixed` in one iteration, result as in the change doc.
- RH8402-003, text on the next line, end of file: `no-diagnostic`.
- RH8402-003, header ending with a line break: ` extra` `fixed`; next line and correct file `no-diagnostic`; end of file without a line break `fixed` (also on `main`'s comparison).
- RH8402-003, `/* Copyright (c) Example. */`: code behind it `no-fix-offered`; `// note` behind it `fixed`; line break `no-diagnostic`.
- RH8402-003, U+2028 behind the header: `no-diagnostic`; U+FEFF behind it: `fixed`. Lone `\r`, U+0085, and U+2029 were not run.
- RH8402-006, both mixed runs: `fixed`, results as written.
- Change doc, change 4: `fixed`, results as written.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

The issue and its comment report the maintainer's round 8 decisions in agent text only. Questions 1 and 2 show their consequences; question 3 is not named in either.

**1 · RH8402 · Files must start with configured copyright header — text behind the header on its last line**

Configured header: the first three lines below without ` extra`.

Input:
```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright> extra
// File note

namespace N;
```

Before (`main`): not reported.

After, A (recommended): reported at the start of the file; the fix replaces all leading comments, the note included, as it does for every old header today:
```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>

namespace N;
```

After, B: reported; no fix offered.

The other side of the boundary, under both options: without ` extra`, the file is not reported and the note stays.

Why A: the file has a wrong header, and the fix treats it like every other wrong header.

**2 · RH8402 · Files must start with configured copyright header — code behind a `/* */` header on its line**

Configured header: `/* Copyright (c) Example. */`.

Input:
```csharp
/* Copyright (c) Example. */ namespace N;
```

Before (`main`): not reported.

After, A (recommended): reported at the start of the file; no fix offered, because the comment shares its line with code.

After, B: not reported; only more comment text on the header's line is.

The neighbour `/* Copyright (c) Example. */ // note` is reported under both options, and the fix removes `// note`. With a line break behind the header, nothing is reported.

Why A: it is the rule as decided, a line break or the end of the file behind the header.

**3 · RH8402 · Files must start with configured copyright header — a header without the word "copyright"**

Configured header: `// Licensed under MIT.`.

Input:
```csharp
// Licensed under MIT. extra
namespace N;
```

Before (`main`): not reported.

After, A (recommended): reported; the fix keeps the old line below the header, as it does today for every leading comment without the word "copyright":
```csharp
// Licensed under MIT.
// Licensed under MIT. extra
namespace N;
```

After, B: reported; the fix replaces the line:
```csharp
// Licensed under MIT.
namespace N;
```

After, C: reported; no fix offered.

The same choice holds for the configured header `/* Licensed under MIT. */` and the input `/* Licensed under MIT. */ namespace N;`: A writes the header above that line, so it stands there twice.

Why A: no text of the user is lost, and the leftover line is easy to delete by hand.

For the lead: RH8402-005 already demands option A, so question 3 may count as resolved. I list it because the duplicated header looks wrong and is new for files accepted today. RH8402-005 is unchanged; B or C needs a change there.

## Internal choices

- The condition stays in RH8402-003 instead of a new requirement: it is a qualifier of "starts with the header", and the issue names that requirement.
- A line break is each of the five terminators C# recognizes, as elsewhere in the specs; the alternative, only `\r` and `\n`, would report a file accepted today.
- A header that ends with a line break brings the required line break itself; requiring a second one would report correct files and the fix would never satisfy it. An implementation has to handle this case explicitly.
- The clarification of RH8402-006 needs no change doc; it is mentioned in this one because it concerns the output of change 2.
- The rule page is unchanged: it already says a file has to start with the header, and text on its last line is a corner case.

## Follow-up candidates

_None._
