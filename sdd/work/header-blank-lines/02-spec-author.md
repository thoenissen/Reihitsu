Role: spec author
Commit: 96c97cf (code as on `main` at 27e63c0)
Verdict: change doc written

The specs, the change doc `sdd/changes/2026-12/header-blank-lines.md` (`Draft`), the four rule pages, and the four rows of the package README are written on the answers to questions 1 to 9 of the first batch. Four further cases that no answer names are under *Output questions*. The spec decides none of them; the tests of the cases it does decide can be written without them, but the answers belong into the spec before the tests of the new rules are finished.

## Changed requirements

- FMT-BLANK-021 — Two members are separated by a blank line — clarified (points to the two new requirements)
- FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards — changed (covers the two new gaps)
- FMT-BLANK-027 — The file attribute lists are followed by a blank line — added
- FMT-BLANK-028 — The extern alias directives are followed by a blank line — added
- SHARED-HEADER-001 — A header element needs a blank line behind it — added
- SHARED-HEADER-002 — Code on the element's line is not reported — added
- SHARED-HEADER-003 — The diagnostic is on the element — added
- SHARED-HEADER-004 — The fix inserts the missing blank lines — added
- SHARED-HEADER-005 — Documentation written behind the element withholds the fix — added
- RH5050-001, RH5050-002 — extern alias directives: reported, fix — added
- RH5051-001, RH5051-002 — using directives: reported, fix — added
- RH5052-001, RH5052-002 — file attribute lists: reported, fix — added
- RH5053-001, RH5053-002 — head of a file-scoped namespace: reported, fix — added
- FMT-BREAK-009, FMT-BREAK-064, FMT-BREAK-070 — examples only: their outputs show the new blank lines

Non-goals of RH5114, RH5119, RH5501, and RH5503 point to the new rules. `sdd/formatter-architecture.md` names the new gaps in the blank-line phase's row.

## Examples for the tests

FMT-BLANK-026 (the new examples at its end), FMT-BLANK-027, FMT-BLANK-028, SHARED-HEADER-001 to SHARED-HEADER-005, RH5050-001 to RH5053-002, and the changed outputs of FMT-BREAK-009, FMT-BREAK-064, and FMT-BREAK-070. Tests that pin today's output of these last three change with them.

## Examples checked

All 156 C# blocks of the new and changed examples were written to a fixture directory outside the repository, without markup.

- `scripts/compile-fixture.sh`: the only errors are CS0430 on every block with `extern alias` (no reference has that alias) and CS8805 on every block with top-level statements (the script compiles a library). These blocks are parsed only; every other block compiles.
- `scripts/format.sh --force` with today's code: every formatter output of FMT-BLANK-026 to FMT-BLANK-028, FMT-BREAK-009, FMT-BREAK-064, and FMT-BREAK-070, and every fix result of SHARED-HEADER-004 and RH5050-002 to RH5053-002, stays unchanged, so no existing requirement works against them.
- Input against output of every pair of FMT-BLANK-026 (new examples), FMT-BLANK-027, FMT-BLANK-028, SHARED-HEADER-004, and RH5050-002 to RH5053-002: they differ only in blank lines, except the last example of FMT-BLANK-028, where the using phase also reorders the directives; today's output of its input has that order.
- Fix results of RH5051 and RH5053: where the element is the only gap of the input, formatting the input today gives the fix result.
- SHARED-HEADER-002: `scripts/apply-fix.sh --diagnostics-only RH5501` reports the second example.
- SHARED-HEADER-005: `scripts/apply-fix.sh RH8303` moves the `///` comment and writes the blank line above it; RH8302 reports an empty line below the comment left behind the directive; RH8303 does not report the `/** */` form.
- Not run, because it is not built: what RH5050 to RH5053 report, and their fixes.
- `scripts/test.sh --project architecture`: 3 of 368 tests fail, each only because the rules and tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. The index, `Uses`, and ledger tests pass.

## Output questions

The recommended option follows the reason of an earlier answer where the question says so; the lead decides whether that answer covers the case.

**10 · RH5050 to RH5053 · a comment directly below the element, with a blank line below the comment**

Input:
```csharp
using System;
// about C

class C;
```

Before (`main`): RH5020 (Comments should be preceded by a blank line) reports the comment. The formatter writes a blank line above the comment and keeps the other.

After, A (recommended): RH5051 (Using directives should be followed by a blank line) reports `using System;` as well, and its fix gives the formatter's output.
```csharp
using System;

// about C

class C;
```

After, B: only RH5020 reports; the blank line below the comment counts for the new rule.

The neighbour without the blank line below the comment is reported by both, as answered in question 6.

Why A: the line below the directive is not blank, and with RH5020 turned off nothing else would say so. Answer 6 names a comment directly below the element but does not show this blank line; the rules for blank lines in front of statements, which it names, would count it.

**11 · RH5050 to RH5053 · a region directive that misses a blank line elsewhere in the gap**

Input 1:
```csharp
using System;

#region R
class C;

#endregion // R
```
Input 2:
```csharp
using System;

// about C
#region R

class C;

#endregion // R
```
Input 3:
```csharp
using System;
#region R
class C;

#endregion // R
```

Before (`main`): RH5032 (Region directives should be followed by a blank line) reports the `#region` of inputs 1 and 3, and RH5031 (Region directives should be preceded by a blank line) that of inputs 2 and 3. The formatter writes every missing blank line.

After, A (recommended): the new rule asks only for the blank line behind the element. Inputs 1 and 2 are not reported by it. In input 3, `using System;` is reported, as answered in question 6, and its fix writes only the blank line above the directive; RH5032 stays.
```csharp
using System;

#region R
class C;

#endregion // R
```

After, B: `using System;` is reported in all three inputs, and the fix writes every blank line the formatter writes. For inputs 1 and 3:
```csharp
using System;

#region R

class C;

#endregion // R
```
For input 2:
```csharp
using System;

// about C

#region R

class C;

#endregion // R
```

Why A: in inputs 1 and 2 a blank line already follows the directive, and the missing one belongs to the region, which has rules of its own. The reason of answer 7, the same layout from the fix as from formatting, speaks for B.

**12 · RH5050 to RH5053 · the code stands behind a comment that spans several lines**

Input:
```csharp
using System; /* a
b */ class C;
```

Before (`main`): RH5104 (Comments must be on their own line) reports the comment. The formatter refuses the file.

After, A (recommended): RH5051 reports `using System;` as well, and offers no fix.

After, B: RH5051 does not report it.

Why A: the class is not on the directive's line, and the rule for the blank line behind a closing brace, whose boundary answer 8 takes over, reports this shape without a fix.

**13 · RH5050 to RH5053 · an element that is not complete**

Input 1:
```csharp
using System
class C;
```
Input 2, where the parser takes the `extern` for the start of an extern alias directive:
```csharp
namespace N;

extern X;
class C;
```

Before (`main`): the compiler reports the error; no rule reports the gap. The formatter leaves both unchanged.

After, A (recommended): neither is reported: an element without its `;` or `]`, and an `extern` without the `alias` keyword.

After, B: `using System` and `extern X;` are reported.

The neighbour is the complete element, which is reported.

Why A: the compiler already reports the error, and the element is reported once it is complete. RH5119 (Extern alias directives must be placed on separate lines) was decided this way for both shapes, for this reason.

## Internal choices

- One shared spec, `sdd/specs/shared/header-blank-lines.md` (prefix SHARED-HEADER), holds what the four rules share; the alternative, restating it in each rule's spec, is against `sdd/README.md`.
- FMT-BLANK-026 is extended to the two new gaps, and each new gap has a requirement of its own; the alternative, one requirement for all header gaps, is rejected because each gap has its own reason.
- The fix is withheld for a documentation comment of the next element that starts on the element's line (SHARED-HEADER-005), a rare input class; the alternative, moving the comment, is the RH8303 fix's job.
- The code-fix titles follow `Insert blank line after closing brace` of RH5030; they are listed in the change doc under *Texts and severity*.
- The pages of RH5501 to RH5504 stay unchanged: what these rules report and write does not change, and each page's correction is the output of its own fix.
- `Code owners` of the shared spec is `—` until a type implements it; the implementer names the type there and in `sdd/specs/README.md`.

No code fix's result changes: no fix hands a compilation unit or a namespace to the formatter, and the RH7201 to RH7207 fixes run the using phase alone. This was read from the calls in `Reihitsu.Analyzer.CodeFixes`, not run.

Outside this role's files, a new rule also has entries in the two resource files, `.editorconfig`, and `Reihitsu.sln`.

## Follow-up candidates

_None._
